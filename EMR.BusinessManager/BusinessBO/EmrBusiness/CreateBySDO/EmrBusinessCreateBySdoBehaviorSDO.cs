using EMR.CheckBusiness.EmrBusiness;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetBusinessBO;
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

namespace EMR.BusinessManager.BusinessBO.EmrBusiness.CreateBySDO
{
    class EmrBusinessCreateBySdoBehaviorSDO: BusinessBase, IExecute
    {
        private EMR_BUSINESS recentBusiness;

        private EmrBusinessCreateSDO data;
        private bool isRun = false;

        private IExecute emrBusinessCreate;
        private IExecute emrSignerFlowCreate;
        private IExecute emrFlowCreate;

        internal EmrBusinessCreateBySdoBehaviorSDO(EmrBusinessCreateSDO sdo)
            : base()
        {
            this.data = sdo;
        }

        internal EmrBusinessCreateBySdoBehaviorSDO(CommonParam param, EmrBusinessCreateSDO sdo)
            : base(param)
        {
            this.data = sdo;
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
                    resultData = this.recentBusiness;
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
                valid = valid && IsNotNull(this.data);
                valid = valid && EmrBusinessCheckVerifyValidData.Verify(param, this.data);
                valid = valid && EmrBusinessCheckVerifyDuplicate.Verify(param, this.data.EmrFlows);
                if (valid)
                {
                    this.ProcessEmrBusiness();

                    this.ProcessSignerFlow();

                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                this.RollbackData();
                result = false;
            }
            return result;
        }

        private void ProcessEmrBusiness()
        {
            EMR_BUSINESS business = new EMR_BUSINESS();
            business.BUSINESS_CODE = data.BusinessCode;
            business.BUSINESS_NAME = data.BusinessName;
            this.emrBusinessCreate = new BusinessBusinessObject(param).CreateBehavior<EMR_BUSINESS>(business);
            if (this.emrBusinessCreate == null || !this.emrBusinessCreate.Run())
            {
                throw new Exception("Tao EMR_BUSINESS that bai");
            }
            this.recentBusiness = new GetBusinessBusiness().Get<EMR_BUSINESS>(business.ID); ;
        }

        private void ProcessSignerFlow()
        {
            List<EMR_SIGNER_FLOW> lstSigerFlow = new List<EMR_SIGNER_FLOW>();

            foreach (EmrFlowCreateSDO sdo in data.EmrFlows)
            {
                EMR_FLOW flowCreate = new EMR_FLOW();
                flowCreate.FLOW_CODE = sdo.FlowCode;
                flowCreate.FLOW_NAME = sdo.FlowName;
                flowCreate.NUM_ORDER = sdo.NumOrder;
                flowCreate.ROOM_CODE = sdo.RoomCode;
                flowCreate.ROOM_NAME = sdo.RoomName;
                flowCreate.ROOM_TYPE_CODE = sdo.RoomTypeCode;
                flowCreate.BUSINESS_ID = this.recentBusiness.ID;
                this.emrFlowCreate = new BusinessBusinessObject(param).CreateBehavior<EMR_FLOW>(flowCreate);
                if (this.emrFlowCreate == null || !this.emrFlowCreate.Run())
                {
                    throw new Exception("Tao EMR_FLOW that bai");
                }
                if (flowCreate != null)
                {
                    foreach (var sigerId in sdo.SignerIds)
                    {
                        EMR_SIGNER_FLOW SigerFlow = new EMR_SIGNER_FLOW();
                        SigerFlow.FLOW_ID = flowCreate.ID;
                        SigerFlow.SIGNER_ID = sigerId;
                        lstSigerFlow.Add(SigerFlow);
                    }
                }
            }

            this.emrSignerFlowCreate = new BusinessBusinessObject(param).CreateBehavior<EMR_SIGNER_FLOW>(lstSigerFlow);
            if (this.emrSignerFlowCreate == null || !this.emrSignerFlowCreate.Run())
            {
                throw new Exception("Tao EMR_SIGNER_FLOW that bai");
            }
        }

        void IExecute.Rollback()
        {

        }

        private void RollbackData()
        {
            try
            {
                if (this.emrBusinessCreate != null) this.emrBusinessCreate.Rollback();
                if (this.emrFlowCreate != null) this.emrFlowCreate.Rollback();
                if (this.emrSignerFlowCreate != null) this.emrSignerFlowCreate.Rollback();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
