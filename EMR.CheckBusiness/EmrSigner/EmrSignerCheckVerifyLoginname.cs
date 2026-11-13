using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetSignerBO;
using EMR.GetManager.GetSignerBO.EmrSigner.Ev;
using EMR.UTILITY;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.CheckBusiness.EmrSigner
{
    public class EmrSignerCheckVerifyLoginname
    {
        public static bool Verify(CommonParam param, string loginname)
        {
            bool result = true;
            try
            {
                EMR_SIGNER raw = new GetSignerBusiness().Get<EMR_SIGNER>(loginname);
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

        public static bool Verify(CommonParam param, string loginname, ref EMR_SIGNER raw)
        {
            bool result = true;
            try
            {
                raw = new GetSignerBusiness().Get<EMR_SIGNER>(loginname);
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

        public static bool Verify(CommonParam param, List<string> loginnames, ref List<EMR_SIGNER> listRaw)
        {
            bool result = true;
            try
            {
                if (loginnames != null && loginnames.Count > 0)
                {
                    EmrSignerFilterQuery filterQuery = new EmrSignerFilterQuery();
                    filterQuery.LOGINNAMEs = loginnames;
                    List<EMR_SIGNER> lstData = new GetSignerBusiness().Get<List<EMR_SIGNER>>(filterQuery);
                    if (lstData == null || lstData.Count != loginnames.Count)
                    {
                        result = false;
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                        Inventec.Common.Logging.LogSystem.Error("Ds loginnames khong chinh xac hoac co id trung nhau");
                        Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => loginnames), loginnames));
                    }
                    listRaw = lstData;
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
