using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.TDO
{
    public class HsmSignCreateTDO : DocumentTDO
    {
        public string Description { get; set; }
        public bool IsFinishSign { get; set; }
        public string RoomCode { get; set; }
        public string RoomTypeCode { get; set; }
        public string WorkingDepartmentName { get; set; }
        public PointSignTDO PointSign { get; set; }//Nguoi ky bang HSM
        public bool IsSignElectronic { get; set; }
        public bool? IsSigning { get; set; }
    }
}
