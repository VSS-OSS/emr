using EMR.GetManager.GetBusinessBO.EmrBusiness.Ev;
using EMR.GetManager.GetBusinessBO.EmrFlow.Ev;
using EMR.GetManager.GetBusinessBO.EmrSignerFlow.Ev;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetBusinessBO
{
    class Get : BusinessBase
    {
        private object entity;

        internal Get(CommonParam param, object data)
            : base(param)
        {
            this.entity = data;
        }

        internal IGet Execute<T>()
        {
            IGet result = null;
            try
            {
                if (TypeCollection.EmrBusiness.Contains(typeof(T)))
                {
                    result = EmrBusinessGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrFlow.Contains(typeof(T)))
                {
                    result = EmrFlowGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrSignerFlow.Contains(typeof(T)))
                {
                    result = EmrSignerFlowGetBehaviorFactory.MakeIGet(param, this.entity);
                }
               
                else
                {
                    LogSystem.Warn("Type Do not in TypeCollection - GetBusinessBO." + (this.ClassName ?? "") + LogUtil.TraceData(". Type", typeof(T)));
                }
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
