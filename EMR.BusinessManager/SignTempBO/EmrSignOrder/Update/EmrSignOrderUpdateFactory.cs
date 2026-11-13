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

namespace EMR.BusinessManager.SignTempBO.EmrSignOrder.Update
{
    class EmrSignOrderUpdateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data, object beforeData)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_SIGN_ORDER))
                {
                    result = new EmrSignOrderUpdateBehaviorEv(param, (EMR_SIGN_ORDER)data, (EMR_SIGN_ORDER)beforeData);
                }
                else if (data.GetType() == typeof(List<EMR_SIGN_ORDER>))
                {
                    result = new EmrSignOrderUpdateBehaviorListEv(param, (List<EMR_SIGN_ORDER>)data, (List<EMR_SIGN_ORDER>)beforeData);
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
