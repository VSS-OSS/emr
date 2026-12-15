using System;
using System.Collections.Generic;

namespace EMR.StorageMigrator
{
    // ===== Doi tuong trao doi voi EMR (khop EMR.SDO.EmrStorageMigrate*) =====

    public class EmrMigrateRequest
    {
        public List<string> TreatmentCodes { get; set; }
        public List<string> LegacyUrls { get; set; }
    }

    public class EmrMigrateResult
    {
        public string TreatmentCode { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
        public bool IsScaned { get; set; }
        public int TotalUrl { get; set; }
        public int ReadyCount { get; set; }
        public int MigratedCount { get; set; }
        public int AlreadyCount { get; set; }
        public int MissingCount { get; set; }
        public int ErrorCount { get; set; }
        public int RolledBackCount { get; set; }
        public int UpdatedRowCount { get; set; }
        public List<EmrMigrateFile> Files { get; set; }
        public List<EmrMosUrl> MosUrls { get; set; }
    }

    public class EmrMigrateFile
    {
        public string LegacyUrl { get; set; }
        public string NewUrl { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
        public long Length { get; set; }
        public string Sha256 { get; set; }
        public List<string> Columns { get; set; }
    }

    public class EmrMosUrl
    {
        public string DocumentCode { get; set; }
        public string HisCode { get; set; }
        public string OldUrl { get; set; }
        public string NewUrl { get; set; }
    }

    // ===== Doi tuong trao doi voi MOS (khop MOS.SDO.EmrDocumentUrlChange*, api/EmrIntegrate/DocumentUrlUpdate) =====

    public class MosUrlChange
    {
        public string DocumentCode { get; set; }
        public string OldUrl { get; set; }
        public string NewUrl { get; set; }
    }

    public class MosUrlChangeResult
    {
        public string DocumentCode { get; set; }
        public string OldUrl { get; set; }
        public string NewUrl { get; set; }
        public int TrackingCount { get; set; }
        public int InfusionCount { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    // ===== Khung ket qua chung cua backend (Inventec.Core.ApiResultObject) =====

    public class ApiResponse<T>
    {
        public T Data { get; set; }
        public bool Success { get; set; }
        public ApiParamDto Param { get; set; }

        public string MessageText
        {
            get
            {
                if (Param == null) return "";
                List<string> all = new List<string>();
                if (Param.Messages != null) all.AddRange(Param.Messages);
                if (Param.BugCodes != null && Param.BugCodes.Count > 0) all.Add("BugCodes: " + String.Join(",", Param.BugCodes));
                return String.Join(" | ", all);
            }
        }
    }

    public class ApiParamDto
    {
        public List<string> Messages { get; set; }
        public List<string> BugCodes { get; set; }
        public bool HasException { get; set; }
    }

    // ===== Doi tuong hien thi tren luoi =====

    public enum RunMode
    {
        Check,
        Migrate,
        Rollback
    }

    public class TreatmentRow
    {
        public TreatmentRow()
        {
            Files = new List<EmrMigrateFile>();
            MosUrls = new List<EmrMosUrl>();
            MosResults = new List<MosUrlChangeResult>();
        }

        public string TreatmentCode { get; set; }
        public int FileCount { get; set; }
        public int DoneCount { get; set; }
        public int AlreadyCount { get; set; }
        public int MissingCount { get; set; }
        public int ErrorCount { get; set; }
        public int UpdatedRowCount { get; set; }
        public bool IsScaned { get; set; }
        public bool EmrSuccess { get; set; }
        public string EmrMessage { get; set; }

        /// <summary>So lan da gop ket qua EMR vao dong nay (che do thu muc co the gui nhieu lo cho mot ho so).</summary>
        public int MergeCount { get; set; }

        /// <summary>null = chua dong bo; true/false = ket qua goi MOS.</summary>
        public bool? MosOk { get; set; }
        public string MosMessage { get; set; }

        public List<EmrMigrateFile> Files { get; set; }
        public List<EmrMosUrl> MosUrls { get; set; }
        public List<MosUrlChangeResult> MosResults { get; set; }

        public string Status { get; set; }
    }
}
