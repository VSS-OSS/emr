using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrTreatment
{
    public partial class EmrTreatmentDAO : EntityBase
    {
        private EmrTreatmentCreate CreateWorker
        {
            get
            {
                return (EmrTreatmentCreate)Worker.Get<EmrTreatmentCreate>();
            }
        }
        private EmrTreatmentUpdate UpdateWorker
        {
            get
            {
                return (EmrTreatmentUpdate)Worker.Get<EmrTreatmentUpdate>();
            }
        }
        private EmrTreatmentDelete DeleteWorker
        {
            get
            {
                return (EmrTreatmentDelete)Worker.Get<EmrTreatmentDelete>();
            }
        }
        private EmrTreatmentTruncate TruncateWorker
        {
            get
            {
                return (EmrTreatmentTruncate)Worker.Get<EmrTreatmentTruncate>();
            }
        }
        private EmrTreatmentGet GetWorker
        {
            get
            {
                return (EmrTreatmentGet)Worker.Get<EmrTreatmentGet>();
            }
        }
        private EmrTreatmentCheck CheckWorker
        {
            get
            {
                return (EmrTreatmentCheck)Worker.Get<EmrTreatmentCheck>();
            }
        }

        public bool Create(EMR_TREATMENT data)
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

        public bool CreateList(List<EMR_TREATMENT> listData)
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

        public bool Update(EMR_TREATMENT data)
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

        public bool UpdateList(List<EMR_TREATMENT> listData)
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

        public bool Delete(EMR_TREATMENT data)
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

        public bool DeleteList(List<EMR_TREATMENT> listData)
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

        public bool Truncate(EMR_TREATMENT data)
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

        public bool TruncateList(List<EMR_TREATMENT> listData)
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

        public List<EMR_TREATMENT> Get(EmrTreatmentSO search, CommonParam param)
        {
            List<EMR_TREATMENT> result = new List<EMR_TREATMENT>();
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

        public EMR_TREATMENT GetById(long id, EmrTreatmentSO search)
        {
            EMR_TREATMENT result = null;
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
