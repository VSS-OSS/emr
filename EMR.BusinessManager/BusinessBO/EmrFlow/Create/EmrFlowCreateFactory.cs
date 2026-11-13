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

namespace EMR.BusinessManager.BusinessBO.EmrFlow.Create
{
    class EmrFlowCreateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_FLOW))
                {
                    result = new EmrFlowCreateBehaviorEv(param, (EMR_FLOW)data);
                }
                else if (data.GetType() == typeof(List<EMR_FLOW>))
                {
                    result = new EmrFlowCreateBehaviorListEv(param, (List<EMR_FLOW>)data);
                }
                else if (data.GetType() == typeof(EmrFlowTempSDO))
                {
                    result = new EmrFlowCreateBehaviorSDO(param, (EmrFlowTempSDO)data);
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
