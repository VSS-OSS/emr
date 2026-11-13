using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetEmrDocumentPairRuleBO
{
    class TypeCollection
    {
        internal static readonly List<Type> EmrDocumentPairRule = new List<Type>() { typeof(EMR_DOCUMENT_PAIR_RULE), typeof(List<EMR_DOCUMENT_PAIR_RULE>) };
    }
}
