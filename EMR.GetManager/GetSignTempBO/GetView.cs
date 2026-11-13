using EMR.GetManager.GetSignTempBO.EmrSignOrder.V;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetSignTempBO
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
                if (TypeCollection.EmrSignOrderView.Contains(typeof(T)))
                {
                    result = EmrSignOrderGetViewBehaviorFactory.MakeIGet(param, this.entity);
                }
                else
                {
                    LogSystem.Warn("Type Do not in TypeCollection - GetSignTempBO." + (this.ClassName ?? "") + LogUtil.TraceData(". Type", typeof(T)));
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
