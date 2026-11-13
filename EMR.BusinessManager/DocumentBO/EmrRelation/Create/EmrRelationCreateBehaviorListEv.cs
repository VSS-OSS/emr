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

namespace EMR.BusinessManager.DocumentBO.EmrRelation.Create
{
    class EmrRelationCreateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_RELATION> recentRelations = new List<EMR_RELATION>();
        private List<EMR_RELATION> entity;
        private bool isRun = false;

        internal EmrRelationCreateBehaviorListEv(List<EMR_RELATION> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrRelationCreateBehaviorListEv(CommonParam param, List<EMR_RELATION> data)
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
                valid = valid && EmrRelationCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (EMR_RELATION data in this.entity)
                    {
                        valid = valid && EmrRelationCheckVerifyExistsCode.Verify(param, data.RELATION_CODE, null);
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrRelationDAO.CreateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrRelation__TaoThatBai);
                            throw new Exception("Tao EMR_RELATION that bai");
                        }
                        result = true;
                        this.recentRelations.AddRange(this.entity);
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
                    if (!DAOWorker.EmrRelationDAO.TruncateList(this.recentRelations))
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
