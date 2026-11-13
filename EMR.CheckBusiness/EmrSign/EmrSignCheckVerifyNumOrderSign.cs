using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using EMR.UTILITY;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.CheckBusiness.EmrSign
{
    public class EmrSignCheckVerifyNumOrderSign
    {
        public static bool Verify(CommonParam param, EMR_DOCUMENT document, EMR_SIGN sign, List<EMR_SIGN> listSign)
        {
            bool valid = true;
            try
            {
                if (document.IS_SIGN_PARALLEL == Constant.IS_TRUE)
                {
                    return true;
                }
                List<EMR_SIGN> signs = listSign != null ? listSign.Where(o => o.NUM_ORDER < sign.NUM_ORDER).ToList() : null;
                if (signs != null && signs.Exists(e => !e.VERSION_ID.HasValue || (e.IS_SIGNING.HasValue && e.IS_SIGNING.Value == Constant.IS_TRUE)))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__ChuaDenLuotKy);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        public static bool Verify(CommonParam param, EMR_DOCUMENT document, EMR_SIGN sign)
        {
            bool valid = true;
            try
            {
                if (document.IS_SIGN_PARALLEL == Constant.IS_TRUE)
                {
                    return true;
                }
                EmrSignFilterQuery filter = new EmrSignFilterQuery();
                filter.DOCUMENT_ID = sign.DOCUMENT_ID;
                List<EMR_SIGN> listSign = new GetManager.GetDocumentBO.GetDocumentBusiness().Get<List<EMR_SIGN>>(filter);
                if (listSign == null || listSign.Count <= 0)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    throw new Exception("Van ban chua duoc thiet lap thu tu ky");
                }

                if (listSign.Exists(e => e.REJECT_TIME.HasValue))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument__VanBanDaBiTuChoiKy);
                    return false;
                }

                List<EMR_SIGN> signs = listSign != null ? listSign.Where(o => o.NUM_ORDER < sign.NUM_ORDER).ToList() : null;
                if (signs != null && signs.Exists(e => !e.VERSION_ID.HasValue || (e.IS_SIGNING.HasValue && e.IS_SIGNING.Value == Constant.IS_TRUE)))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__ChuaDenLuotKy);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }
    }
}
