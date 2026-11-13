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
    public class EmrDocumentCheckVerifyIsNotDelete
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
                if (raw.IS_DELETE == Constant.IS_TRUE)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument__VanBanDaBiXoa);
                    return false;
                }
            }
            return result;
        }
    }
}
