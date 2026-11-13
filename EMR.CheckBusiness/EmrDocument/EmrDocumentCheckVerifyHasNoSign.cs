using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.UTILITY;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrDocument.Ev;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;

namespace EMR.CheckBusiness.EmrDocument
{
    public class EmrDocumentCheckVerifyHasNoSign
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
                EmrSignFilterQuery filter = new EmrSignFilterQuery();
                filter.DOCUMENT_ID = raw.ID;
                filter.HAS_SIGN_TIME = true;
                List<EMR_SIGN> signs = new GetDocumentBusiness().Get<List<EMR_SIGN>>(filter);
                if (signs != null && signs.Count > 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument__VanBanDaCoNguoiKy);
                    return false;
                }
            }
            return result;
        }
    }
}
