// PadToSerial: コントローラを探して読む
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace PadToSerial
{
    struct RawPad
    {
        public bool Up, Down, Left, Right;
        public uint Buttons;
    }

    abstract class PadDevice
    {
        public string Name;
        public string MapKey;
        protected abstract string ButtonName(int index);

        public string InputName(int i)
        {
            const string arrows = "↑↓←→";
            if (i >= Input.Up && i < Input.Count) return Tx.T("十字 ", "D-pad ") + arrows[i - Input.Up];
            return ButtonName(i);
        }

        public abstract bool Read(bool useStick, out RawPad pad);
        public abstract Mapping DefaultMapping();
        public abstract Mapping DefaultSnes();
        public override string ToString() { return Name; }

        protected static string Clean(string s) { return s.Replace("=", "_").Replace("\r", "").Replace("\n", "").Trim(); }
    }

    sealed class XInputPad : PadDevice
    {
        static readonly string[] Names = { "A", "B", "X", "Y", "LB", "RB", "BACK", "START", "LS", "RS", "LT", "RT" };
        static readonly ushort[] Bits = { 0x1000, 0x2000, 0x4000, 0x8000, 0x0100, 0x0200, 0x0020, 0x0010, 0x0040, 0x0080 };
        readonly uint index;

        public XInputPad(uint index)
        {
            this.index = index;
            MapKey = "XInput";
            Name = Tx.T("Xbox 型のコントローラ ", "Xbox-type controller ") + (index + 1) + " (XInput)";
        }

        public static bool Present(uint index) { Native.XINPUT_STATE s; return Native.XInputRead(index, out s); }

        protected override string ButtonName(int i) { return i >= 0 && i < Names.Length ? Names[i] : "-"; }

        public override Mapping DefaultMapping() { return new Mapping(new[] { 0, 1, 2, 7 }, new[] { 5, 4, -1, -1 }); }

        public override Mapping DefaultSnes() { return Mapping.ForSnes(7, 6, 1, 0, 3, 2, 4, 5); }

        public override bool Read(bool useStick, out RawPad p)
        {
            p = new RawPad();
            Native.XINPUT_STATE s;
            if (!Native.XInputRead(index, out s)) return false;
            var g = s.Gamepad;
            for (int i = 0; i < Bits.Length; i++) if ((g.wButtons & Bits[i]) != 0) p.Buttons |= 1u << i;
            if (g.bLeftTrigger > 64) p.Buttons |= 1u << 10;
            if (g.bRightTrigger > 64) p.Buttons |= 1u << 11;
            p.Up = (g.wButtons & 0x1) != 0;
            p.Down = (g.wButtons & 0x2) != 0;
            p.Left = (g.wButtons & 0x4) != 0;
            p.Right = (g.wButtons & 0x8) != 0;
            if (useStick)
            {
                const int T = 16000;
                if (g.sThumbLY > T) p.Up = true;
                if (g.sThumbLY < -T) p.Down = true;
                if (g.sThumbLX < -T) p.Left = true;
                if (g.sThumbLX > T) p.Right = true;
            }
            return true;
        }
    }

    sealed class WinMMPad : PadDevice
    {
        readonly int id, xMin, xMax, yMin, yMax;

        public WinMMPad(int id, Native.JOYCAPS caps, string oemName)
        {
            this.id = id;
            xMin = caps.wXmin; xMax = caps.wXmax; yMin = caps.wYmin; yMax = caps.wYmax;
            if (xMax <= xMin) { xMin = 0; xMax = 65535; }
            if (yMax <= yMin) { yMin = 0; yMax = 65535; }
            string n = Clean(string.IsNullOrEmpty(oemName) ? caps.szPname : oemName);
            MapKey = "J:" + n;
            Name = n + Tx.T(" (ジョイスティック ", " (joystick ") + (id + 1) + ")";
        }

        protected override string ButtonName(int i) { return i >= 0 && i < 32 ? Tx.T("ボタン ", "Button ") + (i + 1) : "-"; }

        public override Mapping DefaultMapping() { return new Mapping(new[] { 0, 1, 2, 3 }, new[] { -1, -1, -1, -1 }); }

        public override Mapping DefaultSnes() { return Mapping.ForSnes(9, 8, 2, 1, 3, 0, 4, 5); }

        public override bool Read(bool useStick, out RawPad p)
        {
            p = new RawPad();
            var ji = new Native.JOYINFOEX { dwSize = Marshal.SizeOf(typeof(Native.JOYINFOEX)), dwFlags = Native.JOY_RETURNALL | Native.JOY_RETURNPOVCTS };
            if (Native.joyGetPosEx(id, ref ji) != 0) return false;
            p.Buttons = ji.dwButtons;
            int pov = ji.dwPOV;
            if (pov >= 0 && pov < 36000)
            {
                p.Up = pov <= 6750 || pov >= 29250;
                p.Right = pov >= 2250 && pov <= 15750;
                p.Down = pov >= 11250 && pov <= 24750;
                p.Left = pov >= 20250 && pov <= 33750;
            }
            if (useStick)
            {
                int cx = (xMin + xMax) / 2, rx = (xMax - xMin) / 4;
                int cy = (yMin + yMax) / 2, ry = (yMax - yMin) / 4;
                if (ji.dwXpos < cx - rx) p.Left = true;
                if (ji.dwXpos > cx + rx) p.Right = true;
                if (ji.dwYpos < cy - ry) p.Up = true;
                if (ji.dwYpos > cy + ry) p.Down = true;
            }
            return true;
        }
    }

    static class PadList
    {
        public static List<PadDevice> Find()
        {
            var list = new List<PadDevice>();
            for (uint i = 0; i < 4; i++)
                if (XInputPad.Present(i)) list.Add(new XInputPad(i));
            try { Native.joyConfigChanged(0); } catch (Exception) { }
            int n = Native.joyGetNumDevs();
            for (int id = 0; id < n && id < 16; id++)
            {
                var ji = new Native.JOYINFOEX { dwSize = Marshal.SizeOf(typeof(Native.JOYINFOEX)), dwFlags = Native.JOY_RETURNALL };
                if (Native.joyGetPosEx(id, ref ji) != 0) continue;
                var caps = new Native.JOYCAPS();
                if (Native.joyGetDevCaps((IntPtr)id, ref caps, Marshal.SizeOf(typeof(Native.JOYCAPS))) != 0) continue;
                list.Add(new WinMMPad(id, caps, OemName(id, caps.szRegKey)));
            }
            return list;
        }

        static string OemName(int id, string regKey)
        {
            try
            {
                string oem = null;
                string k1 = @"System\CurrentControlSet\Control\MediaResources\Joystick\" + regKey + @"\CurrentJoystickSettings";
                foreach (var root in new[] { Registry.CurrentUser, Registry.LocalMachine })
                    using (var k = root.OpenSubKey(k1))
                        if (k != null && (oem = k.GetValue("Joystick" + (id + 1) + "OEMName") as string) != null) break;
                if (string.IsNullOrEmpty(oem)) return null;
                string k2 = @"System\CurrentControlSet\Control\MediaProperties\PrivateProperties\Joystick\OEM\" + oem;
                foreach (var root in new[] { Registry.CurrentUser, Registry.LocalMachine })
                    using (var k = root.OpenSubKey(k2))
                    {
                        var s = k == null ? null : k.GetValue("OEMName") as string;
                        if (!string.IsNullOrEmpty(s)) return s;
                    }
                return oem;
            }
            catch (Exception) { return null; }
        }
    }
}
