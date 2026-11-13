using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrAttachment;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.DocumentBO.EmrAttachment.Update
{
    class EmrAttachmentUpdateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_ATTACHMENT> recentAttachments = new List<EMR_ATTACHMENT>();
        private List<EMR_ATTACHMENT> entity;
        private List<EMR_ATTACHMENT> befores;
        private bool isRun = false;

        internal EmrAttachmentUpdateBehaviorListEv(List<EMR_ATTACHMENT> data, List<EMR_ATTACHMENT> beforeUpdates)
            : base()
        {
            this.entity = data;
            this.befores = beforeUpdates;
        }

        internal EmrAttachmentUpdateBehaviorListEv(CommonParam param, List<EMR_ATTACHMENT> data, List<EMR_ATTACHMENT> beforeUpdates)
            : base(param)
        {
            this.entity = data;
            this.befores = beforeUpdates;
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
                List<EMR_ATTACHMENT> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                if (IsNotNullOrEmpty(this.befores))
                {
                    listRaw = this.befores;
                }
                else
                {
                    valid = valid && EmrAttachmentCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                }
                valid = valid && EmrAttachmentCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrAttachmentCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    if (!DAOWorker.EmrAttachmentDAO.UpdateList(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrAttachment__SuaThatBai);
                        throw new Exception("Sua EMR_ATTACHMENT that bai");
                    }
                    result = true;
                    this.recentAttachments.AddRange(listRaw);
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
                if (IsNotNullOrEmpty(this.recentAttachments))
                {
                    if (!DAOWorker.EmrAttachmentDAO.UpdateList(this.recentAttachments))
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
