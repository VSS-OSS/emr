using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class EmrSignTempSDO
    {
        public long? SignTempId { get; set; }
        public string SignTempCode { get; set; }
        public string SignTempName { get; set; }

        public List<EmrSignOrderSDO> SignOrders { get; set; }
    }
}
