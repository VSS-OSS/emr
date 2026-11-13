using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrSigner
{
    public partial class EmrSignerDAO : EntityBase
    {
        public EMR_SIGNER GetByLoginname(string loginname, EmrSignerSO search)
        {
            EMR_SIGNER result = null;

            try
            {
                result = GetWorker.GetByLoginname(loginname, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }

        public Dictionary<string, EMR_SIGNER> GetDicByLoginname(EmrSignerSO search, CommonParam param)
        {
            Dictionary<string, EMR_SIGNER> result = new Dictionary<string, EMR_SIGNER>();
            try
            {
                result = GetWorker.GetDicByLoginname(search, param);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }

            return result;
        }

        public bool ExistsLoginname(string loginname, long? id)
        {

            try
            {
                return CheckWorker.ExistsLoginname(loginname, id);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                throw;
            }
        }
    }
}
