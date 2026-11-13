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
    class EmrFlowGetBehaviorCode : BusinessBase, IGet
    {
        private string filter;

        internal EmrFlowGetBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrFlowGetBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            EMR_FLOW result = null;
            try
            {
                result = DAOWorker.EmrFlowDAO.GetByCode(this.filter, new EmrFlowFilterQuery().Query());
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
