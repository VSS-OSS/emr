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
    class EmrRecordTypeUpdateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_RECORD_TYPE> recentRecordTypes = new List<EMR_RECORD_TYPE>();
        private List<EMR_RECORD_TYPE> entity;
        private List<EMR_RECORD_TYPE> befores;
        private bool isRun = false;

        internal EmrRecordTypeUpdateBehaviorListEv(List<EMR_RECORD_TYPE> data, List<EMR_RECORD_TYPE> beforeUpdates)
            : base()
        {
            this.entity = data;
            this.befores = beforeUpdates;
        }

        internal EmrRecordTypeUpdateBehaviorListEv(CommonParam param, List<EMR_RECORD_TYPE> data, List<EMR_RECORD_TYPE> beforeUpdates)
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
                List<EMR_RECORD_TYPE> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                if (IsNotNullOrEmpty(this.befores))
                {
                    listRaw = this.befores;
                }
                else
                {
                    valid = valid && EmrRecordTypeCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                }
                valid = valid && EmrRecordTypeCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrRecordTypeCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (var data in this.entity)
                    {
                        valid = valid && EmrRecordTypeCheckVerifyExistsCode.Verify(param, data.RECORD_TYPE_CODE, data.ID);
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrRecordTypeDAO.UpdateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrRecordType__SuaThatBai);
                            throw new Exception("Sua EMR_RECORD_TYPE that bai");
                        }
                        result = true;
                        this.recentRecordTypes.AddRange(listRaw);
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
