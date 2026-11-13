using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrSignerFlow;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.BusinessBO.EmrSignerFlow.Delete
{
    class EmrSignerFlowDeleteBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_SIGNER_FLOW> recentSignerFlows = new List<EMR_SIGNER_FLOW>();
        private List<EMR_SIGNER_FLOW> entity;
        private bool isRun = false;

        internal EmrSignerFlowDeleteBehaviorListEv(List<EMR_SIGNER_FLOW> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrSignerFlowDeleteBehaviorListEv(CommonParam param, List<EMR_SIGNER_FLOW> data)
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
                List<EMR_SIGNER_FLOW> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                valid = valid && EmrSignerFlowCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                valid = valid && EmrSignerFlowCheckVerifyIsUnlock.Verify(param, listRaw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_SIGNER_FLOW, EMR_SIGNER_FLOW>();
                    List<EMR_SIGNER_FLOW> befores = AutoMapper.Mapper.Map<List<EMR_SIGNER_FLOW>>(listRaw);

                    if (!DAOWorker.EmrSignerFlowDAO.DeleteList(listRaw))
                    {
                        throw new Exception("Xoa EMR_SIGNER_FLOW that bai");
                    }
                    result = true;
                    this.recentSignerFlows.AddRange(befores);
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
                if (IsNotNullOrEmpty(this.recentSignerFlows))
                {
                    if (!DAOWorker.EmrSignerFlowDAO.UpdateList(this.recentSignerFlows))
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
