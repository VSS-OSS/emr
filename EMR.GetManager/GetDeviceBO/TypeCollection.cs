using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDeviceBO
{
    class TypeCollection
    {
        internal static readonly List<Type> EmrDevice = new List<Type>() { typeof(EMR_DEVICE), typeof(List<EMR_DEVICE>) };
    }
}
