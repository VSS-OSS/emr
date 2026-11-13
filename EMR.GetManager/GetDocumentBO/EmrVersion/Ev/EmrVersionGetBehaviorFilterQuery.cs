using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrVersion.Ev
{
    class EmrVersionGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrVersionFilterQuery filterQuery;

        internal EmrVersionGetBehaviorFilterQuery(EmrVersionFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrVersionGetBehaviorFilterQuery(CommonParam param, EmrVersionFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_VERSION> result = null;
            try
            {
                result = DAOWorker.EmrVersionDAO.Get(this.filterQuery.Query(), param);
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
