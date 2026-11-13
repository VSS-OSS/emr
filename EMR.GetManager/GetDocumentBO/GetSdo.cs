using EMR.GetManager.GetDocumentBO.EmrDocument.Count;
using EMR.GetManager.GetDocumentBO.EmrDocument.CountByHisCode;
using EMR.GetManager.GetDocumentBO.EmrDocument.Sdo.Watermark;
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
    class GetSdo : BusinessBase
    {
        private object entity;

        internal GetSdo(CommonParam param, object data)
            : base(param)
        {
            this.entity = data;
        }

        internal IGet Execute<T>()
        {
            IGet result = null;
            try
            {
                if (TypeCollection.EmrDocumentCountSDO.Contains(typeof(T)))
                {
                    result = EmrDocumentGetCountFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrDocumentWatermarkSDO.Contains(typeof(T)))
                {
                    result = EmrDocumentGetWatermarkFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrDocumentCountByHisCodeSDO.Contains(typeof(T)))
                {
                    result = EmrDocumentGetCountByHisCodeFactory.MakeIGet(param, this.entity);
                }
                else
                {
                    LogSystem.Warn("Type Do not in TypeCollection - GetDocumentBO." + (this.ClassName ?? "") + LogUtil.TraceData(". Type", typeof(T)));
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
