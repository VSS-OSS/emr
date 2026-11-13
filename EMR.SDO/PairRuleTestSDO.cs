using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class PairRuleTestSDO
    {
        public string HisCode { get; set; }
        public string GroupCode { get; set; }
    }

    public class PairRuleTestResultSDO
    {
        public string PairKey { get; set; }
        public long? ExamCategoryId { get; set; }
        public string ExamCategoryName { get; set; }
        public long? MatchedRuleId { get; set; }
    }
}
