using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrSignTemp;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.GetManager.GetSignTempBO.EmrSignOrder.Ev;
using EMR.GetManager.GetSignTempBO;

namespace EMR.BusinessManager.SignTempBO.EmrSignTemp.Truncate
{
    class EmrSignTempTruncateBehaviorId : BusinessBase, IExecute
    {
        private long entity;
        private bool isRun = false;

        internal EmrSignTempTruncateBehaviorId(long data)
            : base()
        {
            this.entity = data;
        }

        internal EmrSignTempTruncateBehaviorId(CommonParam param, long data)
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
                EMR_SIGN_TEMP raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrSignTempCheckVerifyId.Verify(param, this.entity, ref raw);
                valid = valid && EmrSignTempCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrSignTempCheckVerifyConstraint.Verify(param, raw.ID);
                if (valid)
                {
                    this.ProcessSignOrder(raw);

                    if (!DAOWorker.EmrSignTempDAO.Truncate(raw))
                    {
                        throw new Exception("Xoa EMR_SIGN_TEMP that bai");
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

        private void ProcessSignOrder(EMR_SIGN_TEMP raw)
        {

            EmrSignOrderFilterQuery orderFilter = new EmrSignOrderFilterQuery();
            orderFilter.SIGN_TEMP_ID = raw.ID;
            List<EMR_SIGN_ORDER> lstOld = new GetSignTempBusiness().Get<List<EMR_SIGN_ORDER>>(orderFilter);
            if (IsNotNullOrEmpty(lstOld))
            {
                if (!new SignTempBusinessObject(param).Truncate<EMR_SIGN_ORDER>(lstOld, lstOld))
                {
                    throw new Exception("Trucate EMR_SIGN_ORDER that bai");
                }
            }
        }

        void IExecute.Rollback()
        {

        }
    }
}
