using EMR.BusinessManager.BusinessBO.EmrBusiness.Delete;
using EMR.BusinessManager.BusinessBO.EmrFlow.Delete;
using EMR.BusinessManager.BusinessBO.EmrSignerFlow.Delete;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.BusinessBO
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
                if (TypeCollection.EmrBusiness.Contains(typeof(T)))
                {
                    result = EmrBusinessDeleteFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrFlow.Contains(typeof(T)))
                {
                    result = EmrFlowDeleteFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrSignerFlow.Contains(typeof(T)))
                {
                    result = EmrSignerFlowDeleteFactory.MakeIExecute(param, this.entity);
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
