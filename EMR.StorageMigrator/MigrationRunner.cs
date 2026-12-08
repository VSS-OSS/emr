using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace EMR.StorageMigrator
{
    /// <summary>
    /// Dieu phoi mot lan chay: gui tung yeu cau sang EMR, sau do (neu bat) gui cap URL sang MOS.
    /// Moi buoc deu ghi log. Dung giua chung: chi dung truoc khi bat dau yeu cau tiep theo,
    /// khong cat ngang mot yeu cau dang chay (EMR doi URL trong mot transaction).
    /// </summary>
    public class MigrationRunner
    {
        public const string NO_TREATMENT = "(khong xac dinh)";

        private const string EMR_PATH = "api/EmrStorageMigrate/";
        /// <summary>API cua MOS (EmrIntegrateController, MOS.MANAGER\EmrIntegrate\DocumentUrlUpdate).</summary>
        public const string MOS_PATH = "api/EmrIntegrate/DocumentUrlUpdate";

        private readonly Settings _settings;
        private readonly ApiClient _api;
        private readonly CancellationToken _token;
        private readonly Dictionary<string, TreatmentRow> _rows = new Dictionary<string, TreatmentRow>(StringComparer.OrdinalIgnoreCase);

        public event Action<TreatmentRow> RowChanged;
        public event Action<int, int, string> Progress;

        public MigrationRunner(Settings settings, ApiClient api, CancellationToken token)
        {
            _settings = settings;
            _api = api;
            _token = token;
        }

        public List<TreatmentRow> Rows
        {
            get { return _rows.Values.ToList(); }
        }

        /// <summary>Chay danh sach yeu cau gui EMR.</summary>
        public void Run(List<EmrMigrateRequest> requests, RunMode mode, bool syncMos)
        {
            Logger.Info(String.Format("===== BAT DAU {0}: {1} yeu cau; Dong bo MOS={2}; EMR={3}; MOS={4} =====",
                ModeText(mode), requests.Count, syncMos, _settings.EmrApiUri, _settings.MosApiUri));

            for (int i = 0; i < requests.Count; i++)
            {
                if (_token.IsCancellationRequested)
                {
                    Logger.Warn(String.Format("Dung theo yeu cau nguoi dung. Da xu ly {0}/{1} yeu cau.", i, requests.Count));
                    break;
                }

                EmrMigrateRequest request = requests[i];
                string label = Describe(request);
                RaiseProgress(i, requests.Count, label);
                Logger.Info(String.Format("[{0}/{1}] {2} {3}", i + 1, requests.Count, ModeText(mode), label));

                try
                {
                    ApiResponse<List<EmrMigrateResult>> response = _api.Post<List<EmrMigrateResult>>(_settings.EmrApiUri, EMR_PATH + mode, request);
                    if (response == null || response.Data == null)
                    {
                        string message = response != null ? response.MessageText : "Khong co phan hoi";
                        Logger.Error(String.Format("EMR tu choi/loi cho {0}: {1}", label, message));
                        this.MarkRequestFailed(request, "EMR: " + message);
                        continue;
                    }

                    foreach (EmrMigrateResult result in response.Data)
                    {
                        TreatmentRow row = this.Merge(result);
                        LogResult(mode, result);

                        if (mode != RunMode.Check && result.MosUrls != null && result.MosUrls.Count > 0)
                        {
                            if (syncMos)
                            {
                                this.SyncMos(row, result.MosUrls);
                            }
                            else
                            {
                                row.MosOk = null;
                                row.MosMessage = "Chua dong bo MOS (" + result.MosUrls.Count + " URL).";
                                Logger.Warn(String.Format("Ho so {0}: bo qua dong bo MOS theo lua chon, {1} URL can doi.", row.TreatmentCode, result.MosUrls.Count));
                            }
                        }
                        else if (mode != RunMode.Check && row.MosOk == null && row.MosUrls.Count == 0)
                        {
                            row.MosOk = true;
                            row.MosMessage = "Khong co URL can doi ben MOS.";
                        }

                        this.UpdateStatus(row, mode);
                        this.RaiseRow(row);
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error("Loi khi xu ly " + label, ex);
                    this.MarkRequestFailed(request, "Loi: " + Inner(ex).Message);
                }
            }

            RaiseProgress(requests.Count, requests.Count, "Xong");
            Logger.Info(String.Format("===== KET THUC {0}: {1} ho so; An toan/thanh cong={2}; Loi={3} =====",
                ModeText(mode), _rows.Count, _rows.Values.Count(o => o.EmrSuccess && o.ErrorCount == 0 && o.MosOk != false),
                _rows.Values.Count(o => !o.EmrSuccess || o.ErrorCount > 0 || o.MosOk == false)));
        }

        /// <summary>Gui lai cac cap URL chua dong bo / loi sang MOS (doc tu file MosUrls_*.csv).</summary>
        public void ResyncMos(List<MosCsvRow> csvRows)
        {
            List<MosCsvRow> pending = csvRows.Where(o => !String.Equals(o.MosStatus, "OK", StringComparison.OrdinalIgnoreCase)).ToList();
            List<IGrouping<string, MosCsvRow>> groups = pending.GroupBy(o => o.TreatmentCode ?? NO_TREATMENT).ToList();

            Logger.Info(String.Format("===== BAT DAU DONG BO LAI MOS: {0} cap URL chua OK / {1}; {2} ho so; MOS={3} =====",
                pending.Count, csvRows.Count, groups.Count, _settings.MosApiUri));

            for (int i = 0; i < groups.Count; i++)
            {
                if (_token.IsCancellationRequested)
                {
                    Logger.Warn("Dung theo yeu cau nguoi dung.");
                    break;
                }

                RaiseProgress(i, groups.Count, groups[i].Key);
                TreatmentRow row = this.GetRow(groups[i].Key);
                row.MosUrls = groups[i].Select(o => new EmrMosUrl { DocumentCode = o.DocumentCode, HisCode = o.HisCode, OldUrl = o.OldUrl, NewUrl = o.NewUrl }).ToList();
                row.MosResults.Clear();
                row.EmrSuccess = true;
                row.EmrMessage = "Dong bo lai MOS tu file CSV.";
                this.SyncMos(row, row.MosUrls);
                row.Status = row.MosOk == true ? "MOS da dong bo" : "MOS LOI - " + row.MosMessage;
                this.RaiseRow(row);
            }

            RaiseProgress(groups.Count, groups.Count, "Xong");
            Logger.Info("===== KET THUC DONG BO LAI MOS =====");
        }

        private void SyncMos(TreatmentRow row, List<EmrMosUrl> urls)
        {
            List<MosUrlChange> changes = urls.Select(o => new MosUrlChange { DocumentCode = o.DocumentCode, OldUrl = o.OldUrl, NewUrl = o.NewUrl }).ToList();
            try
            {
                Logger.Info(String.Format("Ho so {0}: gui {1} cap URL sang MOS.", row.TreatmentCode, changes.Count));
                ApiResponse<List<MosUrlChangeResult>> response = _api.Post<List<MosUrlChangeResult>>(_settings.MosApiUri, MOS_PATH, changes);
                List<MosUrlChangeResult> results = response != null ? response.Data : null;
                if (results == null)
                {
                    row.MosOk = false;
                    row.MosMessage = "MOS: " + (response != null ? response.MessageText : "khong co phan hoi");
                    Logger.Error(String.Format("Ho so {0}: MOS loi - {1}", row.TreatmentCode, row.MosMessage));
                    return;
                }

                row.MosResults.RemoveAll(o => results.Any(r => r.DocumentCode == o.DocumentCode && r.OldUrl == o.OldUrl));
                row.MosResults.AddRange(results);
                foreach (MosUrlChangeResult r in results)
                {
                    string line = String.Format("  MOS | {0} | {1} -> {2} | HIS_TRACKING={3}; HIS_INFUSION={4} | {5}",
                        r.DocumentCode, r.OldUrl, r.NewUrl, r.TrackingCount, r.InfusionCount, r.Message);
                    if (r.Success) Logger.Info(line); else Logger.Error(line);
                }

                bool ok = results.Count == changes.Count && results.TrueForAll(o => o.Success);
                row.MosOk = ok;
                row.MosMessage = String.Format("{0}: HIS_TRACKING={1}, HIS_INFUSION={2} dong", ok ? "OK" : "Co loi",
                    results.Sum(o => o.TrackingCount), results.Sum(o => o.InfusionCount));
            }
            catch (Exception ex)
            {
                row.MosOk = false;
                row.MosMessage = "Loi goi MOS: " + Inner(ex).Message;
                Logger.Error("Ho so " + row.TreatmentCode + ": loi goi MOS", ex);
            }
        }

        private TreatmentRow Merge(EmrMigrateResult result)
        {
            TreatmentRow row = this.GetRow(result.TreatmentCode ?? NO_TREATMENT);
            row.IsScaned = result.IsScaned;
            row.FileCount += result.TotalUrl;
            row.DoneCount += result.ReadyCount + result.MigratedCount + result.RolledBackCount;
            row.AlreadyCount += result.AlreadyCount;
            row.MissingCount += result.MissingCount;
            row.ErrorCount += result.ErrorCount;
            row.UpdatedRowCount += result.UpdatedRowCount;
            row.EmrSuccess = (row.MergeCount == 0 || row.EmrSuccess) && result.Success;
            row.MergeCount++;
            row.EmrMessage = String.IsNullOrEmpty(row.EmrMessage) ? result.Message : row.EmrMessage + " | " + result.Message;
            if (result.Files != null) row.Files.AddRange(result.Files);
            if (result.MosUrls != null) row.MosUrls.AddRange(result.MosUrls);
            return row;
        }

        private void UpdateStatus(TreatmentRow row, RunMode mode)
        {
            string missing = row.MissingCount > 0 ? String.Format(" ({0} file da mat tren o dia, giu nguyen URL)", row.MissingCount) : "";
            if (row.TreatmentCode == NO_TREATMENT)
            {
                row.Status = "Khong xac dinh duoc ho so";
                return;
            }

            if (mode == RunMode.Check)
            {
                if (!row.EmrSuccess || row.ErrorCount > 0) row.Status = "Co loi";
                else if (row.DoneCount == 0) row.Status = row.AlreadyCount > 0 ? "Da chuyen truoc do" : "Khong co file can chuyen";
                else if (!row.IsScaned) row.Status = "San sang - CHUA QUET (nen cho job quet xong)";
                else row.Status = "San sang";
                row.Status += missing;
                return;
            }

            string done = mode == RunMode.Migrate ? "Da doi URL EMR" : "Da hoan tac EMR";
            if (!row.EmrSuccess || row.ErrorCount > 0)
            {
                row.Status = row.DoneCount > 0 ? done + " mot phan - CO LOI" : "LOI - URL giu nguyen";
            }
            else if (row.MosOk == false)
            {
                row.Status = done + " - MOS LOI (chay Dong bo lai MOS)";
            }
            else if (row.MosOk == null)
            {
                row.Status = done + " - CHUA dong bo MOS";
            }
            else if (mode == RunMode.Migrate)
            {
                row.Status = row.DoneCount > 0 || row.AlreadyCount > 0 ? "AN TOAN de xoa tren o dia" : "Khong co file can chuyen";
            }
            else
            {
                row.Status = row.DoneCount > 0 ? "Da hoan tac" : "Khong co file can hoan tac";
            }
            row.Status += missing;
        }

        private void MarkRequestFailed(EmrMigrateRequest request, string message)
        {
            List<string> keys = request.TreatmentCodes != null && request.TreatmentCodes.Count > 0
                ? request.TreatmentCodes
                : new List<string> { FolderOf(request.LegacyUrls) };

            foreach (string key in keys)
            {
                TreatmentRow row = this.GetRow(key);
                row.EmrSuccess = false;
                row.ErrorCount = Math.Max(row.ErrorCount, 1);
                row.EmrMessage = message;
                row.Status = "LOI - URL giu nguyen";
                this.RaiseRow(row);
            }
        }

        private TreatmentRow GetRow(string key)
        {
            TreatmentRow row;
            if (!_rows.TryGetValue(key, out row))
            {
                row = new TreatmentRow { TreatmentCode = key };
                _rows[key] = row;
            }
            return row;
        }

        private static void LogResult(RunMode mode, EmrMigrateResult r)
        {
            string head = String.Format("Ho so {0} | {1} | Success={2} | URL={3}; SanSang={4}; DaChuyen={5}; DaCo={6}; Mat={7}; Loi={8}; HoanTac={9}; DongCSDL={10}; IS_SCANED={11} | {12}",
                r.TreatmentCode ?? NO_TREATMENT, ModeText(mode), r.Success, r.TotalUrl, r.ReadyCount, r.MigratedCount, r.AlreadyCount,
                r.MissingCount, r.ErrorCount, r.RolledBackCount, r.UpdatedRowCount, r.IsScaned ? 1 : 0, r.Message);
            if (r.Success) Logger.Info(head); else Logger.Error(head);

            if (r.Files == null) return;
            foreach (EmrMigrateFile f in r.Files)
            {
                string line = String.Format("  FILE | {0} | {1} -> {2} | {3} bytes | sha256={4} | {5} | {6}",
                    f.Status, f.LegacyUrl, f.NewUrl, f.Length, f.Sha256, f.Columns != null ? String.Join(" ; ", f.Columns) : "", f.Message);
                if (f.Status == "ERROR" || f.Status == "NO_TREATMENT") Logger.Error(line);
                else if (f.Status == "MISSING" || f.Status == "NOT_IN_DB") Logger.Warn(line);
                else Logger.Info(line);
            }
        }

        private static string Describe(EmrMigrateRequest request)
        {
            if (request.TreatmentCodes != null && request.TreatmentCodes.Count > 0)
            {
                return "ho so " + String.Join(",", request.TreatmentCodes);
            }
            return String.Format("thu muc {0} ({1} file)", FolderOf(request.LegacyUrls), request.LegacyUrls != null ? request.LegacyUrls.Count : 0);
        }

        private static string FolderOf(List<string> urls)
        {
            if (urls == null || urls.Count == 0) return NO_TREATMENT;
            string u = urls[0];
            int i = u.LastIndexOf('\\');
            return i > 0 ? u.Substring(0, i) : u;
        }

        public static string ModeText(RunMode mode)
        {
            switch (mode)
            {
                case RunMode.Check: return "KIEM TRA";
                case RunMode.Migrate: return "CHUYEN";
                case RunMode.Rollback: return "HOAN TAC";
                default: return mode.ToString();
            }
        }

        private static Exception Inner(Exception ex)
        {
            while (ex.InnerException != null) ex = ex.InnerException;
            return ex;
        }

        private void RaiseRow(TreatmentRow row)
        {
            Action<TreatmentRow> h = RowChanged;
            if (h != null) h(row);
        }

        private void RaiseProgress(int done, int total, string text)
        {
            Action<int, int, string> h = Progress;
            if (h != null) h(done, total, text);
        }
    }
}
