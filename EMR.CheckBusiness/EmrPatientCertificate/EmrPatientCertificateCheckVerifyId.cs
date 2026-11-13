using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using EMR.UTILITY;
using System.Collections.Generic;
using EMR.GetManager.GetPatientBO;

namespace EMR.CheckBusiness.EmrPatientCertificate
{
    public class EmrPatientCertificateCheckVerifyId
    {
        public static bool Verify(CommonParam param, long id)
        {
            bool result = true;
            try
            {
                EMR_PATIENT_CERTIFICATE raw = new GetPatientBusiness().Get<EMR_PATIENT_CERTIFICATE>(id);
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

        public static bool Verify(CommonParam param, long id, ref EMR_PATIENT_CERTIFICATE raw)
        {
            bool result = true;
            try
            {
                raw = new GetPatientBusiness().Get<EMR_PATIENT_CERTIFICATE>(id);
                if (raw == null)
                {
                    result = false;
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__DuLieuKhongHopLe);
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

        public static bool Verify(CommonParam param, List<long> ids, ref List<EMR_PATIENT_CERTIFICATE> listRaw)
        {
            bool result = true;
            try
            {
                if (ids != null && ids.Count > 0)
                {
                    List<EMR_PATIENT_CERTIFICATE> lstData = new GetPatientBusiness().Get<List<EMR_PATIENT_CERTIFICATE>>(ids);
                    if (lstData == null || lstData.Count != ids.Count)
                    {
                        result = false;
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                        Inventec.Common.Logging.LogSystem.Error("Ds ids khong chinh xac hoac co id trung nhau");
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
