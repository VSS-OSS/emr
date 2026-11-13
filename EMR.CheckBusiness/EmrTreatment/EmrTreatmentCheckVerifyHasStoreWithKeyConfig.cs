using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO;
using EMR.UTILITY;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.CheckBusiness.EmrTreatment
{
    public class EmrTreatmentCheckVerifyHasStoreWithKeyConfig
    {
        public static bool Verify(CommonParam param, EMR_TREATMENT raw)
        {
            bool result = true;
            try
            {
                bool valid = true;

                valid = valid && raw != null;
                valid = valid && EMR.ConfigManager.EmrDocumentCFG.BLOCK_WHEN_STORED;
                if (valid)
                {
                    // "Da luu tru" = STORE_CODE khac null VA STORE_TIME khac null
                    if (raw.STORE_TIME.HasValue && !string.IsNullOrWhiteSpace(raw.STORE_CODE))
                    {
                        result = false;
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrTreatment__HoSoBenhAnDaDuocLuuTru);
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

        public static bool Verify(CommonParam param, List<EMR_TREATMENT> raws)
        {
            bool result = true;
            try
            {
                if (raws != null && raws.Count > 0)
                {
                    foreach (var raw in raws)
                    {
                        result = result && Verify(param, raw);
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

        public static bool Verify(CommonParam param, EMR_TREATMENT raw, long? documentTypeId)
        {
            bool result = true;
            try
            {
                // "Da luu tru" = STORE_CODE khac null VA STORE_TIME khac null
                bool isStored = raw != null
                    && raw.STORE_TIME.HasValue
                    && !string.IsNullOrWhiteSpace(raw.STORE_CODE);

                if (isStored)
                {
                    bool isAllowEditWhenStored = false;
                    if (documentTypeId.HasValue)
                    {
                        EMR_DOCUMENT_TYPE docType = new GetDocumentBusiness().Get<EMR_DOCUMENT_TYPE>(documentTypeId.Value);
                        if (docType != null && docType.IS_ALLOW_EDIT_WHEN_STORED == 1)
                        {
                            isAllowEditWhenStored = true;
                        }
                    }

                    if (!isAllowEditWhenStored && EMR.ConfigManager.EmrDocumentCFG.BLOCK_WHEN_STORED)
                    {
                        result = false;
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrTreatment__HoSoBenhAnDaDuocLuuTru);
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

        public static bool Verify(CommonParam param, List<EMR_TREATMENT> raws, long? documentTypeId)
        {
            bool result = true;
            try
            {
                if (raws != null && raws.Count > 0)
                {
                    foreach (var raw in raws)
                    {
                        result = result && Verify(param, raw, documentTypeId);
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
    }
}
