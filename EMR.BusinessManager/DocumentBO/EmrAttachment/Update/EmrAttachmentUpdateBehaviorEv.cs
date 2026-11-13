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
    class EmrAttachmentUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_ATTACHMENT> recentAttachments = new List<EMR_ATTACHMENT>();
        private EMR_ATTACHMENT entity;
        private EMR_ATTACHMENT before;
        private bool isRun = false;

        internal EmrAttachmentUpdateBehaviorEv(EMR_ATTACHMENT data, EMR_ATTACHMENT beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrAttachmentUpdateBehaviorEv(CommonParam param, EMR_ATTACHMENT data, EMR_ATTACHMENT beforeUpdate)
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
                EMR_ATTACHMENT raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before == null)
                {
                    valid = valid && EmrAttachmentCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                else
                {
                    raw = this.before;
                }
                valid = valid && EmrAttachmentCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrAttachmentCheckVerifyIsUnlock.Verify(param, raw);
                if (valid)
                {
                    if (!DAOWorker.EmrAttachmentDAO.Update(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrAttachment__SuaThatBai);
                        throw new Exception("Sua EMR_ATTACHMENT that bai");
                    }
                    result = true;
                    this.recentAttachments.Add(raw);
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
