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
    class EmrSignFlowUserGetViewBehaviorCode : BusinessBase, IGet
    {
        private string filter;

        internal EmrSignFlowUserGetViewBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrSignFlowUserGetViewBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            V_EMR_SIGN_FLOW_USER result = null;
            try
            {
                result = DAOWorker.EmrSignFlowUserDAO.GetViewByCode(this.filter, new EmrSignFlowUserViewFilterQuery().Query());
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
