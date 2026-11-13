using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.EmrSignFlowUserBO.EmrSignFlowUser.Truncate
{
    class EmrSignFlowUserTruncateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data, object beforeUpdate)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_SIGN_FLOW_USER))
                {
                    result = new EmrSignFlowUserTruncateBehaviorEv(param, (EMR_SIGN_FLOW_USER)data, (EMR_SIGN_FLOW_USER)beforeUpdate);
                }
                else if (data.GetType() == typeof(List<EMR_SIGN_FLOW_USER>))
                {
                    result = new EmrSignFlowUserTruncateBehaviorListEv(param, (List<EMR_SIGN_FLOW_USER>)data, (List<EMR_SIGN_FLOW_USER>)beforeUpdate);
                }
                else if (data.GetType() == typeof(long))
                {
                    result = new EmrSignFlowUserTruncateBehaviorId(param, (long)data);
                }
                else if (data.GetType() == typeof(List<long>))
                {
                    result = new EmrSignFlowUserTruncateBehaviorListId(param, (List<long>)data);
                }
                if (result == null) throw new NullReferenceException();
            }
            catch (NullReferenceException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__FactoryKhoiTaoDoiTuongThatBai);
                LogSystem.Error("Factory khong khoi tao duoc doi tuong." + data.GetType().ToString() + LogUtil.TraceData("data", data), ex);
                result = null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }
    }
}
