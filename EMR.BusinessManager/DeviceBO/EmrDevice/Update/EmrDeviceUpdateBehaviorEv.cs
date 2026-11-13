using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrDevice;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.DeviceBO.EmrDevice.Update
{
    class EmrDeviceUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_DEVICE> recentDevices = new List<EMR_DEVICE>();
        private EMR_DEVICE entity;
        private EMR_DEVICE before;
        private bool isRun = false;

        internal EmrDeviceUpdateBehaviorEv(EMR_DEVICE data, EMR_DEVICE beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrDeviceUpdateBehaviorEv(CommonParam param, EMR_DEVICE data, EMR_DEVICE beforeUpdate)
            : base(param)
        {
            this.entity = data;
            this.before = beforeUpdate;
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
                EMR_DEVICE raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before == null)
                {
                    valid = valid && EmrDeviceCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                else
                {
                    raw = this.before;
                }
                valid = valid && EmrDeviceCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrDeviceCheckVerifyIsUnlock.Verify(param, raw);
                if (valid)
                {
                    if (!DAOWorker.EmrDeviceDAO.Update(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrDevice__SuaThatBai);
                        throw new Exception("Sua EMR_DEVICE that bai");
                    }
                    result = true;
                    this.recentDevices.Add(raw);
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
                if (IsNotNullOrEmpty(this.recentDevices))
                {
                    if (!DAOWorker.EmrDeviceDAO.UpdateList(this.recentDevices))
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
