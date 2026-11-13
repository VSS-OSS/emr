using EMR.BusinessManager.EventLogUtil;
using EMR.CheckBusiness.EmrTreatment;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EMR.BusinessManager.TreatmentBO.EmrTreatment.ApproveSign.Unapprove
{
    class EmrTreatmentUnapproveBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_TREATMENT> recentTreatments = new List<EMR_TREATMENT>();

        private long entity;
        private bool isRun = false;

        internal EmrTreatmentUnapproveBehaviorEv(long data)
            : base()
        {
            this.entity = data;
        }

        internal EmrTreatmentUnapproveBehaviorEv(CommonParam param, long data)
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

                EMR_TREATMENT raw = null;

                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrTreatmentCheckVerifyIsUnlock.Verify(param, this.entity, ref raw);
                valid = valid && EmrTreatmentCheckVerifyUnapprovalSign.Verify(param, raw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_TREATMENT, EMR_TREATMENT>();
                    EMR_TREATMENT before = AutoMapper.Mapper.Map<EMR_TREATMENT>(raw);

                    raw.APPROVAL_SIGN_STATUS = IMSys.DbConfig.EMR_RS.EMR_APPROVAL_SIGN_STATUS.CXL;
                    raw.LAST_APPROVAL_SIGNER_ID = null;

                    if (!DAOWorker.EmrTreatmentDAO.Update(raw))
                    {
                        throw new Exception("Cap nhat EMR_TREATMENT that bai");
                    }

                    result = true;
                    this.recentTreatments.Add(before);

                    //lưu nhật ký tác động
                    new EventLogGenerator(LibraryEventLog.EventLog.Enum.EmrTreatment_HuyKyDuyetHoSo).TreatmentCode(raw.TREATMENT_CODE).Run();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
                this.isRun = false;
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
