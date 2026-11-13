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
    class EmrBusinessUpdateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_BUSINESS> recentBusinesss = new List<EMR_BUSINESS>();
        private List<EMR_BUSINESS> entity;
        private List<EMR_BUSINESS> befores;
        private bool isRun = false;

        internal EmrBusinessUpdateBehaviorListEv(List<EMR_BUSINESS> data, List<EMR_BUSINESS> beforeUpdates)
            : base()
        {
            this.entity = data;
            this.befores = beforeUpdates;
        }

        internal EmrBusinessUpdateBehaviorListEv(CommonParam param, List<EMR_BUSINESS> data, List<EMR_BUSINESS> beforeUpdates)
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
                List<EMR_BUSINESS> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                if (IsNotNullOrEmpty(this.befores))
                {
                    listRaw = this.befores;
                }
                else
                {
                    valid = valid && EmrBusinessCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                }
                valid = valid && EmrBusinessCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrBusinessCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (EMR_BUSINESS data in this.entity)
                    {
                        valid = valid && EmrBusinessCheckVerifyExistsCode.Verify(param, data.BUSINESS_CODE, data.ID);
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrBusinessDAO.UpdateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrBusiness__SuaThatBai);
                            throw new Exception("Sua EMR_BUSINESS that bai");
                        }
                        result = true;
                        this.recentBusinesss.AddRange(listRaw);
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
