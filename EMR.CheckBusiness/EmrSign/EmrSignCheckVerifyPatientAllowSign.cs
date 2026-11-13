using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.CheckBusiness.EmrSign
{
    public class EmrSignCheckVerifyPatientAllowSign
    {
        public static bool Verify(CommonParam param, EMR_TREATMENT emrTreatment, EMR_DOCUMENT emrDocument)
        {
            bool result = false;
            try
            {
                //Văn bản (không có người ký tiếp theo và bệnh nhân chưa ký) hoặc người ký tiếp theo là bệnh nhân
                bool signersCheck = ("," + emrDocument.SIGNERS + ",").Contains(("," + "#@!@#" + emrTreatment.PATIENT_CODE + ","));
                string nextSigner = "#@!@#" + emrTreatment.PATIENT_CODE;
                if ((string.IsNullOrWhiteSpace(emrDocument.NEXT_SIGNER) && !signersCheck) || emrDocument.NEXT_SIGNER == nextSigner)
                {
                    result = true;
                }
                else
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign_VanBanDaCoNguoiKyTiepTheoVaBenhNhanDaKy);
                    return false;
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
    }
}
