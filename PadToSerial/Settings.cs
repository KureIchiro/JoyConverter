// PadToSerial: 設定(%APPDATA%\PadToSerial\settings.txt)と表示の言語
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace PadToSerial
{
    static class Tx
    {
        public static readonly bool Ja = Decide();

        static bool Decide()
        {
            var env = Environment.GetEnvironmentVariable("PADTOSERIAL_LANG");
            if (!string.IsNullOrEmpty(env)) return env.StartsWith("ja", StringComparison.OrdinalIgnoreCase);
            return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ja";
        }

        public static string T(string ja, string en) { return Ja ? ja : en; }
    }

    sealed class Settings
    {
        public string Mode = "3";
        public string Port1 = "", Port2 = "";
        public string Pad1, Pad2;
        public bool AutoStart, UseStick = true;
        public readonly Dictionary<string, string> Maps = new Dictionary<string, string>();
        public readonly Dictionary<string, string> SnesMaps = new Dictionary<string, string>();

        static string FilePath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PadToSerial", "settings.txt"); }
        }

        public static Settings Load()
        {
            var s = new Settings();
            try
            {
                if (!File.Exists(FilePath)) return s;
                foreach (var line in File.ReadAllLines(FilePath, Encoding.UTF8))
                {
                    int i = line.IndexOf('=');
                    if (i <= 0) continue;
                    string k = line.Substring(0, i), v = line.Substring(i + 1);
                    switch (k)
                    {
                        case "Mode": s.Mode = v; break;
                        case "Port1": s.Port1 = v; break;
                        case "Port2": s.Port2 = v; break;
                        case "Pad1": s.Pad1 = v; break;
                        case "Pad2": s.Pad2 = v; break;
                        case "AutoStart": s.AutoStart = v == "1"; break;
                        case "UseStick": s.UseStick = v != "0"; break;
                        default:
                            if (k.StartsWith("Map.")) s.Maps[k.Substring(4)] = v;
                            else if (k.StartsWith("SnesMap.")) s.SnesMaps[k.Substring(8)] = v;
                            break;
                    }
                }
            }
            catch (Exception) { }
            return s;
        }

        public void Save()
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("Mode=" + Mode);
                sb.AppendLine("Port1=" + Port1);
                sb.AppendLine("Port2=" + Port2);
                sb.AppendLine("Pad1=" + (Pad1 ?? ""));
                sb.AppendLine("Pad2=" + (Pad2 ?? ""));
                sb.AppendLine("AutoStart=" + (AutoStart ? "1" : "0"));
                sb.AppendLine("UseStick=" + (UseStick ? "1" : "0"));
                foreach (var kv in Maps) sb.AppendLine("Map." + kv.Key + "=" + kv.Value);
                foreach (var kv in SnesMaps) sb.AppendLine("SnesMap." + kv.Key + "=" + kv.Value);
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                File.WriteAllText(FilePath, sb.ToString(), new UTF8Encoding(false));
            }
            catch (Exception) { }
        }
    }
}
