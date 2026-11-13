using EMR.BusinessManager.RecordBO.EmrRecord.Delete;
using EMR.BusinessManager.RecordBO.EmrRecordData.Delete;
using EMR.BusinessManager.RecordBO.EmrRecordType.Delete;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.RecordBO
{
    class Delete : BusinessBase
    {
        private object entity;

        internal Delete(CommonParam param, object data)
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
                    result = EmrRecordDeleteFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrRecordData.Contains(typeof(T)))
                {
                    result = EmrRecordDataDeleteFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrRecordType.Contains(typeof(T)))
                {
                    result = EmrRecordTypeDeleteFactory.MakeIExecute(param, this.entity);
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
