using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.DAO.EmrSigner
{
    public partial class EmrSignerDAO : EntityBase
    {
        public List<V_EMR_SIGNER> GetView(EmrSignerSO search, CommonParam param)
        {
            List<V_EMR_SIGNER> result = new List<V_EMR_SIGNER>();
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

        public V_EMR_SIGNER GetViewById(long id, EmrSignerSO search)
        {
            V_EMR_SIGNER result = null;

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
