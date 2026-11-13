using EMR.BusinessManager.RecordBO.EmrRecord.Truncate;
using EMR.BusinessManager.RecordBO.EmrRecordData.Truncate;
using EMR.BusinessManager.RecordBO.EmrRecordType.Truncate;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.RecordBO
{
    class Truncate : BusinessBase
    {
        private object before;
        private object entity;

        internal Truncate(CommonParam param, object data, object beforeUpdate)
            : base(param)
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal IExecute Execute<T>()
        {
            IExecute result = null;
            try
            {
                if (TypeCollection.EmrRecord.Contains(typeof(T)))
                {
                    result = EmrRecordTruncateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrRecordData.Contains(typeof(T)))
                {
                    result = EmrRecordDataTruncateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrRecordType.Contains(typeof(T)))
                {
                    result = EmrRecordTypeTruncateFactory.MakeIExecute(param, this.entity, this.before);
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
