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
using EMR.CheckBusiness.EmrTreatment;

namespace EMR.BusinessManager.RecordBO.EmrRecord.Delete
{
    class EmrRecordDeleteBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_RECORD> recentRecords = new List<EMR_RECORD>();
        private EMR_RECORD entity;
        private bool isRun = false;

        internal EmrRecordDeleteBehaviorEv(EMR_RECORD data)
            : base()
        {
            this.entity = data;
        }

        internal EmrRecordDeleteBehaviorEv(CommonParam param, EMR_RECORD data)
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
                EMR_RECORD raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrRecordCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                valid = valid && EmrRecordCheckVerifyIsUnlock.Verify(param, raw);

                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_RECORD, EMR_RECORD>();
                    EMR_RECORD before = AutoMapper.Mapper.Map<EMR_RECORD>(raw);

                    if (!DAOWorker.EmrRecordDAO.Delete(raw))
                    {
                        throw new Exception("Xoa EMR_RECORD that bai");
                    }
                    result = true;
                    this.recentRecords.Add(before);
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
