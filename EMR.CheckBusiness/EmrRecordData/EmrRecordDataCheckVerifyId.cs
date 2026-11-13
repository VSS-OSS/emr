using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using EMR.GetManager.GetRecordBO;
using EMR.UTILITY;
using System.Collections.Generic;

namespace EMR.CheckBusiness.EmrRecordData
{
    public class EmrRecordDataCheckVerifyId
    {
        public static bool Verify(CommonParam param, long id)
        {
            bool result = true;
            try
            {
                EMR_RECORD_DATA raw = new GetRecordBusiness().Get<EMR_RECORD_DATA>(id);
                if (raw == null)
                {
                    result = false;
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        public static bool Verify(CommonParam param, long id, ref EMR_RECORD_DATA raw)
        {
            bool result = true;
            try
            {
                EMR_RECORD_DATA data = new GetRecordBusiness().Get<EMR_RECORD_DATA>(id);
                if (data == null || data.IS_DELETE == Constant.IS_TRUE)
                {
                    result = false;
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                }
                raw = data;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        public static bool Verify(CommonParam param, List<long> ids, ref List<EMR_RECORD_DATA> listRaw)
        {
            bool result = true;
            try
            {
                List<EMR_RECORD_DATA> lstData = new GetRecordBusiness().Get<List<EMR_RECORD_DATA>>(ids);
                if (lstData == null || lstData.Count != ids.Count)
                {
                    result = false;
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    Inventec.Common.Logging.LogSystem.Error("Ds ids khong chinh xac hoac co id trung nhau");
                }
                listRaw = lstData;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }
    }
}
