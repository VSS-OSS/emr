using EMR.BusinessManager.BusinessBO.EmrBusiness.ChangeLock.Lock;
using EMR.BusinessManager.BusinessBO.EmrFlow.ChangeLock.Lock;
using EMR.BusinessManager.BusinessBO.EmrSignerFlow.ChangeLock.Lock;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.BusinessBO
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
                if (TypeCollection.EmrBusiness.Contains(typeof(T)))
                {
                    result = EmrBusinessLockFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrFlow.Contains(typeof(T)))
                {
                    result = EmrFlowLockFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrSignerFlow.Contains(typeof(T)))
                {
                    result = EmrSignerFlowLockFactory.MakeIExecute(param, this.entity);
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
