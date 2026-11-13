using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.UTILITY;
using EMR.SDO;

namespace EMR.CheckBusiness.EmrSignOrder
{
    public class EmrSignOrderCheckVerifyValidData
    {
        public static bool Verify(CommonParam param, EMR_SIGN_ORDER data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (data.SIGN_TEMP_ID <= 0) throw new ArgumentNullException("data.SIGN_TEMP_ID");
                if (data.NUM_ORDER < 0) throw new ArgumentNullException("data.NUM_ORDER");
                if (!data.SIGNER_ID.HasValue && data.IS_PATIENT_SIGN != Constant.IS_TRUE) throw new ArgumentNullException("data.SIGNER_ID && data.PATIENT_CODE && data.FLOW_ID");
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

        public static bool Verify(CommonParam param, List<EMR_SIGN_ORDER> datas)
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
