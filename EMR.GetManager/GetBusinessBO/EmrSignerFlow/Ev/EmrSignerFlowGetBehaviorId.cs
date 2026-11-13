using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetBusinessBO.EmrSignerFlow.Ev
{
    class EmrSignerFlowGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrSignerFlowGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrSignerFlowGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_SIGNER_FLOW result = null;
            try
            {
                result = DAOWorker.EmrSignerFlowDAO.GetById(this.filter, new EmrSignerFlowFilterQuery().Query());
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
