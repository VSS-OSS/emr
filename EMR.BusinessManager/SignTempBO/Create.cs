using EMR.BusinessManager.SignTempBO.EmrSignOrder.Create;
using EMR.BusinessManager.SignTempBO.EmrSignTemp.Create;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace EMR.BusinessManager.SignTempBO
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
                if (TypeCollection.EmrSignTemp.Contains(typeof(T)))
                {
                    result = EmrSignTempCreateFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrSignOrder.Contains(typeof(T)))
                {
                    result = EmrSignOrderCreateFactory.MakeIExecute(param, this.entity);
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
