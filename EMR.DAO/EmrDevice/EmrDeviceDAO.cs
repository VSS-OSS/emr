using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrDevice
{
    public partial class EmrDeviceDAO : EntityBase
    {
        private EmrDeviceCreate CreateWorker
        {
            get
            {
                return (EmrDeviceCreate)Worker.Get<EmrDeviceCreate>();
            }
        }
        private EmrDeviceUpdate UpdateWorker
        {
            get
            {
                return (EmrDeviceUpdate)Worker.Get<EmrDeviceUpdate>();
            }
        }
        private EmrDeviceDelete DeleteWorker
        {
            get
            {
                return (EmrDeviceDelete)Worker.Get<EmrDeviceDelete>();
            }
        }
        private EmrDeviceTruncate TruncateWorker
        {
            get
            {
                return (EmrDeviceTruncate)Worker.Get<EmrDeviceTruncate>();
            }
        }
        private EmrDeviceGet GetWorker
        {
            get
            {
                return (EmrDeviceGet)Worker.Get<EmrDeviceGet>();
            }
        }
        private EmrDeviceCheck CheckWorker
        {
            get
            {
                return (EmrDeviceCheck)Worker.Get<EmrDeviceCheck>();
            }
        }

        public bool Create(EMR_DEVICE data)
        {
            bool result = false;
            try
            {
                result = CreateWorker.Create(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool CreateList(List<EMR_DEVICE> listData)
        {
            bool result = false;
            try
            {
                result = CreateWorker.CreateList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool Update(EMR_DEVICE data)
        {
            bool result = false;
            try
            {
                result = UpdateWorker.Update(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool UpdateList(List<EMR_DEVICE> listData)
        {
            bool result = false;
            try
            {
                result = UpdateWorker.UpdateList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool Delete(EMR_DEVICE data)
        {
            bool result = false;
            try
            {
                result = DeleteWorker.Delete(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool DeleteList(List<EMR_DEVICE> listData)
        {
            bool result = false;

            try
            {
                result = DeleteWorker.DeleteList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool Truncate(EMR_DEVICE data)
        {
            bool result = false;
            try
            {
                result = TruncateWorker.Truncate(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool TruncateList(List<EMR_DEVICE> listData)
        {
            bool result = false;
            try
            {
                result = TruncateWorker.TruncateList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public List<EMR_DEVICE> Get(EmrDeviceSO search, CommonParam param)
        {
            List<EMR_DEVICE> result = new List<EMR_DEVICE>();
            try
            {
                result = GetWorker.Get(search, param);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }
            return result;
        }

        public EMR_DEVICE GetById(long id, EmrDeviceSO search)
        {
            EMR_DEVICE result = null;
            try
            {
                result = GetWorker.GetById(id, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }

        public bool IsUnLock(long id)
        {
            try
            {
                return CheckWorker.IsUnLock(id);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                throw;
            }
        }
    }
}
