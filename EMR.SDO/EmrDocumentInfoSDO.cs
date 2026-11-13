using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class EmrDocumentInfoSDO
    {
        public long DocumentId { get; set; }
        public string DocumentName { get; set; }
        public long? DocumentTypeId { get; set; }
        public long? DocumentGroupId { get; set; }
        public long? DocumentTime { get; set; }
    }
}
