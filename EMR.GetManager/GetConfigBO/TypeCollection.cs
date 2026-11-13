using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetConfigBO
{
    class TypeCollection
    {
        internal static readonly List<Type> EmrConfig = new List<Type>() { typeof(EMR_CONFIG), typeof(List<EMR_CONFIG>) };
    }
}
