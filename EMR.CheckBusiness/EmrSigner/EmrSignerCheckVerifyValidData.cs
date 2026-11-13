using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using EMR.UTILITY;

namespace EMR.CheckBusiness.EmrSigner
{
    public class EmrSignerCheckVerifyValidData
    {
        public static bool Verify(CommonParam param, EMR_SIGNER data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (String.IsNullOrWhiteSpace(data.LOGINNAME)) throw new ArgumentNullException("data.LOGINNAME");
                if (String.IsNullOrWhiteSpace(data.USERNAME)) throw new ArgumentNullException("data.USERNAME");
                if (String.IsNullOrWhiteSpace(data.TITLE)) throw new ArgumentNullException("data.TITLE");
                if (String.IsNullOrWhiteSpace(data.DEPARTMENT_CODE)) throw new ArgumentNullException("data.DEPARTMENT_CODE");
                if (String.IsNullOrWhiteSpace(data.DEPARTMENT_NAME)) throw new ArgumentNullException("data.DEPARTMENT_NAME");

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

        public static bool Verify(CommonParam param, List<EMR_SIGNER> datas)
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

        public static bool Verify(CommonParam param, List<TDO.SignTDO> list, ref List<EMR_SIGNER> emrSigners)
        {
            bool result = true;
            try
            {
                if (list != null && list.Count > 0)
                {
                    if (emrSigners == null)
                    {
                        emrSigners = new List<EMR_SIGNER>();
                    }

                    List<EMR_SIGNER> emrSignerIds = null;
                    result = result && EmrSignerCheckVerifyId.Verify(param, list.Where(o => o.SignerId.HasValue).Select(s => s.SignerId.Value).ToList(), ref emrSignerIds);
                    if (emrSignerIds != null && emrSignerIds.Count > 0)
                    {
                        emrSigners.AddRange(emrSignerIds);
                    }

                    List<EMR_SIGNER> emrSignerLoginnames = null;
                    result = result && EmrSignerCheckVerifyLoginname.Verify(param, list.Where(o => !String.IsNullOrWhiteSpace(o.Loginname)).Select(s => s.Loginname).ToList(), ref emrSignerLoginnames);
                    if (emrSignerLoginnames != null && emrSignerLoginnames.Count > 0)
                    {
                        emrSigners.AddRange(emrSignerLoginnames);
                    }
                }

                result = result && EmrSignerCheckVerifyIsUnlock.Verify(param, emrSigners);
            }
            catch (Exception ex)
            {
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }
    }
}
