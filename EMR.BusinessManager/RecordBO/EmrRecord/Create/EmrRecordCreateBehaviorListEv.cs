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

namespace EMR.BusinessManager.RecordBO.EmrRecord.Create
{
    class EmrRecordCreateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_RECORD> recentRecords = new List<EMR_RECORD>();
        private List<EMR_RECORD> entity;
        private bool isRun = false;

        internal EmrRecordCreateBehaviorListEv(List<EMR_RECORD> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrRecordCreateBehaviorListEv(CommonParam param, List<EMR_RECORD> data)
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
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrRecordCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (EMR_RECORD data in this.entity)
                    {
                        valid = valid && EmrRecordCheckVerifyExistsCode.Verify(param, data.RECORD_CODE, null);
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrRecordDAO.CreateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrRecord__TaoThatBai);
                            throw new Exception("Tao EMR_RECORD that bai");
                        }
                        result = true;
                        this.recentRecords.AddRange(this.entity);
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
                    if (!DAOWorker.EmrRecordDAO.TruncateList(this.recentRecords))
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
