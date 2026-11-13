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

namespace EMR.BusinessManager.EmrDocumentScanedBO.EmrDocumentScaned.Truncate
{
    class EmrDocumentScanedTruncateBehaviorEv : BusinessBase, IExecute
    {
        private EMR_DOCUMENT_SCANED before;
        private EMR_DOCUMENT_SCANED entity;
        private bool isRun = false;

        internal EmrDocumentScanedTruncateBehaviorEv(EMR_DOCUMENT_SCANED data, EMR_DOCUMENT_SCANED beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrDocumentScanedTruncateBehaviorEv(CommonParam param, EMR_DOCUMENT_SCANED data, EMR_DOCUMENT_SCANED beforeUpdate)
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
                EMR_DOCUMENT_SCANED raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before != null)
                {
                    raw = this.before;
                }
                else
                {
                    valid = valid && EmrDocumentScanedCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                valid = valid && EmrDocumentScanedCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrDocumentScanedCheckVerifyConstraint.Verify(param, raw.ID);
                if (valid)
                {
                    if (!DAOWorker.EmrDocumentScanedDAO.Truncate(this.entity))
                    {
                        throw new Exception("Xoa EMR_DOCUMENT_SCANED that bai");
                    }
                    result = true;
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

        }
    }
}
