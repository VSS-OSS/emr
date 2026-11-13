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
    class EmrSignFlowUserGetBehaviorCode : BusinessBase, IGet
    {
        private string filter;

        internal EmrSignFlowUserGetBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrSignFlowUserGetBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            EMR_SIGN_FLOW_USER result = null;
            try
            {
                result = DAOWorker.EmrSignFlowUserDAO.GetByCode(this.filter, new EmrSignFlowUserFilterQuery().Query());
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
