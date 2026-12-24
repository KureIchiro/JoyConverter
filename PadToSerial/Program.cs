// PadToSerial: PC につないだコントローラ(USB・Bluetooth)を、USB シリアル変換の TX から
// このシリーズのジョイスティックコンバータと同じ形式で送る
// Copyright (c) 2026 Kure Ichiro. MIT License.
using System;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Text;
using System.Windows.Forms;

namespace PadToSerial
{
    static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length >= 2 && args[0] == "--selftest") return SelfTest(args[1]);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Length >= 2 && args[0] == "--render") return Render(args[1], args.Length >= 3 ? args[2] : "3");
            Application.Run(new MainForm(null));
            return 0;
        }

        static int SelfTest(string outPath)
        {
            var sb = new StringBuilder();
            int fail = 0;
            Action<string, bool> check = (name, ok) => { sb.AppendLine((ok ? "OK   " : "FAIL ") + name); if (!ok) fail++; };
            check("3 buttons, P1 idle = 7F", Protocol.Byte3(0, 0) == 0x7F);
            check("3 buttons, P2 idle = FF", Protocol.Byte3(0, 1) == 0xFF);
            check("3 buttons, P1 up + button 1 = 6E", Protocol.Byte3(0x11, 0) == 0x6E);
            check("3 buttons, P2 right + button 3 = B7", Protocol.Byte3(0x48, 1) == 0xB7);
            check("4 buttons, idle = FF", Protocol.Byte4(0) == 0xFF);
            check("4 buttons, button 4 = 7F", Protocol.Byte4(0x80) == 0x7F);
            var m = new Mapping(new[] { -1, -1, -1, -1 }, new[] { 0, 1, -1, -1 });
            var p = new RawPad { Buttons = 3 };
            check("turbo 0 ms: button 1 on, button 2 off", Protocol.Logical(p, true, m, 0) == 0x10);
            check("turbo 40 ms: button 1 off, button 2 on", Protocol.Logical(p, true, m, 40) == 0x20);
            check("turbo 80 ms: button 1 on again", Protocol.Logical(p, true, m, 80) == 0x10);
            var m2 = new Mapping(new[] { 0, 1, 2, 7 }, new[] { -1, -1, -1, -1 });
            check("normal: buttons 0 and 7 -> 1 and 4", Protocol.Logical(new RawPad { Buttons = 0x81, Left = true }, true, m2, 0) == (0x04 | 0x10 | 0x80));
            check("not connected -> nothing", Protocol.Logical(new RawPad { Buttons = 1, Up = true }, false, m2, 0) == 0);
            check("mapping save/load", Mapping.Load(m2.Save(), Mapping.Buttons) != null && Mapping.Load(m2.Save(), Mapping.Buttons).Save() == m2.Save());
            var b = new byte[4];
            Func<int, int, string> snes = (s1, s2) => Protocol.Pack(SendMode.Snes, s1, s2, b) + ":" + BitConverter.ToString(b);
            check("SNES, idle = 3F 7F BF FF", snes(0, 0) == "4:3F-7F-BF-FF");
            check("SNES, P1 up + START, P2 button 1 + SR", snes(0x011, 0x840) == "4:2E-7F-BF-DE");
            check("SNES, every bit", snes(0xFFF, 0xFFF) == "4:00-40-80-C0");
            var ms = new Mapping(new[] { Input.Up, Input.Down, Input.Left, 9, 7, 6, 1, 0, 3, 2, 4, 5 }, new[] { -1, -1, -1, -1, -1, -1, 8, 8, -1, -1, -1, -1 });
            check("SNES, D-pad up + button 9 = up + right", Protocol.LogicalSnes(new RawPad { Up = true, Buttons = 1u << 9 }, true, ms, 0) == 0x009);
            check("SNES, turbo 0 ms: button 1 only", Protocol.LogicalSnes(new RawPad { Buttons = 1u << 8 }, true, ms, 0) == 0x040);
            check("SNES, turbo 40 ms: button 2 only", Protocol.LogicalSnes(new RawPad { Buttons = 1u << 8 }, true, ms, 40) == 0x080);
            check("SNES, not connected -> nothing", Protocol.LogicalSnes(new RawPad { Up = true, Buttons = 0xFFFF }, false, ms, 0) == 0);
            check("SNES mapping save/load", Mapping.Load(ms.Save(), Mapping.Snes).Save() == ms.Save() && Mapping.Load(ms.Save(), Mapping.Buttons) == null);
            var snd = new Sender();
            snd.Start("COM250", null, SendMode.Two3);
            System.Threading.Thread.Sleep(300);
            check("sender: missing port reported (" + snd.Status + ")", snd.Running && snd.Status.Contains("COM250"));
            snd.Stop();
            check("sender: stopped", !snd.Running);
            foreach (var d in PadList.Find()) sb.AppendLine("pad:  " + d.Name + "  [" + d.MapKey + "]");
            foreach (var n in SerialPort.GetPortNames()) sb.AppendLine("port: " + n);
            foreach (var pi in PortItem.Find()) sb.AppendLine("port name: " + pi.Text);
            sb.AppendLine(fail == 0 ? "ALL OK" : fail + " FAILED");
            File.WriteAllText(outPath, sb.ToString(), new UTF8Encoding(false));
            return fail;
        }

        static int Render(string outPath, string mode)
        {
            using (var f = new MainForm(mode))
            {
                f.StartPosition = FormStartPosition.Manual;
                f.Location = new Point(-32000, -32000);
                f.ShowInTaskbar = false;
                f.Show();
                Application.DoEvents();
                using (var bmp = new Bitmap(f.Width, f.Height))
                {
                    f.DrawToBitmap(bmp, new Rectangle(0, 0, f.Width, f.Height));
                    bmp.Save(outPath);
                }
                f.Close();
            }
            return 0;
        }
    }
}
