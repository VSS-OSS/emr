using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetEmrSignFlowUserBO.EmrSignFlowUser.Ev
{
    class EmrSignFlowUserGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrSignFlowUserGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrSignFlowUserGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_SIGN_FLOW_USER> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrSignFlowUserFilterQuery filterQuery = new EmrSignFlowUserFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrSignFlowUserDAO.Get(filterQuery.Query(), param);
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
