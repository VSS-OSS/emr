using EMR.DAO.Base;
using EMR.UTILITY;
using Inventec.Core;
using System;

namespace EMR.CheckBusiness.EmrRelation
{
    public class EmrRelationCheckVerifyExistsCode
    {
        public static bool Verify(CommonParam param, string code, long? id)
        {
            bool result = true;
            try
            {
                if (DAOWorker.EmrRelationDAO.ExistsCode(code, id))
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
