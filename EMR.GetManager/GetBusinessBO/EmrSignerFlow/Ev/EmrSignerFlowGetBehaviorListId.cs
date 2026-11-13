using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetBusinessBO.EmrSignerFlow.Ev
{
    class EmrSignerFlowGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrSignerFlowGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrSignerFlowGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_SIGNER_FLOW> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrSignerFlowFilterQuery filterQuery = new EmrSignerFlowFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrSignerFlowDAO.Get(filterQuery.Query(), param);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }
    }
}
