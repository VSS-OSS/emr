using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrDocumentGroup;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.DocumentBO.EmrDocumentGroup.Update
{
    class EmrDocumentGroupUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT_GROUP> recentDocumentGroups = new List<EMR_DOCUMENT_GROUP>();
        private EMR_DOCUMENT_GROUP entity;
        private EMR_DOCUMENT_GROUP before;
        private bool isRun = false;

        internal EmrDocumentGroupUpdateBehaviorEv(EMR_DOCUMENT_GROUP data, EMR_DOCUMENT_GROUP beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrDocumentGroupUpdateBehaviorEv(CommonParam param, EMR_DOCUMENT_GROUP data, EMR_DOCUMENT_GROUP beforeUpdate)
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
                EMR_DOCUMENT_GROUP raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before == null)
                {
                    valid = valid && EmrDocumentGroupCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                else
                {
                    raw = this.before;
                }
                valid = valid && EmrDocumentGroupCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrDocumentGroupCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrDocumentGroupCheckVerifyExistsCode.Verify(param, this.entity.DOCUMENT_GROUP_CODE, this.entity.ID);
                if (valid)
                {
                    if (!DAOWorker.EmrDocumentGroupDAO.Update(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrDocumentGroup__SuaThatBai);
                        throw new Exception("Sua EMR_DOCUMENT_GROUP that bai");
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
                    if (!DAOWorker.EmrDocumentGroupDAO.UpdateList(this.recentDocumentGroups))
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
