using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class EmrDocumentWatermarkSDO
    {
        public long DocumentId { get; set; }
        public float? DocumentWidth { get; set; }
        public float? DocumentHeight { get; set; }
        public string Base64Data { get; set; }

        public List<PointConfigSDO> PointSigns { get; set; }
    }
}
