using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrPatientSignAuth
{
    public partial class EmrPatientSignAuthDAO : EntityBase
    {
        private EmrPatientSignAuthCreate CreateWorker
        {
            get
            {
                return (EmrPatientSignAuthCreate)Worker.Get<EmrPatientSignAuthCreate>();
            }
        }
        private EmrPatientSignAuthUpdate UpdateWorker
        {
            get
            {
                return (EmrPatientSignAuthUpdate)Worker.Get<EmrPatientSignAuthUpdate>();
            }
        }
        private EmrPatientSignAuthDelete DeleteWorker
        {
            get
            {
                return (EmrPatientSignAuthDelete)Worker.Get<EmrPatientSignAuthDelete>();
            }
        }
        private EmrPatientSignAuthTruncate TruncateWorker
        {
            get
            {
                return (EmrPatientSignAuthTruncate)Worker.Get<EmrPatientSignAuthTruncate>();
            }
        }
        private EmrPatientSignAuthGet GetWorker
        {
            get
            {
                return (EmrPatientSignAuthGet)Worker.Get<EmrPatientSignAuthGet>();
            }
        }
        private EmrPatientSignAuthCheck CheckWorker
        {
            get
            {
                return (EmrPatientSignAuthCheck)Worker.Get<EmrPatientSignAuthCheck>();
            }
        }

        public bool Create(EMR_PATIENT_SIGN_AUTH data)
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

        public bool CreateList(List<EMR_PATIENT_SIGN_AUTH> listData)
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

        public bool Update(EMR_PATIENT_SIGN_AUTH data)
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

        public bool UpdateList(List<EMR_PATIENT_SIGN_AUTH> listData)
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

        public bool Delete(EMR_PATIENT_SIGN_AUTH data)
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

        public bool DeleteList(List<EMR_PATIENT_SIGN_AUTH> listData)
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

        public bool Truncate(EMR_PATIENT_SIGN_AUTH data)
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

        public bool TruncateList(List<EMR_PATIENT_SIGN_AUTH> listData)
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

        public List<EMR_PATIENT_SIGN_AUTH> Get(EmrPatientSignAuthSO search, CommonParam param)
        {
            List<EMR_PATIENT_SIGN_AUTH> result = new List<EMR_PATIENT_SIGN_AUTH>();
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

        public EMR_PATIENT_SIGN_AUTH GetById(long id, EmrPatientSignAuthSO search)
        {
            EMR_PATIENT_SIGN_AUTH result = null;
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
