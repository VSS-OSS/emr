using EMR.BusinessManager.TreatmentBO.EmrTreatment.Create;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.BusinessManager.TreatmentBO.EmrViewer.Create;
namespace EMR.BusinessManager.TreatmentBO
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
                if (TypeCollection.EmrTreatment.Contains(typeof(T)))
                {
                    result = EmrTreatmentCreateFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrViewer.Contains(typeof(T)))
                {
                    result = EmrViewerCreateFactory.MakeIExecute(param, this.entity);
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
