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
    class EmrRelationGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrRelationGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrRelationGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_RELATION> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrRelationFilterQuery filterQuery = new EmrRelationFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrRelationDAO.Get(filterQuery.Query(), param);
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
