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

namespace EMR.BusinessManager.RecordBO.EmrRecordType.Create
{
    class EmrRecordTypeCreateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_RECORD_TYPE> recentRecordTypes = new List<EMR_RECORD_TYPE>();
        private List<EMR_RECORD_TYPE> entity;
        private bool isRun = false;

        internal EmrRecordTypeCreateBehaviorListEv(List<EMR_RECORD_TYPE> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrRecordTypeCreateBehaviorListEv(CommonParam param, List<EMR_RECORD_TYPE> data)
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
                valid = valid && EmrRecordTypeCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (var data in this.entity)
                    {
                        valid = valid && EmrRecordTypeCheckVerifyExistsCode.Verify(param, data.RECORD_TYPE_CODE, null);
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrRecordTypeDAO.CreateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrRecordType__TaoThatBai);
                            throw new Exception("Tao EMR_RECORD_TYPE that bai");
                        }
                        result = true;
                        this.recentRecordTypes.AddRange(this.entity);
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
                if (IsNotNullOrEmpty(this.recentRecordTypes))
                {
                    if (!DAOWorker.EmrRecordTypeDAO.TruncateList(this.recentRecordTypes))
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
