using EMR.BusinessManager.EmrDocumentScanedBO.EmrDocumentScaned.Update;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.EmrDocumentScanedBO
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
                if (TypeCollection.EmrDocumentScaned.Contains(typeof(T)))
                {
                    result = EmrDocumentScanedUpdateFactory.MakeIExecute(param, this.entity, this.before);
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
