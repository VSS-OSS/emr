using EMR.BusinessManager.SignerBO.EmrSigner.AutoUpdate;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.SignerBO
{
    class AutoUpdate: BusinessBase
    {
        private object data;

        internal AutoUpdate(CommonParam param, object data)
            : base(param)
        {
            this.data = data;
        }

        internal IExecute Execute<T>()
        {
            IExecute result = null;
            try
            {
                if (TypeCollection.EmrSigner.Contains(typeof(T)))
                {
                    result = EmrSignerAutoUpdateFactory.MakeIExecute(param, this.data);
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
