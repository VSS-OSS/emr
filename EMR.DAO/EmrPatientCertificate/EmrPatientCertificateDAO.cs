using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrPatientCertificate
{
    public partial class EmrPatientCertificateDAO : EntityBase
    {
        private EmrPatientCertificateCreate CreateWorker
        {
            get
            {
                return (EmrPatientCertificateCreate)Worker.Get<EmrPatientCertificateCreate>();
            }
        }
        private EmrPatientCertificateUpdate UpdateWorker
        {
            get
            {
                return (EmrPatientCertificateUpdate)Worker.Get<EmrPatientCertificateUpdate>();
            }
        }
        private EmrPatientCertificateDelete DeleteWorker
        {
            get
            {
                return (EmrPatientCertificateDelete)Worker.Get<EmrPatientCertificateDelete>();
            }
        }
        private EmrPatientCertificateTruncate TruncateWorker
        {
            get
            {
                return (EmrPatientCertificateTruncate)Worker.Get<EmrPatientCertificateTruncate>();
            }
        }
        private EmrPatientCertificateGet GetWorker
        {
            get
            {
                return (EmrPatientCertificateGet)Worker.Get<EmrPatientCertificateGet>();
            }
        }
        private EmrPatientCertificateCheck CheckWorker
        {
            get
            {
                return (EmrPatientCertificateCheck)Worker.Get<EmrPatientCertificateCheck>();
            }
        }

        public bool Create(EMR_PATIENT_CERTIFICATE data)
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

        public bool CreateList(List<EMR_PATIENT_CERTIFICATE> listData)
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

        public bool Update(EMR_PATIENT_CERTIFICATE data)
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

        public bool UpdateList(List<EMR_PATIENT_CERTIFICATE> listData)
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

        public bool Delete(EMR_PATIENT_CERTIFICATE data)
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

        public bool DeleteList(List<EMR_PATIENT_CERTIFICATE> listData)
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

        public bool Truncate(EMR_PATIENT_CERTIFICATE data)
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

        public bool TruncateList(List<EMR_PATIENT_CERTIFICATE> listData)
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

        public List<EMR_PATIENT_CERTIFICATE> Get(EmrPatientCertificateSO search, CommonParam param)
        {
            List<EMR_PATIENT_CERTIFICATE> result = new List<EMR_PATIENT_CERTIFICATE>();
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

        public EMR_PATIENT_CERTIFICATE GetById(long id, EmrPatientCertificateSO search)
        {
            EMR_PATIENT_CERTIFICATE result = null;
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
