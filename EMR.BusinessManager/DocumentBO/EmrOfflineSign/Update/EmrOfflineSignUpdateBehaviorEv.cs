using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrOfflineSign;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.DocumentBO.EmrOfflineSign.Update
{
    class EmrOfflineSignUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_OFFLINE_SIGN> recentOfflineSigns = new List<EMR_OFFLINE_SIGN>();
        private EMR_OFFLINE_SIGN entity;
        private EMR_OFFLINE_SIGN before;
        private bool isRun = false;

        internal EmrOfflineSignUpdateBehaviorEv(EMR_OFFLINE_SIGN data, EMR_OFFLINE_SIGN beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrOfflineSignUpdateBehaviorEv(CommonParam param, EMR_OFFLINE_SIGN data, EMR_OFFLINE_SIGN beforeUpdate)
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
                EMR_OFFLINE_SIGN raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before == null)
                {
                    valid = valid && EmrOfflineSignCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                else
                {
                    raw = this.before;
                }
                valid = valid && EmrOfflineSignCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrOfflineSignCheckVerifyIsUnlock.Verify(param, raw);
                if (valid)
                {
                    if (!DAOWorker.EmrOfflineSignDAO.Update(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrOfflineSign__SuaThatBai);
                        throw new Exception("Sua EMR_OFFLINE_SIGN that bai");
                    }
                    result = true;
                    this.recentOfflineSigns.Add(raw);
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
                if (IsNotNullOrEmpty(this.recentOfflineSigns))
                {
                    if (!DAOWorker.EmrOfflineSignDAO.UpdateList(this.recentOfflineSigns))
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
