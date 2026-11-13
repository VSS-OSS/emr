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
    class EmrTreatmentUpdateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_TREATMENT> recentTreatments = new List<EMR_TREATMENT>();
        private List<EMR_TREATMENT> entity;
        private List<EMR_TREATMENT> befores;
        private bool isRun = false;

        internal EmrTreatmentUpdateBehaviorListEv(List<EMR_TREATMENT> data, List<EMR_TREATMENT> beforeUpdates)
            : base()
        {
            this.entity = data;
            this.befores = beforeUpdates;
        }

        internal EmrTreatmentUpdateBehaviorListEv(CommonParam param, List<EMR_TREATMENT> data, List<EMR_TREATMENT> beforeUpdates)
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
                List<EMR_TREATMENT> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                if (IsNotNullOrEmpty(this.befores))
                {
                    listRaw = this.befores;
                }
                else
                {
                    valid = valid && EmrTreatmentCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                }
                valid = valid && EmrTreatmentCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrTreatmentCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (EMR_TREATMENT data in this.entity)
                    {
                        valid = valid && EmrTreatmentCheckVerifyExistsCode.Verify(param, data.TREATMENT_CODE, data.ID);
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrTreatmentDAO.UpdateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrTreatment__SuaThatBai);
                            throw new Exception("Sua EMR_TREATMENT that bai");
                        }
                        result = true;
                        this.recentTreatments.AddRange(listRaw);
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
