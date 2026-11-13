using EMR.BusinessManager.DocumentBO.EmrSign.PatientSign;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EMR.BusinessManager.DocumentBO
{
    class PatientSign: BusinessBase
    {
        private object entity;

        internal PatientSign(CommonParam param, object data)
            : base(param)
        {
            this.entity = data;
        }

        internal IExecute Execute<T>()
        {
            IExecute result = null;
            try
            {
                if (TypeCollection.EmrSign.Contains(typeof(T)))
                {
                    result = EmrPatientSignBehaviorFactory.MakeIExecute(param, this.entity);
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
