using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrDocumentPairRule
{
    public partial class EmrDocumentPairRuleDAO : EntityBase
    {
        public List<V_EMR_DOCUMENT_PAIR_RULE> GetView(EmrDocumentPairRuleSO search, CommonParam param)
        {
            List<V_EMR_DOCUMENT_PAIR_RULE> result = new List<V_EMR_DOCUMENT_PAIR_RULE>();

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

        public EMR_DOCUMENT_PAIR_RULE GetByCode(string code, EmrDocumentPairRuleSO search)
        {
            EMR_DOCUMENT_PAIR_RULE result = null;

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
        
        public V_EMR_DOCUMENT_PAIR_RULE GetViewById(long id, EmrDocumentPairRuleSO search)
        {
            V_EMR_DOCUMENT_PAIR_RULE result = null;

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

        public V_EMR_DOCUMENT_PAIR_RULE GetViewByCode(string code, EmrDocumentPairRuleSO search)
        {
            V_EMR_DOCUMENT_PAIR_RULE result = null;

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

        public Dictionary<string, EMR_DOCUMENT_PAIR_RULE> GetDicByCode(EmrDocumentPairRuleSO search, CommonParam param)
        {
            Dictionary<string, EMR_DOCUMENT_PAIR_RULE> result = new Dictionary<string, EMR_DOCUMENT_PAIR_RULE>();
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
