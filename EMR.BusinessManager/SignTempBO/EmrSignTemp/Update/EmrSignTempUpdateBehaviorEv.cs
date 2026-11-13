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

namespace EMR.BusinessManager.SignTempBO.EmrSignTemp.Update
{
    class EmrSignTempUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_SIGN_TEMP> recentSignTemps = new List<EMR_SIGN_TEMP>();
        private EMR_SIGN_TEMP entity;
        private EMR_SIGN_TEMP before;
        private bool isRun = false;

        internal EmrSignTempUpdateBehaviorEv(EMR_SIGN_TEMP data, EMR_SIGN_TEMP beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrSignTempUpdateBehaviorEv(CommonParam param, EMR_SIGN_TEMP data, EMR_SIGN_TEMP beforeUpdate)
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
                EMR_SIGN_TEMP raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before == null)
                {
                    valid = valid && EmrSignTempCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                else
                {
                    raw = this.before;
                }
                valid = valid && EmrSignTempCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrSignTempCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrSignTempCheckVerifyExistsCode.Verify(param, this.entity.SIGN_TEMP_CODE, this.entity.ID);
                if (valid)
                {
                    if (!DAOWorker.EmrSignTempDAO.Update(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrSignTemp__SuaThatBai);
                        throw new Exception("Sua EMR_SIGN_TEMP that bai");
                    }
                    result = true;
                    this.recentSignTemps.Add(raw);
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
