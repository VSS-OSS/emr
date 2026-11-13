using EMR.BusinessManager.BusinessBO.EmrBusiness.Update;
using EMR.BusinessManager.BusinessBO.EmrFlow.Update;
using EMR.BusinessManager.BusinessBO.EmrSignerFlow.Update;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.BusinessBO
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
                if (TypeCollection.EmrBusiness.Contains(typeof(T)))
                {
                    result = EmrBusinessUpdateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrFlow.Contains(typeof(T)))
                {
                    result = EmrFlowUpdateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrSignerFlow.Contains(typeof(T)))
                {
                    result = EmrSignerFlowUpdateFactory.MakeIExecute(param, this.entity, this.before);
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
