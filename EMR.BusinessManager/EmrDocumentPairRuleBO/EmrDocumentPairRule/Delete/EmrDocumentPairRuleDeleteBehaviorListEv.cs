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

namespace EMR.BusinessManager.EmrDocumentPairRuleBO.EmrDocumentPairRule.Delete
{
    class EmrDocumentPairRuleDeleteBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_DOCUMENT_PAIR_RULE> recentDevices = new List<EMR_DOCUMENT_PAIR_RULE>();
        private List<EMR_DOCUMENT_PAIR_RULE> entity;
        private bool isRun = false;

        internal EmrDocumentPairRuleDeleteBehaviorListEv(List<EMR_DOCUMENT_PAIR_RULE> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentPairRuleDeleteBehaviorListEv(CommonParam param, List<EMR_DOCUMENT_PAIR_RULE> data)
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
                List<EMR_DOCUMENT_PAIR_RULE> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                valid = valid && EmrDocumentPairRuleCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                valid = valid && EmrDocumentPairRuleCheckVerifyIsUnlock.Verify(param, listRaw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_DOCUMENT_PAIR_RULE, EMR_DOCUMENT_PAIR_RULE>();
                    List<EMR_DOCUMENT_PAIR_RULE> befores = AutoMapper.Mapper.Map<List<EMR_DOCUMENT_PAIR_RULE>>(listRaw);

                    if (!DAOWorker.EmrDocumentPairRuleDAO.DeleteList(listRaw))
                    {
                        throw new Exception("Xoa EMR_DOCUMENT_PAIR_RULE that bai");
                    }
                    PairRuleResolver.InvalidateAll();
                    result = true;
                    this.recentDevices.AddRange(befores);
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
                if (IsNotNullOrEmpty(this.recentDevices))
                {
                    if (!DAOWorker.EmrDocumentPairRuleDAO.UpdateList(this.recentDevices))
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
