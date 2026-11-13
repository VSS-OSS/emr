using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.SignerBO.EmrSigner.Truncate
{
    class EmrSignerTruncateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data, object beforeUpdate)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_SIGNER))
                {
                    result = new EmrSignerTruncateBehaviorEv(param, (EMR_SIGNER)data, (EMR_SIGNER)beforeUpdate);
                }
                else if (data.GetType() == typeof(List<EMR_SIGNER>))
                {
                    result = new EmrSignerTruncateBehaviorListEv(param, (List<EMR_SIGNER>)data, (List<EMR_SIGNER>)beforeUpdate);
                }
                else if (data.GetType() == typeof(long))
                {
                    result = new EmrSignerTruncateBehaviorId(param, (long)data);
                }
                else if (data.GetType() == typeof(List<long>))
                {
                    result = new EmrSignerTruncateBehaviorListId(param, (List<long>)data);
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
