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

namespace EMR.BusinessManager.EmrDocumentScanedBO.EmrDocumentScaned.Update
{
    class EmrDocumentScanedUpdateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT_SCANED> recentDatas = new List<EMR_DOCUMENT_SCANED>();
        private List<EMR_DOCUMENT_SCANED> entity;
        private List<EMR_DOCUMENT_SCANED> befores;
        private bool isRun = false;

        internal EmrDocumentScanedUpdateBehaviorListEv(List<EMR_DOCUMENT_SCANED> data, List<EMR_DOCUMENT_SCANED> beforeUpdates)
            : base()
        {
            this.entity = data;
            this.befores = beforeUpdates;
        }

        internal EmrDocumentScanedUpdateBehaviorListEv(CommonParam param, List<EMR_DOCUMENT_SCANED> data, List<EMR_DOCUMENT_SCANED> beforeUpdates)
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
                List<EMR_DOCUMENT_SCANED> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                if (IsNotNullOrEmpty(this.befores))
                {
                    listRaw = this.befores;
                }
                else
                {
                    valid = valid && EmrDocumentScanedCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                }
                valid = valid && EmrDocumentScanedCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrDocumentScanedCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (EMR_DOCUMENT_SCANED data in this.entity)
                    {
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrDocumentScanedDAO.UpdateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrDocumentScaned_CapNhatThatBai);
                            throw new Exception("Sua EMR_DOCUMENT_SCANED that bai");
                        }
                        result = true;
                        this.recentDatas.AddRange(listRaw);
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
