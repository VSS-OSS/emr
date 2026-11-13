using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.UTILITY;
using EMR.GetManager.GetRecordBO;
using EMR.GetManager.GetRecordBO.EmrRecordType.Ev;

namespace EMR.CheckBusiness.EmrRecordType
{
    public class EmrRecordTypeCheckVerifyIsCreator
    {
        public static bool Verify(CommonParam param, EMR_RECORD_TYPE data)
        {
            bool result = true;
            try
            {
                result = Check(param, data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        public static bool Verify(CommonParam param, List<EMR_RECORD_TYPE> datas)
        {
            bool result = true;
            try
            {
                if (datas != null && datas.Count > 0)
                {
                    foreach (var data in datas)
                    {
                        result = result && Check(param, data);
                    }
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

        private static bool Check(CommonParam param, EMR_RECORD_TYPE raw)
        {
            bool result = true;
            if (raw == null)
            {
                result = false;
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
            }
            else
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                if (raw.CREATOR!=loginname)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__DuLieuDoNguoiKhacTao);
                    return false;
                }
            }
            return result;
        }
    }
}
