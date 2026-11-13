using EMR.GetManager.GetTreatmentBO.EmrTreatment.V;
using EMR.GetManager.GetTreatmentBO.EmrViewer.V;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetTreatmentBO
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
                if (TypeCollection.EmrViewerView.Contains(typeof(T)))
                {
                    result = EmrViewerGetViewBehaviorFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrTreatmentView.Contains(typeof(T)))
                {
                    result = EmrTreatmentGetViewBehaviorFactory.MakeIGet(param, this.entity);
                }
                else
                {
                    LogSystem.Warn("Type Do not in TypeCollection - GetTreatmentBO." + (this.ClassName ?? "") + LogUtil.TraceData(". Type", typeof(T)));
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
