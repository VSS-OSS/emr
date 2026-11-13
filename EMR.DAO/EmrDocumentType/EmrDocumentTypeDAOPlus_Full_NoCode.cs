using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrDocumentType
{
    public partial class EmrDocumentTypeDAO : EntityBase
    {
        public List<V_EMR_DOCUMENT_TYPE> GetView(EmrDocumentTypeSO search, CommonParam param)
        {
            List<V_EMR_DOCUMENT_TYPE> result = new List<V_EMR_DOCUMENT_TYPE>();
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

        public V_EMR_DOCUMENT_TYPE GetViewById(long id, EmrDocumentTypeSO search)
        {
            V_EMR_DOCUMENT_TYPE result = null;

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
