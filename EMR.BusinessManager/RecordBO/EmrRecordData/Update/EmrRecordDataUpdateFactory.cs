using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.RecordBO.EmrRecordData.Update
{
    class EmrRecordDataUpdateFactory
    {
        internal static IExecute MakeIExecute(CommonParam param, object data,object beforeData)
        {
            IExecute result = null;
            try
            {
                if (data.GetType() == typeof(EMR_RECORD_DATA))
                {
                    result = new EmrRecordDataUpdateBehaviorEv(param, (EMR_RECORD_DATA)data, (EMR_RECORD_DATA)beforeData);
                }
                else if (data.GetType() == typeof(List<EMR_RECORD_DATA>))
                {
                    result = new EmrRecordDataUpdateBehaviorListEv(param, (List<EMR_RECORD_DATA>)data, (List<EMR_RECORD_DATA>)beforeData);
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
