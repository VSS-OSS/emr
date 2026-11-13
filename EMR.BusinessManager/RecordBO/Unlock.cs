using EMR.BusinessManager.RecordBO.EmrRecord.ChangeLock.Unlock;
using EMR.BusinessManager.RecordBO.EmrRecordData.ChangeLock.Unlock;
using EMR.BusinessManager.RecordBO.EmrRecordType.ChangeLock.Unlock;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.RecordBO
{
    class Unlock : BusinessBase
    {
        private object entity;

        internal Unlock(CommonParam param, object data)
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
                    result = EmrRecordUnlockFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrRecordData.Contains(typeof(T)))
                {
                    result = EmrRecordDataUnlockFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrRecordType.Contains(typeof(T)))
                {
                    result = EmrRecordTypeUnlockFactory.MakeIExecute(param, this.entity);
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
