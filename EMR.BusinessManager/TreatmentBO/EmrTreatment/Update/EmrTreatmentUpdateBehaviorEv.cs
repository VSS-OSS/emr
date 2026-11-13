using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrTreatment;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.TreatmentBO.EmrTreatment.Update
{
    class EmrTreatmentUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_TREATMENT> recentTreatments = new List<EMR_TREATMENT>();
        private EMR_TREATMENT entity;
        private EMR_TREATMENT before;
        private bool isRun = false;

        internal EmrTreatmentUpdateBehaviorEv(EMR_TREATMENT data, EMR_TREATMENT beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrTreatmentUpdateBehaviorEv(CommonParam param, EMR_TREATMENT data, EMR_TREATMENT beforeUpdate)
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
                EMR_TREATMENT raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before == null)
                {
                    valid = valid && EmrTreatmentCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                else
                {
                    raw = this.before;
                }
                valid = valid && EmrTreatmentCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrTreatmentCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrTreatmentCheckVerifyExistsCode.Verify(param, this.entity.TREATMENT_CODE, this.entity.ID);
                if (valid)
                {
                    if (!DAOWorker.EmrTreatmentDAO.Update(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrTreatment__SuaThatBai);
                        throw new Exception("Sua EMR_TREATMENT that bai");
                    }
                    result = true;
                    this.recentTreatments.Add(raw);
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
                if (IsNotNullOrEmpty(this.recentTreatments))
                {
                    if (!DAOWorker.EmrTreatmentDAO.UpdateList(this.recentTreatments))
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
