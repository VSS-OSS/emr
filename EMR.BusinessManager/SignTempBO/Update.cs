using EMR.BusinessManager.SignTempBO.EmrSignTemp.Update;
using EMR.BusinessManager.SignTempBO.EmrSignOrder.Update;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.SignTempBO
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
                if (TypeCollection.EmrSignTemp.Contains(typeof(T)))
                {
                    result = EmrSignTempUpdateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrSignOrder.Contains(typeof(T)))
                {
                    result = EmrSignOrderUpdateFactory.MakeIExecute(param, this.entity, this.before);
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
