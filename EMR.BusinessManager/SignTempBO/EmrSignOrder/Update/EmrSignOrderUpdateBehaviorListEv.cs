using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrSignOrder;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.SignTempBO.EmrSignOrder.Update
{
    class EmrSignOrderUpdateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_SIGN_ORDER> recentSignOrders = new List<EMR_SIGN_ORDER>();
        private List<EMR_SIGN_ORDER> entity;
        private List<EMR_SIGN_ORDER> befores;
        private bool isRun = false;

        internal EmrSignOrderUpdateBehaviorListEv(List<EMR_SIGN_ORDER> data, List<EMR_SIGN_ORDER> beforeUpdates)
            : base()
        {
            this.entity = data;
            this.befores = beforeUpdates;
        }

        internal EmrSignOrderUpdateBehaviorListEv(CommonParam param, List<EMR_SIGN_ORDER> data, List<EMR_SIGN_ORDER> beforeUpdates)
            : base(param)
        {
            this.entity = data;
            this.befores = beforeUpdates;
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
                List<EMR_SIGN_ORDER> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                if (IsNotNullOrEmpty(this.befores))
                {
                    listRaw = this.befores;
                }
                else
                {
                    valid = valid && EmrSignOrderCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                }
                valid = valid && EmrSignOrderCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrSignOrderCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    if (!DAOWorker.EmrSignOrderDAO.UpdateList(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrSignOrder__SuaThatBai);
                        throw new Exception("Sua EMR_SIGN_ORDER that bai");
                    }
                    result = true;
                    this.recentSignOrders.AddRange(listRaw);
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
                if (IsNotNullOrEmpty(this.recentSignOrders))
                {
                    if (!DAOWorker.EmrSignOrderDAO.UpdateList(this.recentSignOrders))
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
