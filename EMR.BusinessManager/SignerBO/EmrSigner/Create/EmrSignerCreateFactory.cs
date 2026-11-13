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

namespace EMR.BusinessManager.SignerBO.EmrSigner.Create
{
    class EmrSignerCreateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_SIGNER))
                {
                    result = new EmrSignerCreateBehaviorEv(param, (EMR_SIGNER)data);
                }
                else if (data.GetType() == typeof(List<EmrSignerSDO>))
                {
                    result = new EmrSignerCreateBehaviorListEv(param, (List<EmrSignerSDO>)data);
                }
                else if (data.GetType() == typeof(EmrSignerSDO))
                {
                    result = new EmrSignerCreateBehaviorSDO(param, (EmrSignerSDO)data);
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
