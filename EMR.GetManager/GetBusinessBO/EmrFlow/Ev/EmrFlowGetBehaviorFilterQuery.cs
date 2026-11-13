using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetBusinessBO.EmrFlow.Ev
{
    class EmrFlowGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrFlowFilterQuery filterQuery;

        internal EmrFlowGetBehaviorFilterQuery(EmrFlowFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrFlowGetBehaviorFilterQuery(CommonParam param, EmrFlowFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_FLOW> result = null;
            try
            {
                result = DAOWorker.EmrFlowDAO.Get(this.filterQuery.Query(), param);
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
