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
    class EmrSignFlowUserGetViewBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrSignFlowUserGetViewBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrSignFlowUserGetViewBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            V_EMR_SIGN_FLOW_USER result = null;
            try
            {
                result = DAOWorker.EmrSignFlowUserDAO.GetViewById(this.filter, new EmrSignFlowUserViewFilterQuery().Query());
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
