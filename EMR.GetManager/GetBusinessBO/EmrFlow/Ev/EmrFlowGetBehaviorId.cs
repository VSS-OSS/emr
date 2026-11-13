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
    class EmrFlowGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrFlowGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrFlowGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_FLOW result = null;
            try
            {
                result = DAOWorker.EmrFlowDAO.GetById(this.filter, new EmrFlowFilterQuery().Query());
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
