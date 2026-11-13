using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.Delete
{
    class EmrDocumentDeleteFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_DOCUMENT))
                {
                    result = new EmrDocumentDeleteBehaviorEv(param, (EMR_DOCUMENT)data);
                }
                else if (data.GetType() == typeof(List<EMR_DOCUMENT>))
                {
                    result = new EmrDocumentDeleteBehaviorListEv(param, (List<EMR_DOCUMENT>)data);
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
