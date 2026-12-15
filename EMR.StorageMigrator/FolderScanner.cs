using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace EMR.StorageMigrator
{
    /// <summary>
    /// Quet thu muc tren server FSS va doi duong dan file thanh URL FSS dang luu trong CSDL.
    /// Vi du: E:\FSS\Upload2\EMR\202004\000000016289\a.pdf  ->  \Upload2\EMR\202004\000000016289\a.pdf
    /// Chi DOC thu muc, khong ghi/xoa/di chuyen file nao.
    /// </summary>
    public static class FolderScanner
    {
        private static readonly string[] IGNORED = new string[] { "thumbs.db", "desktop.ini" };

        public static List<string> Scan(string folder, string fssRoot)
        {
            string root = NormalizeRoot(fssRoot);
            string full = Path.GetFullPath(folder).TrimEnd('\\');

            if (!full.StartsWith(root + "\\", StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception(String.Format("Thu muc '{0}' khong nam trong thu muc goc FSS '{1}'.", full, root));
            }
            if (!Directory.Exists(full))
            {
                throw new Exception("Khong tim thay thu muc: " + full);
            }

            return Directory.EnumerateFiles(full, "*", SearchOption.AllDirectories)
                .Where(f => !IGNORED.Contains(Path.GetFileName(f).ToLowerInvariant()))
                .Select(f => ToLegacyUrl(f, root))
                .OrderBy(u => u, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public static string ToLegacyUrl(string file, string fssRoot)
        {
            string root = NormalizeRoot(fssRoot);
            string full = Path.GetFullPath(file);
            if (!full.StartsWith(root + "\\", StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception("File nam ngoai thu muc goc FSS: " + full);
            }
            return full.Substring(root.Length);
        }

        /// <summary>Gom URL theo thu muc chua file, moi nhom chia nho theo batchSize.</summary>
        public static List<List<string>> GroupByFolder(List<string> urls, int batchSize)
        {
            List<List<string>> result = new List<List<string>>();
            foreach (IGrouping<string, string> g in urls.GroupBy(u => u.Substring(0, Math.Max(u.LastIndexOf('\\'), 0)), StringComparer.OrdinalIgnoreCase))
            {
                List<string> items = g.ToList();
                for (int i = 0; i < items.Count; i += batchSize)
                {
                    result.Add(items.Skip(i).Take(batchSize).ToList());
                }
            }
            return result;
        }

        private static string NormalizeRoot(string fssRoot)
        {
            if (String.IsNullOrWhiteSpace(fssRoot))
            {
                throw new Exception("Chua cau hinh thu muc goc FSS.");
            }
            return Path.GetFullPath(fssRoot).TrimEnd('\\');
        }
    }
}
