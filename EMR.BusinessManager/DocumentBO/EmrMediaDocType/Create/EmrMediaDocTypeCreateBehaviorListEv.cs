using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrMediaDocType;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.DocumentBO.EmrMediaDocType.Create
{
    class EmrMediaDocTypeCreateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_MEDIA_DOC_TYPE> recentDocumentGroups = new List<EMR_MEDIA_DOC_TYPE>();
        private List<EMR_MEDIA_DOC_TYPE> entity;
        private bool isRun = false;

        internal EmrMediaDocTypeCreateBehaviorListEv(List<EMR_MEDIA_DOC_TYPE> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrMediaDocTypeCreateBehaviorListEv(CommonParam param, List<EMR_MEDIA_DOC_TYPE> data)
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
                valid = valid && EmrMediaDocTypeCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (EMR_MEDIA_DOC_TYPE data in this.entity)
                    {
                        valid = valid && EmrMediaDocTypeCheckVerifyExistsCode.Verify(param, data.MEDIA_DOC_TYPE_CODE, null);
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrMediaDocTypeDAO.CreateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrMediaDocType__TaoThatBai);
                            throw new Exception("Tao EMR_MEDIA_DOC_TYPE that bai");
                        }
                        result = true;
                        this.recentDocumentGroups.AddRange(this.entity);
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
                if (IsNotNullOrEmpty(this.recentDocumentGroups))
                {
                    if (!DAOWorker.EmrMediaDocTypeDAO.TruncateList(this.recentDocumentGroups))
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
