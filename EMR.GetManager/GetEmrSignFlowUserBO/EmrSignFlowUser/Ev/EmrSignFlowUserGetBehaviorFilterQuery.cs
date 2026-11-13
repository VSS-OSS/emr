using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetEmrSignFlowUserBO.EmrSignFlowUser.Ev
{
    class EmrSignFlowUserGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrSignFlowUserFilterQuery filterQuery;

        internal EmrSignFlowUserGetBehaviorFilterQuery(EmrSignFlowUserFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrSignFlowUserGetBehaviorFilterQuery(CommonParam param, EmrSignFlowUserFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_SIGN_FLOW_USER> result = null;
            try
            {
                result = DAOWorker.EmrSignFlowUserDAO.Get(this.filterQuery.Query(), param);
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
