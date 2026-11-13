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
    class EmrDocumentScanedTruncateBehaviorListId : BusinessBase, IExecute
    {
        private List<long> entity;
        private bool isRun = false;

        internal EmrDocumentScanedTruncateBehaviorListId(List<long> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentScanedTruncateBehaviorListId(CommonParam param, List<long> data)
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
                valid = valid && EmrDocumentScanedCheckVerifyId.Verify(param, this.entity, ref listRaw);
                valid = valid && EmrDocumentScanedCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrDocumentScanedCheckVerifyConstraint.Verify(param, this.entity);
                if (valid)
                {
                    if (!DAOWorker.EmrDocumentScanedDAO.TruncateList(listRaw))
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
