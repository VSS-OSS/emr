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
    class EmrRecordUpdateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_RECORD> recentRecords = new List<EMR_RECORD>();
        private List<EMR_RECORD> entity;
        private List<EMR_RECORD> befores;
        private bool isRun = false;

        internal EmrRecordUpdateBehaviorListEv(List<EMR_RECORD> data, List<EMR_RECORD> beforeUpdates)
            : base()
        {
            this.entity = data;
            this.befores = beforeUpdates;
        }

        internal EmrRecordUpdateBehaviorListEv(CommonParam param, List<EMR_RECORD> data, List<EMR_RECORD> beforeUpdates)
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
                List<EMR_RECORD> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                if (IsNotNullOrEmpty(this.befores))
                {
                    listRaw = this.befores;
                }
                else
                {
                    valid = valid && EmrRecordCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                }
                valid = valid && EmrRecordCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrRecordCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (EMR_RECORD data in this.entity)
                    {
                        valid = valid && EmrRecordCheckVerifyExistsCode.Verify(param, data.RECORD_CODE, data.ID);
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrRecordDAO.UpdateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrRecord__SuaThatBai);
                            throw new Exception("Sua EMR_RECORD that bai");
                        }
                        result = true;
                        this.recentRecords.AddRange(listRaw);
                    }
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
