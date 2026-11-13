using EMR.DAO.EmrAttachment;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.DAO.EmrSignerAuthToken
{
    public partial class EmrSignerAuthTokenDAO : EntityBase
    {
        private EmrSignerAuthTokenCreate CreateWorker
        {
            get
            {
                return (EmrSignerAuthTokenCreate)Worker.Get<EmrSignerAuthTokenCreate>();
            }
        }
        private EmrSignerAuthTokenUpdate UpdateWorker
        {
            get
            {
                return (EmrSignerAuthTokenUpdate)Worker.Get<EmrSignerAuthTokenUpdate>();
            }
        }
        private EmrSignerAuthTokenDelete DeleteWorker
        {
            get
            {
                return (EmrSignerAuthTokenDelete)Worker.Get<EmrSignerAuthTokenDelete>();
            }
        }
        private EmrSignerAuthTokenTruncate TruncateWorker
        {
            get
            {
                return (EmrSignerAuthTokenTruncate)Worker.Get<EmrSignerAuthTokenTruncate>();
            }
        }
        private EmrSignerAuthTokenGet GetWorker
        {
            get
            {
                return (EmrSignerAuthTokenGet)Worker.Get<EmrSignerAuthTokenGet>();
            }
        }
        private EmrSignerAuthTokenCheck CheckWorker
        {
            get
            {
                return (EmrSignerAuthTokenCheck)Worker.Get<EmrSignerAuthTokenCheck>();
            }
        }

        public bool Create(EMR_SIGNER_AUTH_TOKEN data)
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

        public bool CreateList(List<EMR_SIGNER_AUTH_TOKEN> listData)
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

        public bool Update(EMR_SIGNER_AUTH_TOKEN data)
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

        public bool UpdateList(List<EMR_SIGNER_AUTH_TOKEN> listData)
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

        public bool Delete(EMR_SIGNER_AUTH_TOKEN data)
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

        public bool DeleteList(List<EMR_SIGNER_AUTH_TOKEN> listData)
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

        public bool Truncate(EMR_SIGNER_AUTH_TOKEN data)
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

        public bool TruncateList(List<EMR_SIGNER_AUTH_TOKEN> listData)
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

        public List<EMR_SIGNER_AUTH_TOKEN> Get(EmrSignerAuthTokenSO search, CommonParam param)
        {
            List<EMR_SIGNER_AUTH_TOKEN> result = new List<EMR_SIGNER_AUTH_TOKEN>();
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

        public EMR_SIGNER_AUTH_TOKEN GetById(long id, EmrSignerAuthTokenSO search)
        {
            EMR_SIGNER_AUTH_TOKEN result = null;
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
