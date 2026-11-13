using AutoMapper;
using EMR.CheckBusiness.EmrDevice;
using EMR.ConfigManager;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDeviceBO;
using EMR.GetManager.GetDeviceBO.EmrDevice.Ev;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DeviceBO.EmrDevice.Register
{
    class EmrDeviceRegisterBehaviorSDO : BusinessBase, IExecute
    {
        private EmrDeviceSDO data;
        private bool isRun = false;
        private EMR_DEVICE recentDevice;

        private IExecute emrDeviceCreate;
        private IExecute emrDeviceUpdate;

        internal EmrDeviceRegisterBehaviorSDO(EmrDeviceSDO sdo)
            : base()
        {
            this.data = sdo;
        }

        internal EmrDeviceRegisterBehaviorSDO(CommonParam param, EmrDeviceSDO sdo)
            : base(param)
        {
            this.data = sdo;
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
                    resultData = this.recentDevice;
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
                List<EMR_DEVICE> lstDevice = null;

                valid = valid & EmrDeviceCheckVerifyValidData.Verify(param, data);
                valid = valid && EmrDeviceCheckVerifyCode.VerifyTokenDeviceNoSetError(param, data.TokenDevice, ref lstDevice);
                valid = valid && (lstDevice == null || EmrDeviceCheckVerifyIsUnlock.Verify(param, lstDevice));

                if (valid)
                {
                    EMR_DEVICE raw = new EMR_DEVICE();
                    if (lstDevice == null || lstDevice.Count == 0)
                    {
                        raw.DEVICE_CODE = data.DeviceId;
                        raw.TOKEN_DEVICE = data.TokenDevice;
                        raw.LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                        raw.USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                        raw.DEVICE_TYPE = data.DeviceType;
                        raw.LAST_REGISTER_TIME = Inventec.Common.DateTime.Get.Now().Value;
                        this.emrDeviceCreate = new DeviceBusinessObject(param).CreateBehavior<EMR_DEVICE>(raw);
                        if (this.emrDeviceCreate == null || !this.emrDeviceCreate.Run())
                        {
                            throw new Exception("Tao EMR_DEVICE that bai");
                        }
                    }
                    else if (lstDevice.Count == 1)
                    {
                        Mapper.CreateMap<EMR_DEVICE, EMR_DEVICE>();
                        EMR_DEVICE before = Mapper.Map<EMR_DEVICE>(lstDevice.FirstOrDefault());
                        raw.ID = before.ID;
                        raw.DEVICE_CODE = data.DeviceId;
                        raw.TOKEN_DEVICE = data.TokenDevice;
                        raw.LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                        raw.USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                        raw.DEVICE_TYPE = data.DeviceType;
                        raw.LAST_REGISTER_TIME = Inventec.Common.DateTime.Get.Now().Value;
                        this.emrDeviceUpdate = new DeviceBusinessObject(param).UpdateBehavior<EMR_DEVICE>(raw, before);
                        if (this.emrDeviceUpdate == null || !this.emrDeviceUpdate.Run())
                        {
                            throw new Exception("Cap nhat EMR_DEVICE that bai");
                        }
                    }
                    else if (lstDevice.Count > 1)
                    {
                        raw = lstDevice.OrderByDescending(t => t.LAST_REGISTER_TIME).FirstOrDefault();
                        Mapper.CreateMap<EMR_DEVICE, EMR_DEVICE>();
                        EMR_DEVICE before = Mapper.Map<EMR_DEVICE>(raw);
                        raw.ID = before.ID;
                        raw.DEVICE_CODE = data.DeviceId;
                        raw.TOKEN_DEVICE = data.TokenDevice;
                        raw.LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                        raw.USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                        raw.DEVICE_TYPE = data.DeviceType;
                        raw.LAST_REGISTER_TIME = Inventec.Common.DateTime.Get.Now().Value;
                        this.emrDeviceUpdate = new DeviceBusinessObject(param).UpdateBehavior<EMR_DEVICE>(raw, before);
                        if (this.emrDeviceUpdate == null || !this.emrDeviceUpdate.Run())
                        {
                            throw new Exception("Cap nhat EMR_DEVICE that bai");
                        }

                        List<EMR_DEVICE> lstDelete = lstDevice.Where(t => t.ID != raw.ID).ToList();
                        if (IsNotNullOrEmpty(lstDelete) && !new DeviceBusinessObject(param).Truncate<List<EMR_DEVICE>>(lstDelete, lstDelete))
                        {
                            throw new Exception("Xoa EMR_DEVICE that bai");
                        }

                    }
                    this.recentDevice = raw;
                    result = true;
                    EmrDeviceCFG.Reset();
                }

            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        

        void IExecute.Rollback()
        {
            throw new NotImplementedException();
        }
    }
}
