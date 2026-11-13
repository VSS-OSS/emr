using EMR.BusinessManager.Processor;
using EMR.ConfigManager;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.Scheduler.OfflineSign
{
    class EmrSignProcessor : BusinessBase
    {
        private List<EmrOfflineSignProcessor> offlineSignProcessors = new List<EmrOfflineSignProcessor>();

        internal EmrSignProcessor()
            : base()
        {

        }

        internal EmrSignProcessor(CommonParam param)
            : base(param)
        {

        }

        internal void Run(Document doc, List<EMR_OFFLINE_SIGN> emrOfflineSigns, List<EMR_SIGN> signInDocs)
        {
            try
            {
                List<string> sqls = new List<string>();
                signInDocs = signInDocs.OrderBy(o => o.NUM_ORDER).ToList();
                List<EMR_VERSION> createVersion = new List<EMR_VERSION>();

                foreach (EMR_SIGN sign in signInDocs)
                {
                    if ((sign.ATTEMPT_NUMBER ?? 0) > CommonCFG.RE_SIGN_MAX_NUMBER
                        || !sign.VERSION_ID.HasValue)
                    {
                        sqls.Add(String.Format("UPDATE EMR_SIGN SET SIGN_STT_ID = 3 WHERE ID = {0}", sign.ID));
                        break;
                    }
                    List<EMR_OFFLINE_SIGN> offSigns = emrOfflineSigns.Where(o => o.SIGN_ID == sign.ID).ToList();
                    if (offSigns.Any(a => a.SIGN_STT_ID == IMSys.DbConfig.EMR_RS.EMR_SIGN_STT.ID__FAILED))
                    {
                        sqls.Add(String.Format("UPDATE EMR_SIGN SET SIGN_STT_ID = 3 WHERE ID = {0}", sign.ID));
                        break;
                    }

                    bool success = true;
                    if (IsNotNullOrEmpty(offSigns))
                    {
                        offSigns = offSigns.OrderBy(o => o.ID).ToList();
                        foreach (EMR_OFFLINE_SIGN item in offSigns)
                        {
                            EMR_VERSION newVersion = null;
                            EmrOfflineSignProcessor offlineProcessor = new EmrOfflineSignProcessor();
                            this.offlineSignProcessors.Add(offlineProcessor);
                            if (!offlineProcessor.Run(doc, sign, item, ref sqls, ref newVersion))
                            {
                                success = false;
                                break;
                            }

                            createVersion.Add(newVersion);
                        }
                    }
                    else
                    {
                        LogSystem.Info("EMR_SIGN is not has EMR_OFFLINE_SIGN. Update EMR_SIGN success.");
                    }
                    if (success)
                    {
                        sqls.Add(String.Format("UPDATE EMR_SIGN SET SIGN_STT_ID = 1 WHERE ID = {0}", sign.ID));
                    }
                }

                if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls))
                {
                    throw new Exception("EmrSignProcessor. Execute Sql failed. \n" + LogUtil.TraceData("Sqls", sqls));
                }

                DeleteOldVersion(createVersion);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                this.Rollback();
            }
        }

        private void DeleteOldVersion(List<EMR_VERSION> version)
        {
            try
            {
                new DeleteOldVersionProcessor().Run(version);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void Rollback()
        {
            try
            {
                if (IsNotNullOrEmpty(this.offlineSignProcessors))
                {
                    foreach (EmrOfflineSignProcessor processor in this.offlineSignProcessors)
                    {
                        try
                        {
                            processor.Rollback();
                        }
                        catch (Exception ex)
                        {
                            Inventec.Common.Logging.LogSystem.Error(ex);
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
