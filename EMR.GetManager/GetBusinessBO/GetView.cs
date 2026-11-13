using EMR.GetManager.GetBusinessBO.EmrFlow.V;
using EMR.GetManager.GetBusinessBO.EmrSignerFlow.V;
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
    class GetView : BusinessBase
    {
        private object entity;

        internal GetView(CommonParam param, object data)
            : base(param)
        {
            this.entity = data;
        }

        internal IGet Execute<T>()
        {
            IGet result = null;
            try
            {
                if (TypeCollection.EmrFlowView.Contains(typeof(T)))
                {
                    result = EmrFlowGetViewBehaviorFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrSignerFlowView.Contains(typeof(T)))
                {
                    result = EmrSignerFlowGetViewBehaviorFactory.MakeIGet(param, this.entity);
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
