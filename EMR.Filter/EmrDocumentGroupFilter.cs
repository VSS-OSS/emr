using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.Filter
{
    public class EmrDocumentGroupFilter : FilterBase
    {
        public string DOCUMENT_GROUP_CODE__EXACT { get; set; }
        public long? PARENT_ID { get; set; }

        public List<long> PARENT_IDs { get; set; }

        public bool? IS_LEAF { get; set; }

        public EmrDocumentGroupFilter()
            : base()
        {
        }
    }
}
