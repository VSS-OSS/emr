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

namespace EMR.BusinessManager.DocumentBO.EmrDocumentContent.Truncate
{
    class EmrDocumentContentTruncateBehaviorId : BusinessBase, IExecute
    {
        private long entity;
        private bool isRun = false;

        internal EmrDocumentContentTruncateBehaviorId(long data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentContentTruncateBehaviorId(CommonParam param, long data)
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
                EMR_DOCUMENT_CONTENT raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrDocumentContentCheckVerifyId.Verify(param, this.entity, ref raw);
                valid = valid && EmrDocumentContentCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrDocumentContentCheckVerifyConstraint.Verify(param, raw.ID);
                if (valid)
                {
                    if (!String.IsNullOrWhiteSpace(raw.URL))
                    {
                        try
                        {
                            Inventec.Fss.Client.FileDelete.DeleteFile(Constant.APPLICATION_CODE, raw.URL);
                        }
                        catch (Inventec.Fss.Client.FileDeleteException ex)
                        {
                            Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData("__FileDeleteException__", ex));
                        }
                    }
                    if (!DAOWorker.EmrDocumentContentDAO.Truncate(raw))
                    {
                        throw new Exception("Xoa EMR_DOCUMENT_CONTENT that bai");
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
