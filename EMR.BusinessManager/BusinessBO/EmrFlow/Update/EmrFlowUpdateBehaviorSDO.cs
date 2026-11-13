using EMR.CheckBusiness.EmrFlow;
using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetBusinessBO.EmrSignerFlow.Ev;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.BusinessBO.EmrFlow.Update
{
    public class EmrFlowUpdateBehaviorSDO : BusinessBase, IExecute
    {
        private List<EMR_FLOW> recentFlows = new List<EMR_FLOW>();
        private EmrFlowTempSDO entity;
        private bool isRun = false;

        internal EmrFlowUpdateBehaviorSDO(EmrFlowTempSDO data)
            : base()
        {
            this.entity = data;
        }

        internal EmrFlowUpdateBehaviorSDO(CommonParam param, EmrFlowTempSDO data)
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
                valid = valid && IsNotNull(this.entity.EmrFlow);
                valid = valid && EmrFlowCheckVerifyId.Verify(param, this.entity.EmrFlow.ID, ref raw);
                valid = valid && EmrFlowCheckVerifyValidData.Verify(param, this.entity.EmrFlow);
                valid = valid && EmrFlowCheckVerifyIsUnlock.Verify(param, raw);
                if (valid)
                {
                    if (!DAOWorker.EmrFlowDAO.Update(this.entity.EmrFlow))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrFlow__SuaThatBai);
                        throw new Exception("Sua EMR_FLOW that bai");
                    }

                    if (this.entity.flowIdTemp.HasValue)
                    {
                        var tempSO = new EmrSignerFlowSO();
                        tempSO.listEmrSignerFlowExpression.Add(o => o.FLOW_ID == this.entity.flowIdTemp.Value); 
                        var signerTemps = DAOWorker.EmrSignerFlowDAO.Get(tempSO, param);
                        var currentSO = new EmrSignerFlowSO();
                        currentSO.listEmrSignerFlowExpression.Add(o => o.FLOW_ID == this.entity.EmrFlow.ID);
                        var currentSigners = DAOWorker.EmrSignerFlowDAO.Get(currentSO, param); 
                        var existedSignerIds = new HashSet<long>(currentSigners.Select(o => o.SIGNER_ID) ?? new List<long>()); 
                        if (signerTemps != null && signerTemps.Count > 0)
                        {
                            foreach (var signer in signerTemps)
                            {
                                if (existedSignerIds.Contains(signer.SIGNER_ID))
                                    continue;

                                var newSigner = new EMR_SIGNER_FLOW
                                {
                                    FLOW_ID = this.entity.EmrFlow.ID,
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
