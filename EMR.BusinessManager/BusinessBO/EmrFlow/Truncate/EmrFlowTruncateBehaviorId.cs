using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrFlow;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.BusinessBO.EmrFlow.Truncate
{
    class EmrFlowTruncateBehaviorId : BusinessBase, IExecute
    {
        private long entity;
        private bool isRun = false;

        internal EmrFlowTruncateBehaviorId(long data)
            : base()
        {
            this.entity = data;
        }

        internal EmrFlowTruncateBehaviorId(CommonParam param, long data)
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
                EMR_FLOW raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrFlowCheckVerifyId.Verify(param, this.entity, ref raw);
                valid = valid && EmrFlowCheckVerifyIsUnlock.Verify(param, raw);
                // TK-328: api/EmrFlow/Delete chạy vào nhánh này - chỉ người tạo được xóa (kiểm tra trước cả xóa mềm 34483)
                valid = valid && EmrFlowCheckVerifyIsCreator.Verify(param, raw);
                // 34483: thứ tự ký đã gán người ký (EMR_SIGNER_FLOW) hoặc đã dùng trong văn bản (EMR_SIGN) thì xóa mềm
                // (IS_DELETE = 1, IS_ACTIVE = 0): giữ lịch sử ký, văn bản đang chờ ký theo thứ tự này vẫn ký tiếp được;
                // chưa dùng thì xóa hẳn như cũ
                if (valid && !EmrFlowCheckVerifyConstraint.Verify(new CommonParam(), raw.ID))
                {
                    raw.IS_ACTIVE = IMSys.DbConfig.EMR_RS.COMMON.IS_ACTIVE__FALSE;
                    raw.IS_DELETE = 1;
                    if (!DAOWorker.EmrFlowDAO.Update(raw))
                    {
                        throw new Exception("Xoa mem EMR_FLOW that bai");
                    }
                    return true;
                }
                valid = valid && EmrFlowCheckVerifyConstraint.Verify(param, raw.ID);
                if (valid)
                {
                    if (!DAOWorker.EmrFlowDAO.Truncate(raw))
                    {
                        throw new Exception("Xoa EMR_FLOW that bai");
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
