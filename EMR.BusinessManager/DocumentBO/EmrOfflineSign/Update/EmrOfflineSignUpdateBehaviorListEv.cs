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
    class EmrOfflineSignUpdateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_OFFLINE_SIGN> recentOfflineSigns = new List<EMR_OFFLINE_SIGN>();
        private List<EMR_OFFLINE_SIGN> entity;
        private List<EMR_OFFLINE_SIGN> befores;
        private bool isRun = false;

        internal EmrOfflineSignUpdateBehaviorListEv(List<EMR_OFFLINE_SIGN> data, List<EMR_OFFLINE_SIGN> beforeUpdates)
            : base()
        {
            this.entity = data;
            this.befores = beforeUpdates;
        }

        internal EmrOfflineSignUpdateBehaviorListEv(CommonParam param, List<EMR_OFFLINE_SIGN> data, List<EMR_OFFLINE_SIGN> beforeUpdates)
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
                List<EMR_OFFLINE_SIGN> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                if (IsNotNullOrEmpty(this.befores))
                {
                    listRaw = this.befores;
                }
                else
                {
                    valid = valid && EmrOfflineSignCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                }
                valid = valid && EmrOfflineSignCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrOfflineSignCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    if (!DAOWorker.EmrOfflineSignDAO.UpdateList(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrOfflineSign__SuaThatBai);
                        throw new Exception("Sua EMR_OFFLINE_SIGN that bai");
                    }
                    result = true;
                    this.recentOfflineSigns.AddRange(listRaw);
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
