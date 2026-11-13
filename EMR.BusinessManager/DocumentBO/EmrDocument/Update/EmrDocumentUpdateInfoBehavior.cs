using EMR.CheckBusiness.EmrDocument;
using EMR.CheckBusiness.EmrTreatment;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.Update
{
    class EmrDocumentUpdateInfoBehavior : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT> recentDocuments = new List<EMR_DOCUMENT>();

        private EmrDocumentInfoSDO entity;
        private EMR_DOCUMENT recentDocument;

        private IExecute emrDocumentUpdate;

        internal EmrDocumentUpdateInfoBehavior(EmrDocumentInfoSDO data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentUpdateInfoBehavior(CommonParam param, EmrDocumentInfoSDO data)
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
                    result = true;
                    resultData = this.recentDocument;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                resultData = null;
            }
            return result;
        }

        bool Run()
        {
            bool result = false;
            try
            {
                bool valid = true;
                EMR_DOCUMENT raw = null;
                EMR_TREATMENT treatment = null;
                valid = valid && EmrDocumentCheckVerifyValidData.VerifyForUpdateByCode(param, this.entity);
                valid = valid && EmrDocumentCheckVerifyId.Verify(param, this.entity.DocumentId, ref raw);
                valid = valid && EmrDocumentCheckVerifyIsUnlock.Verify(param, raw);
                if (raw.TREATMENT_ID.HasValue)
                {
                    valid = valid && EmrTreatmentCheckVerifyId.Verify(param, raw.TREATMENT_ID.Value, ref treatment);
                    valid = valid && EmrTreatmentCheckVerifyHasNoStoreTime.Verify(param, treatment);
                }
                
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_DOCUMENT, EMR_DOCUMENT>();
                    EMR_DOCUMENT before = AutoMapper.Mapper.Map<EMR_DOCUMENT>(raw);

                    raw.DOCUMENT_NAME = this.entity.DocumentName;
                    raw.DOCUMENT_GROUP_ID = this.entity.DocumentGroupId;
                    raw.DOCUMENT_TIME = this.entity.DocumentTime;
                    raw.DOCUMENT_TYPE_ID = this.entity.DocumentTypeId;
                    if (raw.DOCUMENT_TIME.HasValue)
                    {
                        raw.DOCUMENT_DATE = (raw.DOCUMENT_TIME.Value - (raw.DOCUMENT_TIME.Value % 1000000));
                    }

                    if (!DAOWorker.EmrDocumentDAO.Update(raw))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrDocument__SuaThatBai);
                        throw new Exception("Sua EMR_DOCUMENT that bai");
                    }
                    result = true;
                    this.recentDocuments.Add(before);
                    this.recentDocument = raw;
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
        void IExecute.Rollback()
        {
            this.RollbackData();
        }

        private void RollbackData()
        {
            try
            {
                if (IsNotNullOrEmpty(this.recentDocuments))
                {
                    if (!DAOWorker.EmrDocumentDAO.UpdateList(this.recentDocuments))
                    {
                        LogSystem.Warn("Rollback that bai. Kiem tra lai du lieu");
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
