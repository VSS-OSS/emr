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

namespace EMR.BusinessManager.EmrSignFlowUserBO.EmrSignFlowUser.Delete
{
    class EmrSignFlowUserDeleteBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_SIGN_FLOW_USER> recentDatas = new List<EMR_SIGN_FLOW_USER>();
        private EMR_SIGN_FLOW_USER entity;
        private bool isRun = false;

        internal EmrSignFlowUserDeleteBehaviorEv(EMR_SIGN_FLOW_USER data)
            : base()
        {
            this.entity = data;
        }

        internal EmrSignFlowUserDeleteBehaviorEv(CommonParam param, EMR_SIGN_FLOW_USER data)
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
                EMR_SIGN_FLOW_USER raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrSignFlowUserCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                valid = valid && EmrSignFlowUserCheckVerifyIsUnlock.Verify(param, raw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_SIGN_FLOW_USER, EMR_SIGN_FLOW_USER>();
                    EMR_SIGN_FLOW_USER before = AutoMapper.Mapper.Map<EMR_SIGN_FLOW_USER>(raw);

                    if (!DAOWorker.EmrSignFlowUserDAO.Delete(raw))
                    {
                        throw new Exception("Xoa EMR_SIGN_FLOW_USER that bai");
                    }
                    result = true;
                    this.recentDatas.Add(before);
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
