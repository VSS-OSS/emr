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

namespace EMR.BusinessManager.TreatmentBO.EmrTreatment.Create
{
    class EmrTreatmentCreateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_TREATMENT> recentTreatments = new List<EMR_TREATMENT>();
        private List<EMR_TREATMENT> entity;
        private bool isRun = false;

        internal EmrTreatmentCreateBehaviorListEv(List<EMR_TREATMENT> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrTreatmentCreateBehaviorListEv(CommonParam param, List<EMR_TREATMENT> data)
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
                valid = valid && EmrTreatmentCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (EMR_TREATMENT data in this.entity)
                    {
                        valid = valid && EmrTreatmentCheckVerifyExistsCode.Verify(param, data.TREATMENT_CODE, null);
                        valid = valid && EMR.CheckBusiness.License.LicenseCheck.Verify(param, data.MEDI_ORG_CODE, Constant.APPLICATION_CODE);
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrTreatmentDAO.CreateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrTreatment__TaoThatBai);
                            throw new Exception("Tao EMR_TREATMENT that bai");
                        }
                        result = true;
                        this.recentTreatments.AddRange(this.entity);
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
                    if (!DAOWorker.EmrTreatmentDAO.TruncateList(this.recentTreatments))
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
