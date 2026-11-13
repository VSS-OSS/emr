using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrDocumentGroup;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.DocumentBO.EmrDocumentGroup.Create
{
    class EmrDocumentGroupCreateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT_GROUP> recentDocumentGroups = new List<EMR_DOCUMENT_GROUP>();
        private List<EMR_DOCUMENT_GROUP> entity;
        private bool isRun = false;

        internal EmrDocumentGroupCreateBehaviorListEv(List<EMR_DOCUMENT_GROUP> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentGroupCreateBehaviorListEv(CommonParam param, List<EMR_DOCUMENT_GROUP> data)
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
                valid = valid && EmrDocumentGroupCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (EMR_DOCUMENT_GROUP data in this.entity)
                    {
                        valid = valid && EmrDocumentGroupCheckVerifyExistsCode.Verify(param, data.DOCUMENT_GROUP_CODE, null);
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrDocumentGroupDAO.CreateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrDocumentGroup__TaoThatBai);
                            throw new Exception("Tao EMR_DOCUMENT_GROUP that bai");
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
                    if (!DAOWorker.EmrDocumentGroupDAO.TruncateList(this.recentDocumentGroups))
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
