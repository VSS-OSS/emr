using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetEmrDocumentScanedBO
{
    class TypeCollection
    {
        internal static readonly List<Type> EmrDocumentScaned = new List<Type>() { typeof(EMR_DOCUMENT_SCANED), typeof(List<EMR_DOCUMENT_SCANED>) };
    }
}
