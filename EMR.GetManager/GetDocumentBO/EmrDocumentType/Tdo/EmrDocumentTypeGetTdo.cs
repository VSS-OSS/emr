using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.TDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetDocumentBO.EmrDocumentType.Tdo
{
    class EmrDocumentTypeGetTdo : BusinessBase, IGet
    {
        internal EmrDocumentTypeGetTdo()
            : base()
        {
        }

        internal EmrDocumentTypeGetTdo(CommonParam param)
            : base(param)
        {
        }

        object IGet.Get()
        {
            List<DocumentTypeTDO> result = null;
            try
            {
                // Danh muc dang hoat dong: chua xoa (IS_DELETE != 1) va mo khoa (IS_ACTIVE = 1)
                EmrDocumentTypeSO search = new EmrDocumentTypeSO();
                search.listEmrDocumentTypeExpression.Add(o => !o.IS_DELETE.HasValue || o.IS_DELETE != Constant.IS_TRUE);
                search.listEmrDocumentTypeExpression.Add(o => o.IS_ACTIVE == Constant.IS_TRUE);

                List<EMR_DOCUMENT_TYPE> data = DAOWorker.EmrDocumentTypeDAO.Get(search, param);
                result = (data ?? new List<EMR_DOCUMENT_TYPE>()).Select(o => Convert(o)).ToList();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        private static DocumentTypeTDO Convert(EMR_DOCUMENT_TYPE o)
        {
            return new DocumentTypeTDO()
            {
                Id = o.ID,
                CreateTime = o.CREATE_TIME,
                ModifyTime = o.MODIFY_TIME,
                Creator = o.CREATOR,
                Modifier = o.MODIFIER,
                AppCreator = o.APP_CREATOR,
                AppModifier = o.APP_MODIFIER,
                IsActive = o.IS_ACTIVE,
                IsDelete = o.IS_DELETE,
                GroupCode = o.GROUP_CODE,
                DocumentTypeCode = o.DOCUMENT_TYPE_CODE,
                DocumentTypeName = o.DOCUMENT_TYPE_NAME,
                IsMultiSign = o.IS_MULTI_SIGN,
                IsHasOne = o.IS_HAS_ONE,
                NumOrder = o.NUM_ORDER,
                IsSignParallel = o.IS_SIGN_PARALLEL,
                IsSystem = o.IS_SYSTEM,
                IsMandatory = o.IS_MANDATORY,
                IsAllowDuplicateHisCode = o.IS_ALLOW_DUPLICATE_HIS_CODE,
                IsAllowPatientIssue = o.IS_ALLOW_PATIENT_ISSUE,
                SignerExceptionLoginname = o.SIGNER_EXCEPTION_LOGINNAME,
                IsMedicalPaymentEvidence = o.IS_MEDICAL_PAYMENT_EVIDENCE,
                MustCancelBeforeDelete = o.MUST_CANCEL_BEFORE_DELETE,
                IsRequiredToComplete = o.IS_REQUIRED_TO_COMPLETE,
                PatientSignatureDisplayType = o.PATIENT_SIGNATURE_DISPLAY_TYPE,
                PatientMustSign = o.PATIENT_MUST_SIGN,
                ViewZoomPercent = o.VIEW_ZOOM_PERCENT,
                IsWarningChangeDepartment = o.IS_WARNING_CHANGE_DEPARTMENT,
                DocRoleTag = o.DOC_ROLE_TAG,
                SortMode = o.SORT_MODE,
                IsAllowEditWhenStored = o.IS_ALLOW_EDIT_WHEN_STORED,
            };
        }
    }
}
