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

        public EMR_DOCUMENT_TYPE GetByCode(string code, EmrDocumentTypeSO search)
        {
            EMR_DOCUMENT_TYPE result = null;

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

        public V_EMR_DOCUMENT_TYPE GetViewByCode(string code, EmrDocumentTypeSO search)
        {
            V_EMR_DOCUMENT_TYPE result = null;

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

        public Dictionary<string, EMR_DOCUMENT_TYPE> GetDicByCode(EmrDocumentTypeSO search, CommonParam param)
        {
            Dictionary<string, EMR_DOCUMENT_TYPE> result = new Dictionary<string, EMR_DOCUMENT_TYPE>();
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
