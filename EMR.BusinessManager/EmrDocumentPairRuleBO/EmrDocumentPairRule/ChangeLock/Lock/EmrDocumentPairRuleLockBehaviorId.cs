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

namespace EMR.BusinessManager.EmrDocumentPairRuleBO.EmrDocumentPairRule.ChangeLock.Lock
{
    class EmrDocumentPairRuleLockBehaviorId : BusinessBase, IExecute
    {
        private EMR_DOCUMENT_PAIR_RULE recentData;
        private long entity;
        private bool isRun = false;

        internal EmrDocumentPairRuleLockBehaviorId(long data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentPairRuleLockBehaviorId(CommonParam param, long data)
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
                    resultData = this.recentData;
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
                valid = valid && IsGreaterThanZero(this.entity);
                valid = valid && EmrDocumentPairRuleCheckVerifyId.Verify(param, this.entity, ref raw);
                valid = valid && EmrDocumentPairRuleCheckVerifyIsUnlock.Verify(param, raw);
                if (valid)
                {
                    raw.IS_ACTIVE = IMSys.DbConfig.EMR_RS.COMMON.IS_ACTIVE__FALSE;
                    if (!DAOWorker.EmrDocumentPairRuleDAO.Update(raw))
                    {
                        throw new Exception("Khoa EMR_DOCUMENT_PAIR_RULE that bai");
                    }
                    result = true;
                    this.recentData = raw;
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
