using EMR.BusinessManager.DocumentBO.EmrDocument.Cancel;
using EMR.BusinessManager.DocumentBO.EmrSign.Cancel;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO
{
    class Cancel: BusinessBase
    {
        private object entity;

        internal Cancel(CommonParam param, object data)
            : base(param)
        {
            this.entity = data;
        }

        internal IExecute Execute<T>()
        {
            IExecute result = null;
            try
            {
                if (TypeCollection.EmrDocument.Contains(typeof(T)))
                {
                    result = EmrDocumentCancelFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrSign.Contains(typeof(T)))
                {
                    result = EmrSignCancelBehaviorFactory.MakeIExecute(param, this.entity);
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
