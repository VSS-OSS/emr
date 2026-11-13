using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrRecordData;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.RecordBO.EmrRecordData.Update
{
    class EmrRecordDataUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_RECORD_DATA> recentRecordDatas = new List<EMR_RECORD_DATA>();
        private EMR_RECORD_DATA entity;
        private EMR_RECORD_DATA before;
        private bool isRun = false;

        internal EmrRecordDataUpdateBehaviorEv(EMR_RECORD_DATA data, EMR_RECORD_DATA beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrRecordDataUpdateBehaviorEv(CommonParam param, EMR_RECORD_DATA data, EMR_RECORD_DATA beforeUpdate)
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
                EMR_RECORD_DATA raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before == null)
                {
                    valid = valid && EmrRecordDataCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                else
                {
                    raw = this.before;
                }
                valid = valid && EmrRecordDataCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrRecordDataCheckVerifyIsUnlock.Verify(param, raw);
                if (valid)
                {
                    if (!DAOWorker.EmrRecordDataDAO.Update(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrRecordData__SuaThatBai);
                        throw new Exception("Sua EMR_RECORD_DATA that bai");
                    }
                    result = true;
                    this.recentRecordDatas.Add(raw);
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
                if (IsNotNullOrEmpty(this.recentRecordDatas))
                {
                    if (!DAOWorker.EmrRecordDataDAO.UpdateList(this.recentRecordDatas))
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
