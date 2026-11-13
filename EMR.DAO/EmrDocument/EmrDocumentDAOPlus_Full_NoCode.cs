using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrDocument
{
    public partial class EmrDocumentDAO : EntityBase
    {
        public List<V_EMR_DOCUMENT> GetView(EmrDocumentSO search, CommonParam param)
        {
            List<V_EMR_DOCUMENT> result = new List<V_EMR_DOCUMENT>();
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

        public V_EMR_DOCUMENT GetViewById(long id, EmrDocumentSO search)
        {
            V_EMR_DOCUMENT result = null;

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
