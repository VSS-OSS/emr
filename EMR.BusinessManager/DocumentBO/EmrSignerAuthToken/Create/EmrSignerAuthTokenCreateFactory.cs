using EMR.BusinessManager.DocumentBO.EmrSign.Create;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO.EmrSignerAuthToken.Create
{
    class EmrSignerAuthTokenCreateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_SIGNER_AUTH_TOKEN))
                {
                    result = new EmrSignerAuthTokenCreateBehaviorEv(param, (EMR_SIGNER_AUTH_TOKEN)data);
                }
                else if (data.GetType() == typeof(List<EMR_SIGNER_AUTH_TOKEN>))
                {
                    result = new EmrSignerAuthTokenCreateBehaviorListEv(param, (List<EMR_SIGNER_AUTH_TOKEN>)data);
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
