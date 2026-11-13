using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.TDO
{
    public class VerifySignDataTDO
    {
        public string DocumentCode { get; set; }
        public string VerifyData { get; set; }

        public string SignedInfoData { get; set; }
        public string ErrMessage { get; set; }
        public bool VerifyResult { get; set; }
    }
}
