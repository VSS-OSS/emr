using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrRelation
{
    public partial class EmrRelationDAO : EntityBase
    {
        public List<V_EMR_RELATION> GetView(EmrRelationSO search, CommonParam param)
        {
            List<V_EMR_RELATION> result = new List<V_EMR_RELATION>();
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

        public V_EMR_RELATION GetViewById(long id, EmrRelationSO search)
        {
            V_EMR_RELATION result = null;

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
