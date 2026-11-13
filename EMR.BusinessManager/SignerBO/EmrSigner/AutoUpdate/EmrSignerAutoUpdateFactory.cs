using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using Inventec.Common.Logging;
using Inventec.Core;
using System;

namespace EMR.BusinessManager.SignerBO.EmrSigner.AutoUpdate
{
    class EmrSignerAutoUpdateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_SIGNER))
                {
                    result = new EmrSignerAutoUpdateSignImageBehavior(param, (EMR_SIGNER)data);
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
