using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrDocumentScaned;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.EmrDocumentScanedBO.EmrDocumentScaned.Delete
{
    class EmrDocumentScanedDeleteBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT_SCANED> recentDevices = new List<EMR_DOCUMENT_SCANED>();
        private List<EMR_DOCUMENT_SCANED> entity;
        private bool isRun = false;

        internal EmrDocumentScanedDeleteBehaviorListEv(List<EMR_DOCUMENT_SCANED> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentScanedDeleteBehaviorListEv(CommonParam param, List<EMR_DOCUMENT_SCANED> data)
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
                List<EMR_DOCUMENT_SCANED> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                valid = valid && EmrDocumentScanedCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                valid = valid && EmrDocumentScanedCheckVerifyIsUnlock.Verify(param, listRaw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_DOCUMENT_SCANED, EMR_DOCUMENT_SCANED>();
                    List<EMR_DOCUMENT_SCANED> befores = AutoMapper.Mapper.Map<List<EMR_DOCUMENT_SCANED>>(listRaw);

                    if (!DAOWorker.EmrDocumentScanedDAO.DeleteList(listRaw))
                    {
                        throw new Exception("Xoa EMR_DOCUMENT_SCANED that bai");
                    }
                    result = true;
                    this.recentDevices.AddRange(befores);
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
                if (IsNotNullOrEmpty(this.recentDevices))
                {
                    if (!DAOWorker.EmrDocumentScanedDAO.UpdateList(this.recentDevices))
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
