using EMR.BusinessManager.SignTempBO.EmrSignTemp.Truncate;
using EMR.BusinessManager.SignTempBO.EmrSignOrder.Truncate;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.SignTempBO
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
                if (TypeCollection.EmrSignTemp.Contains(typeof(T)))
                {
                    result = EmrSignTempTruncateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrSignOrder.Contains(typeof(T)))
                {
                    result = EmrSignOrderTruncateFactory.MakeIExecute(param, this.entity, this.before);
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
