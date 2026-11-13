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
using EMR.BusinessManager.BusinessBO.EmrBusiness.CreateBySDO;
using EMR.SDO;

namespace EMR.BusinessManager.BusinessBO.EmrBusiness.Create
{
    class EmrBusinessCreateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_BUSINESS))
                {
                    result = new EmrBusinessCreateBehaviorEv(param, (EMR_BUSINESS)data);
                }
                else if (data.GetType() == typeof(List<EMR_BUSINESS>))
                {
                    result = new EmrBusinessCreateBehaviorListEv(param, (List<EMR_BUSINESS>)data);
                }
                else if (data.GetType() == typeof(EmrBusinessCreateSDO))
                {
                    result = new EmrBusinessCreateBySdoBehaviorSDO(param, (EmrBusinessCreateSDO)data);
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
