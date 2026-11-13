using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetTreatmentBO.EmrTreatment.Ev
{
    class EmrTreatmentGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrTreatmentGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrTreatmentGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_TREATMENT result = null;
            try
            {
                result = DAOWorker.EmrTreatmentDAO.GetById(this.filter, new EmrTreatmentFilterQuery().Query());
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
