using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class EmrSignHsmSDO
    {
        public long EmrDocumentId { get; set; }
        public long EmrSignId { get; set; }
        public long? SignTime { get; set; }
        public string Description { get; set; }
        public string CardCode { get; set; }
        public string CmndNumber { get; set; }
        public string ServiceCode { get; set; }
        public string RelationPeopleName { get; set; }
        public long? RelationId { get; set; }
        public bool IsFinishSign { get; set; }
        public string RelationName { get; set; }
        public string RoomCode { get; set; }
        public string RoomTypeCode { get; set; }
        public string LinkCode { get; set; }
        public string WorkingDepartmentName { get; set; }
        public EmrPointSignSDO PointSign { get; set; }
        public bool IsSignElectronic { get; set; }
        public bool? IsSigning { get; set; }

        /// <summary>
        /// Tùy chọn ảnh chữ ký
        /// </summary>
        public byte[] SignedImageData { get; set; }
    }
}
