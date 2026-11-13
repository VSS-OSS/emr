using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.BusinessManager.TreatmentBO;
using EMR.EFMODEL.DataModels;

namespace EMR.BusinessManager.Manager
{
    public partial class EmrTreatmentManager : ManagerBase
    {
        public object CreateOrUpdate(object data)
        {
            object result = null;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                TreatmentBusinessObject bo = new TreatmentBusinessObject();
                if (!bo.CreateOrUpdate<EMR_TREATMENT>(data, ref result))
                {
                    result = null;
                }
                CopyCommonParamInfo(bo);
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
