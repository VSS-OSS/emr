using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.TDO
{
    public class SignTDO
    {
        public string DocumentCode { get; set; }
        public long NumOrder { get; set; }
        public string Loginname { get; set; }
        public string Username { get; set; }
        public long? SignTime { get; set; }
        public long? SignerId { get; set; }
        public string DepartmentCode { get; set; }
        public string DepartmentName { get; set; }
        public string Title { get; set; }
        public string PatientCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string SerialNumber { get; set; }
        public string CardCode { get; set; }
        public string CmndNumber { get; set; }
        public string ServiceCode { get; set; }
        public string RelationPeopleName { get; set; }
        public string RelationName { get; set; }
        public long? RelationId { get; set; }
        public long? FlowId { get; set; }
        public string RoomCode { get; set; }
        public string RoomName { get; set; }
        public string RoomTypeCode { get; set; }
        public VersionTDO Version { get; set; }
        public string LinkCode { get; set; }
        public bool IsSigned { get; set; }
        public string Description { get; set; }
        public string UnSigners { get; set; }

        /// <summary>
        /// Tùy chọn ảnh chữ ký
        /// </summary>
        public byte[] SignedImageData { get; set; }
    }
}
