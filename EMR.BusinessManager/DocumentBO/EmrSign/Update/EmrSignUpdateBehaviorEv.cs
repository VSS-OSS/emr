using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrSign;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.BusinessManager.EventLogUtil;
using EMR.GetManager.GetDocumentBO;

namespace EMR.BusinessManager.DocumentBO.EmrSign.Update
{
    class EmrSignUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_SIGN> recentSigns = new List<EMR_SIGN>();
        private EMR_SIGN entity;
        private EMR_SIGN before;
        private bool isRun = false;

        internal EmrSignUpdateBehaviorEv(EMR_SIGN data, EMR_SIGN beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrSignUpdateBehaviorEv(CommonParam param, EMR_SIGN data, EMR_SIGN beforeUpdate)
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
                EMR_SIGN raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before == null)
                {
                    valid = valid && EmrSignCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                else
                {
                    raw = this.before;
                }
                valid = valid && EmrSignCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrSignCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyIsUnSigned.Verify(param, raw);
                if (valid)
                {
                    if (!DAOWorker.EmrSignDAO.Update(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrSign__SuaThatBai);
                        throw new Exception("Sua EMR_SIGN that bai");
                    }
                    result = true;
                    this.recentSigns.Add(raw);

                    EMR_DOCUMENT document = new GetDocumentBusiness().Get<EMR_DOCUMENT>(raw.DOCUMENT_ID);
                    EmrSignLog.Edit(document, new List<EMR_SIGN> { raw }, new List<EMR_SIGN> { this.entity }, LibraryEventLog.EventLog.Enum.EmrSignEventLogUpdate);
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
                if (IsNotNullOrEmpty(this.recentSigns))
                {
                    if (!DAOWorker.EmrSignDAO.UpdateList(this.recentSigns))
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
