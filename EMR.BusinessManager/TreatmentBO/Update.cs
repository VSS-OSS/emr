using EMR.BusinessManager.TreatmentBO.EmrTreatment.Update;
using EMR.BusinessManager.TreatmentBO.EmrViewer.Update;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.TreatmentBO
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
                if (TypeCollection.EmrTreatment.Contains(typeof(T)))
                {
                    result = EmrTreatmentUpdateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrViewer.Contains(typeof(T)))
                {
                    result = EmrViewerUpdateFactory.MakeIExecute(param, this.entity, this.before);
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
