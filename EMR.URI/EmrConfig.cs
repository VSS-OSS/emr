using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.URI
{
    public class EmrConfig
    {
        public const string GET = "api/EmrConfig/Get";
        public const string CREATE = "api/EmrConfig/Create";
        public const string UPDATE = "api/EmrConfig/Update";
        public const string LOCK = "api/EmrConfig/Lock";
        public const string UNLOCK = "api/EmrConfig/Unlock";
        public const string DELETE = "api/EmrConfig/Delete";
        public const string RESET_ALL = "api/EmrConfig/ResetAll";
        public const string UPDATE_LIST = "api/EmrConfig/UpdateList";
    }
}
