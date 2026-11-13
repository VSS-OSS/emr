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

namespace EMR.BusinessManager.DocumentBO.EmrOfflineSign.ChangeLock.Lock
{
    class EmrOfflineSignLockBehaviorId : BusinessBase, IExecute
    {
        private EMR_OFFLINE_SIGN recentOfflineSign;
        private long entity;
        private bool isRun = false;

        internal EmrOfflineSignLockBehaviorId(long data)
            : base()
        {
            this.entity = data;
        }

        internal EmrOfflineSignLockBehaviorId(CommonParam param, long data)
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
                    resultData = this.recentOfflineSign;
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
                valid = valid && IsGreaterThanZero(this.entity);
                valid = valid && EmrOfflineSignCheckVerifyId.Verify(param, this.entity, ref raw);
                valid = valid && EmrOfflineSignCheckVerifyIsUnlock.Verify(param, raw);
                if (valid)
                {
                    raw.IS_ACTIVE = IMSys.DbConfig.EMR_RS.COMMON.IS_ACTIVE__FALSE;
                    if (!DAOWorker.EmrOfflineSignDAO.Update(raw))
                    {
                        throw new Exception("Khoa EMR_OFFLINE_SIGN that bai");
                    }
                    result = true;
                    this.recentOfflineSign = raw;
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

        }
    }
}
