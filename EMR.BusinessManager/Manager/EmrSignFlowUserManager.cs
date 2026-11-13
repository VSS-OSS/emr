using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.BusinessManager.EmrSignFlowUserBO;
using EMR.EFMODEL.DataModels;

namespace EMR.BusinessManager.Manager
{
    public partial class EmrSignFlowUserManager : ManagerBase
    {
        public EmrSignFlowUserManager(CommonParam param)
            : base(param)
        {

        }


        //public object Create(object data)
        //{
        //    object result = null;
        //    try
        //    {
        //        if (!IsNotNull(data)) throw new ArgumentNullException("data");
        //        EmrSignFlowUserBusinessObject bo = new EmrSignFlowUserBusinessObject();
        //        if (!bo.Create<EMR_SIGN_FLOW_USER>(data, ref result))
        //        {
        //            result = null;
        //        }
        //        CopyCommonParamInfo(bo);
        //    }
        //    catch (Exception ex)
        //    {
        //        Inventec.Common.Logging.LogSystem.Error(ex);
        //        param.HasException = true;
        //        result = null;
        //    }
        //    return result;
        //}

        //public object Update(object data)
        //{
        //    object result = null;
        //    try
        //    {
        //        if (!IsNotNull(data)) throw new ArgumentNullException("data");
        //        EmrSignFlowUserBusinessObject bo = new EmrSignFlowUserBusinessObject();
        //        if (bo.Update<EMR_SIGN_FLOW_USER>(data, null))
        //        {
        //            result = data;
        //        }
        //        CopyCommonParamInfo(bo);
        //    }
        //    catch (Exception ex)
        //    {
        //        Inventec.Common.Logging.LogSystem.Error(ex);
        //        param.HasException = true;
        //        result = null;
        //    }
        //    return result;
        //}

        public object Lock(object data)
        {
            object result = null;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                EmrSignFlowUserBusinessObject bo = new EmrSignFlowUserBusinessObject();
                if (bo.Lock<EMR_SIGN_FLOW_USER>(data))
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
                EmrSignFlowUserBusinessObject bo = new EmrSignFlowUserBusinessObject();
                if (bo.Unlock<EMR_SIGN_FLOW_USER>(data))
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
                EmrSignFlowUserBusinessObject bo = new EmrSignFlowUserBusinessObject();
                if (bo.Truncate<EMR_SIGN_FLOW_USER>(data, null))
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
