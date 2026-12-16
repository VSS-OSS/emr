using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.FileStorage;
using EMR.SDO;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace EMR.BusinessManager.StorageMigrate
{
    /// <summary>
    /// Chuyen file EMR dang luu tren o dia FSS (URL dang \Upload2\EMR\...) sang MongoDB (GridFS) va doi URL
    /// trong CSDL EMR thanh ObjectId - dung dinh dang ma FSS dang tra ve cho file luu GridFS.
    ///
    /// NGUYEN TAC AN TOAN
    /// - Khong xoa, khong di chuyen, khong doi ten file tren o dia.
    /// - Khong sua cau hinh FSS. Chi ghi them file vao GridFS (database + bucket FSS dang doc).
    /// - Moi file: tai qua FSS -> tinh SHA256 -> ghi GridFS -> TAI LAI QUA FSS bang ObjectId -> so SHA256.
    ///   Doi soat khong dat thi khong doi URL cua ca ho so.
    /// - Doi URL cua mot ho so trong MOT lenh PL/SQL (BEGIN ... END) nen hoac doi het hoac khong doi gi.
    /// - Moi lenh UPDATE kem dieu kien "COT = URL cu": neu nguoi dung vua ky lai (URL da doi) thi khong ghi de.
    /// - Chay lai khong sinh ban trung: tim GridFS theo metadata.legacyUrl truoc khi ghi.
    /// - File da bi xoa khoi o dia (MISSING): giu nguyen URL, cac file con lai cua ho so van chuyen binh thuong.
    ///
    /// Bang / cot duoc doi (chi URL, khong cot nao khac):
    ///   EMR_VERSION (URL, JSON_URL, XML_URL), EMR_DOCUMENT (LAST_VERSION_URL, LAST_JSON_VERSION_URL,
    ///   LAST_XML_VERSION_URL, HEADER_URL), EMR_ATTACHMENT.URL, EMR_DOCUMENT_CONTENT.URL,
    ///   EMR_DOCUMENT_SCANED.URL, EMR_TREATMENT.AVATAR_URL.
    /// </summary>
    class StorageMigrateProcessor : BusinessBase
    {
        private enum Mode { Check, Migrate, Rollback }

        /// <summary>Mot vi tri trong CSDL dang giu URL file.</summary>
        private class UrlRef
        {
            public string Table;
            public string Column;
            public long Id;
            public string Url;
            public string DocumentCode;
            public string HisCode;
            public string Canceler;

            public string Key { get { return Table + "." + Column + "#" + Id; } }
        }

        private class WorkItem
        {
            public string TreatmentCode;
            /// <summary>URL da chuan hoa can xu ly. Null = moi URL vat ly cua ho so.</summary>
            public HashSet<string> UrlFilter;
            /// <summary>URL goc tool gui len (de bao NOT_IN_DB dung chuoi tool gui).</summary>
            public List<string> RequestedUrls;
        }

        private const string T_VERSION = "EMR_VERSION";
        private const string T_DOCUMENT = "EMR_DOCUMENT";
        private const string T_ATTACHMENT = "EMR_ATTACHMENT";
        private const string T_CONTENT = "EMR_DOCUMENT_CONTENT";
        private const string T_SCANED = "EMR_DOCUMENT_SCANED";
        private const string T_TREATMENT = "EMR_TREATMENT";

        /// <summary>Chi mot tien trinh Migrate/Rollback chay tai mot thoi diem, tranh ghi trung GridFS.</summary>
        private static readonly object WRITE_LOCK = new object();

        internal StorageMigrateProcessor()
            : base()
        {
        }

        internal StorageMigrateProcessor(CommonParam param)
            : base(param)
        {
        }

        internal List<EmrStorageMigrateResultSDO> Check(EmrStorageMigrateSDO data)
        {
            return this.Run(data, Mode.Check);
        }

        internal List<EmrStorageMigrateResultSDO> Migrate(EmrStorageMigrateSDO data)
        {
            return this.RunLocked(data, Mode.Migrate);
        }

        internal List<EmrStorageMigrateResultSDO> Rollback(EmrStorageMigrateSDO data)
        {
            return this.RunLocked(data, Mode.Rollback);
        }

        private List<EmrStorageMigrateResultSDO> RunLocked(EmrStorageMigrateSDO data, Mode mode)
        {
            if (!Monitor.TryEnter(WRITE_LOCK))
            {
                param.Messages.Add("Dang co mot tien trinh chuyen kho luu tru khac chay. Vui long cho xong roi thu lai.");
                return null;
            }

            try
            {
                return this.Run(data, mode);
            }
            finally
            {
                Monitor.Exit(WRITE_LOCK);
            }
        }

        private List<EmrStorageMigrateResultSDO> Run(EmrStorageMigrateSDO data, Mode mode)
        {
            try
            {
                if (!StorageMigrateCFG.Enabled)
                {
                    param.Messages.Add("API chuyen kho luu tru dang tat. Bat khoa EMR.StorageMigrate.Enabled = true trong Web.config cua EMR.");
                    return null;
                }

                if (String.IsNullOrWhiteSpace(StorageMigrateCFG.MongoDatabase))
                {
                    param.Messages.Add("Chua khai bao EMR.StorageMigrate.MongoDatabase (phai trung fss.Api.MongoDB.DatabaseName cua FSS).");
                    return null;
                }

                List<string> codes = Clean(data != null ? data.TreatmentCodes : null);
                List<string> urls = Clean(data != null ? data.LegacyUrls : null);
                if (codes.Count == 0 && urls.Count == 0)
                {
                    param.Messages.Add("Phai truyen TreatmentCodes hoac LegacyUrls.");
                    return null;
                }
                if (codes.Count > StorageMigrateCFG.MaxTreatmentPerRequest)
                {
                    param.Messages.Add(String.Format("Toi da {0} ho so moi lan goi.", StorageMigrateCFG.MaxTreatmentPerRequest));
                    return null;
                }
                if (urls.Count > StorageMigrateCFG.MaxUrlPerRequest)
                {
                    param.Messages.Add(String.Format("Toi da {0} URL moi lan goi.", StorageMigrateCFG.MaxUrlPerRequest));
                    return null;
                }

                StorageMigrateGridFsService gridFs = new StorageMigrateGridFsService(
                    StorageMigrateCFG.MongoConnectionName, StorageMigrateCFG.MongoDatabase, StorageMigrateCFG.BucketName);

                LogSystem.Info(String.Format("StorageMigrate {0} bat dau. TreatmentCodes={1}; So URL={2}; Database={3}; Bucket={4}; Prefixes={5}",
                    mode, String.Join(",", codes), urls.Count, StorageMigrateCFG.MongoDatabase, StorageMigrateCFG.BucketName,
                    String.Join("|", StorageMigrateCFG.AllowedPrefixes)));

                List<EmrStorageMigrateResultSDO> results = new List<EmrStorageMigrateResultSDO>();
                List<WorkItem> works = new List<WorkItem>();

                foreach (string code in codes)
                {
                    works.Add(new WorkItem { TreatmentCode = code });
                }

                if (urls.Count > 0)
                {
                    EmrStorageMigrateResultSDO unresolved;
                    works.AddRange(this.ResolveByUrls(urls, out unresolved));
                    if (unresolved != null)
                    {
                        results.Add(unresolved);
                    }
                }

                foreach (WorkItem work in works)
                {
                    EmrStorageMigrateResultSDO result;
                    try
                    {
                        result = this.ProcessTreatment(work, mode, gridFs);
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("StorageMigrate loi ho so " + work.TreatmentCode);
                        LogSystem.Error(ex);
                        result = NewResult(work.TreatmentCode);
                        result.Success = false;
                        result.Message = "Loi he thong: " + ex.Message;
                    }
                    results.Add(result);
                }

                LogSystem.Info(String.Format("StorageMigrate {0} ket thuc. So ho so={1}; Thanh cong={2}",
                    mode, results.Count, results.Count(o => o.Success)));
                return results;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.Messages.Add("Loi: " + ex.Message);
                param.HasException = true;
                return null;
            }
        }

        #region Xac dinh ho so tu URL (tool quet thu muc)

        /// <summary>
        /// Gom URL theo thu muc chua file roi xac dinh ho so:
        ///   1. EMR_TREATMENT.STORAGE_FOLDER_NAME = phan thu muc sau tien to (vd 202004\000000016289)
        ///   2. neu khong co: EMR_TREATMENT.TREATMENT_CODE = ten thu muc cuoi cung
        /// </summary>
        private List<WorkItem> ResolveByUrls(List<string> urls, out EmrStorageMigrateResultSDO unresolved)
        {
            unresolved = null;
            Dictionary<string, WorkItem> byCode = new Dictionary<string, WorkItem>(StringComparer.OrdinalIgnoreCase);
            List<EmrStorageMigrateFileSDO> failed = new List<EmrStorageMigrateFileSDO>();

            foreach (IGrouping<string, string> group in urls.GroupBy(o => GetFolder(o), StringComparer.OrdinalIgnoreCase))
            {
                string reason;
                string code = this.ResolveFolder(group.Key, out reason);
                if (code == null)
                {
                    foreach (string url in group)
                    {
                        failed.Add(new EmrStorageMigrateFileSDO { LegacyUrl = url, Status = EmrStorageMigrateFileStatus.NO_TREATMENT, Message = reason });
                    }
                    continue;
                }

                WorkItem work;
                if (!byCode.TryGetValue(code, out work))
                {
                    work = new WorkItem { TreatmentCode = code, UrlFilter = new HashSet<string>(), RequestedUrls = new List<string>() };
                    byCode[code] = work;
                }

                foreach (string url in group)
                {
                    work.UrlFilter.Add(Normalize(url));
                    work.RequestedUrls.Add(url);
                }
            }

            if (failed.Count > 0)
            {
                unresolved = NewResult(null);
                unresolved.Success = false;
                unresolved.Message = "Khong xac dinh duoc ho so cho mot so file.";
                unresolved.Files = failed;
                unresolved.ErrorCount = failed.Count;
                LogSystem.Warn(String.Format("StorageMigrate: {0} URL khong xac dinh duoc ho so.", failed.Count));
            }

            return byCode.Values.ToList();
        }

        private string ResolveFolder(string folderUrl, out string reason)
        {
            reason = null;
            string prefix = StorageMigrateCFG.AllowedPrefixes.FirstOrDefault(p => (folderUrl + "\\").StartsWith(p, StringComparison.OrdinalIgnoreCase));
            if (prefix == null)
            {
                reason = "URL nam ngoai tien to duoc phep (EMR.StorageMigrate.AllowedPrefixes).";
                return null;
            }

            string relative = (folderUrl + "\\").Substring(prefix.Length).Trim('\\');
            if (relative.Length == 0)
            {
                reason = "File nam ngay o thu muc goc, khong co thu muc ho so.";
                return null;
            }

            List<EMR_TREATMENT> byFolder = DAOWorker.SqlDAO.GetSql<EMR_TREATMENT>(
                "SELECT * FROM EMR_TREATMENT WHERE STORAGE_FOLDER_NAME = :param1 OR STORAGE_FOLDER_NAME = :param2",
                relative, relative.Replace('\\', '/'));
            if (byFolder == null)
            {
                throw new Exception("Loi doc EMR_TREATMENT theo STORAGE_FOLDER_NAME.");
            }

            string lastSegment = relative.Split('\\').Last();
            if (byFolder.Count == 1)
            {
                return byFolder[0].TREATMENT_CODE;
            }
            if (byFolder.Count > 1)
            {
                EMR_TREATMENT match = byFolder.FirstOrDefault(o => String.Equals(o.TREATMENT_CODE, lastSegment, StringComparison.OrdinalIgnoreCase));
                if (match != null)
                {
                    return match.TREATMENT_CODE;
                }
                reason = "Nhieu ho so cung thu muc luu: " + String.Join(",", byFolder.Select(o => o.TREATMENT_CODE));
                return null;
            }

            List<EMR_TREATMENT> byCode = DAOWorker.SqlDAO.GetSql<EMR_TREATMENT>(
                "SELECT * FROM EMR_TREATMENT WHERE TREATMENT_CODE = :param1", lastSegment);
            if (byCode == null)
            {
                throw new Exception("Loi doc EMR_TREATMENT theo TREATMENT_CODE.");
            }
            if (byCode.Count == 1)
            {
                return byCode[0].TREATMENT_CODE;
            }

            reason = "Khong tim thay ho so co thu muc luu '" + relative + "' hoac ma dieu tri '" + lastSegment + "'.";
            return null;
        }

        #endregion

        #region Xu ly mot ho so

        private EmrStorageMigrateResultSDO ProcessTreatment(WorkItem work, Mode mode, StorageMigrateGridFsService gridFs)
        {
            EmrStorageMigrateResultSDO result = NewResult(work.TreatmentCode);

            List<EMR_TREATMENT> treatments = DAOWorker.SqlDAO.GetSql<EMR_TREATMENT>(
                "SELECT * FROM EMR_TREATMENT WHERE TREATMENT_CODE = :param1", work.TreatmentCode);
            if (treatments == null)
            {
                throw new Exception("Loi doc EMR_TREATMENT.");
            }
            if (treatments.Count == 0)
            {
                result.Message = "Khong tim thay ho so.";
                LogSystem.Warn("StorageMigrate: khong tim thay ho so " + work.TreatmentCode);
                return result;
            }

            EMR_TREATMENT treatment = treatments[0];
            result.IsScaned = treatment.IS_SCANED == 1;

            List<UrlRef> refs = this.Collect(work.TreatmentCode, treatment);

            if (mode == Mode.Rollback)
            {
                this.DoRollback(work, refs, gridFs, result);
            }
            else
            {
                this.DoMigrate(work, mode, refs, gridFs, result);
            }

            LogSystem.Info(String.Format("StorageMigrate {0} ho so {1}: Success={2}; TotalUrl={3}; Ready={4}; Migrated={5}; Already={6}; Missing={7}; Error={8}; RolledBack={9}; UpdatedRows={10}; Message={11}",
                mode, work.TreatmentCode, result.Success, result.TotalUrl, result.ReadyCount, result.MigratedCount, result.AlreadyCount,
                result.MissingCount, result.ErrorCount, result.RolledBackCount, result.UpdatedRowCount, result.Message));
            return result;
        }

        private void DoMigrate(WorkItem work, Mode mode, List<UrlRef> refs, StorageMigrateGridFsService gridFs, EmrStorageMigrateResultSDO result)
        {
            // URL vat ly can chuyen, gom theo chuoi URL dang luu trong CSDL.
            List<IGrouping<string, UrlRef>> groups = refs
                .Where(o => IsAllowedPhysical(o.Url) && (work.UrlFilter == null || work.UrlFilter.Contains(Normalize(o.Url))))
                .GroupBy(o => o.Url)
                .ToList();

            result.TotalUrl = groups.Count;

            // URL tool gui len nhung ho so khong tham chieu.
            if (work.RequestedUrls != null)
            {
                HashSet<string> found = new HashSet<string>(groups.Select(o => Normalize(o.Key)));
                foreach (string url in work.RequestedUrls.Where(o => !found.Contains(Normalize(o))).Distinct())
                {
                    StorageMigrateGridFsFile previous = refs.Any(r => IsObjectId(r.Url)) ? gridFs.FindByLegacyUrl(url) : null;
                    bool alreadyMigrated = previous != null && refs.Any(r => r.Url == previous.Id);
                    result.Files.Add(new EmrStorageMigrateFileSDO
                    {
                        LegacyUrl = url,
                        Status = alreadyMigrated ? EmrStorageMigrateFileStatus.ALREADY : EmrStorageMigrateFileStatus.NOT_IN_DB,
                        Message = alreadyMigrated ? "Da chuyen truoc do." : "Khong dong CSDL nao cua ho so tham chieu file nay."
                    });
                    if (alreadyMigrated) result.AlreadyCount++;
                }
            }

            // URL da la ObjectId do tool chuyen truoc do (chi bao cao khi xu ly ca ho so).
            if (work.UrlFilter == null)
            {
                foreach (IGrouping<string, UrlRef> g in refs.Where(o => IsObjectId(o.Url)).GroupBy(o => o.Url))
                {
                    StorageMigrateGridFsFile info = gridFs.FindById(g.Key);
                    if (info != null && info.LegacyUrl != null)
                    {
                        result.AlreadyCount++;
                        result.Files.Add(new EmrStorageMigrateFileSDO
                        {
                            LegacyUrl = info.LegacyUrl,
                            NewUrl = g.Key,
                            Status = EmrStorageMigrateFileStatus.ALREADY,
                            Length = info.Length,
                            Sha256 = info.Sha256,
                            Columns = g.Select(o => o.Key).ToList(),
                            Message = "Da chuyen truoc do."
                        });
                    }
                }
            }

            Dictionary<string, string> migrated = new Dictionary<string, string>();
            Dictionary<string, EmrStorageMigrateFileSDO> fileByUrl = new Dictionary<string, EmrStorageMigrateFileSDO>();
            bool fatal = false;

            foreach (IGrouping<string, UrlRef> g in groups)
            {
                string legacyUrl = g.Key;
                EmrStorageMigrateFileSDO file = new EmrStorageMigrateFileSDO
                {
                    LegacyUrl = legacyUrl,
                    Columns = g.Select(o => o.Key).ToList()
                };
                result.Files.Add(file);
                fileByUrl[legacyUrl] = file;

                if (fatal)
                {
                    file.Status = EmrStorageMigrateFileStatus.ERROR;
                    file.Message = "Dung xu ly do loi doi soat o file truoc.";
                    result.ErrorCount++;
                    continue;
                }

                // 1. Doc file goc qua FSS.
                byte[] content;
                string readError;
                bool notFound;
                if (!this.ReadLegacy(legacyUrl, g.ToList(), out content, out readError, out notFound))
                {
                    file.Status = notFound ? EmrStorageMigrateFileStatus.MISSING : EmrStorageMigrateFileStatus.ERROR;
                    file.Message = readError;
                    if (notFound) result.MissingCount++; else result.ErrorCount++;
                    LogSystem.Warn(String.Format("StorageMigrate: khong doc duoc file. treatment={0}; url={1}; loi={2}", work.TreatmentCode, legacyUrl, readError));
                    continue;
                }

                file.Length = content.LongLength;
                file.Sha256 = Sha256Hex(content);

                if (mode == Mode.Check)
                {
                    file.Status = EmrStorageMigrateFileStatus.READY;
                    result.ReadyCount++;
                    continue;
                }

                // 2. Ghi GridFS (dung lai ban da co neu trung noi dung).
                string id = null;
                bool created = false;
                StorageMigrateGridFsFile existing = gridFs.FindByLegacyUrl(legacyUrl);
                if (existing != null && String.Equals(existing.Sha256, file.Sha256, StringComparison.OrdinalIgnoreCase))
                {
                    id = existing.Id;
                    LogSystem.Info(String.Format("StorageMigrate: dung lai file GridFS da co. url={0}; id={1}", legacyUrl, id));
                }
                else
                {
                    id = gridFs.Upload(Path.GetFileName(legacyUrl.Replace('/', '\\')), content, legacyUrl, work.TreatmentCode, file.Sha256);
                    created = true;
                }

                // 3. Doi soat: tai lai qua FSS bang ObjectId, so SHA256.
                string verifyError = this.VerifyViaFss(id, file.Sha256, content.LongLength);
                if (verifyError != null)
                {
                    if (created)
                    {
                        gridFs.DeleteMigrated(id);
                    }
                    file.Status = EmrStorageMigrateFileStatus.ERROR;
                    file.Message = "Doi soat qua FSS that bai: " + verifyError
                        + ". Kiem tra EMR.StorageMigrate.MongoDatabase/BucketName co trung voi cau hinh MongoDB cua FSS khong.";
                    result.ErrorCount++;
                    fatal = true;
                    LogSystem.Error(String.Format("StorageMigrate: doi soat that bai. treatment={0}; url={1}; id={2}; loi={3}", work.TreatmentCode, legacyUrl, id, verifyError));
                    continue;
                }

                file.NewUrl = id;
                migrated[legacyUrl] = id;
            }

            if (mode == Mode.Check)
            {
                result.Success = true;
                result.Message = String.Format("San sang chuyen {0} file.", result.ReadyCount);
                return;
            }

            if (fatal)
            {
                result.Success = false;
                result.Message = "Doi soat qua FSS that bai, KHONG doi URL cua ho so nay.";
                foreach (EmrStorageMigrateFileSDO f in fileByUrl.Values.Where(o => o.Status == null))
                {
                    f.Status = EmrStorageMigrateFileStatus.ERROR;
                    f.Message = "Khong doi URL do ho so co file doi soat that bai.";
                    f.NewUrl = null;
                    result.ErrorCount++;
                }
                return;
            }

            if (migrated.Count == 0)
            {
                result.Success = result.ErrorCount == 0;
                result.Message = result.TotalUrl == 0 ? "Khong co file vat ly can chuyen." : "Khong co file nao chuyen duoc.";
                return;
            }

            // 4. Doi URL trong CSDL (mot lenh PL/SQL cho ca ho so).
            List<UrlRef> targets = groups.Where(o => migrated.ContainsKey(o.Key)).SelectMany(o => o).ToList();
            List<string> sqls = targets.Select(o => BuildUpdate(o, o.Url, migrated[o.Url])).ToList();

            if (!DAOWorker.SqlDAO.Execute(sqls))
            {
                result.Success = false;
                result.Message = "Cap nhat CSDL that bai, URL giu nguyen. File da ghi GridFS se duoc dung lai khi chay lai.";
                foreach (string url in migrated.Keys)
                {
                    fileByUrl[url].Status = EmrStorageMigrateFileStatus.ERROR;
                    fileByUrl[url].Message = "Cap nhat CSDL that bai.";
                    result.ErrorCount++;
                }
                LogSystem.Error("StorageMigrate: cap nhat CSDL that bai. treatment=" + work.TreatmentCode + LogUtil.TraceData(" sqls", sqls));
                return;
            }

            // 5. Doc lai de dem so dong da doi (dong nao vua bi nguoi dung doi URL thi khong bi ghi de).
            List<UrlRef> after = this.Collect(work.TreatmentCode, null);
            Dictionary<string, string> afterByKey = after.GroupBy(o => o.Key).ToDictionary(o => o.Key, o => o.First().Url);
            List<UrlRef> updated = targets.Where(o => afterByKey.ContainsKey(o.Key) && afterByKey[o.Key] == migrated[o.Url]).ToList();
            result.UpdatedRowCount = updated.Count;

            foreach (string url in migrated.Keys)
            {
                fileByUrl[url].Status = EmrStorageMigrateFileStatus.MIGRATED;
                fileByUrl[url].Message = "Da chuyen va doi URL.";
                result.MigratedCount++;
            }

            result.MosUrls = BuildMosUrls(updated, migrated);
            result.Success = result.ErrorCount == 0;
            result.Message = String.Format("Da chuyen {0} file, doi {1}/{2} dong CSDL.", result.MigratedCount, updated.Count, targets.Count);
            if (updated.Count < targets.Count)
            {
                result.Message += " Mot so dong khong doi vi URL da thay doi trong luc chuyen (nguoi dung vua thao tac).";
            }

            LogSystem.Info("StorageMigrate: da doi URL. treatment=" + work.TreatmentCode + LogUtil.TraceData(" map", migrated));
        }

        private void DoRollback(WorkItem work, List<UrlRef> refs, StorageMigrateGridFsService gridFs, EmrStorageMigrateResultSDO result)
        {
            Dictionary<string, string> back = new Dictionary<string, string>();
            List<IGrouping<string, UrlRef>> groups = refs.Where(o => IsObjectId(o.Url)).GroupBy(o => o.Url).ToList();

            foreach (IGrouping<string, UrlRef> g in groups)
            {
                StorageMigrateGridFsFile info = gridFs.FindById(g.Key);
                if (info == null || info.LegacyUrl == null)
                {
                    continue; // File GridFS khong do tool tao: khong dong vao.
                }
                if (work.UrlFilter != null && !work.UrlFilter.Contains(Normalize(info.LegacyUrl)))
                {
                    continue;
                }

                result.TotalUrl++;
                EmrStorageMigrateFileSDO file = new EmrStorageMigrateFileSDO
                {
                    LegacyUrl = info.LegacyUrl,
                    NewUrl = g.Key,
                    Length = info.Length,
                    Sha256 = info.Sha256,
                    Columns = g.Select(o => o.Key).ToList()
                };
                result.Files.Add(file);

                // Chi hoan tac khi file cu van con doc duoc, tranh tro ve file da mat.
                byte[] content;
                string readError;
                bool notFound;
                if (!this.ReadLegacy(info.LegacyUrl, g.ToList(), out content, out readError, out notFound))
                {
                    file.Status = notFound ? EmrStorageMigrateFileStatus.MISSING : EmrStorageMigrateFileStatus.ERROR;
                    file.Message = "Khong hoan tac vi file cu khong doc duoc: " + readError;
                    if (notFound) result.MissingCount++; else result.ErrorCount++;
                    continue;
                }

                back[g.Key] = info.LegacyUrl;
            }

            if (back.Count == 0)
            {
                result.Success = result.ErrorCount == 0;
                result.Message = result.TotalUrl == 0 ? "Khong co file nao do tool chuyen can hoan tac." : "Khong hoan tac duoc file nao.";
                return;
            }

            List<UrlRef> targets = groups.Where(o => back.ContainsKey(o.Key)).SelectMany(o => o).ToList();
            List<string> sqls = targets.Select(o => BuildUpdate(o, o.Url, back[o.Url])).ToList();
            if (!DAOWorker.SqlDAO.Execute(sqls))
            {
                result.Success = false;
                result.Message = "Cap nhat CSDL that bai, khong hoan tac.";
                foreach (EmrStorageMigrateFileSDO f in result.Files.Where(o => o.Status == null))
                {
                    f.Status = EmrStorageMigrateFileStatus.ERROR;
                    f.Message = "Cap nhat CSDL that bai.";
                    result.ErrorCount++;
                }
                LogSystem.Error("StorageMigrate: hoan tac that bai. treatment=" + work.TreatmentCode + LogUtil.TraceData(" sqls", sqls));
                return;
            }

            List<UrlRef> after = this.Collect(work.TreatmentCode, null);
            Dictionary<string, string> afterByKey = after.GroupBy(o => o.Key).ToDictionary(o => o.Key, o => o.First().Url);
            List<UrlRef> updated = targets.Where(o => afterByKey.ContainsKey(o.Key) && afterByKey[o.Key] == back[o.Url]).ToList();
            result.UpdatedRowCount = updated.Count;

            foreach (EmrStorageMigrateFileSDO f in result.Files.Where(o => o.Status == null))
            {
                f.Status = EmrStorageMigrateFileStatus.ROLLED_BACK;
                f.Message = "Da doi URL ve gia tri cu.";
                result.RolledBackCount++;
            }

            result.MosUrls = BuildMosUrls(updated, back);
            result.Success = result.ErrorCount == 0;
            result.Message = String.Format("Da hoan tac {0} file, doi {1}/{2} dong CSDL.", result.RolledBackCount, updated.Count, targets.Count);
            LogSystem.Info("StorageMigrate: da hoan tac. treatment=" + work.TreatmentCode + LogUtil.TraceData(" map", back));
        }

        #endregion

        #region Doc CSDL

        /// <summary>Lay moi vi tri dang giu URL file cua ho so. Loi doc CSDL thi nem exception (khong xu ly du lieu thieu).</summary>
        private List<UrlRef> Collect(string treatmentCode, EMR_TREATMENT treatment)
        {
            const string BY_DOC = " WHERE DOCUMENT_ID IN (SELECT ID FROM EMR_DOCUMENT WHERE TREATMENT_CODE = :param1)";

            List<EMR_DOCUMENT> docs = Require(DAOWorker.SqlDAO.GetSql<EMR_DOCUMENT>("SELECT * FROM EMR_DOCUMENT WHERE TREATMENT_CODE = :param1", treatmentCode), T_DOCUMENT);
            List<EMR_VERSION> versions = Require(DAOWorker.SqlDAO.GetSql<EMR_VERSION>("SELECT * FROM EMR_VERSION" + BY_DOC, treatmentCode), T_VERSION);
            List<EMR_ATTACHMENT> attachments = Require(DAOWorker.SqlDAO.GetSql<EMR_ATTACHMENT>("SELECT * FROM EMR_ATTACHMENT" + BY_DOC, treatmentCode), T_ATTACHMENT);
            List<EMR_DOCUMENT_CONTENT> contents = Require(DAOWorker.SqlDAO.GetSql<EMR_DOCUMENT_CONTENT>("SELECT * FROM EMR_DOCUMENT_CONTENT" + BY_DOC, treatmentCode), T_CONTENT);
            List<EMR_DOCUMENT_SCANED> scaneds = Require(DAOWorker.SqlDAO.GetSql<EMR_DOCUMENT_SCANED>("SELECT * FROM EMR_DOCUMENT_SCANED WHERE TREATMENT_CODE = :param1", treatmentCode), T_SCANED);
            if (treatment == null)
            {
                treatment = Require(DAOWorker.SqlDAO.GetSql<EMR_TREATMENT>("SELECT * FROM EMR_TREATMENT WHERE TREATMENT_CODE = :param1", treatmentCode), T_TREATMENT).FirstOrDefault();
            }

            Dictionary<long, EMR_DOCUMENT> docById = docs.GroupBy(o => o.ID).ToDictionary(o => o.Key, o => o.First());
            List<UrlRef> refs = new List<UrlRef>();

            foreach (EMR_DOCUMENT d in docs)
            {
                Add(refs, T_DOCUMENT, "LAST_VERSION_URL", d.ID, d.LAST_VERSION_URL, d);
                Add(refs, T_DOCUMENT, "LAST_JSON_VERSION_URL", d.ID, d.LAST_JSON_VERSION_URL, d);
                Add(refs, T_DOCUMENT, "LAST_XML_VERSION_URL", d.ID, d.LAST_XML_VERSION_URL, d);
                Add(refs, T_DOCUMENT, "HEADER_URL", d.ID, d.HEADER_URL, d);
            }
            foreach (EMR_VERSION v in versions)
            {
                EMR_DOCUMENT d = docById.ContainsKey(v.DOCUMENT_ID) ? docById[v.DOCUMENT_ID] : null;
                Add(refs, T_VERSION, "URL", v.ID, v.URL, d);
                Add(refs, T_VERSION, "JSON_URL", v.ID, v.JSON_URL, d);
                Add(refs, T_VERSION, "XML_URL", v.ID, v.XML_URL, d);
            }
            foreach (EMR_ATTACHMENT a in attachments)
            {
                Add(refs, T_ATTACHMENT, "URL", a.ID, a.URL, docById.ContainsKey(a.DOCUMENT_ID) ? docById[a.DOCUMENT_ID] : null);
            }
            foreach (EMR_DOCUMENT_CONTENT c in contents)
            {
                Add(refs, T_CONTENT, "URL", c.ID, c.URL, docById.ContainsKey(c.DOCUMENT_ID) ? docById[c.DOCUMENT_ID] : null);
            }
            foreach (EMR_DOCUMENT_SCANED s in scaneds)
            {
                Add(refs, T_SCANED, "URL", s.ID, s.URL, null);
            }
            if (treatment != null)
            {
                Add(refs, T_TREATMENT, "AVATAR_URL", treatment.ID, treatment.AVATAR_URL, null);
            }

            return refs;
        }

        private static void Add(List<UrlRef> refs, string table, string column, long id, string url, EMR_DOCUMENT doc)
        {
            if (String.IsNullOrWhiteSpace(url))
            {
                return;
            }

            refs.Add(new UrlRef
            {
                Table = table,
                Column = column,
                Id = id,
                Url = url,
                DocumentCode = doc != null ? doc.DOCUMENT_CODE : null,
                HisCode = doc != null ? doc.HIS_CODE : null,
                Canceler = doc != null ? doc.CANCELER : null
            });
        }

        private static List<T> Require<T>(List<T> data, string table)
        {
            if (data == null)
            {
                throw new Exception("Loi doc bang " + table + ", dung xu ly ho so de tranh doi URL thieu.");
            }
            return data;
        }

        #endregion

        #region Doc file / doi soat qua FSS

        /// <summary>
        /// Doc file goc qua FSS (cach EMR van doc hang ngay). Neu that bai va URL co chen ten nguoi huy
        /// (logic CANCELER cua EMR) thi thu them ban bo ten nguoi huy.
        /// </summary>
        private bool ReadLegacy(string url, List<UrlRef> refs, out byte[] content, out string error, out bool notFound)
        {
            content = null;
            error = null;
            notFound = false;

            Exception first;
            content = TryDownload(url, out first);
            if (content != null)
            {
                return true;
            }

            string canceler = refs.Select(o => o.Canceler).FirstOrDefault(o => !String.IsNullOrWhiteSpace(o));
            if (canceler != null && url.Contains(canceler + "."))
            {
                string alt = url.Remove(url.LastIndexOf(canceler + "."), canceler.Length);
                Exception second;
                content = TryDownload(alt, out second);
                if (content != null)
                {
                    LogSystem.Info(String.Format("StorageMigrate: doc file theo URL bo ten nguoi huy. url={0}; alt={1}", url, alt));
                    return true;
                }
            }

            notFound = IsNotFound(first);
            error = notFound ? "File khong con tren FSS (da bi xoa)." : ("Loi doc file: " + Describe(first));
            return false;
        }

        private static byte[] TryDownload(string url, out Exception error)
        {
            error = null;
            try
            {
                using (MemoryStream stream = Inventec.Fss.Client.FileDownload.GetFile(url))
                {
                    if (stream == null || stream.Length == 0)
                    {
                        error = new Exception("File rong hoac khong doc duoc.");
                        return null;
                    }
                    return stream.ToArray();
                }
            }
            catch (Exception ex)
            {
                error = ex;
                return null;
            }
        }

        /// <summary>Tai file qua FSS bang ObjectId va so voi SHA256 goc. Tra ve null neu dat.</summary>
        private string VerifyViaFss(string id, string sha256, long length)
        {
            Exception error;
            byte[] data = TryDownload(id, out error);
            if (data == null)
            {
                return "FSS khong tra ve file theo ObjectId " + id + " (" + Describe(error) + ")";
            }
            if (data.LongLength != length)
            {
                return String.Format("Kich thuoc khac nhau: goc={0}, qua FSS={1}", length, data.LongLength);
            }
            string check = Sha256Hex(data);
            if (!String.Equals(check, sha256, StringComparison.OrdinalIgnoreCase))
            {
                return "SHA256 khac nhau";
            }
            return null;
        }

        private static bool IsNotFound(Exception ex)
        {
            for (Exception e = ex; e != null; e = e.InnerException)
            {
                Inventec.Fss.Client.FileDownloadException fde = e as Inventec.Fss.Client.FileDownloadException;
                if (fde != null && fde.StatusCode == HttpStatusCode.NotFound)
                {
                    return true;
                }
                if (e.Message != null && e.Message.IndexOf("NotFound", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            return false;
        }

        private static string Describe(Exception ex)
        {
            if (ex == null)
            {
                return "khong ro";
            }
            Exception inner = ex;
            while (inner.InnerException != null)
            {
                inner = inner.InnerException;
            }
            return inner.Message;
        }

        #endregion

        #region Tien ich

        private static string BuildUpdate(UrlRef r, string oldUrl, string newUrl)
        {
            // Ten bang/cot lay tu danh sach co dinh trong code, khong lay tu dau vao.
            return String.Format("UPDATE {0} SET {1} = '{2}' WHERE ID = {3} AND {1} = '{4}'",
                r.Table, r.Column, Escape(newUrl), r.Id, Escape(oldUrl));
        }

        private static List<EmrStorageMigrateMosUrlSDO> BuildMosUrls(List<UrlRef> updated, Dictionary<string, string> map)
        {
            // HIS luu URL file PDF cua van ban (LastVersionUrl) - la URL cua EMR_DOCUMENT.LAST_VERSION_URL
            // hoac cua mot EMR_VERSION.URL cu hon neu HIS chua cap nhat.
            return updated
                .Where(o => o.DocumentCode != null
                    && ((o.Table == T_DOCUMENT && o.Column == "LAST_VERSION_URL") || (o.Table == T_VERSION && o.Column == "URL")))
                .GroupBy(o => o.DocumentCode + "|" + o.Url)
                .Select(g => new EmrStorageMigrateMosUrlSDO
                {
                    DocumentCode = g.First().DocumentCode,
                    HisCode = g.First().HisCode,
                    OldUrl = g.First().Url,
                    NewUrl = map[g.First().Url]
                })
                .ToList();
        }

        private static EmrStorageMigrateResultSDO NewResult(string treatmentCode)
        {
            return new EmrStorageMigrateResultSDO
            {
                TreatmentCode = treatmentCode,
                Files = new List<EmrStorageMigrateFileSDO>(),
                MosUrls = new List<EmrStorageMigrateMosUrlSDO>()
            };
        }

        private static List<string> Clean(List<string> values)
        {
            if (values == null)
            {
                return new List<string>();
            }
            return values.Where(o => !String.IsNullOrWhiteSpace(o)).Select(o => o.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        private static string Normalize(string url)
        {
            return (url ?? "").Trim().Replace('/', '\\').ToUpperInvariant();
        }

        private static string GetFolder(string url)
        {
            string n = (url ?? "").Trim().Replace('/', '\\');
            int index = n.LastIndexOf('\\');
            return index > 0 ? n.Substring(0, index) : n;
        }

        private static bool IsAllowedPhysical(string url)
        {
            if (String.IsNullOrWhiteSpace(url))
            {
                return false;
            }
            string n = url.Trim().Replace('/', '\\');
            if (!n.StartsWith("\\") || n.StartsWith("\\S3\\", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            return StorageMigrateCFG.AllowedPrefixes.Any(p => n.StartsWith(p, StringComparison.OrdinalIgnoreCase));
        }

        private static bool IsObjectId(string url)
        {
            if (url == null || url.Length != 24)
            {
                return false;
            }
            foreach (char c in url)
            {
                bool hex = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
                if (!hex) return false;
            }
            return true;
        }

        private static string Escape(string value)
        {
            return (value ?? "").Replace("'", "''");
        }

        private static string Sha256Hex(byte[] data)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(data);
                StringBuilder sb = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        #endregion
    }
}
