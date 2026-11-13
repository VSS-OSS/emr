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

namespace EMR.BusinessManager.SignerBO.EmrSigner.Update
{
    class EmrSignerUpdateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_SIGNER> recentSigners = new List<EMR_SIGNER>();
        private List<EMR_SIGNER> entity;
        private List<EMR_SIGNER> befores;
        private bool isRun = false;

        internal EmrSignerUpdateBehaviorListEv(List<EMR_SIGNER> data, List<EMR_SIGNER> beforeUpdates)
            : base()
        {
            this.entity = data;
            this.befores = beforeUpdates;
        }

        internal EmrSignerUpdateBehaviorListEv(CommonParam param, List<EMR_SIGNER> data, List<EMR_SIGNER> beforeUpdates)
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
                List<EMR_SIGNER> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                if (IsNotNullOrEmpty(this.befores))
                {
                    listRaw = this.befores;
                }
                else
                {
                    valid = valid && EmrSignerCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                }
                valid = valid && EmrSignerCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrSignerCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (var data in this.entity)
                    {
                        valid = valid && EmrSignerCheckVerifyExistsLoginname.Verify(param, data.LOGINNAME, data.ID);
                        if (valid)
                        {
                            EMR_SIGNER raw = listRaw != null ? listRaw.FirstOrDefault(o => o.ID == data.ID) : null;
                            if (EMR.ConfigManager.EmrSignCFG.HSM_INTEGRATE_OPTION == ConfigManager.EmrSignCFG.HSMIntegrateOption.HSM_ESIGNCLOUD
                                && raw != null && data.HSM_USER_CODE != raw.HSM_USER_CODE)
                            {
                                string afterCryptPcode = BVTimHN.ConvertUtil.cryptPcode(data.HSM_USER_CODE);
                                if (!String.IsNullOrEmpty(afterCryptPcode))
                                    data.HSM_USER_CODE = afterCryptPcode;
                            }
                        }
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrSignerDAO.UpdateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrSigner__SuaThatBai);
                            throw new Exception("Sua EMR_SIGNER that bai");
                        }
                        result = true;
                        this.recentSigners.AddRange(listRaw);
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
