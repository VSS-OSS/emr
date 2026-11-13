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

namespace EMR.BusinessManager.EmrDocumentPairRuleBO.EmrDocumentPairRule.Create
{
    class EmrDocumentPairRuleCreateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT_PAIR_RULE> recentDatas = new List<EMR_DOCUMENT_PAIR_RULE>();
        private EMR_DOCUMENT_PAIR_RULE entity;
        private bool isRun = false;

        internal EmrDocumentPairRuleCreateBehaviorEv(EMR_DOCUMENT_PAIR_RULE data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentPairRuleCreateBehaviorEv(CommonParam param, EMR_DOCUMENT_PAIR_RULE data)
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
                valid = valid && EmrDocumentPairRuleCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    if (!DAOWorker.EmrDocumentPairRuleDAO.Create(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrDocumentPairRule_ThemMoiThatBai);
                        throw new Exception("Tao EMR_DOCUMENT_PAIR_RULE that bai");
                    }
                    PairRuleResolver.InvalidateCache(this.entity.GROUP_CODE);
                    result = true;
                    this.recentDatas.Add(this.entity);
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
                if (IsNotNullOrEmpty(this.recentDatas))
                {
                    if (!DAOWorker.EmrDocumentPairRuleDAO.TruncateList(this.recentDatas))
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
