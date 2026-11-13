using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class EmrSignRejectSDO
    {
        public long EmrSignId { get; set; }
        public string RejectReason { get; set; }
        public long? RejectTime { get; set; }
        public string RoomCode { get; set; }
        public string RoomTypeCode { get; set; }
    }
}
