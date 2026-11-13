using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrOfflineSign.Ev
{
    class EmrOfflineSignGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrOfflineSignFilterQuery filterQuery;

        internal EmrOfflineSignGetBehaviorFilterQuery(EmrOfflineSignFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrOfflineSignGetBehaviorFilterQuery(CommonParam param, EmrOfflineSignFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_OFFLINE_SIGN> result = null;
            try
            {
                result = DAOWorker.EmrOfflineSignDAO.Get(this.filterQuery.Query(), param);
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
