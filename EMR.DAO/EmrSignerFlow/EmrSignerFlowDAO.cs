using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrSignerFlow
{
    public partial class EmrSignerFlowDAO : EntityBase
    {
        private EmrSignerFlowCreate CreateWorker
        {
            get
            {
                return (EmrSignerFlowCreate)Worker.Get<EmrSignerFlowCreate>();
            }
        }
        private EmrSignerFlowUpdate UpdateWorker
        {
            get
            {
                return (EmrSignerFlowUpdate)Worker.Get<EmrSignerFlowUpdate>();
            }
        }
        private EmrSignerFlowDelete DeleteWorker
        {
            get
            {
                return (EmrSignerFlowDelete)Worker.Get<EmrSignerFlowDelete>();
            }
        }
        private EmrSignerFlowTruncate TruncateWorker
        {
            get
            {
                return (EmrSignerFlowTruncate)Worker.Get<EmrSignerFlowTruncate>();
            }
        }
        private EmrSignerFlowGet GetWorker
        {
            get
            {
                return (EmrSignerFlowGet)Worker.Get<EmrSignerFlowGet>();
            }
        }
        private EmrSignerFlowCheck CheckWorker
        {
            get
            {
                return (EmrSignerFlowCheck)Worker.Get<EmrSignerFlowCheck>();
            }
        }

        public bool Create(EMR_SIGNER_FLOW data)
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

        public bool CreateList(List<EMR_SIGNER_FLOW> listData)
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

        public bool Update(EMR_SIGNER_FLOW data)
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

        public bool UpdateList(List<EMR_SIGNER_FLOW> listData)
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

        public bool Delete(EMR_SIGNER_FLOW data)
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

        public bool DeleteList(List<EMR_SIGNER_FLOW> listData)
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

        public bool Truncate(EMR_SIGNER_FLOW data)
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

        public bool TruncateList(List<EMR_SIGNER_FLOW> listData)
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

        public List<EMR_SIGNER_FLOW> Get(EmrSignerFlowSO search, CommonParam param)
        {
            List<EMR_SIGNER_FLOW> result = new List<EMR_SIGNER_FLOW>();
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

        public EMR_SIGNER_FLOW GetById(long id, EmrSignerFlowSO search)
        {
            EMR_SIGNER_FLOW result = null;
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
