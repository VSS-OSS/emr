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
    class EmrSignTempUpdateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_SIGN_TEMP> recentSignTemps = new List<EMR_SIGN_TEMP>();
        private List<EMR_SIGN_TEMP> entity;
        private List<EMR_SIGN_TEMP> befores;
        private bool isRun = false;

        internal EmrSignTempUpdateBehaviorListEv(List<EMR_SIGN_TEMP> data, List<EMR_SIGN_TEMP> beforeUpdates)
            : base()
        {
            this.entity = data;
            this.befores = beforeUpdates;
        }

        internal EmrSignTempUpdateBehaviorListEv(CommonParam param, List<EMR_SIGN_TEMP> data, List<EMR_SIGN_TEMP> beforeUpdates)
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
                List<EMR_SIGN_TEMP> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                if (IsNotNullOrEmpty(this.befores))
                {
                    listRaw = this.befores;
                }
                else
                {
                    valid = valid && EmrSignTempCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                }
                valid = valid && EmrSignTempCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrSignTempCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (EMR_SIGN_TEMP data in this.entity)
                    {
                        valid = valid && EmrSignTempCheckVerifyExistsCode.Verify(param, data.SIGN_TEMP_CODE, data.ID);
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrSignTempDAO.UpdateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrSignTemp__SuaThatBai);
                            throw new Exception("Sua EMR_SIGN_TEMP that bai");
                        }
                        result = true;
                        this.recentSignTemps.AddRange(listRaw);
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
