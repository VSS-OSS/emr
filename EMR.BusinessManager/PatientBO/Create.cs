using EMR.BusinessManager.PatientBO.EmrPatientCertificate.Create;
using EMR.BusinessManager.SignerBO.EmrSigner.Create;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.PatientBO
{
    class Create : BusinessBase
    {
        private object entity;

        internal Create(CommonParam param, object data)
            : base(param)
        {
            this.entity = data;
        }

        internal IExecute Execute<T>()
        {
            IExecute result = null;
            try
            {
                if (TypeCollection.EmrPatientCertificate.Contains(typeof(T)))
                {
                    result = EmrPatientCertificateCreateFactory.MakeIExecute(param, this.entity);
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
