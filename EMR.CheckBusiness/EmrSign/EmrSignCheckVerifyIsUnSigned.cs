using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.UTILITY;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;

namespace EMR.CheckBusiness.EmrSign
{
    public class EmrSignCheckVerifyIsUnSigned
    {
        public static bool Verify(CommonParam param, EMR_SIGN data)
        {
            bool result = true;
            try
            {
                if (data.VERSION_ID.HasValue && (!data.IS_SIGNING.HasValue || data.IS_SIGNING.Value != Constant.IS_TRUE))
                {
                    MessageUtil.SetMessage(param, !String.IsNullOrWhiteSpace(data.PATIENT_CODE)
                        ? LibraryMessage.Message.Enum.EmrSign__VanBanDaDuocBenhNhanKy
                        : LibraryMessage.Message.Enum.EmrSign__NguoiKyDaKyVanBan);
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
