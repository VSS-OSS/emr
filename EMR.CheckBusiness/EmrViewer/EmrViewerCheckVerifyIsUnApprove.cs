using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.GetManager.GetTreatmentBO;
using EMR.GetManager.GetTreatmentBO.EmrViewer.Ev;
using EMR.UTILITY;

namespace EMR.CheckBusiness.EmrViewer
{
    public class EmrViewerCheckVerifyIsUnApprove
    {
        
        public static bool Verify(CommonParam param, EMR_VIEWER data)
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

        public static bool Verify(CommonParam param, List<EMR_VIEWER> datas)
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

        private static bool Check(CommonParam param, EMR_VIEWER raw)
        {
            bool result = true;
            if (raw == null)
            {
                result = false;
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
            }
            else if (raw.APPROVAL_TIME.HasValue)
            {
                result = false;
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrViewer__YeuCauXemDaDuocDuyet);
            }
            return result;
        }
    }
}
