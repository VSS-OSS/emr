using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.TDO
{
    public class DocumentTDO
    {
        public string DocumentCode { get; set; }
        public string DocumentName { get; set; }
        public long? DocumentId { get; set; }
        public string TreatmentCode { get; set; }
        public long? DocumentTypeId { get; set; }
        public long? DocumentGroupId { get; set; }
        public string HisCode { get; set; }
        public bool IsCapture { get; set; }
        public VersionTDO OriginalVersion { get; set; }
        public string Base64Header { get; set; }
        public string MergeCode { get; set; }
        public decimal? OriginalHigh { get; set; }
        public bool? IsSignParallel { get; set; }
        public long? DocumentTime { get; set; }
        public List<SignTDO> Signs { get; set; }
        public string Loginname { get; set; }
        public string HisOrder { get; set; }

        public string BusinessCode { get; set; }///Ma nghiep vu Neu co ma thi tao Sign thoe Flow. Neu khong co thi thep SignTDO
        public string DependentCode { get; set; }
        public string ParentDependentCode { get; set; }
        public long? AttachmentCount { get; set; }
        public string DepartmentCode { get; set; }

        public string PaperName { get; set; }
        public int? RawKind { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public bool IsOutsideTreatment { get; set; } //van ban ngoai ho so
        public string MediOrgCode { get; set; } // ma co so kcb

        public FileType FileType { get; set; }
    }

    public enum FileType
    {
        PDF = 0,
        XML = 1,
        JSON = 2,
        JPEG = 3
    }
}
