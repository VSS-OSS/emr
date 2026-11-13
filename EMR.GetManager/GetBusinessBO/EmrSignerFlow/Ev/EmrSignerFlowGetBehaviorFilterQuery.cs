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
    class EmrSignerFlowGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrSignerFlowFilterQuery filterQuery;

        internal EmrSignerFlowGetBehaviorFilterQuery(EmrSignerFlowFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrSignerFlowGetBehaviorFilterQuery(CommonParam param, EmrSignerFlowFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_SIGNER_FLOW> result = null;
            try
            {
                result = DAOWorker.EmrSignerFlowDAO.Get(this.filterQuery.Query(), param);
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
