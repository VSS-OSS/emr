using EMR.BusinessManager.RecordBO.EmrRecord.Update;
using EMR.BusinessManager.RecordBO.EmrRecordData.Update;
using EMR.BusinessManager.RecordBO.EmrRecordType.Update;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.RecordBO
{
    class Update : BusinessBase
    {
        private object entity;
        private object before;

        internal Update(CommonParam param, object data, object beforeData)
            : base(param)
        {
            this.entity = data;
            this.before = beforeData;
        }

        internal IExecute Execute<T>()
        {
            IExecute result = null;
            try
            {
                if (TypeCollection.EmrRecord.Contains(typeof(T)))
                {
                    result = EmrRecordUpdateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrRecordData.Contains(typeof(T)))
                {
                    result = EmrRecordDataUpdateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrRecordType.Contains(typeof(T)))
                {
                    result = EmrRecordTypeUpdateFactory.MakeIExecute(param, this.entity, this.before);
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
