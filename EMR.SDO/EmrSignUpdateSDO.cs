using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class EmrSignUpdateSDO
    {
        public long DocumentId { get; set; }
        public List<EMR_SIGN> Updates { get; set; }
        public List<EMR_SIGN> Creates { get; set; }
    }
}
