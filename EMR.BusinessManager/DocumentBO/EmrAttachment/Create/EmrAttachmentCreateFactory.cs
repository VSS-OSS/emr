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

namespace EMR.BusinessManager.DocumentBO.EmrAttachment.Create
{
    class EmrAttachmentCreateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_ATTACHMENT))
                {
                    result = new EmrAttachmentCreateBehaviorEv(param, (EMR_ATTACHMENT)data);
                }
                if (data.GetType() == typeof(EmrAttachmentSDO))
                {
                    result = new EmrAttachmentCreateBehaviorSDO(param, (EmrAttachmentSDO)data);
                }
                else if (data.GetType() == typeof(List<EMR_ATTACHMENT>))
                {
                    result = new EmrAttachmentCreateBehaviorListEv(param, (List<EMR_ATTACHMENT>)data);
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
