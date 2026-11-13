using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrSignFlowUser
{
    public partial class EmrSignFlowUserDAO : EntityBase
    {
        public List<V_EMR_SIGN_FLOW_USER> GetView(EmrSignFlowUserSO search, CommonParam param)
        {
            List<V_EMR_SIGN_FLOW_USER> result = new List<V_EMR_SIGN_FLOW_USER>();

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

        public EMR_SIGN_FLOW_USER GetByCode(string code, EmrSignFlowUserSO search)
        {
            EMR_SIGN_FLOW_USER result = null;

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
        
        public V_EMR_SIGN_FLOW_USER GetViewById(long id, EmrSignFlowUserSO search)
        {
            V_EMR_SIGN_FLOW_USER result = null;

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

        public V_EMR_SIGN_FLOW_USER GetViewByCode(string code, EmrSignFlowUserSO search)
        {
            V_EMR_SIGN_FLOW_USER result = null;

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

        public Dictionary<string, EMR_SIGN_FLOW_USER> GetDicByCode(EmrSignFlowUserSO search, CommonParam param)
        {
            Dictionary<string, EMR_SIGN_FLOW_USER> result = new Dictionary<string, EMR_SIGN_FLOW_USER>();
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
