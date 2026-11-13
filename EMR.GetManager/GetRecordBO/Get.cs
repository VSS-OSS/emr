using EMR.GetManager.GetRecordBO.EmrRecord.Ev;
using EMR.GetManager.GetRecordBO.EmrRecordData.Ev;
using EMR.GetManager.GetRecordBO.EmrRecordType.Ev;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetRecordBO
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
                if (TypeCollection.EmrRecord.Contains(typeof(T)))
                {
                    result = EmrRecordGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrRecordData.Contains(typeof(T)))
                {
                    result = EmrRecordDataGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrRecordType.Contains(typeof(T)))
                {
                    result = EmrRecordTypeGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else
                {
                    LogSystem.Warn("Type Do not in TypeCollection - GetRecordBO." + (this.ClassName ?? "") + LogUtil.TraceData(". Type", typeof(T)));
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
