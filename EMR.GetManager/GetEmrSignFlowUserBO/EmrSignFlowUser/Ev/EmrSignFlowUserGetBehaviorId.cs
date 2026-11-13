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
    class EmrSignFlowUserGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrSignFlowUserGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrSignFlowUserGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_SIGN_FLOW_USER result = null;
            try
            {
                result = DAOWorker.EmrSignFlowUserDAO.GetById(this.filter, new EmrSignFlowUserFilterQuery().Query());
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
