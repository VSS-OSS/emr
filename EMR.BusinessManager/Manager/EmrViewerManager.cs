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
    public partial class EmrViewerManager : ManagerBase
    {
        public EmrViewerManager(CommonParam param)
            : base(param)
        {

        }


        public object Create(object data)
        {
            object result = null;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                TreatmentBusinessObject bo = new TreatmentBusinessObject();
                if (!bo.Create<EMR_VIEWER>(data, ref result))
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
        public object CreateT(object data)
        {
            object result = null;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                TreatmentBusinessObject bo = new TreatmentBusinessObject();
                if (!bo.Create<List<EMR_VIEWER>>(data, ref result))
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
        public object Update(object data)
        {
            object result = null;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                TreatmentBusinessObject bo = new TreatmentBusinessObject();
                if (bo.Update<EMR_VIEWER>(data, null))
                {
                    result = data;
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

        public object Lock(object data)
        {
            object result = null;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                TreatmentBusinessObject bo = new TreatmentBusinessObject();
                if (bo.Lock<EMR_VIEWER>(data))
                {
                    result = data;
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

        public object Unlock(object data)
        {
            object result = null;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                TreatmentBusinessObject bo = new TreatmentBusinessObject();
                if (bo.Unlock<EMR_VIEWER>(data))
                {
                    result = data;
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

        public bool Delete(object data)
        {
            bool result = false;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                TreatmentBusinessObject bo = new TreatmentBusinessObject();
                if (bo.Truncate<EMR_VIEWER>(data, null))
                {
                    result = true;
                }
                CopyCommonParamInfo(bo);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
