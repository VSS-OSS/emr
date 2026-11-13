using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.UTILITY;
using EMR.TDO;
using EMR.SDO;
using System.Linq;
using Inventec.Core;
using EMR.GetManager.GetSignerBO;

namespace EMR.CheckBusiness.EmrBusiness
{
    public class EmrBusinessCheckVerifyValidData
    {
        public static bool Verify(CommonParam param, EMR_BUSINESS data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (String.IsNullOrWhiteSpace(data.BUSINESS_NAME)) throw new ArgumentNullException("data.BUSINESS_NAME");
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

        public static bool Verify(CommonParam param, List<EMR_BUSINESS> datas)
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

        public static bool Verify(CommonParam param, EmrBusinessCreateSDO data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (String.IsNullOrWhiteSpace(data.BusinessName)) throw new ArgumentNullException("data.BusinessName");
                if (data.EmrFlows == null || data.EmrFlows.Count <= 0) throw new ArgumentNullException("data.EmrFlows");

                if (data.EmrFlows.Any(a => a.NumOrder <= 0))
                {
                    throw new ArgumentNullException("EmrFlows.NumOrder");
                }

                if (data.EmrFlows.Any(a => (string.IsNullOrWhiteSpace(a.FlowCode) || string.IsNullOrWhiteSpace(a.FlowName))))
                {
                    throw new ArgumentNullException("EmrFlows.FlowCode hoac EmrFlows.FlowName null");
                }

                if (data.EmrFlows.Any(a => a.SignerIds == null || a.SignerIds.Count() <= 0))
                {
                    throw new ArgumentNullException("EmrFlows.SignerIds null");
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
