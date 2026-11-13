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
    class EmrSignerFlowGetViewBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrSignerFlowViewFilterQuery filterQuery;

        internal EmrSignerFlowGetViewBehaviorFilterQuery(EmrSignerFlowViewFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrSignerFlowGetViewBehaviorFilterQuery(CommonParam param, EmrSignerFlowViewFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<V_EMR_SIGNER_FLOW> result = null;
            try
            {
                result = DAOWorker.EmrSignerFlowDAO.GetView(this.filterQuery.Query(), param);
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
