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
    class EmrPatientCertificateGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrPatientCertificateFilterQuery filterQuery;

        internal EmrPatientCertificateGetBehaviorFilterQuery(EmrPatientCertificateFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrPatientCertificateGetBehaviorFilterQuery(CommonParam param, EmrPatientCertificateFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_PATIENT_CERTIFICATE> result = null;
            try
            {
                result = DAOWorker.EmrPatientCertificateDAO.Get(this.filterQuery.Query(), param);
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
