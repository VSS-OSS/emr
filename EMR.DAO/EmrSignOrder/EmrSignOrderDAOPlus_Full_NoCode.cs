using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrSignOrder
{
    public partial class EmrSignOrderDAO : EntityBase
    {
        public List<V_EMR_SIGN_ORDER> GetView(EmrSignOrderSO search, CommonParam param)
        {
            List<V_EMR_SIGN_ORDER> result = new List<V_EMR_SIGN_ORDER>();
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

        public V_EMR_SIGN_ORDER GetViewById(long id, EmrSignOrderSO search)
        {
            V_EMR_SIGN_ORDER result = null;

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
