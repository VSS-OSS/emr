using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.BusinessManager.TreatmentBO;
using EMR.EFMODEL.DataModels;
using EMR.BusinessManager.PatientBO;

namespace EMR.BusinessManager.Manager
{
    public partial class EmrPatientCertificateManager : ManagerBase
    {
        public EmrPatientCertificateManager(CommonParam param)
            : base(param)
        {

        }

        public object Create(object data)
        {
            object result = null;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                PatientBusinessObject bo = new PatientBusinessObject();
                if (!bo.Create<EMR_PATIENT_CERTIFICATE>(data, ref result))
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
                PatientBusinessObject bo = new PatientBusinessObject();
                if (bo.Update<EMR_PATIENT_CERTIFICATE>(data, null))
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
                PatientBusinessObject bo = new PatientBusinessObject();
                if (bo.Lock<EMR_PATIENT_CERTIFICATE>(data))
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
                PatientBusinessObject bo = new PatientBusinessObject();
                if (bo.Unlock<EMR_PATIENT_CERTIFICATE>(data))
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
                PatientBusinessObject bo = new PatientBusinessObject();
                if (bo.Truncate<EMR_PATIENT_CERTIFICATE>(data, null))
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

        public object Check(object data)
        {
            object result = null;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                PatientBusinessObject bo = new PatientBusinessObject();
                if (!bo.Check<EMR_PATIENT_CERTIFICATE>(data, ref result))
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

        public object Register(object data)
        {
            object result = null;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                PatientBusinessObject bo = new PatientBusinessObject();
                if (!bo.Register<EMR_PATIENT_CERTIFICATE>(data, ref result))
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
