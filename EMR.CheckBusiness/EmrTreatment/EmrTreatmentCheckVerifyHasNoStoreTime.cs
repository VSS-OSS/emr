using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.GetManager.GetTreatmentBO;
using EMR.GetManager.GetTreatmentBO.EmrTreatment.Ev;
using EMR.UTILITY;

namespace EMR.CheckBusiness.EmrTreatment
{
    public class EmrTreatmentCheckVerifyHasNoStoreTime
    {
        public static bool Verify(CommonParam param, EMR_TREATMENT data)
        {
            bool result = true;
            try
            {
                result = Check(param, data);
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
                if (datas != null && datas.Count > 0)
                {
                    foreach (var data in datas)
                    {
                        result = result && Check(param, data);
                    }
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

        private static bool Check(CommonParam param, EMR_TREATMENT raw)
        {
            bool result = true;
            if (raw == null)
            {
                result = false;
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
            }
            else if (raw.STORE_TIME.HasValue)
            {
                result = false;
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrTreatment__HoSoBenhAnDaDuocLuuTru);
            }
            return result;
        }
    }
}
