using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using Inventec.Core;
using SDA.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.CheckBusiness.License
{
    public class LicenseCheck
    {
        public static bool Verify(CommonParam param, string mediOrgCode, string appCode)
        {
            bool result = true;
            try
            {
                //if (data == null) throw new ArgumentNullException("data is null");

                if (LicenseProcessor.LICENSE_LIST == null || LicenseProcessor.LICENSE_LIST.Count == 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__ChuaNhapMaKichHoatHoacMaHetHan);
                    Inventec.Common.Logging.LogSystem.Error("LICENSE_LIST is null");
                    return false;
                }

                if (String.IsNullOrWhiteSpace(mediOrgCode)) return result;

                long dateNow = Inventec.Common.TypeConvert.Parse.ToInt64(DateTime.Now.ToString("yyyyMMdd"));
                if (dateNow == 0)
                {
                    dateNow = 99999999;
                }

                List<SdaLicenseSDO> licenses = null;
                if (LicenseProcessor.LICENSE_LIST != null)
                {
                    licenses = LicenseProcessor.LICENSE_LIST.Where(o => o.AppCode == appCode && ((o.ClientCode == mediOrgCode) || String.IsNullOrWhiteSpace(mediOrgCode)) && o.ExpiredDate >= dateNow).ToList();
                }

                if (licenses == null || licenses.Count == 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__ChuaNhapMaKichHoatHoacMaHetHan);
                    Inventec.Common.Logging.LogSystem.Error("licenses is null");
                    result = false;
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
