using EMR.BusinessManager.TreatmentBO.EmrTreatment.ChangeLock.Unlock;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.BusinessManager.TreatmentBO.EmrViewer.ChangeLock.Unlock;

namespace EMR.BusinessManager.TreatmentBO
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
                if (TypeCollection.EmrTreatment.Contains(typeof(T)))
                {
                    result = EmrTreatmentUnlockFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrViewer.Contains(typeof(T)))
                {
                    result = EmrViewerUnlockFactory.MakeIExecute(param, this.entity);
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
