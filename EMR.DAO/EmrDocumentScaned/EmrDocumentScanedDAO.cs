using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrDocumentScaned
{
    public partial class EmrDocumentScanedDAO : EntityBase
    {
        private EmrDocumentScanedCreate CreateWorker
        {
            get
            {
                return (EmrDocumentScanedCreate)Worker.Get<EmrDocumentScanedCreate>();
            }
        }
        private EmrDocumentScanedUpdate UpdateWorker
        {
            get
            {
                return (EmrDocumentScanedUpdate)Worker.Get<EmrDocumentScanedUpdate>();
            }
        }
        private EmrDocumentScanedDelete DeleteWorker
        {
            get
            {
                return (EmrDocumentScanedDelete)Worker.Get<EmrDocumentScanedDelete>();
            }
        }
        private EmrDocumentScanedTruncate TruncateWorker
        {
            get
            {
                return (EmrDocumentScanedTruncate)Worker.Get<EmrDocumentScanedTruncate>();
            }
        }
        private EmrDocumentScanedGet GetWorker
        {
            get
            {
                return (EmrDocumentScanedGet)Worker.Get<EmrDocumentScanedGet>();
            }
        }
        private EmrDocumentScanedCheck CheckWorker
        {
            get
            {
                return (EmrDocumentScanedCheck)Worker.Get<EmrDocumentScanedCheck>();
            }
        }

        public bool Create(EMR_DOCUMENT_SCANED data)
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

        public bool CreateList(List<EMR_DOCUMENT_SCANED> listData)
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

        public bool Update(EMR_DOCUMENT_SCANED data)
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

        public bool UpdateList(List<EMR_DOCUMENT_SCANED> listData)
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

        public bool Delete(EMR_DOCUMENT_SCANED data)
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

        public bool DeleteList(List<EMR_DOCUMENT_SCANED> listData)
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

        public bool Truncate(EMR_DOCUMENT_SCANED data)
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

        public bool TruncateList(List<EMR_DOCUMENT_SCANED> listData)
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

        public List<EMR_DOCUMENT_SCANED> Get(EmrDocumentScanedSO search, CommonParam param)
        {
            List<EMR_DOCUMENT_SCANED> result = new List<EMR_DOCUMENT_SCANED>();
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

        public EMR_DOCUMENT_SCANED GetById(long id, EmrDocumentScanedSO search)
        {
            EMR_DOCUMENT_SCANED result = null;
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
