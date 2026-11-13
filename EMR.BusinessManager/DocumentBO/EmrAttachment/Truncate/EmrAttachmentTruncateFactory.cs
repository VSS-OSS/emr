using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.DocumentBO.EmrAttachment.Truncate
{
    class EmrAttachmentTruncateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data, object beforeUpdate)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_ATTACHMENT))
                {
                    result = new EmrAttachmentTruncateBehaviorEv(param, (EMR_ATTACHMENT)data, (EMR_ATTACHMENT)beforeUpdate);
                }
                else if (data.GetType() == typeof(List<EMR_ATTACHMENT>))
                {
                    result = new EmrAttachmentTruncateBehaviorListEv(param, (List<EMR_ATTACHMENT>)data, (List<EMR_ATTACHMENT>)beforeUpdate);
                }
                else if (data.GetType() == typeof(long))
                {
                    result = new EmrAttachmentTruncateBehaviorId(param, (long)data);
                }
                else if (data.GetType() == typeof(List<long>))
                {
                    result = new EmrAttachmentTruncateBehaviorListId(param, (List<long>)data);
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
