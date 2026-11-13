using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.BusinessManager.DocumentBO.EmrDocument.Util;
using EMR.CheckBusiness.EmrDocumentPairRule;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.EmrDocumentPairRuleBO.EmrDocumentPairRule.Truncate
{
    class EmrDocumentPairRuleTruncateBehaviorEv : BusinessBase, IExecute
    {
        private EMR_DOCUMENT_PAIR_RULE before;
        private EMR_DOCUMENT_PAIR_RULE entity;
        private bool isRun = false;

        internal EmrDocumentPairRuleTruncateBehaviorEv(EMR_DOCUMENT_PAIR_RULE data, EMR_DOCUMENT_PAIR_RULE beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrDocumentPairRuleTruncateBehaviorEv(CommonParam param, EMR_DOCUMENT_PAIR_RULE data, EMR_DOCUMENT_PAIR_RULE beforeUpdate)
            : base(param)
        {
            this.entity = data;
            this.before = beforeUpdate;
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
                EMR_DOCUMENT_PAIR_RULE raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before != null)
                {
                    raw = this.before;
                }
                else
                {
                    valid = valid && EmrDocumentPairRuleCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                valid = valid && EmrDocumentPairRuleCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrDocumentPairRuleCheckVerifyConstraint.Verify(param, raw.ID);
                if (valid)
                {
                    if (!DAOWorker.EmrDocumentPairRuleDAO.Truncate(this.entity))
                    {
                        throw new Exception("Xoa EMR_DOCUMENT_PAIR_RULE that bai");
                    }
                    PairRuleResolver.InvalidateCache(this.entity.GROUP_CODE);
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
