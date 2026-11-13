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

namespace EMR.BusinessManager.DocumentBO.EmrMediaDocType.Update
{
    class EmrMediaDocTypeUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_MEDIA_DOC_TYPE> recentDocumentGroups = new List<EMR_MEDIA_DOC_TYPE>();
        private EMR_MEDIA_DOC_TYPE entity;
        private EMR_MEDIA_DOC_TYPE before;
        private bool isRun = false;

        internal EmrMediaDocTypeUpdateBehaviorEv(EMR_MEDIA_DOC_TYPE data, EMR_MEDIA_DOC_TYPE beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrMediaDocTypeUpdateBehaviorEv(CommonParam param, EMR_MEDIA_DOC_TYPE data, EMR_MEDIA_DOC_TYPE beforeUpdate)
            : base(param)
        {
            this.entity = data;
            this.before = beforeUpdate;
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
                EMR_MEDIA_DOC_TYPE raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before == null)
                {
                    valid = valid && EmrMediaDocTypeCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                else
                {
                    raw = this.before;
                }
                valid = valid && EmrMediaDocTypeCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrMediaDocTypeCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrMediaDocTypeCheckVerifyExistsCode.Verify(param, this.entity.MEDIA_DOC_TYPE_CODE, this.entity.ID);
                if (valid)
                {
                    if (!DAOWorker.EmrMediaDocTypeDAO.Update(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrMediaDocType__SuaThatBai);
                        throw new Exception("Sua EMR_MEDIA_DOC_TYPE that bai");
                    }
                    result = true;
                    this.recentDocumentGroups.Add(raw);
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
                    if (!DAOWorker.EmrMediaDocTypeDAO.UpdateList(this.recentDocumentGroups))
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
