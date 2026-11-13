using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetEmrDocumentPairRuleBO;
using EMR.GetManager.GetEmrDocumentPairRuleBO.EmrDocumentPairRule.Ev;
using EMR.UTILITY;

namespace EMR.CheckBusiness.EmrDocumentPairRule
{
    public class EmrDocumentPairRuleCheckVerifyIsUnlock
    {
        public static bool Verify(CommonParam param, long id)
        {
            bool result = true;
            try
            {
                EMR_DOCUMENT_PAIR_RULE raw = new GetEmrDocumentPairRuleBusiness().Get<EMR_DOCUMENT_PAIR_RULE>(id);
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

        public static bool Verify(CommonParam param, long id, ref EMR_DOCUMENT_PAIR_RULE raw)
        {
            bool result = true;
            try
            {
                raw = new GetEmrDocumentPairRuleBusiness().Get<EMR_DOCUMENT_PAIR_RULE>(id);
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

        public static bool Verify(CommonParam param, EMR_DOCUMENT_PAIR_RULE data)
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
                    EmrDocumentPairRuleFilterQuery filter = new EmrDocumentPairRuleFilterQuery();
                    filter.IDs = ids;
                    List<EMR_DOCUMENT_PAIR_RULE> listData = new GetEmrDocumentPairRuleBusiness().Get<List<EMR_DOCUMENT_PAIR_RULE>>(filter);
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

        public static bool Verify(CommonParam param, List<EMR_DOCUMENT_PAIR_RULE> datas)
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

        private static bool Check(CommonParam param, EMR_DOCUMENT_PAIR_RULE raw)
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
