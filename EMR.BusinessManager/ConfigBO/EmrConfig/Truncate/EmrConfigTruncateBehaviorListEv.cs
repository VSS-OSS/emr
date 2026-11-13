using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrConfig;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.ConfigBO.EmrConfig.Truncate
{
    class EmrConfigTruncateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_CONFIG> befores;
        private List<EMR_CONFIG> entity;
        private bool isRun = false;

        internal EmrConfigTruncateBehaviorListEv(List<EMR_CONFIG> data, List<EMR_CONFIG> beforeUpdates)
            : base()
        {
            this.entity = data;
            this.befores = beforeUpdates;
        }

        internal EmrConfigTruncateBehaviorListEv(CommonParam param, List<EMR_CONFIG> data, List<EMR_CONFIG> beforeUpdates)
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
                List<EMR_CONFIG> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                if (IsNotNullOrEmpty(this.befores))
                {
                    listRaw = this.befores;
                }
                else
                {
                    valid = valid && EmrConfigCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                }
                valid = valid && EmrConfigCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrConfigCheckVerifyConstraint.Verify(param, listRaw.Select(s => s.ID).ToList());
                if (valid)
                {
                    if (!DAOWorker.EmrConfigDAO.TruncateList(this.entity))
                    {
                        throw new Exception("Xoa EMR_CONFIG that bai");
                    }
                    result = true;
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

        }
    }
}
