using AutoMapper;
using EMR.CheckBusiness.EmrDevice;
using EMR.ConfigManager;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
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

namespace EMR.BusinessManager.DeviceBO.EmrDevice.Remove
{
    class EmrDeviceRemoveBehaviorSDO : BusinessBase, IExecute
    {
        private EmrDeviceSDO data;
        private bool isRun = false;

        internal EmrDeviceRemoveBehaviorSDO(EmrDeviceSDO sdo)
            : base()
        {
            this.data = sdo;
        }

        internal EmrDeviceRemoveBehaviorSDO(CommonParam param, EmrDeviceSDO sdo)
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
                result = this.Run();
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
                List<EMR_DEVICE> raw = null;

                valid = valid & EmrDeviceCheckVerifyValidData.VerifyForRemove(param, data);
                valid = valid && EmrDeviceCheckVerifyCode.VerifyTokenDeviceNoSetError(param, data.TokenDevice, ref raw);
                valid = valid && EmrDeviceCheckVerifyIsUnlock.Verify(param, raw);

                if (valid)
                {
                    if (!IsNotNullOrEmpty(raw))
                    {
                        return true;
                    }
                    else if (!DAOWorker.EmrDeviceDAO.TruncateList(raw))
                    {
                        throw new Exception("Xoa EmrDevice that bai");
                    }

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
