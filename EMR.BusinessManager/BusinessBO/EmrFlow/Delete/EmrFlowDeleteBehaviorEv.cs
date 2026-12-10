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
using EMR.CheckBusiness.EmrTreatment;

namespace EMR.BusinessManager.BusinessBO.EmrFlow.Delete
{
    class EmrFlowDeleteBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_FLOW> recentFlows = new List<EMR_FLOW>();
        private EMR_FLOW entity;
        private bool isRun = false;

        internal EmrFlowDeleteBehaviorEv(EMR_FLOW data)
            : base()
        {
            this.entity = data;
        }

        internal EmrFlowDeleteBehaviorEv(CommonParam param, EMR_FLOW data)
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
                valid = valid && EmrFlowCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                valid = valid && EmrFlowCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrFlowCheckVerifyIsCreator.Verify(param, raw);

                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_FLOW, EMR_FLOW>();
                    EMR_FLOW before = AutoMapper.Mapper.Map<EMR_FLOW>(raw);

                    if (!DAOWorker.EmrFlowDAO.Delete(raw))
                    {
                        throw new Exception("Xoa EMR_FLOW that bai");
                    }
                    result = true;
                    this.recentFlows.Add(before);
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
                if (IsNotNullOrEmpty(this.recentFlows))
                {
                    if (!DAOWorker.EmrFlowDAO.UpdateList(this.recentFlows))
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
