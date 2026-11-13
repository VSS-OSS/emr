using AutoMapper;
using EMR.BusinessManager.DocumentBO.EmrDocument.Util;
using EMR.BusinessManager.Processor;
using EMR.BusinessManager.Sync.Integrate;
using EMR.CheckBusiness.EmrDocument;
using EMR.CheckBusiness.EmrSign;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO.EmrSign.Finish
{
    class EmrSignFinishBehaviorId : BusinessBase, IExecute
    {
        private long entity;
        private EMR_SIGN recentSign;

        private IExecute emrSignUpdate;

        private FireBaseNotificationProcessor notificationProcessor;

        internal EmrSignFinishBehaviorId(long data)
            : base()
        {
            this.entity = data;
            this.notificationProcessor = new FireBaseNotificationProcessor();
        }

        internal EmrSignFinishBehaviorId(CommonParam param, long data)
            : base(param)
        {
            this.entity = data;
            this.notificationProcessor = new FireBaseNotificationProcessor();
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
                    result = true;
                    resultData = this.recentSign;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                this.RollbackData();
                result = false;
            }
            return result;
        }

        private bool Run()
        {
            bool result = false;
            try
            {
                bool valid = true;
                EMR_SIGN raw = null;
                EMR_DOCUMENT document = null;
                valid = valid && EmrSignCheckVerifyId.Verify(param, this.entity, ref raw);
                valid = valid && EmrDocumentCheckVerifyId.Verify(param, raw.DOCUMENT_ID, ref document);
                valid = valid && EmrDocumentCheckVerifyIsNotDelete.Verify(param, document);
                valid = valid && EmrSignCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyLoginname.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyHasVersion.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyIsNoReject.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyIsUnFinnish.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyNumOrderSign.Verify(param, document, raw);
                if (valid)
                {
                    this.ProcessSign(raw);

                    this.UpdateDocument(document);

                    result = true;

                    this.SendNotification(document, raw);
                    this.SyncIntegrate(document);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                this.RollbackData();
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private void ProcessSign(EMR_SIGN raw)
        {
            Mapper.CreateMap<EMR_SIGN, EMR_SIGN>();
            EMR_SIGN before = Mapper.Map<EMR_SIGN>(raw);
            raw.IS_SIGNING = null;
            if (!raw.SIGN_TIME.HasValue)
                raw.SIGN_TIME = Convert.ToInt64(DateTime.Now.ToString("yyyyMMddHHmmss"));
            this.emrSignUpdate = new DocumentBusinessObject(param).UpdateBehavior<EMR_SIGN>(raw, before);
            if (this.emrSignUpdate == null || !this.emrSignUpdate.Run())
            {
                throw new Exception("Update EMR_SIGN that bai");
            }
            this.recentSign = raw;
        }

        private void UpdateDocument(EMR_DOCUMENT document)
        {
            if (document != null)
            {
                EmrDocumentUtil.UpdateTDL(document, null);
            }
        }

        private void SendNotification(EMR_DOCUMENT document, EMR_SIGN raw)
        {
            try
            {
                NotifyData d = new NotifyData();
                d.documentId = document.ID;
                d.SignedLoginname = raw.LOGINNAME;
                if (document.IS_SIGN_PARALLEL == Constant.IS_TRUE)
                {
                    d.sendType = SendType.KY_DUYET;
                }
                else
                {
                    d.sendType = SendType.TRINH_KY_VA_KY_DUYET;
                }
                this.notificationProcessor.Run(d);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void SyncIntegrate(EMR_DOCUMENT document)
        {
            try
            {
                new SyncIntegrateProcessor().InitThreadSync(document.ID);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        void IExecute.Rollback()
        {

        }

        private void RollbackData()
        {
            try
            {
                if (this.emrSignUpdate != null) this.emrSignUpdate.Rollback();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
