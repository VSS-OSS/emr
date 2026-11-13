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
    class EmrSignerAuthTokenDeleteBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_SIGNER_AUTH_TOKEN> recentAttachments = new List<EMR_SIGNER_AUTH_TOKEN>();
        private List<EMR_SIGNER_AUTH_TOKEN> entity;
        private bool isRun = false;

        internal EmrSignerAuthTokenDeleteBehaviorListEv(List<EMR_SIGNER_AUTH_TOKEN> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrSignerAuthTokenDeleteBehaviorListEv(CommonParam param, List<EMR_SIGNER_AUTH_TOKEN> data)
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
                List<EMR_SIGNER_AUTH_TOKEN> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                valid = valid && EmrSignerAuthTokenCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                valid = valid && EmrSignerAuthTokenCheckVerifyIsUnlock.Verify(param, listRaw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_SIGNER_AUTH_TOKEN, EMR_SIGNER_AUTH_TOKEN>();
                    List<EMR_SIGNER_AUTH_TOKEN> befores = AutoMapper.Mapper.Map<List<EMR_SIGNER_AUTH_TOKEN>>(listRaw);

                    if (!DAOWorker.EmrSignerAuthTokenDAO.TruncateList(listRaw))
                    {
                        throw new Exception("Xoa EMR_SIGNER_AUTH_TOKEN that bai");
                    }
                    result = true;
                    this.recentAttachments.AddRange(befores);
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
