using EMR.GetManager.GetTreatmentBO.EmrTreatment.Ev;
using EMR.GetManager.GetTreatmentBO.EmrViewer.Ev;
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
                if (TypeCollection.EmrTreatment.Contains(typeof(T)))
                {
                    result = EmrTreatmentGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrViewer.Contains(typeof(T)))
                {
                    result = EmrViewerGetBehaviorFactory.MakeIGet(param, this.entity);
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
