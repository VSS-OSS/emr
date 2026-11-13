using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrRelation.Ev
{
    class EmrRelationGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrRelationFilterQuery filterQuery;

        internal EmrRelationGetBehaviorFilterQuery(EmrRelationFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrRelationGetBehaviorFilterQuery(CommonParam param, EmrRelationFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_RELATION> result = null;
            try
            {
                result = DAOWorker.EmrRelationDAO.Get(this.filterQuery.Query(), param);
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
