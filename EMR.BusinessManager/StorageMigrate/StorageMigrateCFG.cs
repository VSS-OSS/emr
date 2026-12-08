using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace EMR.BusinessManager.StorageMigrate
{
    /// <summary>
    /// Cau hinh cho cac API chuyen file EMR tu o dia FSS sang MongoDB (khai bao trong appSettings cua EMR.API).
    ///
    ///   EMR.StorageMigrate.Enabled              true/false. Mac dinh false: API tu choi moi yeu cau.
    ///                                           Chi bat trong thoi gian chay tool, chay xong tat lai.
    ///   EMR.StorageMigrate.MongoDatabase        BAT BUOC. Phai trung fss.Api.MongoDB.DatabaseName cua FSS
    ///                                           (vi FSS doc file GridFS tu database nay).
    ///   EMR.StorageMigrate.MongoConnectionName  Ten connection string. Mac dinh "Mongodb".
    ///   EMR.StorageMigrate.BucketName           Bucket GridFS. Mac dinh "fs" (bucket FSS dang dung).
    ///   EMR.StorageMigrate.AllowedPrefixes      Tien to URL vat ly duoc phep chuyen, phan cach bang |.
    ///                                           Mac dinh \Upload2\EMR\
    ///   EMR.StorageMigrate.MaxTreatmentPerRequest  Mac dinh 20.
    ///   EMR.StorageMigrate.MaxUrlPerRequest        Mac dinh 500.
    /// </summary>
    internal class StorageMigrateCFG
    {
        private const string KEY_ENABLED = "EMR.StorageMigrate.Enabled";
        private const string KEY_DATABASE = "EMR.StorageMigrate.MongoDatabase";
        private const string KEY_CONNECTION = "EMR.StorageMigrate.MongoConnectionName";
        private const string KEY_BUCKET = "EMR.StorageMigrate.BucketName";
        private const string KEY_PREFIXES = "EMR.StorageMigrate.AllowedPrefixes";
        private const string KEY_MAX_TREATMENT = "EMR.StorageMigrate.MaxTreatmentPerRequest";
        private const string KEY_MAX_URL = "EMR.StorageMigrate.MaxUrlPerRequest";

        internal static bool Enabled
        {
            get
            {
                string value = Get(KEY_ENABLED);
                bool b;
                return value == "1" || (Boolean.TryParse(value, out b) && b);
            }
        }

        internal static string MongoDatabase { get { return Get(KEY_DATABASE); } }

        internal static string MongoConnectionName
        {
            get
            {
                string value = Get(KEY_CONNECTION);
                return String.IsNullOrWhiteSpace(value) ? "Mongodb" : value;
            }
        }

        internal static string BucketName
        {
            get
            {
                string value = Get(KEY_BUCKET);
                return String.IsNullOrWhiteSpace(value) ? "fs" : value;
            }
        }

        /// <summary>Tien to da chuan hoa: dau gach nguoc, bat dau va ket thuc bang \.</summary>
        internal static List<string> AllowedPrefixes
        {
            get
            {
                string value = Get(KEY_PREFIXES);
                if (String.IsNullOrWhiteSpace(value))
                {
                    value = "\\Upload2\\EMR\\";
                }

                return value.Split('|')
                    .Select(o => (o ?? "").Trim().Replace('/', '\\'))
                    .Where(o => o.Length > 1)
                    .Select(o => (o.StartsWith("\\") ? o : "\\" + o))
                    .Select(o => (o.EndsWith("\\") ? o : o + "\\"))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }
        }

        internal static int MaxTreatmentPerRequest { get { return GetInt(KEY_MAX_TREATMENT, 20); } }
        internal static int MaxUrlPerRequest { get { return GetInt(KEY_MAX_URL, 500); } }

        private static string Get(string key)
        {
            string value = ConfigurationManager.AppSettings[key];
            return value == null ? null : value.Trim();
        }

        private static int GetInt(string key, int defaultValue)
        {
            int value;
            return Int32.TryParse(Get(key), out value) && value > 0 ? value : defaultValue;
        }
    }
}
