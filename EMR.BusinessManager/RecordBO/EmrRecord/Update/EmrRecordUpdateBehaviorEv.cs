using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrRecord;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.RecordBO.EmrRecord.Update
{
    class EmrRecordUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_RECORD> recentRecords = new List<EMR_RECORD>();
        private EMR_RECORD entity;
        private EMR_RECORD before;
        private bool isRun = false;

        internal EmrRecordUpdateBehaviorEv(EMR_RECORD data, EMR_RECORD beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrRecordUpdateBehaviorEv(CommonParam param, EMR_RECORD data, EMR_RECORD beforeUpdate)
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
                EMR_RECORD raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before == null)
                {
                    valid = valid && EmrRecordCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                else
                {
                    raw = this.before;
                }
                valid = valid && EmrRecordCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrRecordCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrRecordCheckVerifyExistsCode.Verify(param, this.entity.RECORD_CODE, this.entity.ID);
                if (valid)
                {
                    if (!DAOWorker.EmrRecordDAO.Update(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrRecord__SuaThatBai);
                        throw new Exception("Sua EMR_RECORD that bai");
                    }
                    result = true;
                    this.recentRecords.Add(raw);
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
                if (IsNotNullOrEmpty(this.recentRecords))
                {
                    if (!DAOWorker.EmrRecordDAO.UpdateList(this.recentRecords))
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
