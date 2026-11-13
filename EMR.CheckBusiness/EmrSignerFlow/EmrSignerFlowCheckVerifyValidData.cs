using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.UTILITY;
using EMR.TDO;

namespace EMR.CheckBusiness.EmrSignerFlow
{
    public class EmrSignerFlowCheckVerifyValidData
    {
        public static bool Verify(CommonParam param, EMR_SIGNER_FLOW data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (data.FLOW_ID <= 0) throw new ArgumentNullException("data.FLOW_ID");
                if (data.SIGNER_ID <= 0) throw new ArgumentNullException("data.SIGNER_ID");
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

        public static bool Verify(CommonParam param, List<EMR_SIGNER_FLOW> datas)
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
