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
    class EmrRelationUpdateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_RELATION> recentRelations = new List<EMR_RELATION>();
        private List<EMR_RELATION> entity;
        private List<EMR_RELATION> befores;
        private bool isRun = false;

        internal EmrRelationUpdateBehaviorListEv(List<EMR_RELATION> data, List<EMR_RELATION> beforeUpdates)
            : base()
        {
            this.entity = data;
            this.befores = beforeUpdates;
        }

        internal EmrRelationUpdateBehaviorListEv(CommonParam param, List<EMR_RELATION> data, List<EMR_RELATION> beforeUpdates)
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
                List<EMR_RELATION> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                if (IsNotNullOrEmpty(this.befores))
                {
                    listRaw = this.befores;
                }
                else
                {
                    valid = valid && EmrRelationCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                }
                valid = valid && EmrRelationCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrRelationCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (EMR_RELATION data in this.entity)
                    {
                        valid = valid && EmrRelationCheckVerifyExistsCode.Verify(param, data.RELATION_CODE, data.ID);
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrRelationDAO.UpdateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrRelation__SuaThatBai);
                            throw new Exception("Sua EMR_RELATION that bai");
                        }
                        result = true;
                        this.recentRelations.AddRange(listRaw);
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
