using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrMediaDocType.Ev
{
    class EmrMediaDocTypeGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrMediaDocTypeFilterQuery filterQuery;

        internal EmrMediaDocTypeGetBehaviorFilterQuery(EmrMediaDocTypeFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrMediaDocTypeGetBehaviorFilterQuery(CommonParam param, EmrMediaDocTypeFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_MEDIA_DOC_TYPE> result = null;
            try
            {
                result = DAOWorker.EmrMediaDocTypeDAO.Get(this.filterQuery.Query(), param);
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
