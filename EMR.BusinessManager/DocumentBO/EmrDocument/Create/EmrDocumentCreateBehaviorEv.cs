using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrDocument;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.CheckBusiness.EmrDocumentType;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.Create
{
    class EmrDocumentCreateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT> recentDocuments = new List<EMR_DOCUMENT>();
        private EMR_DOCUMENT entity;
        private bool isRun = false;

        internal EmrDocumentCreateBehaviorEv(EMR_DOCUMENT data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentCreateBehaviorEv(CommonParam param, EMR_DOCUMENT data)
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
                EMR_DOCUMENT_TYPE documentType = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrDocumentCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrDocumentCheckVerifyExistsCode.Verify(param, this.entity.DOCUMENT_CODE, null);
                if (this.entity.DOCUMENT_TYPE_ID.HasValue)
                {
                    valid = valid && EmrDocumentTypeCheckVerifyId.Verify(param, this.entity.DOCUMENT_TYPE_ID.Value, ref documentType);
                    valid = valid && EmrDocumentTypeCheckVerifyIsUnlock.Verify(param, documentType);
                }
                if (valid)
                {
                    this.entity.REQUEST_LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    this.entity.REQUEST_USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                    if (documentType != null)
                    {
                        this.entity.IS_MULTI_SIGN = documentType.IS_MULTI_SIGN;
                    }
                    // Diem hoi tu cua MOI duong tao van ban (CreateByTdo / CreateWithFile /
                    // CreateAndSignHsm / CreateAndSignUsb) -> tach 5 cot phieu kho tai day
                    // de khong bi sot nhu cot PAIR_KEY dang bi sot o 2 duong ky HSM/USB.
                    Util.HisCodeStockParser.Apply(this.entity);
                    if (!DAOWorker.EmrDocumentDAO.Create(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrDocument__TaoThatBai);
                        throw new Exception("Tao EMR_DOCUMENT that bai");
                    }
                    result = true;
                    this.recentDocuments.Add(this.entity);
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
                    if (!DAOWorker.EmrDocumentDAO.TruncateList(this.recentDocuments))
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
