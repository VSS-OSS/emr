using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class EmrSignUsbSDO
    {
        public long EmrDocumentId { get; set; }
        public long EmrSignId { get; set; }
        public long? SignTime { get; set; }
        public string Base64FileData { get; set; }
        public bool IsFinishSign { get; set; }
        public string RoomCode { get; set; }
        public string RoomTypeCode { get; set; }
        public bool? IsSigning { get; set; }
        public string Description { get; set; }
        public string Base64FileDataJson { get; set; }
        public string Base64FileDataXml { get; set; }
    }
}
