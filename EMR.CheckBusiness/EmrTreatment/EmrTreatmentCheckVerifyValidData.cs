using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.UTILITY;

namespace EMR.CheckBusiness.EmrTreatment
{
    public class EmrTreatmentCheckVerifyValidData
    {
        public static bool Verify(CommonParam param, EMR_TREATMENT data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (String.IsNullOrWhiteSpace(data.TREATMENT_CODE)) throw new ArgumentNullException("data.TREATMENT_CODE");
                if (String.IsNullOrWhiteSpace(data.PATIENT_CODE)) throw new ArgumentNullException("data.PATIENT_CODE");
                if (String.IsNullOrWhiteSpace(data.FIRST_NAME)) throw new ArgumentNullException("data.FIRST_NAME");
                if (data.DOB <= 0) throw new ArgumentNullException("data.DOB");
                if (String.IsNullOrWhiteSpace(data.GENDER_CODE)) throw new ArgumentNullException("data.GENDER_CODE");
                if (String.IsNullOrWhiteSpace(data.TREATMENT_TYPE_CODE)) throw new ArgumentNullException("data.TREATMENT_TYPE_CODE");
                if (String.IsNullOrWhiteSpace(data.BRANCH_CODE)) throw new ArgumentNullException("data.BRANCH_CODE");
                if (data.IN_TIME <= 0) throw new ArgumentNullException("data.IN_TIME");
                if (String.IsNullOrWhiteSpace(data.CURRENT_DEPARTMENT_CODE)) throw new ArgumentNullException("data.CURRENT_DEPARTMENT_CODE");
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                result = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        public static bool Verify(CommonParam param, List<EMR_TREATMENT> datas)
        {
            bool result = true;
            try
            {
                if (datas == null) throw new ArgumentNullException("datas");
                foreach (var data in datas)
                {
                    result = result && Verify(param, data);
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                result = false;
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
