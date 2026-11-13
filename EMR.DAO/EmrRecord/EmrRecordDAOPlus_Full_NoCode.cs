using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrRecord
{
    public partial class EmrRecordDAO : EntityBase
    {
        public List<V_EMR_RECORD> GetView(EmrRecordSO search, CommonParam param)
        {
            List<V_EMR_RECORD> result = new List<V_EMR_RECORD>();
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

        public V_EMR_RECORD GetViewById(long id, EmrRecordSO search)
        {
            V_EMR_RECORD result = null;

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
