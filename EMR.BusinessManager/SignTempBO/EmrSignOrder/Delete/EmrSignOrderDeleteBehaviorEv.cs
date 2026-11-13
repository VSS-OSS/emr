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

namespace EMR.BusinessManager.SignTempBO.EmrSignOrder.Delete
{
    class EmrSignOrderDeleteBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_SIGN_ORDER> recentSignOrders = new List<EMR_SIGN_ORDER>();
        private EMR_SIGN_ORDER entity;
        private bool isRun = false;

        internal EmrSignOrderDeleteBehaviorEv(EMR_SIGN_ORDER data)
            : base()
        {
            this.entity = data;
        }

        internal EmrSignOrderDeleteBehaviorEv(CommonParam param, EMR_SIGN_ORDER data)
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
                EMR_SIGN_ORDER raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrSignOrderCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                valid = valid && EmrSignOrderCheckVerifyIsUnlock.Verify(param, raw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_SIGN_ORDER, EMR_SIGN_ORDER>();
                    EMR_SIGN_ORDER before = AutoMapper.Mapper.Map<EMR_SIGN_ORDER>(raw);

                    if (!DAOWorker.EmrSignOrderDAO.Delete(raw))
                    {
                        throw new Exception("Xoa EMR_SIGN_ORDER that bai");
                    }
                    result = true;
                    this.recentSignOrders.Add(before);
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
