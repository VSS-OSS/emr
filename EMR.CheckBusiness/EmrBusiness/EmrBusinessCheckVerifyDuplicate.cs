using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetSignerBO;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.CheckBusiness.EmrBusiness
{
    public class EmrBusinessCheckVerifyDuplicate
    {
        public static bool Verify(CommonParam param, List<EmrFlowCreateSDO> listSDO)
        {
            bool valid = true;
            try
            {
                if (listSDO != null && listSDO.Count > 0)
                {
                    if (listSDO.GroupBy(o => new { o.FlowCode, o.NumOrder }).ToList().Exists(e => e.Count() > 1))
                    {
                        throw new ArgumentNullException("Khong duoc co 2 vai tro co cung so thu tu");
                    }

                    bool SignerIdsCheck = true;
                    foreach (var item in listSDO)
                    {
                        List<EMR_SIGNER> singers = new GetSignerBusiness().Get<List<EMR_SIGNER>>(item.SignerIds);
                        if (singers != null && singers.Count != item.SignerIds.Count)
                        {
                            SignerIdsCheck = false;
                        }
                    }
                    if (SignerIdsCheck == false)
                    {
                        throw new ArgumentNullException("thong tin nguoi ky(SignerIds) khong hop le");
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }
    }
}
