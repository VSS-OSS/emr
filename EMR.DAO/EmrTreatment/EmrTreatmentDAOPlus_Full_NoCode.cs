using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrTreatment
{
    public partial class EmrTreatmentDAO : EntityBase
    {
        public List<V_EMR_TREATMENT> GetView(EmrTreatmentSO search, CommonParam param)
        {
            List<V_EMR_TREATMENT> result = new List<V_EMR_TREATMENT>();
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

        public V_EMR_TREATMENT GetViewById(long id, EmrTreatmentSO search)
        {
            V_EMR_TREATMENT result = null;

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
