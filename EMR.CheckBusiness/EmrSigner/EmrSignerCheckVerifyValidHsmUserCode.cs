using EMR.EFMODEL.DataModels;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.CheckBusiness.EmrSigner
{
    public class EmrSignerCheckVerifyValidHsmUserCode
    {
        public static bool Verify(CommonParam param, EMR_SIGNER data)
        {
            bool result = true;
            try
            {
                if (EMR.ConfigManager.EmrSignCFG.HSM_INTEGRATE_OPTION == ConfigManager.EmrSignCFG.HSMIntegrateOption.HSM_ESIGNCLOUD)
                {
                    if (data == null) throw new ArgumentNullException("data");
                    if (String.IsNullOrWhiteSpace(data.HSM_USER_CODE)) throw new ArgumentNullException("data.HSM_USER_CODE");
                    if (data.HSM_USER_CODE.Length != 8 && !data.HSM_USER_CODE.All(char.IsDigit))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSigner__MaNguoiKyKhongDungDinhDang);
                        result = false;
                    }
                    if (result)
                    {
                        string afterCryptPcode = BVTimHN.ConvertUtil.cryptPcode(data.HSM_USER_CODE);
                        if (!String.IsNullOrEmpty(afterCryptPcode))
                            data.HSM_USER_CODE = afterCryptPcode;
                        else
                            result = false;
                    }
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

        public static bool Verify(CommonParam param, EmrSignerSDO data)
        {
            bool result = true;
            try
            {
                if (EMR.ConfigManager.EmrSignCFG.HSM_INTEGRATE_OPTION == ConfigManager.EmrSignCFG.HSMIntegrateOption.HSM_ESIGNCLOUD)
                {
                    if (data == null) throw new ArgumentNullException("data");
                    if (data.EmrSigner == null) throw new ArgumentNullException("data.EmrSigner");
                    if (String.IsNullOrWhiteSpace(data.EmrSigner.HSM_USER_CODE)) throw new ArgumentNullException("data.EmrSigner.HSM_USER_CODE");
                    if (data.EmrSigner.HSM_USER_CODE.Length != 8 && !data.EmrSigner.HSM_USER_CODE.All(char.IsDigit))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSigner__MaNguoiKyKhongDungDinhDang);
                        result = false;
                    }
                    if (result)
                    {
                        string afterCryptPcode = BVTimHN.ConvertUtil.cryptPcode(data.EmrSigner.HSM_USER_CODE);
                        if (!String.IsNullOrEmpty(afterCryptPcode))
                            data.EmrSigner.HSM_USER_CODE = afterCryptPcode;
                        else
                            result = false;
                    }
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
