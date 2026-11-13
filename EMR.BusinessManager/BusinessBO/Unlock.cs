using EMR.BusinessManager.BusinessBO.EmrBusiness.ChangeLock.Unlock;
using EMR.BusinessManager.BusinessBO.EmrFlow.ChangeLock.Unlock;
using EMR.BusinessManager.BusinessBO.EmrSignerFlow.ChangeLock.Unlock;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.BusinessBO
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
                if (TypeCollection.EmrBusiness.Contains(typeof(T)))
                {
                    result = EmrBusinessUnlockFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrFlow.Contains(typeof(T)))
                {
                    result = EmrFlowUnlockFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrSignerFlow.Contains(typeof(T)))
                {
                    result = EmrSignerFlowUnlockFactory.MakeIExecute(param, this.entity);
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
