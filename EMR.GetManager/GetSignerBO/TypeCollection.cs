using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetSignerBO
{
    class TypeCollection
    {
        internal static readonly List<Type> EmrSigner = new List<Type>() { typeof(EMR_SIGNER), typeof(List<EMR_SIGNER>) };
    }
}
