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
using EMR.CheckBusiness.EmrTreatment;

namespace EMR.BusinessManager.RecordBO.EmrRecordType.Delete
{
    class EmrRecordTypeDeleteBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_RECORD_TYPE> recentRecordTypes = new List<EMR_RECORD_TYPE>();
        private EMR_RECORD_TYPE entity;
        private bool isRun = false;

        internal EmrRecordTypeDeleteBehaviorEv(EMR_RECORD_TYPE data)
            : base()
        {
            this.entity = data;
        }

        internal EmrRecordTypeDeleteBehaviorEv(CommonParam param, EMR_RECORD_TYPE data)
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
                valid = valid && EmrRecordTypeCheckVerifyIsUnlock.Verify(param, raw);

                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_RECORD_TYPE, EMR_RECORD_TYPE>();
                    EMR_RECORD_TYPE before = AutoMapper.Mapper.Map<EMR_RECORD_TYPE>(raw);

                    if (!DAOWorker.EmrRecordTypeDAO.Delete(raw))
                    {
                        throw new Exception("Xoa EMR_RECORD_TYPE that bai");
                    }
                    result = true;
                    this.recentRecordTypes.Add(before);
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
