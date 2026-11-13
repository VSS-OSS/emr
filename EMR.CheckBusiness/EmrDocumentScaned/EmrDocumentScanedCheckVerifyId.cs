using Inventec.Core;
using System;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetEmrDocumentScanedBO;
using EMR.UTILITY;
using System.Collections.Generic;

namespace EMR.CheckBusiness.EmrDocumentScaned
{
    public class EmrDocumentScanedCheckVerifyId
    {
        public static bool Verify(CommonParam param, long id)
        {
            bool result = true;
            try
            {
                EMR_DOCUMENT_SCANED raw = new GetEmrDocumentScanedBusiness().Get<EMR_DOCUMENT_SCANED>(id);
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

        public static bool Verify(CommonParam param, long id, ref EMR_DOCUMENT_SCANED raw)
        {
            bool result = true;
            try
            {
                raw = new GetEmrDocumentScanedBusiness().Get<EMR_DOCUMENT_SCANED>(id);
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

        public static bool Verify(CommonParam param, List<long> ids, ref List<EMR_DOCUMENT_SCANED> listRaw)
        {
            bool result = true;
            try
            {
                List<EMR_DOCUMENT_SCANED> lstData = new GetEmrDocumentScanedBusiness().Get<List<EMR_DOCUMENT_SCANED>>(ids);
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
