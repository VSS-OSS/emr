using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.GetManager.GetRecordBO;
using EMR.GetManager.GetRecordBO.EmrRecordData.Ev;
using EMR.UTILITY;

namespace EMR.CheckBusiness.EmrRecordData
{
    public class EmrRecordDataCheckVerifyIsUnlock
    {
        public static bool Verify(CommonParam param, long id)
        {
            bool result = true;
            try
            {
                EMR_RECORD_DATA raw = new GetRecordBusiness().Get<EMR_RECORD_DATA>(id);
                result = Check(param, raw);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        public static bool Verify(CommonParam param, long id, ref EMR_RECORD_DATA raw)
        {
            bool result = true;
            try
            {
                raw = new GetRecordBusiness().Get<EMR_RECORD_DATA>(id);
                result = Check(param, raw);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        public static bool Verify(CommonParam param, EMR_RECORD_DATA data)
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

        public static bool Verify(CommonParam param, List<long> ids)
        {
            bool result = true;
            try
            {
                if (ids != null && ids.Count > 0)
                {
                    EmrRecordDataFilterQuery filter = new EmrRecordDataFilterQuery();
                    filter.IDs = ids;
                    List<EMR_RECORD_DATA> listData = new GetRecordBusiness().Get<List<EMR_RECORD_DATA>>(filter);
                    if (listData != null && listData.Count > 0)
                    {
                        foreach (var data in listData)
                        {
                            result = result && Check(param, data);
                        }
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

        public static bool Verify(CommonParam param, List<EMR_RECORD_DATA> datas)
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

        private static bool Check(CommonParam param, EMR_RECORD_DATA raw)
        {
            bool result = true;
            if (raw == null)
            {
                result = false;
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
            }
            else if (IMSys.DbConfig.EMR_RS.COMMON.IS_ACTIVE__TRUE != raw.IS_ACTIVE)
            {
                result = false;
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__DuLieuDangBiKhoa);
            }
            return result;
        }
    }
}
