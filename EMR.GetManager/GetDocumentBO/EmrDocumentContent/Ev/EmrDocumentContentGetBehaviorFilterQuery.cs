using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EMR.GetManager.GetDocumentBO.EmrDocumentContent.Ev
{
    class EmrDocumentContentGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrDocumentContentFilterQuery filterQuery;

        internal EmrDocumentContentGetBehaviorFilterQuery(EmrDocumentContentFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrDocumentContentGetBehaviorFilterQuery(CommonParam param, EmrDocumentContentFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_DOCUMENT_CONTENT> result = null;
            try
            {
                result = DAOWorker.EmrDocumentContentDAO.Get(this.filterQuery.Query(), param);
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
