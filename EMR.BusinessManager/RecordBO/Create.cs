using EMR.BusinessManager.RecordBO.EmrRecord.Create;
using EMR.BusinessManager.RecordBO.EmrRecordData.Create;
using EMR.BusinessManager.RecordBO.EmrRecordType.Create;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace EMR.BusinessManager.RecordBO
{
    class Create : BusinessBase
    {
        private object entity;

        internal Create(CommonParam param, object data)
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
                    result = EmrRecordCreateFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrRecordData.Contains(typeof(T)))
                {
                    result = EmrRecordDataCreateFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrRecordType.Contains(typeof(T)))
                {
                    result = EmrRecordTypeCreateFactory.MakeIExecute(param, this.entity);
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
