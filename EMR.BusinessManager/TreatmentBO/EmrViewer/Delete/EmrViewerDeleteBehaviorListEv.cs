using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrViewer;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.TreatmentBO.EmrViewer.Delete
{
    class EmrViewerDeleteBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_VIEWER> recentViewers = new List<EMR_VIEWER>();
        private List<EMR_VIEWER> entity;
        private bool isRun = false;

        internal EmrViewerDeleteBehaviorListEv(List<EMR_VIEWER> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrViewerDeleteBehaviorListEv(CommonParam param, List<EMR_VIEWER> data)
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
                List<EMR_VIEWER> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                valid = valid && EmrViewerCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                valid = valid && EmrViewerCheckVerifyIsUnlock.Verify(param, listRaw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_VIEWER, EMR_VIEWER>();
                    List<EMR_VIEWER> befores = AutoMapper.Mapper.Map<List<EMR_VIEWER>>(listRaw);

                    if (!DAOWorker.EmrViewerDAO.DeleteList(listRaw))
                    {
                        throw new Exception("Xoa EMR_VIEWER that bai");
                    }
                    result = true;
                    this.recentViewers.AddRange(befores);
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
                if (IsNotNullOrEmpty(this.recentViewers))
                {
                    if (!DAOWorker.EmrViewerDAO.UpdateList(this.recentViewers))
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
