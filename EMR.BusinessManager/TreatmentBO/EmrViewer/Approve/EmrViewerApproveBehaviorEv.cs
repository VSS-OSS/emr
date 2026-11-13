using AutoMapper;
using EMR.CheckBusiness.EmrViewer;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.TreatmentBO.EmrViewer.Approve
{
    class EmrViewerApproveBehaviorEv : BusinessBase, IExecute
    {
        private EMR_VIEWER recentViewer;

        private EMR_VIEWER entity = null;
        private bool isRun = false;

        private IExecute emrViewerUpdate;

        internal EmrViewerApproveBehaviorEv(EMR_VIEWER data)
            : base()
        {
            this.entity = data;
        }

        internal EmrViewerApproveBehaviorEv(CommonParam param, EMR_VIEWER data)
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
                    resultData = this.recentViewer;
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
                EMR_VIEWER raw = null;
                valid = valid && this.ValidData();
                valid = valid && EmrViewerCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                valid = valid && EmrViewerCheckVerifyIsUnApprove.Verify(param, raw);
                valid = valid && EmrViewerCheckVerifyIsUnReject.Verify(param, raw);
                if (valid)
                {
                    Mapper.CreateMap<EMR_VIEWER, EMR_VIEWER>();
                    EMR_VIEWER before = Mapper.Map<EMR_VIEWER>(raw);
                    raw.APPROVAL_TIME = Convert.ToInt64(DateTime.Now.ToString("yyyyMMddHHmmss"));
                    raw.APPROVAL_LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    raw.APPROVAL_USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                    raw.FINISH_TIME = this.entity.FINISH_TIME;
                    this.emrViewerUpdate = new TreatmentBusinessObject(param).UpdateBehavior<EMR_VIEWER>(raw, before);
                    if (this.emrViewerUpdate == null || !this.emrViewerUpdate.Run())
                    {
                        throw new Exception("emrViewerUpdate. Ket thuc nghiep vu");
                    }
                    this.recentViewer = raw;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                this.RollbackData();
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private bool ValidData()
        {
            bool valid = true;

            valid = valid && IsNotNull(this.entity);
            valid = valid && this.entity.FINISH_TIME.HasValue;
            if (!valid)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuDauVaoKhongHopLe);
            }
            return valid;
        }

        void IExecute.Rollback()
        {
            
        }

        private void RollbackData()
        {
            try
            {
                if (this.emrViewerUpdate != null) this.emrViewerUpdate.Rollback();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
