using EMR.CheckBusiness.EmrSignOrder;
using EMR.CheckBusiness.EmrSignTemp;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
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

namespace EMR.BusinessManager.SignTempBO.EmrSignTemp.Create
{
    class EmrSignTempCreateBehaviorSDO : BusinessBase, IExecute
    {
        private EMR_SIGN_TEMP recentSignTemp;

        private EmrSignTempSDO data;
        private bool isRun = false;

        private IExecute emrSignTempCreate;
        private IExecute emrSignOrderCreate;

        internal EmrSignTempCreateBehaviorSDO(EmrSignTempSDO sdo)
            : base()
        {
            this.data = sdo;
        }

        internal EmrSignTempCreateBehaviorSDO(CommonParam param, EmrSignTempSDO sdo)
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
                    resultData = this.recentSignTemp;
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
                valid = valid && EmrSignTempCheckVerifyValidData.Verify(param, this.data);
                valid = valid && EmrSignTempCheckVerifyExistsCode.VerifyPlus(param, this.data.SignTempCode, null);
                valid = valid && EmrSignOrderCheckVerifyDuplicate.Verify(param, this.data.SignOrders);
                if (valid)
                {

                    this.ProcessSignTemp();

                    this.ProcessSignOrder();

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

        private void ProcessSignTemp()
        {
            EMR_SIGN_TEMP temp = new EMR_SIGN_TEMP();
            temp.SIGN_TEMP_CODE = data.SignTempCode;
            temp.SIGN_TEMP_NAME = data.SignTempName;
            this.emrSignTempCreate = new SignTempBusinessObject(param).CreateBehavior<EMR_SIGN_TEMP>(temp);
            if (this.emrSignTempCreate == null || !this.emrSignTempCreate.Run())
            {
                throw new Exception("Tao EMR_SIGN_TEMP that bai");
            }

            this.recentSignTemp = temp;
        }

        private void ProcessSignOrder()
        {
            List<EMR_SIGN_ORDER> lstOrder = new List<EMR_SIGN_ORDER>();

            foreach (EmrSignOrderSDO sdo in data.SignOrders)
            {
                EMR_SIGN_ORDER order = new EMR_SIGN_ORDER();
                order.IS_PATIENT_SIGN = sdo.IsPatientSign ? (short?)Constant.IS_TRUE : null;
                order.SIGNER_ID = sdo.SignerId;
                order.NUM_ORDER = sdo.NumOrder;
                order.SIGN_TEMP_ID = this.recentSignTemp.ID;
                lstOrder.Add(order);
            }

            this.emrSignOrderCreate = new SignTempBusinessObject(param).CreateBehavior<EMR_SIGN_ORDER>(lstOrder);
            if (this.emrSignOrderCreate == null || !this.emrSignOrderCreate.Run())
            {
                throw new Exception("Tao EMR_SIGN_ORDER that bai");
            }

        }

        void IExecute.Rollback()
        {

        }

        private void RollbackData()
        {
            try
            {
                if (this.emrSignOrderCreate != null) this.emrSignOrderCreate.Rollback();
                if (this.emrSignTempCreate != null) this.emrSignTempCreate.Rollback();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
