using EMR.CheckBusiness.EmrSignerAuthToken;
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

namespace EMR.BusinessManager.DocumentBO.EmrSignerAuthToken.Delete
{
    class EmrSignerAuthTokenDeleteBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_SIGNER_AUTH_TOKEN> recentAttachments = new List<EMR_SIGNER_AUTH_TOKEN>();
        private EMR_SIGNER_AUTH_TOKEN entity;
        private bool isRun = false;

        internal EmrSignerAuthTokenDeleteBehaviorEv(EMR_SIGNER_AUTH_TOKEN data)
            : base()
        {
            this.entity = data;
        }

        internal EmrSignerAuthTokenDeleteBehaviorEv(CommonParam param, EMR_SIGNER_AUTH_TOKEN data)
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
                EMR_SIGNER_AUTH_TOKEN raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrSignerAuthTokenCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                valid = valid && EmrSignerAuthTokenCheckVerifyIsUnlock.Verify(param, raw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_SIGNER_AUTH_TOKEN, EMR_SIGNER_AUTH_TOKEN>();
                    EMR_SIGNER_AUTH_TOKEN before = AutoMapper.Mapper.Map<EMR_SIGNER_AUTH_TOKEN>(raw);

                    if (!DAOWorker.EmrSignerAuthTokenDAO.Truncate(raw))
                    {
                        throw new Exception("Xoa EMR_SIGNER_AUTH_TOKEN that bai");
                    }
                    result = true;
                    this.recentAttachments.Add(before);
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
                if (IsNotNullOrEmpty(this.recentAttachments))
                {
                    if (!DAOWorker.EmrSignerAuthTokenDAO.UpdateList(this.recentAttachments))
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
