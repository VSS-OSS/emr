using EMR.GetManager.GetPatientBO.EmrPatientCertificate.Ev;
using EMR.GetManager.GetPatientBO.EmrPatientSignAuth.Ev;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetPatientBO
{
    class Get : BusinessBase
    {
        private object entity;

        internal Get(CommonParam param, object data)
            : base(param)
        {
            this.entity = data;
        }

        internal IGet Execute<T>()
        {
            IGet result = null;
            try
            {
                if (TypeCollection.EmrPatientCertificate.Contains(typeof(T)))
                {
                    result = EmrPatientCertificateGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrPatientSignAuth.Contains(typeof(T)))
                {
                    result = EmrPatientSignAuthGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else
                {
                    LogSystem.Warn("Type Do not in TypeCollection - PatientCertificateBO." + (this.ClassName ?? "") + LogUtil.TraceData(". Type", typeof(T)));
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }
    }
}
