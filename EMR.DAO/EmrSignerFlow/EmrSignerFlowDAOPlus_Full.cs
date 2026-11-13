using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrSignerFlow
{
    public partial class EmrSignerFlowDAO : EntityBase
    {
        public List<V_EMR_SIGNER_FLOW> GetView(EmrSignerFlowSO search, CommonParam param)
        {
            List<V_EMR_SIGNER_FLOW> result = new List<V_EMR_SIGNER_FLOW>();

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

        public EMR_SIGNER_FLOW GetByCode(string code, EmrSignerFlowSO search)
        {
            EMR_SIGNER_FLOW result = null;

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
        
        public V_EMR_SIGNER_FLOW GetViewById(long id, EmrSignerFlowSO search)
        {
            V_EMR_SIGNER_FLOW result = null;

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

        public V_EMR_SIGNER_FLOW GetViewByCode(string code, EmrSignerFlowSO search)
        {
            V_EMR_SIGNER_FLOW result = null;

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

        public Dictionary<string, EMR_SIGNER_FLOW> GetDicByCode(EmrSignerFlowSO search, CommonParam param)
        {
            Dictionary<string, EMR_SIGNER_FLOW> result = new Dictionary<string, EMR_SIGNER_FLOW>();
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
