using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrViewer
{
    public partial class EmrViewerDAO : EntityBase
    {
        public List<V_EMR_VIEWER> GetView(EmrViewerSO search, CommonParam param)
        {
            List<V_EMR_VIEWER> result = new List<V_EMR_VIEWER>();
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

        public V_EMR_VIEWER GetViewById(long id, EmrViewerSO search)
        {
            V_EMR_VIEWER result = null;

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
