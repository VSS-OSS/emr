using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.TDO
{
    public class SyncStatusTDO
    {
        public string HisCode { get; set; }
        public string DocumentCode { get; set; }
        public string LastVersionUrl { get; set; }
        public Status DocumentStatus { get; set; }
    }

    public enum Status
    {
        UNSIGN = 1,
        SINGING = 2,
        FINISHED = 3,
        REJECTED = 4,
        DELETED=5,
    }

    public class ApiTDO<T>
    {
        public T ApiData { get; set; }
    }
}
