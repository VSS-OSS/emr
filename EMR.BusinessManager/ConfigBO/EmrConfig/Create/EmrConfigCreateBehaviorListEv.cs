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

namespace EMR.BusinessManager.ConfigBO.EmrConfig.Create
{
    class EmrConfigCreateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_CONFIG> recentConfigs = new List<EMR_CONFIG>();
        private List<EMR_CONFIG> entity;
        private bool isRun = false;

        internal EmrConfigCreateBehaviorListEv(List<EMR_CONFIG> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrConfigCreateBehaviorListEv(CommonParam param, List<EMR_CONFIG> data)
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
                valid = valid && EmrConfigCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (EMR_CONFIG data in this.entity)
                    {
                        valid = valid && EmrConfigCheckVerifyExistsKey.Verify(param, data.KEY, null);
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrConfigDAO.CreateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrConfig__TaoThatBai);
                            throw new Exception("Tao EMR_CONFIG that bai");
                        }
                        result = true;
                        this.recentConfigs.AddRange(this.entity);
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
                if (IsNotNullOrEmpty(this.recentConfigs))
                {
                    if (!DAOWorker.EmrConfigDAO.TruncateList(this.recentConfigs))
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
