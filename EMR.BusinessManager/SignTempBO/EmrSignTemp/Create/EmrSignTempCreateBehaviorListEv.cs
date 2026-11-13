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

namespace EMR.BusinessManager.SignTempBO.EmrSignTemp.Create
{
    class EmrSignTempCreateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_SIGN_TEMP> recentSignTemps = new List<EMR_SIGN_TEMP>();
        private List<EMR_SIGN_TEMP> entity;
        private bool isRun = false;

        internal EmrSignTempCreateBehaviorListEv(List<EMR_SIGN_TEMP> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrSignTempCreateBehaviorListEv(CommonParam param, List<EMR_SIGN_TEMP> data)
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
                valid = valid && EmrSignTempCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (EMR_SIGN_TEMP data in this.entity)
                    {
                        valid = valid && EmrSignTempCheckVerifyExistsCode.Verify(param, data.SIGN_TEMP_CODE, null);
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrSignTempDAO.CreateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrSignTemp__TaoThatBai);
                            throw new Exception("Tao EMR_SIGN_TEMP that bai");
                        }
                        result = true;
                        this.recentSignTemps.AddRange(this.entity);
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
                    if (!DAOWorker.EmrSignTempDAO.TruncateList(this.recentSignTemps))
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
