using EMR.BusinessManager.BusinessBO.EmrBusiness.Truncate;
using EMR.BusinessManager.BusinessBO.EmrFlow.Truncate;
using EMR.BusinessManager.BusinessBO.EmrSignerFlow.Truncate;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.BusinessBO
{
    class Truncate : BusinessBase
    {
        private object before;
        private object entity;

        internal Truncate(CommonParam param, object data, object beforeUpdate)
            : base(param)
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal IExecute Execute<T>()
        {
            IExecute result = null;
            try
            {
                if (TypeCollection.EmrBusiness.Contains(typeof(T)))
                {
                    result = EmrBusinessTruncateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrFlow.Contains(typeof(T)))
                {
                    result = EmrFlowTruncateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrSignerFlow.Contains(typeof(T)))
                {
                    result = EmrSignerFlowTruncateFactory.MakeIExecute(param, this.entity, this.before);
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
