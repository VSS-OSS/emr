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
    class EmrPatientSignAuthGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrPatientSignAuthGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrPatientSignAuthGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_PATIENT_SIGN_AUTH> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrPatientSignAuthFilterQuery filterQuery = new EmrPatientSignAuthFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrPatientSignAuthDAO.Get(filterQuery.Query(), param);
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
