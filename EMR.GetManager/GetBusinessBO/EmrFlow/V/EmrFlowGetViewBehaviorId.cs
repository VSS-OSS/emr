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
    class EmrFlowGetViewBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrFlowGetViewBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrFlowGetViewBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            V_EMR_FLOW result = null;
            try
            {
                result = DAOWorker.EmrFlowDAO.GetViewById(this.filter, new EmrFlowViewFilterQuery().Query());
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
