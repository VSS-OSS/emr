using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrRelation;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.DocumentBO.EmrRelation.Update
{
    class EmrRelationUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_RELATION> recentRelations = new List<EMR_RELATION>();
        private EMR_RELATION entity;
        private EMR_RELATION before;
        private bool isRun = false;

        internal EmrRelationUpdateBehaviorEv(EMR_RELATION data, EMR_RELATION beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrRelationUpdateBehaviorEv(CommonParam param, EMR_RELATION data, EMR_RELATION beforeUpdate)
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
                EMR_RELATION raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before == null)
                {
                    valid = valid && EmrRelationCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                else
                {
                    raw = this.before;
                }
                valid = valid && EmrRelationCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrRelationCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrRelationCheckVerifyExistsCode.Verify(param, this.entity.RELATION_CODE, this.entity.ID);
                if (valid)
                {
                    if (!DAOWorker.EmrRelationDAO.Update(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrRelation__SuaThatBai);
                        throw new Exception("Sua EMR_RELATION that bai");
                    }
                    result = true;
                    this.recentRelations.Add(raw);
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
                if (IsNotNullOrEmpty(this.recentRelations))
                {
                    if (!DAOWorker.EmrRelationDAO.UpdateList(this.recentRelations))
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
