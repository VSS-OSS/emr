using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using EMR.GetManager.GetDocumentBO;
using EMR.UTILITY;
using System.Collections.Generic;
using EMR.TDO;

namespace EMR.CheckBusiness.EmrDocument
{
    public class EmrDocumentCheckVerifyOutSideTreatment
    {
        public static bool Verify(CommonParam param, bool IsOutsideTreatment,List<SignTDO> Signs)
        {
            bool result = true;
            try
            {
                if (IsOutsideTreatment && Signs != null && Signs.Count > 0 && Signs.Exists(o => !string.IsNullOrWhiteSpace(o.PatientCode)))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument__BenhNhanKhongDuocKyVanBanNay);
                    result = false;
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

        public static bool VerifyPatientSign(CommonParam param, EMR_DOCUMENT data)
        {
            bool result = true;
            try
            {
                if (data.IS_OUTSIDE_TREATMENT.HasValue && data.IS_OUTSIDE_TREATMENT.Value == Constant.IS_TRUE)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument__BenhNhanKhongDuocKyVanBanNay);
                    result = false;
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
