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

namespace EMR.BusinessManager.BusinessBO.EmrFlow.Create
{
    class EmrFlowCreateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_FLOW> recentFlows = new List<EMR_FLOW>();
        private List<EMR_FLOW> entity;
        private bool isRun = false;

        internal EmrFlowCreateBehaviorListEv(List<EMR_FLOW> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrFlowCreateBehaviorListEv(CommonParam param, List<EMR_FLOW> data)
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
                valid = valid && EmrFlowCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (EMR_FLOW data in this.entity)
                    {
                        //valid = valid && EmrFlowCheckVerifyExistsCode.Verify(param, data.FLOW_CODE, null);
                        valid = valid && EmrFlowCheckVerifyExistsNumOrder.Verify(param, data.NUM_ORDER, data.BUSINESS_ID, null);
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrFlowDAO.CreateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrFlow__TaoThatBai);
                            throw new Exception("Tao EMR_FLOW that bai");
                        }
                        result = true;
                        this.recentFlows.AddRange(this.entity);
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
                if (IsNotNullOrEmpty(this.recentFlows))
                {
                    if (!DAOWorker.EmrFlowDAO.TruncateList(this.recentFlows))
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
