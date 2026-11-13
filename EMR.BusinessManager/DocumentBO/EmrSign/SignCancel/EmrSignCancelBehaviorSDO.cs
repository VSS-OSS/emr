using AutoMapper;
using EMR.BusinessManager.DocumentBO.EmrDocument.Util;
using EMR.BusinessManager.Processor;
using EMR.BusinessManager.Sync.Integrate;
using EMR.CheckBusiness.EmrDocument;
using EMR.CheckBusiness.EmrFlow;
using EMR.CheckBusiness.EmrSign;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrVersion.Ev;
using EMR.SDO;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO.EmrSign.Cancel
{
    class EmrSignCancelBehaviorSDO : BusinessBase, IExecute
    {
        private SignCancelSDO entity;
        private EMR_SIGN recentSign;

        private IExecute emrSignUpdate;
        private IExecute emrDocumentUpdate;

        private FireBaseNotificationProcessor notificationProcessor;

        internal EmrSignCancelBehaviorSDO(SignCancelSDO data)
            : base()
        {
            this.entity = data;
            this.notificationProcessor = new FireBaseNotificationProcessor();
        }

        internal EmrSignCancelBehaviorSDO(CommonParam param, SignCancelSDO data)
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
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                bool isBenhNhanKy = false;
                valid = valid && EmrSignCheckVerifyValidData.Verify(param, this.entity, ref raw, ref isBenhNhanKy, loginname);
                valid = valid && EmrDocumentCheckVerifyId.Verify(param, raw.DOCUMENT_ID, ref document);
                if (valid)
                {
                    Mapper.CreateMap<EMR_SIGN, EMR_SIGN>();
                    EMR_SIGN signBefore = Mapper.Map<EMR_SIGN>(raw);
                    this.ProcessSignCancel(raw, signBefore);

                    Mapper.CreateMap<EMR_DOCUMENT, EMR_DOCUMENT>();
                    EMR_DOCUMENT documentBefore = Mapper.Map<EMR_DOCUMENT>(document);
                    string canceler = isBenhNhanKy ? raw.PATIENT_CODE : loginname;
                    this.UpdateDocument(document, documentBefore, canceler);

                    this.UpdateVersion(document, documentBefore);
                    result = true;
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

        private void UpdateVersion(EMR_DOCUMENT document, EMR_DOCUMENT documentBefore)
        {
            if (document != null)
            {
                EmrVersionFilterQuery versionFilter = new EmrVersionFilterQuery();
                versionFilter.DOCUMENT_ID = document.ID;
                List<EMR_VERSION> versions = new GetDocumentBusiness().Get<List<EMR_VERSION>>(versionFilter);
                if (versions != null & versions.Count > 0)
                {
                    var maxID = versions.Max(o => o.ID);
                    EMR_VERSION lastVersion = versions.Where(o => o.ID == maxID).FirstOrDefault();
                    string cancelerBefore = documentBefore.CANCELER ?? "";
                    if (!String.IsNullOrEmpty(lastVersion.URL))
                    {
                        var i = lastVersion.URL.LastIndexOf(cancelerBefore + '.');
                        lastVersion.URL = lastVersion.URL.Remove(i, cancelerBefore.Length).Insert(i, document.CANCELER);
                    }
                    if (!String.IsNullOrEmpty(lastVersion.JSON_URL))
                    {
                        var i = lastVersion.JSON_URL.LastIndexOf(cancelerBefore + '.');
                        lastVersion.JSON_URL = lastVersion.JSON_URL.Remove(i, cancelerBefore.Length).Insert(i, document.CANCELER);
                    }
                    if (!String.IsNullOrEmpty(lastVersion.XML_URL))
                    {
                        var i = lastVersion.XML_URL.LastIndexOf(cancelerBefore + '.');
                        lastVersion.XML_URL = lastVersion.XML_URL.Remove(i, cancelerBefore.Length).Insert(i, document.CANCELER);
                    }
                    if (!DAOWorker.EmrVersionDAO.Update(lastVersion))
                    {
                        throw new Exception("Update EMR_VERSION that bai");
                    }
                }
            }
        }

        private void ProcessSignCancel(EMR_SIGN raw, EMR_SIGN before)
        {
            raw.CANCEL_TIME = Convert.ToInt64(DateTime.Now.ToString("yyyyMMddHHmmss"));
            raw.CANCEL_REASON = this.entity.CancelReason;
            raw.SIGN_TIME = null;
            raw.SIGN_DATE = null;
            raw.VERSION_ID = null;

            this.emrSignUpdate = new DocumentBusinessObject(param).UpdateBehavior<EMR_SIGN>(raw, before);
            if (this.emrSignUpdate == null || !this.emrSignUpdate.Run())
            {
                throw new Exception("Update EMR_SIGN that bai");
            }
            this.recentSign = raw;
        }

        private void UpdateDocument(EMR_DOCUMENT document, EMR_DOCUMENT documentBefore, string canceler)
        {
            if (document != null)
            {
                document.CANCELER = String.Format("{0}{1}", (!String.IsNullOrEmpty(document.CANCELER) ? (document.CANCELER + ",") : ""), canceler);

                this.emrDocumentUpdate = new DocumentBusinessObject(param).UpdateBehavior<EMR_DOCUMENT>(document, documentBefore);
                if (this.emrDocumentUpdate == null || !this.emrDocumentUpdate.Run())
                {
                    throw new Exception("Update EMR_DOCUMENT that bai");
                }

                EmrDocumentUtil.UpdateTDL(document, null);
            }
        }

        void IExecute.Rollback()
        {

        }

        private void RollbackData()
        {
            try
            {
                if (this.emrDocumentUpdate != null) this.emrDocumentUpdate.Rollback();
                if (this.emrSignUpdate != null) this.emrSignUpdate.Rollback();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
