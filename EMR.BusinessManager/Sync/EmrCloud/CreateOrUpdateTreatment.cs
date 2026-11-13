using EMR.ApiConsumerManager;
using EMR.EFMODEL.DataModels;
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
    class CreateOrUpdateTreatment : BusinessBase
    {
        internal CreateOrUpdateTreatment()
            : base()
        {

        }

        internal CreateOrUpdateTreatment(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(EMR_TREATMENT rawData)
        {
            try
            {
                Thread thread = new Thread(new ParameterizedThreadStart(this.ThreadProcessCreateUpdateEmrCloud));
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

        private void ThreadProcessCreateUpdateEmrCloud(object obj)
        {
            try
            {
                if (obj != null && EMR.ConfigManager.CommonCFG.HAS_EMR_CLOUD_CONNECTION_INFO)
                {
                    EMR_TREATMENT emrTreatment = (EMR_TREATMENT)obj;
                    if (!String.IsNullOrWhiteSpace(emrTreatment.MEDI_ORG_CODE))
                    {
                        var apiresult = ApiConsumerWrapperStore.EmrConsumerWrapper.Post<EMR_TREATMENT>(true, "api/EmrTreatment/CreateOrUpdate", param, emrTreatment);
                        if (apiresult == null)
                        {
                            Inventec.Common.Logging.LogSystem.Error("tao du lieu emr treatment that bai!");
                            Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => emrTreatment), emrTreatment));
                            Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => param), param));
                        }
                        else
                        {

                            string sql = "UPDATE EMR_TREATMENT SET IS_SYNC_CLOUD = :param1 WHERE ID = :param2";
                            if (!EMR.DAO.Base.DAOWorker.SqlDAO.Execute(sql, EMR.UTILITY.Constant.IS_TRUE, emrTreatment.ID))
                            {
                                Inventec.Common.Logging.LogSystem.Error("cap nhat du lieu IS_SYNC_CLOUD cho EMR_TREATMENT that bai!");
                                Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => apiresult), apiresult));
                            }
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
