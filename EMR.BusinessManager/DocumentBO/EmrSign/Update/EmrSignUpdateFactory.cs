using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.SDO;

namespace EMR.BusinessManager.DocumentBO.EmrSign.Update
{
    class EmrSignUpdateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data, object beforeData)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_SIGN))
                {
                    result = new EmrSignUpdateBehaviorEv(param, (EMR_SIGN)data, (EMR_SIGN)beforeData);
                }
                else if (data.GetType() == typeof(List<EMR_SIGN>))
                {
                    result = new EmrSignUpdateBehaviorListEv(param, (List<EMR_SIGN>)data, (List<EMR_SIGN>)beforeData);
                }
                else if (data.GetType() == typeof(EmrSignUpdateSDO))
                {
                    result = new EmrSignUpdateBehaviorSDO(param, (EmrSignUpdateSDO)data);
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
