using EMR.BusinessManager.EmrDocumentPairRuleBO.EmrDocumentPairRule.ChangeLock.Unlock;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.EmrDocumentPairRuleBO
{
    class Unlock : BusinessBase
    {
        private object entity;

        internal Unlock(CommonParam param, object data)
            : base(param)
        {
            this.entity = data;
        }

        internal IExecute Execute<T>()
        {
            IExecute result = null;
            try
            {
                if (TypeCollection.EmrDocumentPairRule.Contains(typeof(T)))
                {
                    result = EmrDocumentPairRuleUnlockFactory.MakeIExecute(param, this.entity);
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
