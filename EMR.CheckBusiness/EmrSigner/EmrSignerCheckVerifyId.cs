using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using EMR.GetManager.GetSignerBO;
using EMR.UTILITY;
using System.Collections.Generic;

namespace EMR.CheckBusiness.EmrSigner
{
    public class EmrSignerCheckVerifyId
    {
        public static bool Verify(CommonParam param, long id)
        {
            bool result = true;
            try
            {
                EMR_SIGNER raw = new GetSignerBusiness().Get<EMR_SIGNER>(id);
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

        public static bool Verify(CommonParam param, long id, ref EMR_SIGNER raw)
        {
            bool result = true;
            try
            {
                raw = new GetSignerBusiness().Get<EMR_SIGNER>(id);
                if (raw == null)
                {
                    result = false;
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__DuLieuKhongHopLe);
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

        public static bool Verify(CommonParam param, List<long> ids, ref List<EMR_SIGNER> listRaw)
        {
            bool result = true;
            try
            {
                if (ids != null && ids.Count > 0)
                {
                    List<EMR_SIGNER> lstData = new GetSignerBusiness().Get<List<EMR_SIGNER>>(ids);
                    if (lstData == null || lstData.Count != ids.Count)
                    {
                        result = false;
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                        Inventec.Common.Logging.LogSystem.Error("Ds ids khong chinh xac hoac co id trung nhau");
                    }
                    listRaw = lstData;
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
    }
}
