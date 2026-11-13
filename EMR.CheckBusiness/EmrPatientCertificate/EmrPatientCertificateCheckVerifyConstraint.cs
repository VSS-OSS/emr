using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.GetManager.GetPatientBO.EmrPatientCertificate.Ev;

namespace EMR.CheckBusiness.EmrPatientCertificate
{
    public class EmrPatientCertificateCheckVerifyConstraint
    {
        public static bool Verify(CommonParam param, long id)
        {
            bool valid = true;
            try
            {
                EmrPatientCertificateFilterQuery sFilter = new EmrPatientCertificateFilterQuery();
                sFilter.ID = id;
                List<EMR_PATIENT_CERTIFICATE> exists = new GetManager.GetBusinessBO.GetBusinessBusiness().Get<List<EMR_PATIENT_CERTIFICATE>>(sFilter);
                if (exists != null && exists.Count > 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSignerFlow__TonTaiDuLieu);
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
                foreach (var id in ids)
                {
                    valid = valid && Verify(param, id);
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
