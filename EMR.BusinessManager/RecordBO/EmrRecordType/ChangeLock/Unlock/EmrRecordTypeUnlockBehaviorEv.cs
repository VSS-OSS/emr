using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrRecordType;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.RecordBO.EmrRecordType.ChangeLock.Unlock
{
    class EmrRecordTypeUnlockBehaviorEv : BusinessBase, IExecute
    {
        private EMR_RECORD_TYPE entity;
        private bool isRun = false;

        internal EmrRecordTypeUnlockBehaviorEv(EMR_RECORD_TYPE data)
            : base()
        {
            this.entity = data;
        }

        internal EmrRecordTypeUnlockBehaviorEv(CommonParam param, EMR_RECORD_TYPE data)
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
                EMR_RECORD_TYPE raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrRecordTypeCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                valid = valid && EmrRecordTypeCheckVerifyIsLock.Verify(param, raw);
                if (valid)
                {
                    raw.IS_ACTIVE = IMSys.DbConfig.EMR_RS.COMMON.IS_ACTIVE__TRUE;
                    if (!DAOWorker.EmrRecordTypeDAO.Update(raw))
                    {
                        throw new Exception("Mo khoa EMR_RECORD_TYPE that bai");
                    }
                    result = true;
                    this.entity.IS_ACTIVE = raw.IS_ACTIVE;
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
