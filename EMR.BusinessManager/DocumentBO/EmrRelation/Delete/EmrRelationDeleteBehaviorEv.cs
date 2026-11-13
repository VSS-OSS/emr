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

namespace EMR.BusinessManager.DocumentBO.EmrRelation.Delete
{
    class EmrRelationDeleteBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_RELATION> recentRelations = new List<EMR_RELATION>();
        private EMR_RELATION entity;
        private bool isRun = false;

        internal EmrRelationDeleteBehaviorEv(EMR_RELATION data)
            : base()
        {
            this.entity = data;
        }

        internal EmrRelationDeleteBehaviorEv(CommonParam param, EMR_RELATION data)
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
                EMR_RELATION raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrRelationCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                valid = valid && EmrRelationCheckVerifyIsUnlock.Verify(param, raw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_RELATION, EMR_RELATION>();
                    EMR_RELATION before = AutoMapper.Mapper.Map<EMR_RELATION>(raw);

                    if (!DAOWorker.EmrRelationDAO.Delete(raw))
                    {
                        throw new Exception("Xoa EMR_RELATION that bai");
                    }
                    result = true;
                    this.recentRelations.Add(before);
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
