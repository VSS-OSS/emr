using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.GetManager.GetDocumentBO.EmrDocument.Ev;

namespace EMR.CheckBusiness.EmrMediaDocType
{
    public class EmrMediaDocTypeCheckVerifyConstraint
    {
        public static bool Verify(CommonParam param, long id)
        {
            bool valid = true;
            try
            {
                string querry = "SELECT * FROM EMR_MEDIA_DOC_TYPE WHERE ID = :param";
                List<EMR_MEDIA_DOC_TYPE> exists = new DAO.Sql.SqlDAO().GetSql<EMR_MEDIA_DOC_TYPE>(querry, id);
                if (exists != null && exists.Count > 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrMediaDocType__TonTaiDuLieu);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        public static bool Verify(CommonParam param, List<long> ids)
        {
            bool valid = true;
            try
            {
                var inResult = new DAO.Sql.SqlBuildResult();
                new DAO.Sql.SqlDAO().BuildInClause(inResult, "ID", "ID_IN", ids ?? new List<long>(), -1L);
                string querry = "SELECT * FROM EMR_MEDIA_DOC_TYPE WHERE " + inResult.Conditions[0];
                List<EMR_MEDIA_DOC_TYPE> exists = new DAO.Sql.SqlDAO().GetSql<EMR_MEDIA_DOC_TYPE>(querry, inResult.Parameters);
                if (exists != null && exists.Count > 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrMediaDocType__TonTaiDuLieu);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
    }
}
