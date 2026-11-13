using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Core;
using Inventec.Backend.MANAGER;
using EMR.CheckBusiness.EmrFlow;
using EMR.GetManager.GetBusinessBO.EmrSignerFlow.Ev;
using EMR.DAO.StagingObject;

namespace EMR.BusinessManager.BusinessBO.EmrFlow.Create
{
    public class EmrFlowCreateBehaviorSDO : BusinessBase, IExecute
    {
        private List<EMR_FLOW> recentFlows = new List<EMR_FLOW>();
        private EmrFlowTempSDO entity;
        private bool isRun = false;

        internal EmrFlowCreateBehaviorSDO(EmrFlowTempSDO data)
            : base()
        {
            this.entity = data;
        }

        internal EmrFlowCreateBehaviorSDO(CommonParam param, EmrFlowTempSDO data)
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
                valid = valid && IsNotNull(this.entity.EmrFlow);
                valid = valid && EmrFlowCheckVerifyValidData.Verify(param, this.entity.EmrFlow);
                if (valid)
                {
                    if (!DAOWorker.EmrFlowDAO.Create(this.entity.EmrFlow))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrFlow__TaoThatBai);
                        throw new Exception("Tao EMR_FLOW that bai");
                    }

                    long newFlowId = this.entity.EmrFlow.ID;
                    if (this.entity.flowIdTemp.HasValue)
                    {
                        var tempSO = new EmrSignerFlowSO();
                        tempSO.listEmrSignerFlowExpression.Add(o => o.FLOW_ID == this.entity.flowIdTemp.Value);
                        var signerTemps = DAOWorker.EmrSignerFlowDAO.Get(tempSO, param);
                        if (signerTemps != null && signerTemps.Count > 0)
                        {
                            foreach (var signer in signerTemps)
                            {
                                EMR_SIGNER_FLOW newSigner = new EMR_SIGNER_FLOW
                                {
                                    FLOW_ID = newFlowId,
                                    SIGNER_ID = signer.SIGNER_ID,
                                    IS_ACTIVE = 1
                                };

                                if (!DAOWorker.EmrSignerFlowDAO.Create(newSigner))
                                {
                                    throw new Exception("Tao EMR_SIGNER_FLOW that bai");
                                }
                            }
                        }
                    }

                    result = true;
                    this.recentFlows.Add(this.entity.EmrFlow);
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
