using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.SignTempBO.EmrSignOrder.Truncate
{
    class EmrSignOrderTruncateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data, object beforeUpdate)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_SIGN_ORDER))
                {
                    result = new EmrSignOrderTruncateBehaviorEv(param, (EMR_SIGN_ORDER)data, (EMR_SIGN_ORDER)beforeUpdate);
                }
                else if (data.GetType() == typeof(List<EMR_SIGN_ORDER>))
                {
                    result = new EmrSignOrderTruncateBehaviorListEv(param, (List<EMR_SIGN_ORDER>)data, (List<EMR_SIGN_ORDER>)beforeUpdate);
                }
                else if (data.GetType() == typeof(long))
                {
                    result = new EmrSignOrderTruncateBehaviorId(param, (long)data);
                }
                else if (data.GetType() == typeof(List<long>))
                {
                    result = new EmrSignOrderTruncateBehaviorListId(param, (List<long>)data);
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
