using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.DocumentBO.EmrDocumentContent.Update
{
    class EmrDocumentContentUpdateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data, object beforeData)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_DOCUMENT_CONTENT))
                {
                    result = new EmrDocumentContentUpdateBehaviorEv(param, (EMR_DOCUMENT_CONTENT)data, (EMR_DOCUMENT_CONTENT)beforeData);
                }
                else if (data.GetType() == typeof(List<EMR_DOCUMENT_CONTENT>))
                {
                    result = new EmrDocumentContentUpdateBehaviorListEv(param, (List<EMR_DOCUMENT_CONTENT>)data, (List<EMR_DOCUMENT_CONTENT>)beforeData);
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
