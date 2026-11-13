using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.EmrDocumentScanedBO.EmrDocumentScaned.Truncate
{
    class EmrDocumentScanedTruncateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data, object beforeUpdate)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_DOCUMENT_SCANED))
                {
                    result = new EmrDocumentScanedTruncateBehaviorEv(param, (EMR_DOCUMENT_SCANED)data, (EMR_DOCUMENT_SCANED)beforeUpdate);
                }
                else if (data.GetType() == typeof(List<EMR_DOCUMENT_SCANED>))
                {
                    result = new EmrDocumentScanedTruncateBehaviorListEv(param, (List<EMR_DOCUMENT_SCANED>)data, (List<EMR_DOCUMENT_SCANED>)beforeUpdate);
                }
                else if (data.GetType() == typeof(long))
                {
                    result = new EmrDocumentScanedTruncateBehaviorId(param, (long)data);
                }
                else if (data.GetType() == typeof(List<long>))
                {
                    result = new EmrDocumentScanedTruncateBehaviorListId(param, (List<long>)data);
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
