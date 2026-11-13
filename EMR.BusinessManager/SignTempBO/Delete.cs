using EMR.BusinessManager.SignTempBO.EmrSignTemp.Delete;
using EMR.BusinessManager.SignTempBO.EmrSignOrder.Delete;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.SignTempBO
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
                if (TypeCollection.EmrSignTemp.Contains(typeof(T)))
                {
                    result = EmrSignTempDeleteFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrSignOrder.Contains(typeof(T)))
                {
                    result = EmrSignOrderDeleteFactory.MakeIExecute(param, this.entity);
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
