using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class EmrAttachmentSDO
    {
        public long DocumentId { get; set; }
        public string Extension { get; set; }
        public string AttachmentName { get; set; }
        public string Base64Data { get; set; }
    }
}
