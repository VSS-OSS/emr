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
    class EmrDocumentContentGetBehaviorListId : BusinessBase, IGet
    {
        private List<long> filter;

        internal EmrDocumentContentGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrDocumentContentGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_DOCUMENT_CONTENT> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrDocumentContentFilterQuery filterQuery = new EmrDocumentContentFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrDocumentContentDAO.Get(filterQuery.Query(), param);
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
