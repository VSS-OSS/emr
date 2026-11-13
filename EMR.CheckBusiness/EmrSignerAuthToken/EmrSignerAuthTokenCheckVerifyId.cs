using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetBusinessBO;
using EMR.GetManager.GetDocumentBO;
using EMR.UTILITY;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.CheckBusiness.EmrSignerAuthToken
{
    public class EmrSignerAuthTokenCheckVerifyId
    {
        public static bool Verify(CommonParam param, long id)
        {
            bool result = true;
            try
            {
                EMR_SIGNER_AUTH_TOKEN raw = new GetDocumentBusiness().Get<EMR_SIGNER_AUTH_TOKEN>(id);
                if (raw == null)
                {
                    result = false;
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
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

        public static bool Verify(CommonParam param, long id, ref EMR_SIGNER_AUTH_TOKEN raw)
        {
            bool result = true;
            try
            {
                EMR_SIGNER_AUTH_TOKEN data = new GetDocumentBusiness().Get<EMR_SIGNER_AUTH_TOKEN>(id);
                if (data == null || data.IS_DELETE == Constant.IS_TRUE)
                {
                    result = false;
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                }
                raw = data;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        public static bool Verify(CommonParam param, List<long> ids, ref List<EMR_SIGNER_AUTH_TOKEN> listRaw)
        {
            bool result = true;
            try
            {
                List<EMR_SIGNER_AUTH_TOKEN> lstData = new GetDocumentBusiness().Get<List<EMR_SIGNER_AUTH_TOKEN>>(ids);
                if (lstData == null || lstData.Count != ids.Count)
                {
                    result = false;
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    Inventec.Common.Logging.LogSystem.Error("Ds ids khong chinh xac hoac co id trung nhau");
                }
                listRaw = lstData;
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
