using EMR.BusinessManager.DocumentBO.EmrAttachment.Update;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO.EmrSignerAuthToken.Update
{
    class EmrSignerAuthTokenUpdateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data, object beforeData)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_SIGNER_AUTH_TOKEN))
                {
                    result = new EmrSignerAuthTokenUpdateBehaviorEv(param, (EMR_SIGNER_AUTH_TOKEN)data, (EMR_SIGNER_AUTH_TOKEN)beforeData);
                }
                else if (data.GetType() == typeof(List<EMR_SIGNER_AUTH_TOKEN>))
                {
                    result = new EmrSignerAuthTokenUpdateBehaviorListEv(param, (List<EMR_SIGNER_AUTH_TOKEN>)data, (List<EMR_SIGNER_AUTH_TOKEN>)beforeData);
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
