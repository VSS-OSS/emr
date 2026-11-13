using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.UTILITY;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;

namespace EMR.CheckBusiness.EmrSign
{
    public class EmrSignCheckVerifyHasVersion
    {
        public static bool Verify(CommonParam param, EMR_SIGN data)
        {
            bool result = true;
            try
            {
                if (!data.VERSION_ID.HasValue)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__NguoiKyChuaThucHienKy);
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
