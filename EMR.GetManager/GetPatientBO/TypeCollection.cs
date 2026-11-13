using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetPatientBO
{
    class TypeCollection
    {
        internal static readonly List<Type> EmrPatientCertificate = new List<Type>() { typeof(EMR_PATIENT_CERTIFICATE), typeof(List<EMR_PATIENT_CERTIFICATE>) };
        internal static readonly List<Type> EmrPatientSignAuth = new List<Type>() { typeof(EMR_PATIENT_SIGN_AUTH), typeof(List<EMR_PATIENT_SIGN_AUTH>) };
    }
}
