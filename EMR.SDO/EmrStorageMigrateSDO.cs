using System;
using System.Collections.Generic;

namespace EMR.SDO
{
    /// <summary>
    /// Dau vao cua 3 API chuyen file EMR tu o dia FSS sang MongoDB (GridFS):
    /// EmrStorageMigrate/Check, EmrStorageMigrate/Migrate, EmrStorageMigrate/Rollback.
    ///
    /// Truyen MOT trong hai:
    /// - TreatmentCodes: xu ly toan bo URL vat ly cua cac ho so.
    /// - LegacyUrls: xu ly dung cac URL nay (vd tool quet thu muc tren server FSS).
    ///   EMR tu xac dinh ho so theo thu muc chua file (STORAGE_FOLDER_NAME hoac ma dieu tri).
    /// </summary>
    public class EmrStorageMigrateSDO
    {
        public List<string> TreatmentCodes { get; set; }
        public List<string> LegacyUrls { get; set; }
    }

    /// <summary>Ket qua xu ly cho mot ho so.</summary>
    public class EmrStorageMigrateResultSDO
    {
        /// <summary>Ma dieu tri. Null voi nhom URL khong xac dinh duoc ho so.</summary>
        public string TreatmentCode { get; set; }

        /// <summary>true khi ho so xu ly xong ma khong co loi he thong (file mat van tinh la thanh cong cho phan con lai).</summary>
        public bool Success { get; set; }
        public string Message { get; set; }

        /// <summary>EMR_TREATMENT.IS_SCANED = 1 hay chua. Ho so chua quet tu dong nen cho job quet xong roi moi chuyen.</summary>
        public bool IsScaned { get; set; }

        /// <summary>So URL vat ly (thuoc tien to duoc phep) tim thay trong CSDL.</summary>
        public int TotalUrl { get; set; }
        public int ReadyCount { get; set; }
        public int MigratedCount { get; set; }
        public int AlreadyCount { get; set; }
        public int MissingCount { get; set; }
        public int ErrorCount { get; set; }
        public int RolledBackCount { get; set; }

        /// <summary>So dong CSDL da doi URL.</summary>
        public int UpdatedRowCount { get; set; }

        public List<EmrStorageMigrateFileSDO> Files { get; set; }

        /// <summary>
        /// Cac cap URL ma ben goi (tool) can gui sang MOS (api/EmrIntegrate/DocumentUrlUpdate)
        /// de doi ban sao URL trong HIS_TRACKING / HIS_INFUSION.
        /// </summary>
        public List<EmrStorageMigrateMosUrlSDO> MosUrls { get; set; }
    }

    /// <summary>Trang thai cua mot file.</summary>
    public class EmrStorageMigrateFileStatus
    {
        /// <summary>Check: file doc duoc, se chuyen.</summary>
        public const string READY = "READY";
        /// <summary>Da chep sang GridFS, doi soat dat va da doi URL.</summary>
        public const string MIGRATED = "MIGRATED";
        /// <summary>URL trong CSDL da la ObjectId do tool chuyen truoc do.</summary>
        public const string ALREADY = "ALREADY";
        /// <summary>Khong doc duoc file goc tren FSS (da bi xoa). Giu nguyen URL.</summary>
        public const string MISSING = "MISSING";
        /// <summary>Loi khac. Giu nguyen URL.</summary>
        public const string ERROR = "ERROR";
        /// <summary>URL tool gui len nhung khong dong CSDL nao cua ho so tham chieu.</summary>
        public const string NOT_IN_DB = "NOT_IN_DB";
        /// <summary>Khong xac dinh duoc ho so tu thu muc chua file.</summary>
        public const string NO_TREATMENT = "NO_TREATMENT";
        /// <summary>Da doi URL ve gia tri cu.</summary>
        public const string ROLLED_BACK = "ROLLED_BACK";
    }

    /// <summary>Ket qua cho mot URL (mot file).</summary>
    public class EmrStorageMigrateFileSDO
    {
        public string LegacyUrl { get; set; }

        /// <summary>ObjectId trong GridFS (URL moi).</summary>
        public string NewUrl { get; set; }

        public string Status { get; set; }
        public string Message { get; set; }
        public long Length { get; set; }
        public string Sha256 { get; set; }

        /// <summary>Cac vi tri tham chieu, dang BANG.COT#ID.</summary>
        public List<string> Columns { get; set; }
    }

    /// <summary>Mot cap URL can doi ben MOS.</summary>
    public class EmrStorageMigrateMosUrlSDO
    {
        public string DocumentCode { get; set; }
        public string HisCode { get; set; }
        public string OldUrl { get; set; }
        public string NewUrl { get; set; }
    }
}
