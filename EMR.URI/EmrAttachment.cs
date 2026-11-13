using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.URI
{
    public class EmrAttachment
    {
        public const string GET = "api/EmrAttachment/Get";
        public const string CREATE = "api/EmrAttachment/Create";
        public const string UPDATE = "api/EmrAttachment/Update";
        public const string LOCK = "api/EmrAttachment/Lock";
        public const string UNLOCK = "api/EmrAttachment/Unlock";
        public const string DELETE = "api/EmrAttachment/Delete";
        public const string CREATE_WITH_FILE = "api/EmrAttachment/CreateWithFile";
    }
}
