using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.ConfigBO.EmrConfig.Truncate
{
    class EmrConfigTruncateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data, object beforeUpdate)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_CONFIG))
                {
                    result = new EmrConfigTruncateBehaviorEv(param, (EMR_CONFIG)data, (EMR_CONFIG)beforeUpdate);
                }
                else if (data.GetType() == typeof(List<EMR_CONFIG>))
                {
                    result = new EmrConfigTruncateBehaviorListEv(param, (List<EMR_CONFIG>)data, (List<EMR_CONFIG>)beforeUpdate);
                }
                else if (data.GetType() == typeof(long))
                {
                    result = new EmrConfigTruncateBehaviorId(param, (long)data);
                }
                else if (data.GetType() == typeof(List<long>))
                {
                    result = new EmrConfigTruncateBehaviorListId(param, (List<long>)data);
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
