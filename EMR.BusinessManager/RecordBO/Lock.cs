using EMR.BusinessManager.RecordBO.EmrRecord.ChangeLock.Lock;
using EMR.BusinessManager.RecordBO.EmrRecordData.ChangeLock.Lock;
using EMR.BusinessManager.RecordBO.EmrRecordType.ChangeLock.Lock;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.RecordBO
{
    class Lock : BusinessBase
    {
        private object entity;

        internal Lock(CommonParam param, object data)
            : base(param)
        {
            this.entity = data;
        }

        internal IExecute Execute<T>()
        {
            IExecute result = null;
            try
            {
                if (TypeCollection.EmrRecord.Contains(typeof(T)))
                {
                    result = EmrRecordLockFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrRecordData.Contains(typeof(T)))
                {
                    result = EmrRecordDataLockFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrRecordType.Contains(typeof(T)))
                {
                    result = EmrRecordTypeLockFactory.MakeIExecute(param, this.entity);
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
