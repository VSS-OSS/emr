using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.Filter
{
    public class EmrDocumentWatermarkFilter
    {
        public long? DOCUMENT_ID { get; set; }
        public string DOCUMENT_CODE__EXACT { get; set; }
        public bool? IS_INCLUDE_POINT { get; set; }
    }
}
