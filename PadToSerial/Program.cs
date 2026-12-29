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
            if (args.Length >= 2 && args[0] == "--render") return Render(args[1], args.Length >= 3 ? args[2] : "M");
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
            var m = new Mapping(new[] { -1, -1, -1, -1 }, new[] { 0, 1, -1, -1 });
            var p = new RawPad { Buttons = 3 };
            check("turbo 0 ms: button 1 on, button 2 off", Protocol.Logical(p, true, m, 0) == 0x10);
            check("turbo 40 ms: button 1 off, button 2 on", Protocol.Logical(p, true, m, 40) == 0x20);
            var m2 = new Mapping(new[] { 0, 1, 2, 7 }, new[] { -1, -1, -1, -1 });
            check("3 buttons: the 4th is not used", Protocol.Logical(new RawPad { Buttons = 0x81, Left = true }, true, m2, 0) == (0x04 | 0x10));
            check("not connected -> nothing", Protocol.Logical(new RawPad { Buttons = 1, Up = true }, false, m2, 0) == 0);
            var b = new byte[4];
            Func<int, int, string> md = (s1, s2) => Protocol.Pack(SendMode.Md, s1, s2, b) + ":" + BitConverter.ToString(b);
            check("MD, idle = 3F 7F BF FF", md(0, 0) == "4:3F-7F-BF-FF");
            check("MD, every bit", md(0xFFF, 0xFFF) == "4:00-40-80-C0");
            var mm = Mapping.ForMd(9, 8, 0, 1, 2, 6, 3, 7);
            Func<uint, int> one = btn => { var r = new RawPad { Buttons = btn }; return Protocol.LogicalMd(r, true, mm, 0); };
            check("MD, circle = C", md(one(1u << 2), 0) == "4:3F-7B-BF-FF");
            check("MD, L2 = X, R2 = Z", md(one(1u << 6), one(1u << 7)) == "4:3F-77-BF-DF");
            check("MD, unassigned L1 / R1 do nothing", md(one(1u << 4), one(1u << 5)) == "4:3F-7F-BF-FF");
            check("MD mapping save/load", Mapping.Load(mm.Save(), Mapping.Md).Save() == mm.Save() && Mapping.Load(mm.Save(), Mapping.Buttons) == null);
            var snd = new Sender();
            snd.Start("COM250", SendMode.Md);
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
