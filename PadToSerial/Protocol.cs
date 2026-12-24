// PadToSerial: 送る形式(ジョイスティックコンバータと同じ)
//  115200bps 8N1、12ms ごと
//  2 人・3 ボタン: 1P のバイト(bit7 = 0)、2P のバイト(bit7 = 1)の 2 バイト
//  1 人・4 ボタン: 1 バイト(bit7 = ボタン4)
//  bit0 = 上、bit1 = 下、bit2 = 左、bit3 = 右、bit4 = ボタン1、bit5 = ボタン2、bit6 = ボタン3。0 = 押している
//  SNES(2 人): 1 人 2 バイト(1P の組 0・組 1、2P の組 0・組 1)。bit7 = 1P / 2P、bit6 = 組。0 = 押している
//    組 0: bit0 = 上、bit1 = 下、bit2 = 左、bit3 = 右、bit4 = START、bit5 = SELECT
//    組 1: bit0 = ①(A)、bit1 = ②(B)、bit2 = X、bit3 = Y、bit4 = SL、bit5 = SR
//  連射: 40ms ごとに入れ替える(約 12.5 回/秒)。ボタン2・4(SNES では ②・Y・SR)は残りと逆の位相
using System;

namespace PadToSerial
{
    enum SendMode { Two3, One4, Snes }

    static class Input
    {
        public const int Up = 32, Down = 33, Left = 34, Right = 35, Count = 36;

        public static ulong Bits(RawPad p)
        {
            return p.Buttons | (p.Up ? 1UL << Up : 0) | (p.Down ? 1UL << Down : 0) | (p.Left ? 1UL << Left : 0) | (p.Right ? 1UL << Right : 0);
        }
    }

    sealed class Mapping
    {
        public const int Buttons = 4, Snes = 12;
        public readonly int[] Normal, Turbo;

        public Mapping(int[] normal, int[] turbo)
        {
            Normal = (int[])normal.Clone();
            Turbo = (int[])turbo.Clone();
        }

        public static Mapping ForSnes(int start, int select, int a, int b, int x, int y, int sl, int sr)
        {
            return new Mapping(new[] { Input.Up, Input.Down, Input.Left, Input.Right, start, select, a, b, x, y, sl, sr },
                               new[] { -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1 });
        }

        public string Save() { return string.Join(",", Normal) + ";" + string.Join(",", Turbo); }

        public static Mapping Load(string s, int count)
        {
            try
            {
                var parts = s.Split(';');
                var n = Array.ConvertAll(parts[0].Split(','), int.Parse);
                var t = Array.ConvertAll(parts[1].Split(','), int.Parse);
                if (n.Length != count || t.Length != count) return null;
                return new Mapping(n, t);
            }
            catch (Exception) { return null; }
        }
    }

    static class Protocol
    {
        public const int Baud = 115200;
        public const int PeriodMs = 12;
        public const int TurboMs = 40;

        public static int Pack(SendMode mode, int s1, int s2, byte[] b)
        {
            switch (mode)
            {
                case SendMode.One4:
                    b[0] = Byte4(s1);
                    return 1;
                case SendMode.Snes:
                    b[0] = ByteSnes(s1, 0, 0);
                    b[1] = ByteSnes(s1, 0, 1);
                    b[2] = ByteSnes(s2, 1, 0);
                    b[3] = ByteSnes(s2, 1, 1);
                    return 4;
                default:
                    b[0] = Byte3(s1, 0);
                    b[1] = Byte3(s2, 1);
                    return 2;
            }
        }

        public static int Logical(SendMode mode, RawPad p, bool ok, Mapping m, long ms)
        {
            return mode == SendMode.Snes ? LogicalSnes(p, ok, m, ms) : Logical(p, ok, m, ms);
        }

        public static int Logical(RawPad p, bool ok, Mapping m, long ms)
        {
            if (!ok || m == null) return 0;
            int v = (p.Up ? 1 : 0) | (p.Down ? 2 : 0) | (p.Left ? 4 : 0) | (p.Right ? 8 : 0);
            long phase = (ms / TurboMs) & 1;
            for (int k = 0; k < 4; k++)
            {
                bool on = Has(p.Buttons, m.Normal[k]);
                if (!on && Has(p.Buttons, m.Turbo[k])) on = phase == (k & 1);
                if (on) v |= 0x10 << k;
            }
            return v;
        }

        static bool Has(uint buttons, int i) { return i >= 0 && i < 32 && (buttons & (1u << i)) != 0; }

        public static int LogicalSnes(RawPad p, bool ok, Mapping m, long ms)
        {
            if (!ok || m == null) return 0;
            ulong inp = Input.Bits(p);
            long phase = (ms / TurboMs) & 1;
            int v = 0;
            for (int k = 0; k < Mapping.Snes; k++)
            {
                bool on = Has(inp, m.Normal[k]);
                if (!on && Has(inp, m.Turbo[k])) on = phase == (k & 1);
                if (on) v |= 1 << k;
            }
            return v;
        }

        static bool Has(ulong inp, int i) { return i >= 0 && i < Input.Count && (inp & (1UL << i)) != 0; }

        public static byte ByteSnes(int logical, int player, int set)
        {
            return (byte)((~(logical >> (6 * set)) & 0x3F) | (set << 6) | (player << 7));
        }

        public static byte Byte3(int logical, int player) { return (byte)((~logical & 0x7F) | (player == 0 ? 0 : 0x80)); }

        public static byte Byte4(int logical) { return (byte)(~logical & 0xFF); }
    }
}
