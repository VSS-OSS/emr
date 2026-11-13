using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrSignFlowUser
{
    public partial class EmrSignFlowUserDAO : EntityBase
    {
        private EmrSignFlowUserCreate CreateWorker
        {
            get
            {
                return (EmrSignFlowUserCreate)Worker.Get<EmrSignFlowUserCreate>();
            }
        }
        private EmrSignFlowUserUpdate UpdateWorker
        {
            get
            {
                return (EmrSignFlowUserUpdate)Worker.Get<EmrSignFlowUserUpdate>();
            }
        }
        private EmrSignFlowUserDelete DeleteWorker
        {
            get
            {
                return (EmrSignFlowUserDelete)Worker.Get<EmrSignFlowUserDelete>();
            }
        }
        private EmrSignFlowUserTruncate TruncateWorker
        {
            get
            {
                return (EmrSignFlowUserTruncate)Worker.Get<EmrSignFlowUserTruncate>();
            }
        }
        private EmrSignFlowUserGet GetWorker
        {
            get
            {
                return (EmrSignFlowUserGet)Worker.Get<EmrSignFlowUserGet>();
            }
        }
        private EmrSignFlowUserCheck CheckWorker
        {
            get
            {
                return (EmrSignFlowUserCheck)Worker.Get<EmrSignFlowUserCheck>();
            }
        }

        public bool Create(EMR_SIGN_FLOW_USER data)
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

        public bool CreateList(List<EMR_SIGN_FLOW_USER> listData)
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

        public bool Update(EMR_SIGN_FLOW_USER data)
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

        public bool UpdateList(List<EMR_SIGN_FLOW_USER> listData)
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

        public bool Delete(EMR_SIGN_FLOW_USER data)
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

        public bool DeleteList(List<EMR_SIGN_FLOW_USER> listData)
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

        public bool Truncate(EMR_SIGN_FLOW_USER data)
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

        public bool TruncateList(List<EMR_SIGN_FLOW_USER> listData)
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

        public List<EMR_SIGN_FLOW_USER> Get(EmrSignFlowUserSO search, CommonParam param)
        {
            List<EMR_SIGN_FLOW_USER> result = new List<EMR_SIGN_FLOW_USER>();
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

        public EMR_SIGN_FLOW_USER GetById(long id, EmrSignFlowUserSO search)
        {
            EMR_SIGN_FLOW_USER result = null;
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
