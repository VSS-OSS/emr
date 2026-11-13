using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.UTILITY;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;

namespace EMR.CheckBusiness.EmrSign
{
    public class EmrSignCheckVerifyIsNoWaiting
    {
        public static bool Verify(CommonParam param, EMR_SIGN data)
        {
            bool result = true;
            try
            {
                if (data != null && data.SIGN_STT_ID.HasValue && data.SIGN_STT_ID.Value == IMSys.DbConfig.EMR_RS.EMR_SIGN_STT.ID__WAITING)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__NguoiKyDangChoKyNgoaiTuyenKhongChoPhepThucHienKy, data.LOGINNAME, data.USERNAME);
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
