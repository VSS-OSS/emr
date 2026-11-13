using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class TreatmentCheckViewerSDO
    {
        public long TreatmentId { get; set; }
        public string DepartmentCode { get; set; }
        public string RoomCode { get; set; }
        public bool IsRoomLT { get; set; }
        public string TreatmentCode { get; set; }
    }
}
