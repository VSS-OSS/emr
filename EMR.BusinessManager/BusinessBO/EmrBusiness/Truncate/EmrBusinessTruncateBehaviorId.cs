using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrBusiness;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.BusinessBO.EmrBusiness.Truncate
{
    class EmrBusinessTruncateBehaviorId : BusinessBase, IExecute
    {
        private long entity;
        private bool isRun = false;

        internal EmrBusinessTruncateBehaviorId(long data)
            : base()
        {
            this.entity = data;
        }

        internal EmrBusinessTruncateBehaviorId(CommonParam param, long data)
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
                EMR_BUSINESS raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrBusinessCheckVerifyId.Verify(param, this.entity, ref raw);
                valid = valid && EmrBusinessCheckVerifyIsUnlock.Verify(param, raw);
                // TK-328: api/EmrBusiness/Delete chạy vào nhánh này - chỉ người tạo được xóa
                valid = valid && EmrBusinessCheckVerifyIsCreator.Verify(param, raw);
                valid = valid && EmrBusinessCheckVerifyConstraint.Verify(param, raw.ID);
                if (valid)
                {
                    if (!DAOWorker.EmrBusinessDAO.Truncate(raw))
                    {
                        throw new Exception("Xoa EMR_BUSINESS that bai");
                    }
                    result = true;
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
