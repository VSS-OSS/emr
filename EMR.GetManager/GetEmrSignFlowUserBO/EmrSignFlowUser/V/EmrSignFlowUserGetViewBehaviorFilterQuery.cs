using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetEmrSignFlowUserBO.EmrSignFlowUser.V
{
    class EmrSignFlowUserGetViewBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrSignFlowUserViewFilterQuery filterQuery;

        internal EmrSignFlowUserGetViewBehaviorFilterQuery(EmrSignFlowUserViewFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrSignFlowUserGetViewBehaviorFilterQuery(CommonParam param, EmrSignFlowUserViewFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<V_EMR_SIGN_FLOW_USER> result = null;
            try
            {
                result = DAOWorker.EmrSignFlowUserDAO.GetView(this.filterQuery.Query(), param);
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
