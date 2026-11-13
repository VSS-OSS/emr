using EMR.EFMODEL.DataModels;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.Sync.EmrCloud
{
    class SyncEmrCloudProcessor : BusinessBase
    {
        private static bool IS_RUNNING = false;

        public SyncEmrCloudProcessor()
            : base()
        {

        }

        public SyncEmrCloudProcessor(CommonParam param)
            : base(param)
        {

        }

        public void Run()
        {
            try
            {
                if (IS_RUNNING)
                {
                    LogSystem.Info("Tien trinh SyncEmrCloudProcessor dang duoc chay. Khong cho phep khoi tao tien trinh moi");
                    return;
                }

                #region đồng bộ tài khoản
                string sqlSigner = "SELECT * FROM EMR_SIGNER WHERE IS_SYNC_CLOUD IS NULL OR IS_SYNC_CLOUD <> 1";
                List<EMR_SIGNER> signers = EMR.DAO.Base.DAOWorker.SqlDAO.GetSql<EMR_SIGNER>(sqlSigner);
                if (IsNotNullOrEmpty(signers))
                {
                    foreach (var item in signers)
                    {
                        new SignerCreate().Run(item);
                    }
                }
                #endregion

                #region đồng bộ hồ sơ
                string sqlTreatment = "SELECT * FROM EMR_TREATMENT WHERE IS_SYNC_CLOUD IS NULL OR IS_SYNC_CLOUD <> 1 ORDER BY TREATMENT_CODE DESC FETCH FIRST 500 ROWS ONLY";
                List<EMR_TREATMENT> treatments = EMR.DAO.Base.DAOWorker.SqlDAO.GetSql<EMR_TREATMENT>(sqlTreatment);
                if (IsNotNullOrEmpty(treatments))
                {
                    foreach (var item in treatments)
                    {
                        new CreateOrUpdateTreatment().Run(item);
                    }
                }
                #endregion

                #region đồng bộ văn bản cũ
                
                #endregion
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            IS_RUNNING = false;
        }
    }
}
