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

namespace EMR.BusinessManager.DeviceBO.EmrDevice.Delete
{
    class EmrDeviceDeleteBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_DEVICE> recentDevices = new List<EMR_DEVICE>();
        private EMR_DEVICE entity;
        private bool isRun = false;

        internal EmrDeviceDeleteBehaviorEv(EMR_DEVICE data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDeviceDeleteBehaviorEv(CommonParam param, EMR_DEVICE data)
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
                EMR_DEVICE raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrDeviceCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                valid = valid && EmrDeviceCheckVerifyIsUnlock.Verify(param, raw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_DEVICE, EMR_DEVICE>();
                    EMR_DEVICE before = AutoMapper.Mapper.Map<EMR_DEVICE>(raw);

                    if (!DAOWorker.EmrDeviceDAO.Delete(raw))
                    {
                        throw new Exception("Xoa EMR_DEVICE that bai");
                    }
                    result = true;
                    this.recentDevices.Add(before);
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
