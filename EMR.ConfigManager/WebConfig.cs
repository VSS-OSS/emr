using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.ConfigManager
{
    public class WebConfig
    {
        private const string CONFIG__FIREBASE_FCM_KEY = "EMR.Notificaton.Firebase.Fcm_Key";
        private const string CONFIG__FIREBASE_URL = "EMR.Notificaton.Firebase.SendNotifyUrl";
        private const string CONFIG__FIREBASE_DLL_PATH = "EMR.Notificaton.Firebase.Path";
        private const string CONFIG__STORAGE_OPTION = "EMR.BusinessManager.StorageOption";
        private const string CONFIG__MERGE_IMAGE_DPI = "EMR.BusinessManager.MergeImageDpi";
        private const string CONFIG__MERGE_IMAGE_QUALITY = "EMR.BusinessManager.MergeImageQuality";

        // Giu nguyen hanh vi cu khi web.config khong khai bao: 300 DPI / quality 100
        private const int DEFAULT__MERGE_IMAGE_DPI = 300;
        private const int DEFAULT__MERGE_IMAGE_QUALITY = 100;

        private static string firebaseFcmKey;
        public static string FIREBASE_FCM_KEY
        {
            get
            {
                if (firebaseFcmKey == null)
                {
                    firebaseFcmKey = System.Configuration.ConfigurationManager.AppSettings[CONFIG__FIREBASE_FCM_KEY] ?? "";
                }
                return firebaseFcmKey;
            }
        }

        private static string firebaseUrl;
        public static string FIREBASE_URL
        {
            get
            {
                if (firebaseUrl == null)
                {
                    firebaseUrl = System.Configuration.ConfigurationManager.AppSettings[CONFIG__FIREBASE_URL] ?? "";
                }
                return firebaseUrl;
            }
        }

        private static string firebasePath;
        public static string FIREBASE_PATH
        {
            get
            {
                if (firebasePath == null)
                {
                    firebasePath = System.Configuration.ConfigurationManager.AppSettings[CONFIG__FIREBASE_DLL_PATH] ?? "";
                }
                return firebasePath;
            }
        }

        private static string storageOption;
        public static string STORAGE_OPTION
        {
            get
            {
                if (storageOption == null)
                {
                    storageOption = System.Configuration.ConfigurationManager.AppSettings[CONFIG__STORAGE_OPTION] ?? "";
                }
                return storageOption;
            }
        }

        private static int? mergeImageDpi;
        /// <summary>
        /// DPI dung khi render trang PDF thanh anh trong luong ghep van ban.
        /// Khong khai bao trong web.config => 300 (giu nguyen hanh vi cu).
        /// </summary>
        public static int MERGE_IMAGE_DPI
        {
            get
            {
                if (mergeImageDpi == null)
                {
                    mergeImageDpi = ReadPositiveInt(CONFIG__MERGE_IMAGE_DPI, DEFAULT__MERGE_IMAGE_DPI, 1, 1200);
                }
                return mergeImageDpi.Value;
            }
        }

        private static int? mergeImageQuality;
        /// <summary>
        /// Chat luong JPEG [1-100] khi render trang PDF thanh anh trong luong ghep van ban.
        /// Khong khai bao trong web.config => 100 (giu nguyen hanh vi cu).
        /// </summary>
        public static int MERGE_IMAGE_QUALITY
        {
            get
            {
                if (mergeImageQuality == null)
                {
                    mergeImageQuality = ReadPositiveInt(CONFIG__MERGE_IMAGE_QUALITY, DEFAULT__MERGE_IMAGE_QUALITY, 1, 100);
                }
                return mergeImageQuality.Value;
            }
        }

        /// <summary>
        /// Doc so nguyen tu AppSettings. Neu thieu/sai dinh dang/ngoai khoang [min,max] thi tra ve defaultValue
        /// de khong lam vo luong nghiep vu boi mot gia tri cau hinh sai.
        /// </summary>
        private static int ReadPositiveInt(string key, int defaultValue, int min, int max)
        {
            try
            {
                string raw = System.Configuration.ConfigurationManager.AppSettings[key];
                if (String.IsNullOrWhiteSpace(raw))
                {
                    return defaultValue;
                }

                int value;
                if (!Int32.TryParse(raw.Trim(), out value) || value < min || value > max)
                {
                    Inventec.Common.Logging.LogSystem.Warn(
                        String.Format("Cau hinh {0} khong hop le (\"{1}\"), su dung gia tri mac dinh {2}", key, raw, defaultValue));
                    return defaultValue;
                }
                return value;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return defaultValue;
            }
        }
    }
}
