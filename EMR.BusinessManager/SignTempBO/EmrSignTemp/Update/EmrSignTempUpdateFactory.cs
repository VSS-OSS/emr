using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.TDO;
using EMR.SDO;

namespace EMR.BusinessManager.SignTempBO.EmrSignTemp.Update
{
    class EmrSignTempUpdateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data,object beforeData)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_SIGN_TEMP))
                {
                    result = new EmrSignTempUpdateBehaviorEv(param, (EMR_SIGN_TEMP)data, (EMR_SIGN_TEMP)beforeData);
                }
                else if (data.GetType() == typeof(List<EMR_SIGN_TEMP>))
                {
                    result = new EmrSignTempUpdateBehaviorListEv(param, (List<EMR_SIGN_TEMP>)data, (List<EMR_SIGN_TEMP>)beforeData);
                }
                else if (data.GetType() == typeof(EmrSignTempSDO))
                {
                    result = new EmrSignTempUpdateBehaviorSDO(param, (EmrSignTempSDO)data);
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
