using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetPatientBO.EmrPatientSignAuth.Ev
{
    class EmrPatientSignAuthGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrPatientSignAuthFilterQuery filterQuery;

        internal EmrPatientSignAuthGetBehaviorFilterQuery(EmrPatientSignAuthFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrPatientSignAuthGetBehaviorFilterQuery(CommonParam param, EmrPatientSignAuthFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_PATIENT_SIGN_AUTH> result = null;
            try
            {
                result = DAOWorker.EmrPatientSignAuthDAO.Get(this.filterQuery.Query(), param);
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
