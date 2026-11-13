using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrDocumentType.Ev
{
    class EmrDocumentTypeGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrDocumentTypeFilterQuery filterQuery;

        internal EmrDocumentTypeGetBehaviorFilterQuery(EmrDocumentTypeFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrDocumentTypeGetBehaviorFilterQuery(CommonParam param, EmrDocumentTypeFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_DOCUMENT_TYPE> result = null;
            try
            {
                result = DAOWorker.EmrDocumentTypeDAO.Get(this.filterQuery.Query(), param);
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
