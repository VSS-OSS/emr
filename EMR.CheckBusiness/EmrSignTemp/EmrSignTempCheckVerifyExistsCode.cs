using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.DAO.Base;
using EMR.GetManager.GetSignTempBO;

namespace EMR.CheckBusiness.EmrSignTemp
{
    public class EmrSignTempCheckVerifyExistsCode
    {
        public static bool Verify(CommonParam param, string code, long? id)
        {
            bool result = true;
            try
            {
                if (DAOWorker.EmrSignTempDAO.ExistsCode(code, id))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__MaDaTonTaiTrenHeThong);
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


        public static bool VerifyPlus(CommonParam param, string code, long? id)
        {
            bool result = true;
            try
            {
                EMR_SIGN_TEMP raw = new GetSignTempBusiness().Get<EMR_SIGN_TEMP>(code);
                if (raw != null && raw.ID != id)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSignTemp__MaMauDaTonTai, code, raw.CREATOR);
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
