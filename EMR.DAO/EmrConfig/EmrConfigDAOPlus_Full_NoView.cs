using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrConfig
{
    public partial class EmrConfigDAO : EntityBase
    {
        public EMR_CONFIG GetByKey(string key, EmrConfigSO search)
        {
            EMR_CONFIG result = null;

            try
            {
                result = GetWorker.GetByKey(key, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }

        public Dictionary<string, EMR_CONFIG> GetDicByKey(EmrConfigSO search, CommonParam param)
        {
            Dictionary<string, EMR_CONFIG> result = new Dictionary<string, EMR_CONFIG>();
            try
            {
                result = GetWorker.GetDicByKey(search, param);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }

            return result;
        }

        public bool ExistsKey(string key, long? id)
        {

            try
            {
                return CheckWorker.ExistsKey(key, id);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                throw;
            }
        }
    }
}
