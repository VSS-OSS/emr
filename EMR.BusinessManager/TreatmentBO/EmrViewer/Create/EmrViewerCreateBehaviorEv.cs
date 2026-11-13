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

namespace EMR.BusinessManager.TreatmentBO.EmrViewer.Create
{
    class EmrViewerCreateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_VIEWER> recentViewers = new List<EMR_VIEWER>();
        private EMR_VIEWER entity;
        private bool isRun = false;

        internal EmrViewerCreateBehaviorEv(EMR_VIEWER data)
            : base()
        {
            this.entity = data;
        }

        internal EmrViewerCreateBehaviorEv(CommonParam param, EMR_VIEWER data)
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
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrViewerCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    this.entity.REQUEST_LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    this.entity.REQUEST_USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                    if (!DAOWorker.EmrViewerDAO.Create(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrViewer__TaoThatBai);
                        throw new Exception("Tao EMR_VIEWER that bai");
                    }
                    result = true;
                    this.recentViewers.Add(this.entity);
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
                    if (!DAOWorker.EmrViewerDAO.TruncateList(this.recentViewers))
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
