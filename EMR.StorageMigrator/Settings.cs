using System;
using System.Configuration;

namespace EMR.StorageMigrator
{
    /// <summary>Cau hinh cua tool, doc/ghi trong file EMR.StorageMigrator.exe.config.</summary>
    public class Settings
    {
        public string EmrApiUri { get; set; }
        public string MosApiUri { get; set; }

        /// <summary>Thu muc goc cua site FSS tren server, vd E:\FSS. Dung de doi duong dan file thanh URL \Upload2\EMR\...</summary>
        public string FssRootFolder { get; set; }

        /// <summary>So URL toi da moi lan goi EMR o che do thu muc (EMR gioi han 500).</summary>
        public int UrlBatchSize { get; set; }
        public int RequestTimeoutSeconds { get; set; }

        public static Settings Load()
        {
            Settings s = new Settings();
            s.EmrApiUri = Get("EmrApiUri", "");
            s.MosApiUri = Get("MosApiUri", "");
            s.FssRootFolder = Get("FssRootFolder", @"E:\FSS");
            s.UrlBatchSize = GetInt("UrlBatchSize", 200);
            s.RequestTimeoutSeconds = GetInt("RequestTimeoutSeconds", 600);
            return s;
        }

        public void Save()
        {
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            Set(config, "EmrApiUri", EmrApiUri);
            Set(config, "MosApiUri", MosApiUri);
            Set(config, "FssRootFolder", FssRootFolder);
            Set(config, "UrlBatchSize", UrlBatchSize.ToString());
            Set(config, "RequestTimeoutSeconds", RequestTimeoutSeconds.ToString());
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }

        private static void Set(Configuration config, string key, string value)
        {
            if (config.AppSettings.Settings[key] == null)
            {
                config.AppSettings.Settings.Add(key, value ?? "");
            }
            else
            {
                config.AppSettings.Settings[key].Value = value ?? "";
            }
        }

        private static string Get(string key, string defaultValue)
        {
            string value = ConfigurationManager.AppSettings[key];
            return String.IsNullOrWhiteSpace(value) ? defaultValue : value.Trim();
        }

        private static int GetInt(string key, int defaultValue)
        {
            int value;
            return Int32.TryParse(Get(key, ""), out value) && value > 0 ? value : defaultValue;
        }
    }
}
