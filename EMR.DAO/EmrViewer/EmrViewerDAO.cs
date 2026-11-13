using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrViewer
{
    public partial class EmrViewerDAO : EntityBase
    {
        private EmrViewerCreate CreateWorker
        {
            get
            {
                return (EmrViewerCreate)Worker.Get<EmrViewerCreate>();
            }
        }
        private EmrViewerUpdate UpdateWorker
        {
            get
            {
                return (EmrViewerUpdate)Worker.Get<EmrViewerUpdate>();
            }
        }
        private EmrViewerDelete DeleteWorker
        {
            get
            {
                return (EmrViewerDelete)Worker.Get<EmrViewerDelete>();
            }
        }
        private EmrViewerTruncate TruncateWorker
        {
            get
            {
                return (EmrViewerTruncate)Worker.Get<EmrViewerTruncate>();
            }
        }
        private EmrViewerGet GetWorker
        {
            get
            {
                return (EmrViewerGet)Worker.Get<EmrViewerGet>();
            }
        }
        private EmrViewerCheck CheckWorker
        {
            get
            {
                return (EmrViewerCheck)Worker.Get<EmrViewerCheck>();
            }
        }

        public bool Create(EMR_VIEWER data)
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

        public bool CreateList(List<EMR_VIEWER> listData)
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

        public bool Update(EMR_VIEWER data)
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

        public bool UpdateList(List<EMR_VIEWER> listData)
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

        public bool Delete(EMR_VIEWER data)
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

        public bool DeleteList(List<EMR_VIEWER> listData)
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

        public bool Truncate(EMR_VIEWER data)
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

        public bool TruncateList(List<EMR_VIEWER> listData)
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

        public List<EMR_VIEWER> Get(EmrViewerSO search, CommonParam param)
        {
            List<EMR_VIEWER> result = new List<EMR_VIEWER>();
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

        public EMR_VIEWER GetById(long id, EmrViewerSO search)
        {
            EMR_VIEWER result = null;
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
