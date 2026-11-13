using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.URI
{
    public class EmrRecord
    {
        public const string GET = "api/EmrRecord/Get";
        public const string CREATE = "api/EmrRecord/Create";
        public const string UPDATE = "api/EmrRecord/Update";
        public const string LOCK = "api/EmrRecord/Lock";
        public const string UNLOCK = "api/EmrRecord/Unlock";
        public const string DELETE = "api/EmrRecord/Delete";
    }
}
