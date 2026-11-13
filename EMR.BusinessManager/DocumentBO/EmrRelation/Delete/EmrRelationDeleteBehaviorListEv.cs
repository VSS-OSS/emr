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
    class EmrRelationDeleteBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_RELATION> recentRelations = new List<EMR_RELATION>();
        private List<EMR_RELATION> entity;
        private bool isRun = false;

        internal EmrRelationDeleteBehaviorListEv(List<EMR_RELATION> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrRelationDeleteBehaviorListEv(CommonParam param, List<EMR_RELATION> data)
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
                List<EMR_RELATION> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                valid = valid && EmrRelationCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                valid = valid && EmrRelationCheckVerifyIsUnlock.Verify(param, listRaw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_RELATION, EMR_RELATION>();
                    List<EMR_RELATION> befores = AutoMapper.Mapper.Map<List<EMR_RELATION>>(listRaw);

                    if (!DAOWorker.EmrRelationDAO.DeleteList(listRaw))
                    {
                        throw new Exception("Xoa EMR_RELATION that bai");
                    }
                    result = true;
                    this.recentRelations.AddRange(befores);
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
