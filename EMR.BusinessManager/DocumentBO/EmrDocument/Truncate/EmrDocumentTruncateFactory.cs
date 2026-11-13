using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.Truncate
{
    class EmrDocumentTruncateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data, object beforeUpdate)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_DOCUMENT))
                {
                    result = new EmrDocumentTruncateBehaviorEv(param, (EMR_DOCUMENT)data, (EMR_DOCUMENT)beforeUpdate);
                }
                else if (data.GetType() == typeof(List<EMR_DOCUMENT>))
                {
                    result = new EmrDocumentTruncateBehaviorListEv(param, (List<EMR_DOCUMENT>)data, (List<EMR_DOCUMENT>)beforeUpdate);
                }
                else if (data.GetType() == typeof(long))
                {
                    result = new EmrDocumentTruncateBehaviorId(param, (long)data);
                }
                else if (data.GetType() == typeof(List<long>))
                {
                    result = new EmrDocumentTruncateBehaviorListId(param, (List<long>)data);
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
