using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrVersion;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.DocumentBO.EmrVersion.Delete
{
    class EmrVersionDeleteBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_VERSION> recentVersions = new List<EMR_VERSION>();
        private List<EMR_VERSION> entity;
        private bool isRun = false;

        internal EmrVersionDeleteBehaviorListEv(List<EMR_VERSION> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrVersionDeleteBehaviorListEv(CommonParam param, List<EMR_VERSION> data)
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
                List<EMR_VERSION> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                valid = valid && EmrVersionCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                valid = valid && EmrVersionCheckVerifyIsUnlock.Verify(param, listRaw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_VERSION, EMR_VERSION>();
                    List<EMR_VERSION> befores = AutoMapper.Mapper.Map<List<EMR_VERSION>>(listRaw);

                    if (!DAOWorker.EmrVersionDAO.DeleteList(listRaw))
                    {
                        throw new Exception("Xoa EMR_VERSION that bai");
                    }
                    result = true;
                    this.recentVersions.AddRange(befores);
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
                if (IsNotNullOrEmpty(this.recentVersions))
                {
                    if (!DAOWorker.EmrVersionDAO.UpdateList(this.recentVersions))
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
