using EMR.GetManager.GetDocumentBO.EmrDocument.V;
using EMR.GetManager.GetDocumentBO.EmrSign.V;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetDocumentBO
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
                if (TypeCollection.EmrDocumentView.Contains(typeof(T)))
                {
                    result = EmrDocumentGetViewBehaviorFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrSignView.Contains(typeof(T)))
                {
                    result = EmrSignGetViewBehaviorFactory.MakeIGet(param, this.entity);
                }
                else
                {
                    LogSystem.Warn("Type Do not in TypeCollection - GetDocumentBO." + (this.ClassName ?? "") + LogUtil.TraceData(". Type", typeof(T))); ;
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
