using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrMediaDocType;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.DocumentBO.EmrMediaDocType.Truncate
{
    class EmrMediaDocTypeTruncateBehaviorId : BusinessBase, IExecute
    {
        private long entity;
        private bool isRun = false;

        internal EmrMediaDocTypeTruncateBehaviorId(long data)
            : base()
        {
            this.entity = data;
        }

        internal EmrMediaDocTypeTruncateBehaviorId(CommonParam param, long data)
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
                EMR_MEDIA_DOC_TYPE raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrMediaDocTypeCheckVerifyId.Verify(param, this.entity, ref raw);
                valid = valid && EmrMediaDocTypeCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrMediaDocTypeCheckVerifyConstraint.Verify(param, raw.ID);
                if (valid)
                {
                    if (!DAOWorker.EmrMediaDocTypeDAO.Truncate(raw))
                    {
                        throw new Exception("Xoa EMR_MEDIA_DOC_TYPE that bai");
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
