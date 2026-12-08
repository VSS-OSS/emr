using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace EMR.StorageMigrator
{
    /// <summary>Mot dong trong file MosUrls_*.csv (dung cho chuc nang Dong bo lai MOS).</summary>
    public class MosCsvRow
    {
        public string TreatmentCode;
        public string DocumentCode;
        public string HisCode;
        public string OldUrl;
        public string NewUrl;
        public string MosStatus;
        public string MosMessage;
    }

    /// <summary>
    /// Xuat ket qua moi lan chay ra thu muc Logs:
    ///   KetQua_{Che do}_{thoi gian}.csv  : tung file - URL cu, ObjectId, trang thai, vi tri trong CSDL
    ///   MosUrls_{Che do}_{thoi gian}.csv : cac cap URL can doi ben MOS va ket qua
    /// File UTF-8 co BOM de mo duoc bang Excel.
    /// </summary>
    public static class CsvFile
    {
        public static string[] Write(IEnumerable<TreatmentRow> rows, string label)
        {
            string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string resultPath = Path.Combine(Logger.Folder, String.Format("KetQua_{0}_{1}.csv", label, stamp));
            string mosPath = Path.Combine(Logger.Folder, String.Format("MosUrls_{0}_{1}.csv", label, stamp));

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(Line("TreatmentCode", "TrangThaiHoSo", "LegacyUrl", "NewUrl", "TrangThaiFile", "GhiChuFile", "Length", "Sha256", "ViTriCSDL", "IsScaned"));
            foreach (TreatmentRow r in rows)
            {
                if (r.Files.Count == 0)
                {
                    sb.AppendLine(Line(r.TreatmentCode, r.Status, "", "", "", r.EmrMessage, "", "", "", r.IsScaned ? "1" : "0"));
                    continue;
                }
                foreach (EmrMigrateFile f in r.Files)
                {
                    sb.AppendLine(Line(r.TreatmentCode, r.Status, f.LegacyUrl, f.NewUrl, f.Status, f.Message,
                        f.Length.ToString(), f.Sha256, f.Columns != null ? String.Join(" ; ", f.Columns) : "", r.IsScaned ? "1" : "0"));
                }
            }
            File.WriteAllText(resultPath, sb.ToString(), new UTF8Encoding(true));

            StringBuilder mos = new StringBuilder();
            mos.AppendLine(Line("TreatmentCode", "DocumentCode", "HisCode", "OldUrl", "NewUrl", "MosStatus", "MosMessage"));
            foreach (TreatmentRow r in rows)
            {
                foreach (EmrMosUrl u in r.MosUrls)
                {
                    MosUrlChangeResult res = r.MosResults.FirstOrDefault(o => o.DocumentCode == u.DocumentCode && o.OldUrl == u.OldUrl);
                    string status = res == null ? "CHUA_DONG_BO" : (res.Success ? "OK" : "LOI");
                    string message = res == null ? (r.MosMessage ?? "") : String.Format("{0} (HIS_TRACKING={1}, HIS_INFUSION={2})", res.Message, res.TrackingCount, res.InfusionCount);
                    mos.AppendLine(Line(r.TreatmentCode, u.DocumentCode, u.HisCode, u.OldUrl, u.NewUrl, status, message));
                }
            }
            File.WriteAllText(mosPath, mos.ToString(), new UTF8Encoding(true));

            return new string[] { resultPath, mosPath };
        }

        public static List<MosCsvRow> ReadMos(string path)
        {
            List<MosCsvRow> result = new List<MosCsvRow>();
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            for (int i = 1; i < lines.Length; i++)
            {
                if (String.IsNullOrWhiteSpace(lines[i])) continue;
                List<string> c = Parse(lines[i]);
                if (c.Count < 5) continue;
                result.Add(new MosCsvRow
                {
                    TreatmentCode = c[0],
                    DocumentCode = c[1],
                    HisCode = c[2],
                    OldUrl = c[3],
                    NewUrl = c[4],
                    MosStatus = c.Count > 5 ? c[5] : "",
                    MosMessage = c.Count > 6 ? c[6] : ""
                });
            }
            return result;
        }

        private static string Line(params string[] values)
        {
            return String.Join(",", values.Select(Escape));
        }

        private static string Escape(string value)
        {
            if (value == null) return "";
            if (value.IndexOfAny(new char[] { ',', '"', '\r', '\n' }) >= 0)
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }
            return value;
        }

        private static List<string> Parse(string line)
        {
            List<string> result = new List<string>();
            StringBuilder cur = new StringBuilder();
            bool quoted = false;
            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];
                if (quoted)
                {
                    if (ch == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"') { cur.Append('"'); i++; }
                        else quoted = false;
                    }
                    else cur.Append(ch);
                }
                else if (ch == '"') quoted = true;
                else if (ch == ',') { result.Add(cur.ToString()); cur.Clear(); }
                else cur.Append(ch);
            }
            result.Add(cur.ToString());
            return result;
        }
    }
}
