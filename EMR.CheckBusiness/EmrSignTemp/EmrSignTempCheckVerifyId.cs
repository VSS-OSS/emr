using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using EMR.GetManager.GetSignTempBO;
using EMR.UTILITY;
using System.Collections.Generic;

namespace EMR.CheckBusiness.EmrSignTemp
{
    public class EmrSignTempCheckVerifyId
    {
        public static bool Verify(CommonParam param, long id)
        {
            bool result = true;
            try
            {
                EMR_SIGN_TEMP raw = new GetSignTempBusiness().Get<EMR_SIGN_TEMP>(id);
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

        public static bool Verify(CommonParam param, long id, ref EMR_SIGN_TEMP raw)
        {
            bool result = true;
            try
            {
                EMR_SIGN_TEMP data = new GetSignTempBusiness().Get<EMR_SIGN_TEMP>(id);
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

        public static bool Verify(CommonParam param, List<long> ids, ref List<EMR_SIGN_TEMP> listRaw)
        {
            bool result = true;
            try
            {
                List<EMR_SIGN_TEMP> lstData = new GetSignTempBusiness().Get<List<EMR_SIGN_TEMP>>(ids);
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
