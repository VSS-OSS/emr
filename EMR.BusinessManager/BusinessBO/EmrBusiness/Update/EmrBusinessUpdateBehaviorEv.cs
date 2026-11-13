using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrBusiness;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.BusinessBO.EmrBusiness.Update
{
    class EmrBusinessUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_BUSINESS> recentBusinesss = new List<EMR_BUSINESS>();
        private EMR_BUSINESS entity;
        private EMR_BUSINESS before;
        private bool isRun = false;

        internal EmrBusinessUpdateBehaviorEv(EMR_BUSINESS data, EMR_BUSINESS beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrBusinessUpdateBehaviorEv(CommonParam param, EMR_BUSINESS data, EMR_BUSINESS beforeUpdate)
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
                EMR_BUSINESS raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before == null)
                {
                    valid = valid && EmrBusinessCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                else
                {
                    raw = this.before;
                }
                valid = valid && EmrBusinessCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrBusinessCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrBusinessCheckVerifyExistsCode.Verify(param, this.entity.BUSINESS_CODE, this.entity.ID);
                if (valid)
                {
                    if (!DAOWorker.EmrBusinessDAO.Update(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrBusiness__SuaThatBai);
                        throw new Exception("Sua EMR_BUSINESS that bai");
                    }
                    result = true;
                    this.recentBusinesss.Add(raw);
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
                if (IsNotNullOrEmpty(this.recentBusinesss))
                {
                    if (!DAOWorker.EmrBusinessDAO.UpdateList(this.recentBusinesss))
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
