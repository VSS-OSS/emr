using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrDocumentContent;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.DocumentBO.EmrDocumentContent.ChangeLock.Unlock
{
    class EmrDocumentContentUnlockBehaviorId : BusinessBase, IExecute
    {
        private EMR_DOCUMENT_CONTENT recentDocumentGroup;
        private long entity;
        private bool isRun = false;

        internal EmrDocumentContentUnlockBehaviorId(long data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentContentUnlockBehaviorId(CommonParam param, long data)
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
                    resultData = this.recentDocumentGroup;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                resultData = null;
                result = false;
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
                EMR_DOCUMENT_CONTENT raw = null;
                valid = valid && IsGreaterThanZero(this.entity);
                valid = valid && EmrDocumentContentCheckVerifyId.Verify(param, this.entity, ref raw);
                valid = valid && EmrDocumentContentCheckVerifyIsLock.Verify(param, raw);
                if (valid)
                {
                    raw.IS_ACTIVE = IMSys.DbConfig.EMR_RS.COMMON.IS_ACTIVE__TRUE;
                    if (!DAOWorker.EmrDocumentContentDAO.Update(raw))
                    {
                        throw new Exception("Mo khoa EMR_DOCUMENT_CONTENT that bai");
                    }
                    result = true;
                    this.recentDocumentGroup = raw;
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
