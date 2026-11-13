using EMR.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class EmrDocumentDownloadFileSDO
    {
        public EmrDocumentViewFilter EmrDocumentViewFilter { get; set; }
        public string HisCode { get; set; }
        public bool? IsMerge { get; set; }
        public bool? IsShowPatientSign { get; set; }
        public bool? IsShowWatermark { get; set; }
        public bool? IsView { get; set; }
        public string RoomCode { get; set; }
        public string DepartmentCode { get; set; }
        public bool IsRoomLT { get; set; }
        public List<NumOrderDocumentSDO> NumOrderDocuments { get; set; }
    }

    public class NumOrderDocumentSDO {
        public long? IdDocument { get; set; } //ID của văn bản V_HIS_DOCUMENT
        public long? STT { get; set; } //số thứ tự hiển thị của văn bản
    }
}
