// PadToSerial: 12ms ごとにコントローラを読んでシリアルに送る(別のスレッド)
using System;
using System.Diagnostics;
using System.IO.Ports;
using System.Threading;

namespace PadToSerial
{
    sealed class Sender
    {
        public volatile PadDevice Pad1, Pad2;
        public volatile Mapping Map1, Map2;
        public volatile bool UseStick = true;
        public volatile string Status = "";

        Thread thread;
        volatile bool run;
        string port1, port2;
        SendMode mode;
        long retryAt;

        public bool Running { get { return run; } }

        public void Start(string p1, string p2, SendMode sendMode)
        {
            Stop();
            port1 = p1;
            port2 = sendMode == SendMode.One4 ? p2 : null;
            mode = sendMode;
            retryAt = 0;
            Status = Tx.T("ポートを開いています…", "Opening the port...");
            run = true;
            thread = new Thread(Loop) { IsBackground = true, Name = "PadToSerial", Priority = ThreadPriority.AboveNormal };
            thread.Start();
        }

        public void Stop()
        {
            run = false;
            if (thread != null) { thread.Join(2000); thread = null; }
        }

        void Loop()
        {
            Native.timeBeginPeriod(1);
            SerialPort sp1 = null, sp2 = null;
            var sw = Stopwatch.StartNew();
            long next = 0;
            var b = new byte[4];
            try
            {
                while (run)
                {
                    long now = sw.ElapsedMilliseconds;
                    if (now >= retryAt && (sp1 == null || (port2 != null && sp2 == null)))
                    {
                        retryAt = now + 1000;
                        string err = null;
                        if (sp1 == null) sp1 = Open(port1, ref err);
                        if (port2 != null && sp2 == null) sp2 = Open(port2, ref err);
                        Status = err == null ? SendingText()
                               : err + Tx.T("(1 秒ごとにやり直します)", " (retrying every second)");
                    }
                    int s1 = ReadPad(Pad1, Map1, now), s2 = ReadPad(Pad2, Map2, now);
                    if (sp1 != null)
                    {
                        Write(ref sp1, b, Protocol.Pack(mode, s1, s2, b), now);
                    }
                    if (sp2 != null)
                    {
                        b[0] = Protocol.Byte4(s2);
                        Write(ref sp2, b, 1, now);
                    }
                    next += Protocol.PeriodMs;
                    long wait = next - sw.ElapsedMilliseconds;
                    if (wait < -100) { next = sw.ElapsedMilliseconds; wait = 0; }
                    if (wait > 0) Thread.Sleep((int)wait);
                }
            }
            finally
            {
                Close(sp1);
                Close(sp2);
                Native.timeEndPeriod(1);
            }
        }

        string SendingText()
        {
            return Tx.T("送っています: ", "Sending: ") + port1 + (port2 != null ? " / " + port2 : "")
                 + Tx.T("(12ms ごと)", " (every 12 ms)");
        }

        int ReadPad(PadDevice d, Mapping m, long now)
        {
            if (d == null || m == null) return 0;
            try
            {
                RawPad r;
                bool ok = d.Read(UseStick, out r);
                return Protocol.Logical(mode, r, ok, m, now);
            }
            catch (Exception) { return 0; }
        }

        static SerialPort Open(string name, ref string err)
        {
            var sp = new SerialPort(name, Protocol.Baud, Parity.None, 8, StopBits.One)
            {
                Handshake = Handshake.None,
                WriteTimeout = 200,
                DtrEnable = false,
                RtsEnable = false,
            };
            try { sp.Open(); return sp; }
            catch (Exception e)
            {
                sp.Dispose();
                err = (err == null ? "" : err + " / ") + name + Tx.T(" を開けません: ", " cannot be opened: ") + e.Message;
                return null;
            }
        }

        void Write(ref SerialPort sp, byte[] b, int n, long now)
        {
            try { sp.Write(b, 0, n); }
            catch (Exception e)
            {
                Status = sp.PortName + Tx.T(" に送れません: ", ": cannot send: ") + e.Message + Tx.T("(1 秒ごとにやり直します)", " (retrying every second)");
                Close(sp);
                sp = null;
                retryAt = now + 1000;
            }
        }

        static void Close(SerialPort sp)
        {
            if (sp == null) return;
            try { sp.Close(); } catch (Exception) { }
            sp.Dispose();
        }
    }
}
