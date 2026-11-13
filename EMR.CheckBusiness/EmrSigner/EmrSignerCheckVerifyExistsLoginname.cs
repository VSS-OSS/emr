using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.DAO.Base;

namespace EMR.CheckBusiness.EmrSigner
{
    public class EmrSignerCheckVerifyExistsLoginname
    {
        public static bool Verify(CommonParam param, string loginname, long? id)
        {
            bool result = true;
            try
            {
                if (DAOWorker.EmrSignerDAO.ExistsLoginname(loginname, id))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__TaiKhoanDaTonTai);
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
