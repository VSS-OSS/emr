using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrFlow
{
    public partial class EmrFlowDAO : EntityBase
    {
        public List<V_EMR_FLOW> GetView(EmrFlowSO search, CommonParam param)
        {
            List<V_EMR_FLOW> result = new List<V_EMR_FLOW>();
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

        public V_EMR_FLOW GetViewById(long id, EmrFlowSO search)
        {
            V_EMR_FLOW result = null;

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
