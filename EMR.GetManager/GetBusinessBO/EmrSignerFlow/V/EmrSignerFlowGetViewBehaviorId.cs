using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetBusinessBO.EmrSignerFlow.V
{
    class EmrSignerFlowGetViewBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrSignerFlowGetViewBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrSignerFlowGetViewBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            V_EMR_SIGNER_FLOW result = null;
            try
            {
                result = DAOWorker.EmrSignerFlowDAO.GetViewById(this.filter, new EmrSignerFlowViewFilterQuery().Query());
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
