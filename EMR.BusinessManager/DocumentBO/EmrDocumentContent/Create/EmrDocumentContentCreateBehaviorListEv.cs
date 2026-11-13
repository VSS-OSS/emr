using EMR.CheckBusiness.EmrDocumentContent;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EMR.BusinessManager.DocumentBO.EmrDocumentContent.Create
{
    class EmrDocumentContentCreateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT_CONTENT> recentDocumentGroups = new List<EMR_DOCUMENT_CONTENT>();
        private List<EMR_DOCUMENT_CONTENT> entity;
        private bool isRun = false;

        internal EmrDocumentContentCreateBehaviorListEv(List<EMR_DOCUMENT_CONTENT> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentContentCreateBehaviorListEv(CommonParam param, List<EMR_DOCUMENT_CONTENT> data)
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
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrDocumentContentCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    if (valid)
                    {
                        if (!DAOWorker.EmrDocumentContentDAO.CreateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrDocumentContent__TaoThatBai);
                            throw new Exception("Tao EMR_DOCUMENT_CONTENT that bai");
                        }
                        result = true;
                        this.recentDocumentGroups.AddRange(this.entity);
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
                if (IsNotNullOrEmpty(this.recentDocumentGroups))
                {
                    var deleteUrls = this.recentDocumentGroups.Where(o => String.IsNullOrWhiteSpace(o.URL)).ToList();
                    if (IsNotNullOrEmpty(deleteUrls))
                    {
                        foreach (var item in deleteUrls)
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

                    if (!DAOWorker.EmrDocumentContentDAO.TruncateList(this.recentDocumentGroups))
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
