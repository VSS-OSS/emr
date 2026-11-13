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
    class EmrDocumentScanedDeleteBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT_SCANED> recentDatas = new List<EMR_DOCUMENT_SCANED>();
        private EMR_DOCUMENT_SCANED entity;
        private bool isRun = false;

        internal EmrDocumentScanedDeleteBehaviorEv(EMR_DOCUMENT_SCANED data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentScanedDeleteBehaviorEv(CommonParam param, EMR_DOCUMENT_SCANED data)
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
                EMR_DOCUMENT_SCANED raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrDocumentScanedCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                valid = valid && EmrDocumentScanedCheckVerifyIsUnlock.Verify(param, raw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_DOCUMENT_SCANED, EMR_DOCUMENT_SCANED>();
                    EMR_DOCUMENT_SCANED before = AutoMapper.Mapper.Map<EMR_DOCUMENT_SCANED>(raw);

                    if (!DAOWorker.EmrDocumentScanedDAO.Delete(raw))
                    {
                        throw new Exception("Xoa EMR_DOCUMENT_SCANED that bai");
                    }
                    result = true;
                    this.recentDatas.Add(before);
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
                if (IsNotNullOrEmpty(this.recentDatas))
                {
                    if (!DAOWorker.EmrDocumentScanedDAO.UpdateList(this.recentDatas))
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
