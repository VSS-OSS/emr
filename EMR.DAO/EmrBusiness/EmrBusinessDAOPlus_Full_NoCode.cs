using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrBusiness
{
    public partial class EmrBusinessDAO : EntityBase
    {
        public List<V_EMR_BUSINESS> GetView(EmrBusinessSO search, CommonParam param)
        {
            List<V_EMR_BUSINESS> result = new List<V_EMR_BUSINESS>();
            try
            {
                result = GetWorker.GetView(search, param);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }
            return result;
        }

        public V_EMR_BUSINESS GetViewById(long id, EmrBusinessSO search)
        {
            V_EMR_BUSINESS result = null;

            try
            {
                result = GetWorker.GetViewById(id, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }
    }
}
