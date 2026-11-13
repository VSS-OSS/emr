using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrVersion;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.DocumentBO.EmrVersion.Truncate
{
    class EmrVersionTruncateBehaviorListId : BusinessBase, IExecute
    {
        private List<long> entity;
        private bool isRun = false;

        internal EmrVersionTruncateBehaviorListId(List<long> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrVersionTruncateBehaviorListId(CommonParam param, List<long> data)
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
                List<EMR_VERSION> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                valid = valid && EmrVersionCheckVerifyId.Verify(param, this.entity, ref listRaw);
                valid = valid && EmrVersionCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrVersionCheckVerifyConstraint.Verify(param, this.entity);
                if (valid)
                {
                    if (!DAOWorker.EmrVersionDAO.TruncateList(listRaw))
                    {
                        throw new Exception("Xoa EMR_VERSION that bai");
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
