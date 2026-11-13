using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class EmrFlowCreateSDO
    {
        public string FlowCode { get; set; }
        public string FlowName { get; set; }
        public long NumOrder { get; set; }
        public string RoomCode { get; set; }
        public string RoomName { get; set; }
        public string RoomTypeCode { get; set; }
        public List<long> SignerIds { get; set; } //danh sach ID cua EMR_SIGNER ung voi vai tro
    }
}
