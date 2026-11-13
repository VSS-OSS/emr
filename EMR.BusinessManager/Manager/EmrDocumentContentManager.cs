using EMR.BusinessManager.DocumentBO;
using EMR.EFMODEL.DataModels;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.Manager
{
    public class EmrDocumentContentManager : ManagerBase
    {
        public EmrDocumentContentManager(CommonParam param)
            : base(param)
        {

        }

        public object Create(object data)
        {
            object result = null;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                DocumentBusinessObject bo = new DocumentBusinessObject();
                if (!bo.Create<EMR_DOCUMENT_CONTENT>(data, ref result))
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
                DocumentBusinessObject bo = new DocumentBusinessObject();
                if (bo.Update<EMR_DOCUMENT_CONTENT>(data, null))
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
                DocumentBusinessObject bo = new DocumentBusinessObject();
                if (bo.Lock<EMR_DOCUMENT_CONTENT>(data))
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
                DocumentBusinessObject bo = new DocumentBusinessObject();
                if (bo.Unlock<EMR_DOCUMENT_CONTENT>(data))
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
                DocumentBusinessObject bo = new DocumentBusinessObject();
                if (bo.Truncate<EMR_DOCUMENT_CONTENT>(data, null))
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
