using EMR.ApiConsumerManager;
using EMR.EFMODEL.DataModels;
using EMR.SDO;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EMR.BusinessManager.Sync.EmrCloud
{
    class DocumentDelete : BusinessBase
    {
        internal DocumentDelete()
            : base()
        {

        }

        internal DocumentDelete(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(EMR_DOCUMENT rawData)
        {
            try
            {
                Thread thread = new Thread(new ParameterizedThreadStart(this.ThreadProcessDocumentEmrCloud));
                thread.Start(rawData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
            return true;
        }

        private void ThreadProcessDocumentEmrCloud(object obj)
        {
            try
            {
                if (obj != null && EMR.ConfigManager.CommonCFG.HAS_EMR_CLOUD_CONNECTION_INFO)
                {
                    EMR_DOCUMENT emrDocument = (EMR_DOCUMENT)obj;
                    if (emrDocument.DOCUMENT_CLOUD_ID.HasValue)
                    {
                        EmrDocumentCancelSDO sdo = new EmrDocumentCancelSDO();
                        sdo.CancelReason = emrDocument.CANCEL_REASON;
                        sdo.DocumentId = emrDocument.DOCUMENT_CLOUD_ID.Value;
                        var apiresult = ApiConsumerWrapperStore.EmrConsumerWrapper.Post<bool>(true, "api/EmrDocument/Cancel", param, sdo);
                        if (apiresult == null)
                        {
                            Inventec.Common.Logging.LogSystem.Error("tao du lieu emr treatment that bai!");
                            Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => emrDocument), emrDocument));
                            Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => param), param));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
