using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using EMR.UTILITY;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrDocument.Ev;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;

namespace EMR.CheckBusiness.EmrDocument
{
    public class EmrDocumentCheckVerifyIsNoWaiting
    {
        public static bool Verify(CommonParam param, EMR_DOCUMENT data)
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

        public static bool Verify(CommonParam param, List<EMR_DOCUMENT> datas)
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

        private static bool Check(CommonParam param, EMR_DOCUMENT raw)
        {
            bool result = true;
            if (raw == null)
            {
                result = false;
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
            }
            else
            {
                if (raw.COUNT_RESIGN_WAIT.HasValue && raw.COUNT_RESIGN_WAIT.Value > 0)
                {
                    EmrSignFilterQuery filter = new EmrSignFilterQuery();
                    filter.DOCUMENT_ID = raw.ID;
                    filter.SIGN_STT_ID = IMSys.DbConfig.EMR_RS.EMR_SIGN_STT.ID__WAITING;
                    List<EMR_SIGN> signs = new GetDocumentBusiness().Get<List<EMR_SIGN>>(filter);
                    string signers = "";
                    if (signs != null && signs.Count > 0)
                    {
                        signers = String.Join(", ", signs.Select(s => s.LOGINNAME).ToList());
                    }
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument__TonTaiNguoiKyDangChoKyLai, signers);
                    return false;
                }
            }
            return result;
        }
    }
}
