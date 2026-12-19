using System;
using System.IO;
using System.Text;

namespace EMR.StorageMigrator
{
    /// <summary>
    /// Ghi log ra file Logs\EmrStorageMigrator_yyyyMMdd.log (canh file exe) va day len giao dien.
    /// Moi dong: thoi gian | muc do | noi dung. An toan khi goi tu nhieu luong.
    /// </summary>
    public static class Logger
    {
        private static readonly object LOCK = new object();

        /// <summary>Phat ra moi khi co dong log moi (de giao dien hien thi).</summary>
        public static event Action<string> LineWritten;

        public static string Folder
        {
            get
            {
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }
                return folder;
            }
        }

        public static string CurrentFile
        {
            get { return Path.Combine(Folder, "EmrStorageMigrator_" + DateTime.Now.ToString("yyyyMMdd") + ".log"); }
        }

        public static void Info(string message)
        {
            Write("INFO ", message);
        }

        public static void Warn(string message)
        {
            Write("WARN ", message);
        }

        public static void Error(string message)
        {
            Write("ERROR", message);
        }

        public static void Error(string message, Exception ex)
        {
            Write("ERROR", message + (ex != null ? Environment.NewLine + ex.ToString() : ""));
        }

        private static void Write(string level, string message)
        {
            string line = String.Format("{0:yyyy-MM-dd HH:mm:ss.fff} | {1} | {2}", DateTime.Now, level, message);
            lock (LOCK)
            {
                try
                {
                    File.AppendAllText(CurrentFile, line + Environment.NewLine, Encoding.UTF8);
                }
                catch
                {
                    // Khong de loi ghi log lam dung tien trinh.
                }
            }

            Action<string> handler = LineWritten;
            if (handler != null)
            {
                try
                {
                    handler(line);
                }
                catch
                {
                }
            }
        }
    }
}
