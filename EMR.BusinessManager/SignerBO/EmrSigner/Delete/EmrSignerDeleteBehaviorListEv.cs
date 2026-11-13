using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrSigner;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.SignerBO.EmrSigner.Delete
{
    class EmrSignerDeleteBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_SIGNER> recentSigners = new List<EMR_SIGNER>();
        private List<EMR_SIGNER> entity;
        private bool isRun = false;

        internal EmrSignerDeleteBehaviorListEv(List<EMR_SIGNER> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrSignerDeleteBehaviorListEv(CommonParam param, List<EMR_SIGNER> data)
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
                List<EMR_SIGNER> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                valid = valid && EmrSignerCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                valid = valid && EmrSignerCheckVerifyIsUnlock.Verify(param, listRaw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_SIGNER, EMR_SIGNER>();
                    List<EMR_SIGNER> befores = AutoMapper.Mapper.Map<List<EMR_SIGNER>>(listRaw);

                    if (!DAOWorker.EmrSignerDAO.DeleteList(listRaw))
                    {
                        throw new Exception("Xoa EMR_SIGNER that bai");
                    }
                    result = true;
                    this.recentSigners.AddRange(befores);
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
                if (IsNotNullOrEmpty(this.recentSigners))
                {
                    if (!DAOWorker.EmrSignerDAO.UpdateList(this.recentSigners))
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
