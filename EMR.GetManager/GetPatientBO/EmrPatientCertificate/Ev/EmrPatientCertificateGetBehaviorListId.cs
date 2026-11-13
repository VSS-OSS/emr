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
    class EmrPatientCertificateGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrPatientCertificateGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrPatientCertificateGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_PATIENT_CERTIFICATE> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrPatientCertificateFilterQuery filterQuery = new EmrPatientCertificateFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrPatientCertificateDAO.Get(filterQuery.Query(), param);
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
