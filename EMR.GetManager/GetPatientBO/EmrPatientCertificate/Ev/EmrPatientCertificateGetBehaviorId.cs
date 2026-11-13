using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetPatientBO.EmrPatientCertificate.Ev
{
    class EmrPatientCertificateGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrPatientCertificateGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrPatientCertificateGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_PATIENT_CERTIFICATE result = null;
            try
            {
                result = DAOWorker.EmrPatientCertificateDAO.GetById(this.filter, new EmrPatientCertificateFilterQuery().Query());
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
