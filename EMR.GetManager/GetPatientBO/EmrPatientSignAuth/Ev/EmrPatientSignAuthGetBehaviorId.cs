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
    class EmrPatientSignAuthGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrPatientSignAuthGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrPatientSignAuthGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_PATIENT_SIGN_AUTH result = null;
            try
            {
                result = DAOWorker.EmrPatientSignAuthDAO.GetById(this.filter, new EmrPatientSignAuthFilterQuery().Query());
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
