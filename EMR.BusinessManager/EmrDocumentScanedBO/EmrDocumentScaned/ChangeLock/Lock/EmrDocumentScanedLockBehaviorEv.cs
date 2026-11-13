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

namespace EMR.BusinessManager.EmrDocumentScanedBO.EmrDocumentScaned.ChangeLock.Lock
{
    class EmrDocumentScanedLockBehaviorEv : BusinessBase, IExecute
    {
        private EMR_DOCUMENT_SCANED entity;
        private bool isRun = false;

        internal EmrDocumentScanedLockBehaviorEv(EMR_DOCUMENT_SCANED data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentScanedLockBehaviorEv(CommonParam param, EMR_DOCUMENT_SCANED data)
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
                    raw.IS_ACTIVE = IMSys.DbConfig.EMR_RS.COMMON.IS_ACTIVE__FALSE;
                    if (!DAOWorker.EmrDocumentScanedDAO.Update(raw))
                    {
                        throw new Exception("Khoa EMR_DOCUMENT_SCANED that bai");
                    }
                    result = true;
                    this.entity.IS_ACTIVE = raw.IS_ACTIVE;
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
