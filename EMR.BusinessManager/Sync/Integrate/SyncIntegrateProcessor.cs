using EMR.ConfigManager;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.TDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EMR.BusinessManager.Sync.Integrate
{
    class SyncIntegrateProcessor : BusinessBase
    {
        internal SyncIntegrateProcessor()
            : base()
        {

        }

        internal SyncIntegrateProcessor(CommonParam param)
            : base(param)
        {

        }

        internal void InitThreadSync(long documentId)
        {
            try
            {
                Thread thread = new Thread(new ParameterizedThreadStart(Run));
                thread.Start(documentId);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            // Mọi nghiệp vụ tạo/ký/từ chối/xóa văn bản đều đi qua đây: kiểm tra luôn lượt ký bệnh nhân để báo cho bệnh viện.
            new PatientSignNotifyProcessor().InitThread(documentId);
        }

        internal void Run(object data)
        {
            try
            {
                long documentId = (long)data;
                if (CommonCFG.SYNC_INTEGRATE_ADDRESSES == null || CommonCFG.SYNC_INTEGRATE_ADDRESSES.Count <= 0)
                {
                    LogSystem.Info("SYNC_INTEGRATE_ADDRESSES is null or empty");
                    return;
                }

                V_EMR_DOCUMENT doc = DAOWorker.SqlDAO.GetSqlSingle<V_EMR_DOCUMENT>("SELECT * FROM V_EMR_DOCUMENT WHERE ID = :param1", documentId);
                this.Run(doc);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        internal void Run(V_EMR_DOCUMENT doc)
        {
            try
            {
                if (doc == null)
                {
                    LogSystem.Warn("Document is null");
                }

                if (CommonCFG.SYNC_INTEGRATE_ADDRESSES == null || CommonCFG.SYNC_INTEGRATE_ADDRESSES.Count <= 0)
                {
                    LogSystem.Info("SYNC_INTEGRATE_ADDRESSES is null or empty");
                }

                foreach (string address in CommonCFG.SYNC_INTEGRATE_ADDRESSES)
                {
                    SyncStatusTDO tdo = new SyncStatusTDO();
                    tdo.DocumentCode = doc.DOCUMENT_CODE;
                    tdo.HisCode = doc.HIS_CODE;
                    tdo.LastVersionUrl = doc.LAST_VERSION_URL;
                    if (doc.IS_DELETE == Constant.IS_TRUE)
                    {
                        tdo.DocumentStatus = Status.DELETED;
                    }
                    else if (!String.IsNullOrWhiteSpace(doc.REJECTER))
                    {
                        tdo.DocumentStatus = Status.REJECTED;
                    }
                    else if (String.IsNullOrWhiteSpace(doc.NEXT_SIGNER) && !doc.NEXT_FLOW_ID.HasValue && !String.IsNullOrEmpty(doc.SIGNERS))//có người ký và không có ng ký tiếp theo
                    {
                        tdo.DocumentStatus = Status.FINISHED;
                    }
                    else if (String.IsNullOrWhiteSpace(doc.SIGNERS))
                    {
                        tdo.DocumentStatus = Status.UNSIGN;
                    }
                    else
                    {
                        tdo.DocumentStatus = Status.SINGING;
                    }

                    SyncToIntegrate(address, tdo);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private async Task SyncToIntegrate(string apiAddress, SyncStatusTDO tdo)
        {
            try
            {
                ApiTDO<SyncStatusTDO> apiData = new ApiTDO<SyncStatusTDO>
                {
                    ApiData = tdo
                };

                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage resp = await client.PostAsJsonAsync(apiAddress, apiData);
                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Warn(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: {2}.", apiAddress, resp.StatusCode.GetHashCode(), JsonConvert.SerializeObject(apiData)));
                    }
                    string responseData = await resp.Content.ReadAsStringAsync();
                    LogSystem.Info("ResponseData: " + responseData);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
