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

namespace EMR.BusinessManager.DocumentBO.EmrDocument.Create
{
    class EmrDocumentCreateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT> recentDocuments = new List<EMR_DOCUMENT>();
        private List<EMR_DOCUMENT> entity;
        private bool isRun = false;

        internal EmrDocumentCreateBehaviorListEv(List<EMR_DOCUMENT> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentCreateBehaviorListEv(CommonParam param, List<EMR_DOCUMENT> data)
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
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrDocumentCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (EMR_DOCUMENT data in this.entity)
                    {
                        valid = valid && EmrDocumentCheckVerifyExistsCode.Verify(param, data.DOCUMENT_CODE, null);
                    }
                    if (valid)
                    {
                        this.entity.ForEach(o =>
                        {
                            o.REQUEST_LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                            o.REQUEST_USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                            // Nhanh CreateList di duong RIENG, khong qua EmrDocumentCreateBehaviorEv
                            // -> phai tach 5 cot phieu kho o day nua.
                            Util.HisCodeStockParser.Apply(o);
                        });
                        if (!DAOWorker.EmrDocumentDAO.CreateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrDocument__TaoThatBai);
                            throw new Exception("Tao EMR_DOCUMENT that bai");
                        }
                        result = true;
                        this.recentDocuments.AddRange(this.entity);
                    }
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
