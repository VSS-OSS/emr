using EMR.BusinessManager.BusinessBO.EmrBusiness.Create;
using EMR.BusinessManager.BusinessBO.EmrBusiness.CreateBySDO;
using EMR.BusinessManager.BusinessBO.EmrFlow.Create;
using EMR.BusinessManager.BusinessBO.EmrSignerFlow.Create;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace EMR.BusinessManager.BusinessBO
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
                if (TypeCollection.EmrBusiness.Contains(typeof(T)))
                {
                    result = EmrBusinessCreateFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrFlow.Contains(typeof(T)))
                {
                    result = EmrFlowCreateFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrSignerFlow.Contains(typeof(T)))
                {
                    result = EmrSignerFlowCreateFactory.MakeIExecute(param, this.entity);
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
