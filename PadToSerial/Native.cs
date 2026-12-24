// PadToSerial: Windows の関数(XInput・WinMM)
using System;
using System.Runtime.InteropServices;

namespace PadToSerial
{
    static class Native
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct XINPUT_GAMEPAD
        {
            public ushort wButtons;
            public byte bLeftTrigger;
            public byte bRightTrigger;
            public short sThumbLX;
            public short sThumbLY;
            public short sThumbRX;
            public short sThumbRY;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct XINPUT_STATE
        {
            public uint dwPacketNumber;
            public XINPUT_GAMEPAD Gamepad;
        }

        [DllImport("xinput1_4.dll", EntryPoint = "XInputGetState")]
        static extern uint XInputGetState14(uint dwUserIndex, out XINPUT_STATE pState);

        [DllImport("xinput9_1_0.dll", EntryPoint = "XInputGetState")]
        static extern uint XInputGetState910(uint dwUserIndex, out XINPUT_STATE pState);

        static volatile int xinputDll;

        public static bool XInputRead(uint index, out XINPUT_STATE state)
        {
            state = new XINPUT_STATE();
            for (;;)
            {
                int dll = xinputDll;
                try
                {
                    if (dll == 0 || dll == 1) { bool ok = XInputGetState14(index, out state) == 0; xinputDll = 1; return ok; }
                    if (dll == 2) return XInputGetState910(index, out state) == 0;
                    return false;
                }
                catch (Exception e) when (e is DllNotFoundException || e is EntryPointNotFoundException)
                {
                    xinputDll = (dll == 0 || dll == 1) ? 2 : -1;
                }
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct JOYINFOEX
        {
            public int dwSize;
            public int dwFlags;
            public int dwXpos;
            public int dwYpos;
            public int dwZpos;
            public int dwRpos;
            public int dwUpos;
            public int dwVpos;
            public uint dwButtons;
            public int dwButtonNumber;
            public int dwPOV;
            public int dwReserved1;
            public int dwReserved2;
        }

        public const int JOY_RETURNALL = 0xFF;
        public const int JOY_RETURNPOVCTS = 0x200;
        public const int JOYCAPS_HASPOV = 0x10;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct JOYCAPS
        {
            public ushort wMid;
            public ushort wPid;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string szPname;
            public int wXmin, wXmax, wYmin, wYmax, wZmin, wZmax;
            public int wNumButtons, wPeriodMin, wPeriodMax;
            public int wRmin, wRmax, wUmin, wUmax, wVmin, wVmax;
            public int wCaps, wMaxAxes, wNumAxes, wMaxButtons;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string szRegKey;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string szOEMVxD;
        }

        [DllImport("winmm.dll")]
        public static extern int joyGetPosEx(int uJoyID, ref JOYINFOEX pji);

        [DllImport("winmm.dll")]
        public static extern int joyGetNumDevs();

        [DllImport("winmm.dll", CharSet = CharSet.Unicode, EntryPoint = "joyGetDevCapsW")]
        public static extern int joyGetDevCaps(IntPtr uJoyID, ref JOYCAPS pjc, int cbjc);

        [DllImport("winmm.dll")]
        public static extern int joyConfigChanged(int dwFlags);

        [DllImport("winmm.dll")]
        public static extern int timeBeginPeriod(int uPeriod);

        [DllImport("winmm.dll")]
        public static extern int timeEndPeriod(int uPeriod);
    }
}
