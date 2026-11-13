using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrDocumentContent
{
    public partial class EmrDocumentContentDAO : EntityBase
    {
        public List<V_EMR_DOCUMENT_CONTENT> GetView(EmrDocumentContentSO search, CommonParam param)
        {
            List<V_EMR_DOCUMENT_CONTENT> result = new List<V_EMR_DOCUMENT_CONTENT>();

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

        public EMR_DOCUMENT_CONTENT GetByCode(string code, EmrDocumentContentSO search)
        {
            EMR_DOCUMENT_CONTENT result = null;

            try
            {
                result = GetWorker.GetByCode(code, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }
        
        public V_EMR_DOCUMENT_CONTENT GetViewById(long id, EmrDocumentContentSO search)
        {
            V_EMR_DOCUMENT_CONTENT result = null;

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

        public V_EMR_DOCUMENT_CONTENT GetViewByCode(string code, EmrDocumentContentSO search)
        {
            V_EMR_DOCUMENT_CONTENT result = null;

            try
            {
                result = GetWorker.GetViewByCode(code, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        public Dictionary<string, EMR_DOCUMENT_CONTENT> GetDicByCode(EmrDocumentContentSO search, CommonParam param)
        {
            Dictionary<string, EMR_DOCUMENT_CONTENT> result = new Dictionary<string, EMR_DOCUMENT_CONTENT>();
            try
            {
                result = GetWorker.GetDicByCode(search, param);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }

            return result;
        }

        public bool ExistsCode(string code, long? id)
        {
            try
            {
                return CheckWorker.ExistsCode(code, id);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                throw;
            }
        }
    }
}
