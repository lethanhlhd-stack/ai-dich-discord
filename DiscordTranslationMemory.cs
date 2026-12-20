using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;

namespace TramMa
{
    internal sealed class DiscordTranslationMemory
    {
        readonly string path;
        public DiscordTranslationMemory(string path) { this.path = path; }
        public static DiscordTranslationMemory Local()
        {
            return new DiscordTranslationMemory(Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AIDichThuat-Discord", "translation-memory.json"));
        }

        internal static string Key(string language, string source)
        {
            return language + "\n" + source.Replace("\r\n", "\n").Trim();
        }

        public string Find(string language, string source)
        {
            string value;
            return Load().TryGetValue(Key(language, source), out value) ? value : null;
        }

        Dictionary<string, string> Load()
        {
            if (!File.Exists(path)) return new Dictionary<string, string>(StringComparer.Ordinal);
            var json = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
            return json.Deserialize<Dictionary<string, string>>(File.ReadAllText(path, Encoding.UTF8))
                ?? new Dictionary<string, string>(StringComparer.Ordinal);
        }

        public void Save(string language, string source, string translation)
        {
            using (var gate = new Mutex(false, "Local\\AIDichThuatDiscordMemory"))
            {
                bool held;
                try { held = gate.WaitOne(TimeSpan.FromSeconds(4)); }
                catch (AbandonedMutexException) { held = true; }
                if (!held) throw new IOException("Bộ nhớ dịch đang bận. Hãy thử lưu lại.");
                try
                {
                    var items = Load();
                    items[Key(language, source)] = translation.Trim();
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
                    try
                    {
                        var json = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };
                        File.WriteAllText(temp, json.Serialize(items), new UTF8Encoding(false));
                        if (File.Exists(path)) File.Replace(temp, path, null);
                        else File.Move(temp, path);
                    }
                    finally { if (File.Exists(temp)) File.Delete(temp); }
                }
                finally { gate.ReleaseMutex(); }
            }
        }
    }

    internal sealed class DiscordSessionTranslations
    {
        readonly DiscordTranslationMemory reviewed;
        readonly Dictionary<string, string> session = new Dictionary<string, string>(StringComparer.Ordinal);

        internal DiscordSessionTranslations(DiscordTranslationMemory reviewed)
        {
            this.reviewed = reviewed;
        }

        internal string Find(string language, string source, string original, out bool isReviewed)
        {
            string saved = reviewed.Find(language, source);
            if (saved == null && original != source) saved = reviewed.Find(language, original);
            isReviewed = saved != null;
            if (isReviewed) return saved;
            string translated;
            return session.TryGetValue(DiscordTranslationMemory.Key(language, source), out translated)
                ? translated : null;
        }

        internal static bool IsSuccessful(string translation)
        {
            if (String.IsNullOrWhiteSpace(translation)) return false;
            string value = translation.TrimStart();
            return !value.StartsWith("[Chưa dịch]", StringComparison.OrdinalIgnoreCase) &&
                !value.StartsWith("[Bản dịch chưa hoàn tất]", StringComparison.OrdinalIgnoreCase);
        }

        internal void Remember(string language, string source, string translation)
        {
            if (IsSuccessful(translation)) session[DiscordTranslationMemory.Key(language, source)] = translation;
        }
    }
}

