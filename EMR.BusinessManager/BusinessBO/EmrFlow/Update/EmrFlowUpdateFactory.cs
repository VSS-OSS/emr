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

namespace EMR.BusinessManager.BusinessBO.EmrFlow.Update
{
    class EmrFlowUpdateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data,object beforeData)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_FLOW))
                {
                    result = new EmrFlowUpdateBehaviorEv(param, (EMR_FLOW)data, (EMR_FLOW)beforeData);
                }
                else if (data.GetType() == typeof(List<EMR_FLOW>))
                {
                    result = new EmrFlowUpdateBehaviorListEv(param, (List<EMR_FLOW>)data, (List<EMR_FLOW>)beforeData);
                }
                else if (data.GetType() == typeof(EmrFlowTempSDO))
                {
                    result = new EmrFlowUpdateBehaviorSDO(param, (EmrFlowTempSDO)data);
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
