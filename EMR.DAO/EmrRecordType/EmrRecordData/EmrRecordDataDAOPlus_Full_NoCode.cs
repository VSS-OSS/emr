using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrRecordData
{
    public partial class EmrRecordDataDAO : EntityBase
    {
        public List<V_EMR_RECORD_DATA> GetView(EmrRecordDataSO search, CommonParam param)
        {
            List<V_EMR_RECORD_DATA> result = new List<V_EMR_RECORD_DATA>();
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

        public V_EMR_RECORD_DATA GetViewById(long id, EmrRecordDataSO search)
        {
            V_EMR_RECORD_DATA result = null;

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
