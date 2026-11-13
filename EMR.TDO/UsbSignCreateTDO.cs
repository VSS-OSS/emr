using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.TDO
{
    public class UsbSignCreateTDO : DocumentTDO
    {
        public bool IsFinishSign { get; set; }
        public string RoomCode { get; set; }
        public string RoomTypeCode { get; set; }
        public bool? IsSigning { get; set; }
    }
}
