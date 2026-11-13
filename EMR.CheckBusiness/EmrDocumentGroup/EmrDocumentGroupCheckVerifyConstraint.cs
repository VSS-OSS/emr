using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.GetManager.GetDocumentBO.EmrDocument.Ev;

namespace EMR.CheckBusiness.EmrDocumentGroup
{
    public class EmrDocumentGroupCheckVerifyConstraint
    {
        public static bool Verify(CommonParam param, long id)
        {
            bool valid = true;
            try
            {
                string querry = "SELECT * FROM EMR_DOCUMENT WHERE DOCUMENT_GROUP_ID = :param";
                List<EMR_DOCUMENT> exists = new DAO.Sql.SqlDAO().GetSql<EMR_DOCUMENT>(querry, id);
                if (exists != null && exists.Count > 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument__TonTaiDuLieu);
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
                new DAO.Sql.SqlDAO().BuildInClause(inResult, "DOCUMENT_GROUP_ID", "DGID", ids ?? new List<long>(), -1L);
                string querry = "SELECT * FROM EMR_DOCUMENT WHERE " + inResult.Conditions[0];
                List<EMR_DOCUMENT> exists = new DAO.Sql.SqlDAO().GetSql<EMR_DOCUMENT>(querry, inResult.Parameters);
                if (exists != null && exists.Count > 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument__TonTaiDuLieu);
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
