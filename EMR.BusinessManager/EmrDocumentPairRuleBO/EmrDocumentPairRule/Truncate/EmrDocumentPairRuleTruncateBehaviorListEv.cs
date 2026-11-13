using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrDocumentPairRule;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.EmrDocumentPairRuleBO.EmrDocumentPairRule.Truncate
{
    class EmrDocumentPairRuleTruncateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT_PAIR_RULE> befores;
        private List<EMR_DOCUMENT_PAIR_RULE> entity;
        private bool isRun = false;

        internal EmrDocumentPairRuleTruncateBehaviorListEv(List<EMR_DOCUMENT_PAIR_RULE> data, List<EMR_DOCUMENT_PAIR_RULE> beforeUpdates)
            : base()
        {
            this.entity = data;
            this.befores = beforeUpdates;
        }

        internal EmrDocumentPairRuleTruncateBehaviorListEv(CommonParam param, List<EMR_DOCUMENT_PAIR_RULE> data, List<EMR_DOCUMENT_PAIR_RULE> beforeUpdates)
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
                List<EMR_DOCUMENT_PAIR_RULE> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                if (IsNotNullOrEmpty(this.befores))
                {
                    listRaw = this.befores;
                }
                else
                {
                    valid = valid && EmrDocumentPairRuleCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                }
                valid = valid && EmrDocumentPairRuleCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrDocumentPairRuleCheckVerifyConstraint.Verify(param, listRaw.Select(s => s.ID).ToList());
                if (valid)
                {
                    if (!DAOWorker.EmrDocumentPairRuleDAO.TruncateList(this.entity))
                    {
                        throw new Exception("Xoa EMR_DOCUMENT_PAIR_RULE that bai");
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
