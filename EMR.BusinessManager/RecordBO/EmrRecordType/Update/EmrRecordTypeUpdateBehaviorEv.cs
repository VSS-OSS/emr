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

namespace EMR.BusinessManager.RecordBO.EmrRecordType.Update
{
    class EmrRecordTypeUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_RECORD_TYPE> recentRecordTypes = new List<EMR_RECORD_TYPE>();
        private EMR_RECORD_TYPE entity;
        private EMR_RECORD_TYPE before;
        private bool isRun = false;

        internal EmrRecordTypeUpdateBehaviorEv(EMR_RECORD_TYPE data, EMR_RECORD_TYPE beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrRecordTypeUpdateBehaviorEv(CommonParam param, EMR_RECORD_TYPE data, EMR_RECORD_TYPE beforeUpdate)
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
                EMR_RECORD_TYPE raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before == null)
                {
                    valid = valid && EmrRecordTypeCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                else
                {
                    raw = this.before;
                }
                valid = valid && EmrRecordTypeCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrRecordTypeCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrRecordTypeCheckVerifyExistsCode.Verify(param, this.entity.RECORD_TYPE_CODE, raw.ID);
                if (valid)
                {
                    if (!DAOWorker.EmrRecordTypeDAO.Update(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrRecordType__SuaThatBai);
                        throw new Exception("Sua EMR_RECORD_TYPE that bai");
                    }
                    result = true;
                    this.recentRecordTypes.Add(raw);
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
                if (IsNotNullOrEmpty(this.recentRecordTypes))
                {
                    if (!DAOWorker.EmrRecordTypeDAO.UpdateList(this.recentRecordTypes))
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
