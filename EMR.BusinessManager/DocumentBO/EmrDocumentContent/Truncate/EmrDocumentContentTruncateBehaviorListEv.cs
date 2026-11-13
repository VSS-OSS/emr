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
    class EmrDocumentContentTruncateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT_CONTENT> befores;
        private List<EMR_DOCUMENT_CONTENT> entity;
        private bool isRun = false;

        internal EmrDocumentContentTruncateBehaviorListEv(List<EMR_DOCUMENT_CONTENT> data, List<EMR_DOCUMENT_CONTENT> beforeUpdates)
            : base()
        {
            this.entity = data;
            this.befores = beforeUpdates;
        }

        internal EmrDocumentContentTruncateBehaviorListEv(CommonParam param, List<EMR_DOCUMENT_CONTENT> data, List<EMR_DOCUMENT_CONTENT> beforeUpdates)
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
                List<EMR_DOCUMENT_CONTENT> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                if (IsNotNullOrEmpty(this.befores))
                {
                    listRaw = this.befores;
                }
                else
                {
                    valid = valid && EmrDocumentContentCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                }
                valid = valid && EmrDocumentContentCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrDocumentContentCheckVerifyConstraint.Verify(param, listRaw.Select(s => s.ID).ToList());
                if (valid)
                {
                    foreach (var item in this.entity)
                    {
                        if (!String.IsNullOrWhiteSpace(item.URL))
                        {
                            try
                            {
                                Inventec.Fss.Client.FileDelete.DeleteFile(Constant.APPLICATION_CODE, item.URL);
                            }
                            catch (Inventec.Fss.Client.FileDeleteException ex)
                            {
                                Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData("__FileDeleteException__", ex));
                            }
                        }
                    }

                    if (!DAOWorker.EmrDocumentContentDAO.TruncateList(this.entity))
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
