using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrDocument.V;
using EMR.GetManager.Manager;
using EMR.SDO;
using EMR.UTILITY;
using SDA.SDO;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using Inventec.Fss.Utility;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.Cancel
{
    class EmrDocumentExportReasonBehaviorSdo : BusinessBase, IExecute
    {
        private EmrDocumentExportReasonSDO entity;
        private bool isRun = false;

        internal EmrDocumentExportReasonBehaviorSdo(EmrDocumentExportReasonSDO data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentExportReasonBehaviorSdo(CommonParam param, EmrDocumentExportReasonSDO data)
            : base(param)
        {
            this.entity = data;
        }

        bool IExecute.Run()
        {
            return this.Run();
        }

        bool IExecute.Run(ref object resultData)
        {
            bool result = false;
            try
            {
                if (this.Run())
                {
                    resultData = this.entity;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
                resultData = null;
            }
            return result;
        }

        private bool Run()
        {
            bool result = false;
            try
            {
                if (this.isRun)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__NghiepVuDaDuocXuLy);
                    LogSystem.Error("Nghiep vu da duoc xu ly, khong cho phep xu ly lai");
                    return false;
                }
                this.isRun = true;
                bool valid = true;
                V_EMR_DOCUMENT raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && this.Verify(param, this.entity.DocumentId, ref raw);

                if (valid)
                {
                    

                    var treatmentCode = raw.TREATMENT_CODE;
                    var patientName = raw.VIR_PATIENT_NAME;


                    List<SdaEventLogSDO> eventLogs = EventLogCache.Pop();

                    LogSystem.Info("eventLogs count: " + (eventLogs != null ? eventLogs.Count : 0));

                    //if (eventLogs != null && eventLogs.Count > 0)
                    //{
                    //    var result = ApiConsumerStore.SdaConsumer.Post<ApiResultObject<bool>>("/api/SdaEventLog/CreateList", new CommonParam(), eventLogs);
                    //    if (!result.Success)
                    //    {
                    //        EventLogCache.Push(eventLogs);
                    //        LogSystem.Error("Gui thong tin log len he thong SDA that bai");
                    //    }
                    //}
                    //raw.CANCEL_LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    raw.CANCEL_USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();

                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private bool Verify(CommonParam param, long documentId, ref V_EMR_DOCUMENT raw)
        {
            bool result = true;
            try
            {
                EmrDocumentViewFilterQuery filter = new EmrDocumentViewFilterQuery();
                filter.ID = documentId;
                List<V_EMR_DOCUMENT> data = new EmrDocumentGetManager(param).GetView<List<V_EMR_DOCUMENT>>(filter);
                if (data == null || data.Count == 0)
                {
                    result = false;
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                }
                raw = data.FirstOrDefault();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        void IExecute.Rollback()
        {
            this.RollbackData();
        }

        private void RollbackData()
        {
        }
    }
}
