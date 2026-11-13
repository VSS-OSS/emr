using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrSignTemp;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.CheckBusiness.EmrTreatment;
using System.IO;
using Inventec.Fss.Utility;
using EMR.GetManager.GetSignTempBO;
using EMR.BusinessManager.SplitPdf;

namespace EMR.BusinessManager.SignTempBO.EmrSignTemp.Delete
{
    class EmrSignTempDeleteBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_SIGN_TEMP> recentSignTemps = new List<EMR_SIGN_TEMP>();
        private EMR_SIGN_TEMP entity;
        private bool isRun = false;

        internal EmrSignTempDeleteBehaviorEv(EMR_SIGN_TEMP data)
            : base()
        {
            this.entity = data;
        }

        internal EmrSignTempDeleteBehaviorEv(CommonParam param, EMR_SIGN_TEMP data)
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
                EMR_SIGN_TEMP raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrSignTempCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                valid = valid && EmrSignTempCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrSignTempCheckVerifyIsCreator.Verify(param, raw);

                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_SIGN_TEMP, EMR_SIGN_TEMP>();
                    EMR_SIGN_TEMP before = AutoMapper.Mapper.Map<EMR_SIGN_TEMP>(raw);

                    if (!DAOWorker.EmrSignTempDAO.Delete(raw))
                    {
                        throw new Exception("Xoa EMR_SIGN_TEMP that bai");
                    }
                    result = true;
                    this.recentSignTemps.Add(before);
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
                if (IsNotNullOrEmpty(this.recentSignTemps))
                {
                    if (!DAOWorker.EmrSignTempDAO.UpdateList(this.recentSignTemps))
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
