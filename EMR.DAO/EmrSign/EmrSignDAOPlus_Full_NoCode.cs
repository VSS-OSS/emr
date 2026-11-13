using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrSign
{
    public partial class EmrSignDAO : EntityBase
    {
        public List<V_EMR_SIGN> GetView(EmrSignSO search, CommonParam param)
        {
            List<V_EMR_SIGN> result = new List<V_EMR_SIGN>();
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

        public V_EMR_SIGN GetViewById(long id, EmrSignSO search)
        {
            V_EMR_SIGN result = null;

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
