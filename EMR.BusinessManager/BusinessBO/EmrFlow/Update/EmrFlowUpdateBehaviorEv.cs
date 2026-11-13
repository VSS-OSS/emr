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

namespace EMR.BusinessManager.BusinessBO.EmrFlow.Update
{
    class EmrFlowUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_FLOW> recentFlows = new List<EMR_FLOW>();
        private EMR_FLOW entity;
        private EMR_FLOW before;
        private bool isRun = false;

        internal EmrFlowUpdateBehaviorEv(EMR_FLOW data, EMR_FLOW beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrFlowUpdateBehaviorEv(CommonParam param, EMR_FLOW data, EMR_FLOW beforeUpdate)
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
                EMR_FLOW raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before == null)
                {
                    valid = valid && EmrFlowCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                else
                {
                    raw = this.before;
                }
                valid = valid && EmrFlowCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrFlowCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrFlowCheckVerifyExistsNumOrder.Verify(param, this.entity.NUM_ORDER, this.entity.BUSINESS_ID, this.entity.ID);
                if (valid)
                {
                    if (!DAOWorker.EmrFlowDAO.Update(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrFlow__SuaThatBai);
                        throw new Exception("Sua EMR_FLOW that bai");
                    }
                    result = true;
                    this.recentFlows.Add(raw);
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
