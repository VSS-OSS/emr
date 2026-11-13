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

namespace EMR.BusinessManager.DocumentBO.EmrDocumentGroup.Update
{
    class EmrDocumentGroupUpdateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT_GROUP> recentDocumentGroups = new List<EMR_DOCUMENT_GROUP>();
        private List<EMR_DOCUMENT_GROUP> entity;
        private List<EMR_DOCUMENT_GROUP> befores;
        private bool isRun = false;

        internal EmrDocumentGroupUpdateBehaviorListEv(List<EMR_DOCUMENT_GROUP> data, List<EMR_DOCUMENT_GROUP> beforeUpdates)
            : base()
        {
            this.entity = data;
            this.befores = beforeUpdates;
        }

        internal EmrDocumentGroupUpdateBehaviorListEv(CommonParam param, List<EMR_DOCUMENT_GROUP> data, List<EMR_DOCUMENT_GROUP> beforeUpdates)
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
                List<EMR_DOCUMENT_GROUP> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                if (IsNotNullOrEmpty(this.befores))
                {
                    listRaw = this.befores;
                }
                else
                {
                    valid = valid && EmrDocumentGroupCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                }
                valid = valid && EmrDocumentGroupCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrDocumentGroupCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (EMR_DOCUMENT_GROUP data in this.entity)
                    {
                        valid = valid && EmrDocumentGroupCheckVerifyExistsCode.Verify(param, data.DOCUMENT_GROUP_CODE, data.ID);
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrDocumentGroupDAO.UpdateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrDocumentGroup__SuaThatBai);
                            throw new Exception("Sua EMR_DOCUMENT_GROUP that bai");
                        }
                        result = true;
                        this.recentDocumentGroups.AddRange(listRaw);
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
                    if (!DAOWorker.EmrDocumentGroupDAO.UpdateList(this.recentDocumentGroups))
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
