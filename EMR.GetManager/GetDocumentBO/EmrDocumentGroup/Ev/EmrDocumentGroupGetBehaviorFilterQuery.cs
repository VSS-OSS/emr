using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrDocumentGroup.Ev
{
    class EmrDocumentGroupGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrDocumentGroupFilterQuery filterQuery;

        internal EmrDocumentGroupGetBehaviorFilterQuery(EmrDocumentGroupFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrDocumentGroupGetBehaviorFilterQuery(CommonParam param, EmrDocumentGroupFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_DOCUMENT_GROUP> result = null;
            try
            {
                result = DAOWorker.EmrDocumentGroupDAO.Get(this.filterQuery.Query(), param);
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
