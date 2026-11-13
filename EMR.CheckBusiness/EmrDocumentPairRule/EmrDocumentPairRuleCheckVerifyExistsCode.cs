using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.DAO.Base;

namespace EMR.CheckBusiness.EmrDocumentPairRule
{
    public class EmrDocumentPairRuleCheckVerifyExistsCode
    {
        public static bool Verify(CommonParam param, string code, long? id)
        {
            bool result = true;
            try
            {
                if (DAOWorker.EmrDocumentPairRuleDAO.ExistsCode(code, id))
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
    }
}
