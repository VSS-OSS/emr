using Inventec.Core;
using System;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetEmrSignFlowUserBO;
using EMR.UTILITY;
using System.Collections.Generic;

namespace EMR.CheckBusiness.EmrSignFlowUser
{
    public class EmrSignFlowUserCheckVerifyId
    {
        public static bool Verify(CommonParam param, long id)
        {
            bool result = true;
            try
            {
                EMR_SIGN_FLOW_USER raw = new GetEmrSignFlowUserBusiness().Get<EMR_SIGN_FLOW_USER>(id);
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

        public static bool Verify(CommonParam param, long id, ref EMR_SIGN_FLOW_USER raw)
        {
            bool result = true;
            try
            {
                raw = new GetEmrSignFlowUserBusiness().Get<EMR_SIGN_FLOW_USER>(id);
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

        public static bool Verify(CommonParam param, List<long> ids, ref List<EMR_SIGN_FLOW_USER> listRaw)
        {
            bool result = true;
            try
            {
                List<EMR_SIGN_FLOW_USER> lstData = new GetEmrSignFlowUserBusiness().Get<List<EMR_SIGN_FLOW_USER>>(ids);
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
