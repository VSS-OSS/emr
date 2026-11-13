using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.UTILITY;

namespace EMR.CheckBusiness.EmrViewer
{
    public class EmrViewerCheckVerifyValidData
    {
        public static bool Verify(CommonParam param, EMR_VIEWER data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (data.TREATMENT_ID <= 0) throw new ArgumentNullException("data.TREATMENT_ID");
                if (data.REQUEST_FINISH_TIME <= 0) throw new ArgumentNullException("data.REQUEST_FINISH_TIME");
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                result = false;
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
                if (datas == null) throw new ArgumentNullException("datas");
                foreach (var data in datas)
                {
                    result = result && Verify(param, data);
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                result = false;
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
