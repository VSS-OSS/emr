using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrSignFlowUser;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.EmrSignFlowUserBO.EmrSignFlowUser.Update
{
    class EmrSignFlowUserUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_SIGN_FLOW_USER> recentDatas = new List<EMR_SIGN_FLOW_USER>();
        private EMR_SIGN_FLOW_USER entity;
        private EMR_SIGN_FLOW_USER before;
        private bool isRun = false;

        internal EmrSignFlowUserUpdateBehaviorEv(EMR_SIGN_FLOW_USER data, EMR_SIGN_FLOW_USER beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrSignFlowUserUpdateBehaviorEv(CommonParam param, EMR_SIGN_FLOW_USER data, EMR_SIGN_FLOW_USER beforeUpdate)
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
                EMR_SIGN_FLOW_USER raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before == null)
                {
                    valid = valid && EmrSignFlowUserCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                else
                {
                    raw = this.before;
                }
                valid = valid && EmrSignFlowUserCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrSignFlowUserCheckVerifyIsUnlock.Verify(param, raw);
                if (valid)
                {
                    if (!DAOWorker.EmrSignFlowUserDAO.Update(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrSignFlowUser_CapNhatThatBai);
                        throw new Exception("Sua EMR_SIGN_FLOW_USER that bai");
                    }
                    result = true;
                    this.recentDatas.Add(raw);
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
                if (IsNotNullOrEmpty(this.recentDatas))
                {
                    if (!DAOWorker.EmrSignFlowUserDAO.UpdateList(this.recentDatas))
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
