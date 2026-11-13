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

namespace EMR.BusinessManager.DocumentBO.EmrDocumentGroup.Truncate
{
    class EmrDocumentGroupTruncateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT_GROUP> befores;
        private List<EMR_DOCUMENT_GROUP> entity;
        private bool isRun = false;

        internal EmrDocumentGroupTruncateBehaviorListEv(List<EMR_DOCUMENT_GROUP> data, List<EMR_DOCUMENT_GROUP> beforeUpdates)
            : base()
        {
            this.entity = data;
            this.befores = beforeUpdates;
        }

        internal EmrDocumentGroupTruncateBehaviorListEv(CommonParam param, List<EMR_DOCUMENT_GROUP> data, List<EMR_DOCUMENT_GROUP> beforeUpdates)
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
                valid = valid && EmrDocumentGroupCheckVerifyConstraint.Verify(param, listRaw.Select(s => s.ID).ToList());
                if (valid)
                {
                    if (!DAOWorker.EmrDocumentGroupDAO.TruncateList(this.entity))
                    {
                        throw new Exception("Xoa EMR_DOCUMENT_GROUP that bai");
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
