using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetBusinessBO.EmrFlow.V
{
    class EmrFlowGetViewBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrFlowViewFilterQuery filterQuery;

        internal EmrFlowGetViewBehaviorFilterQuery(EmrFlowViewFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrFlowGetViewBehaviorFilterQuery(CommonParam param, EmrFlowViewFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<V_EMR_FLOW> result = null;
            try
            {
                result = DAOWorker.EmrFlowDAO.GetView(this.filterQuery.Query(), param);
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
