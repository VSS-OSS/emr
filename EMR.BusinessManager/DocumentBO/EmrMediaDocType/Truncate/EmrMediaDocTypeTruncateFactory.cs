using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.DocumentBO.EmrMediaDocType.Truncate
{
    class EmrMediaDocTypeTruncateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data, object beforeUpdate)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_MEDIA_DOC_TYPE))
                {
                    result = new EmrMediaDocTypeTruncateBehaviorEv(param, (EMR_MEDIA_DOC_TYPE)data, (EMR_MEDIA_DOC_TYPE)beforeUpdate);
                }
                else if (data.GetType() == typeof(List<EMR_MEDIA_DOC_TYPE>))
                {
                    result = new EmrMediaDocTypeTruncateBehaviorListEv(param, (List<EMR_MEDIA_DOC_TYPE>)data, (List<EMR_MEDIA_DOC_TYPE>)beforeUpdate);
                }
                else if (data.GetType() == typeof(long))
                {
                    result = new EmrMediaDocTypeTruncateBehaviorId(param, (long)data);
                }
                else if (data.GetType() == typeof(List<long>))
                {
                    result = new EmrMediaDocTypeTruncateBehaviorListId(param, (List<long>)data);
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
