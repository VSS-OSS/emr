using AutoMapper;
using EMR.CheckBusiness.EmrSignOrder;
using EMR.CheckBusiness.EmrSignTemp;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetSignTempBO;
using EMR.GetManager.GetSignTempBO.EmrSignOrder.Ev;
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

namespace EMR.BusinessManager.SignTempBO.EmrSignTemp.Update
{
    class EmrSignTempUpdateBehaviorSDO : BusinessBase, IExecute
    {
        private EMR_SIGN_TEMP recentSignTemp;
        private List<EMR_SIGN_ORDER> recentSignOrders;

        private EmrSignTempSDO data;
        private bool isRun = false;

        private IExecute emrSignTempUpdate;
        private IExecute emrSignOrderCreate;
        private IExecute emrSignOrderTruncate;

        internal EmrSignTempUpdateBehaviorSDO(EmrSignTempSDO sdo)
            : base()
        {
            this.data = sdo;
        }

        internal EmrSignTempUpdateBehaviorSDO(CommonParam param, EmrSignTempSDO sdo)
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
                EMR_SIGN_TEMP raw = null;
                valid = valid && IsNotNull(this.data);
                valid = valid && EmrSignTempCheckVerifyValidData.Verify(param, this.data);
                valid = valid && EmrSignTempCheckVerifyId.Verify(param, data.SignTempId ?? 0, ref raw);
                valid = valid && EmrSignTempCheckVerifyExistsCode.VerifyPlus(param, this.data.SignTempCode, raw.ID);
                valid = valid && EmrSignOrderCheckVerifyDuplicate.Verify(param, this.data.SignOrders);
                if (valid)
                {

                    this.ProcessSignTemp(raw);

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

        private void ProcessSignTemp(EMR_SIGN_TEMP raw)
        {
            Mapper.CreateMap<EMR_SIGN_TEMP, EMR_SIGN_TEMP>();

            EMR_SIGN_TEMP before = Mapper.Map<EMR_SIGN_TEMP>(raw);
            raw.SIGN_TEMP_CODE = data.SignTempCode;
            raw.SIGN_TEMP_NAME = data.SignTempName;
            this.emrSignTempUpdate = new SignTempBusinessObject(param).UpdateBehavior<EMR_SIGN_TEMP>(raw, before);
            if (this.emrSignTempUpdate == null || !this.emrSignTempUpdate.Run())
            {
                throw new Exception("Tao EMR_SIGN_TEMP that bai");
            }

            this.recentSignTemp = raw;
        }

        private void ProcessSignOrder()
        {
            EmrSignOrderFilterQuery orderFilter = new EmrSignOrderFilterQuery();
            orderFilter.SIGN_TEMP_ID = this.recentSignTemp.ID;
            List<EMR_SIGN_ORDER> lstOld = new GetSignTempBusiness().Get<List<EMR_SIGN_ORDER>>(orderFilter);

            if (IsNotNullOrEmpty(lstOld))
            {
                this.emrSignOrderTruncate = new SignTempBusinessObject(param).TruncateBehavior<EMR_SIGN_ORDER>(lstOld, lstOld);
                if (this.emrSignOrderTruncate == null || !this.emrSignOrderTruncate.Run())
                {
                    throw new Exception("Trucate EMR_SIGN_ORDER that bai");
                }
                this.recentSignOrders = lstOld;
            }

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
                if (IsNotNullOrEmpty(this.recentSignOrders))
                {
                    new SignTempBusinessObject().Create<EMR_SIGN_ORDER>(this.recentSignOrders);
                }
                if (this.emrSignTempUpdate != null) this.emrSignTempUpdate.Rollback();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
