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
using EMR.CheckBusiness.EmrTreatment;

namespace EMR.BusinessManager.BusinessBO.EmrBusiness.Delete
{
    class EmrBusinessDeleteBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_BUSINESS> recentBusinesss = new List<EMR_BUSINESS>();
        private EMR_BUSINESS entity;
        private bool isRun = false;

        internal EmrBusinessDeleteBehaviorEv(EMR_BUSINESS data)
            : base()
        {
            this.entity = data;
        }

        internal EmrBusinessDeleteBehaviorEv(CommonParam param, EMR_BUSINESS data)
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
                EMR_BUSINESS raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrBusinessCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                valid = valid && EmrBusinessCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrBusinessCheckVerifyIsCreator.Verify(param, raw);

                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_BUSINESS, EMR_BUSINESS>();
                    EMR_BUSINESS before = AutoMapper.Mapper.Map<EMR_BUSINESS>(raw);

                    if (!DAOWorker.EmrBusinessDAO.Delete(raw))
                    {
                        throw new Exception("Xoa EMR_BUSINESS that bai");
                    }
                    result = true;
                    this.recentBusinesss.Add(before);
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
