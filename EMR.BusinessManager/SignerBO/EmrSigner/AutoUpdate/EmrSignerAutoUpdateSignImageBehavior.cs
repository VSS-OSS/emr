using EMR.CheckBusiness.EmrSigner;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.BusinessManager.SignerBO.EmrSigner.AutoUpdate
{
    class EmrSignerAutoUpdateSignImageBehavior : BusinessBase, IExecute
    {
        private List<EMR_SIGNER> recentSigners = new List<EMR_SIGNER>();
        private EMR_SIGNER entity = null;
        private bool isRun = false;

        internal EmrSignerAutoUpdateSignImageBehavior(EMR_SIGNER data)
            : base()
        {
            this.entity = data;
        }

        internal EmrSignerAutoUpdateSignImageBehavior(CommonParam param, EMR_SIGNER data)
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
                EMR_SIGNER raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrSignerCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                valid = valid && this.ValidConfig();
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_SIGNER, EMR_SIGNER>();
                    EMR_SIGNER before = AutoMapper.Mapper.Map<EMR_SIGNER>(raw);
                    bool success = false;
                    switch (EMR.ConfigManager.EmrSignCFG.HSM_INTEGRATE_OPTION)
                    {
                        case EMR.ConfigManager.EmrSignCFG.HSMIntegrateOption.HSM_EASYSIGN:
                            success = GetImageDataHSM_EASYSIGN(raw);
                            break;
                        default:
                            throw new Exception("He Thong Hsm Hien Tai Chua Ho Tro Lay Anh Chu Ky");
                            break;
                    }
                    if (success)
                    {
                        if (!DAOWorker.EmrSignerDAO.Update(raw))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrSigner__SuaThatBai);
                            throw new Exception("Sua EMR_SIGNER that bai");
                        }
                        this.entity = raw;
                        result = true;
                        this.recentSigners.Add(before);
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

        private bool GetImageDataHSM_EASYSIGN(EMR_SIGNER signer)
        {
            bool result = false;
            try
            {
                Inventec.Sign.EasySignca.Model.GetImageADO resultData = new Inventec.Sign.EasySignca.SignProcessor().GetImage(signer.PCA_SERIAL);
                if (resultData != null)
                {
                    if (resultData.Success && IsNotNullOrEmpty(resultData.Base64Image))
                    {
                        signer.SIGN_IMAGE = Convert.FromBase64String(resultData.Base64Image);
                        result = true;
                    }
                }
                if (!result)
                    Inventec.Common.Logging.LogSystem.Error("Khong lay duoc anh chu ky :" + Inventec.Common.Logging.LogUtil.TraceData("resultData(GetImageADO)", resultData));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
            
        }

        private bool ValidConfig()
        {
            if (EMR.ConfigManager.EmrSignCFG.HSM_INTEGRATE_OPTION == ConfigManager.EmrSignCFG.HSMIntegrateOption.HSM_EASYSIGN)
            {
                return true;
            }
            else
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSigner__HeThongHsmHienTaiChuaHoTroLayAnhChuKy);
                return false;
            }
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
