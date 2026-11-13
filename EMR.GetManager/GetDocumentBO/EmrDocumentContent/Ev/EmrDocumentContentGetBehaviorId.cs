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
    class EmrDocumentContentGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrDocumentContentGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrDocumentContentGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_DOCUMENT_CONTENT result = null;
            try
            {
                result = DAOWorker.EmrDocumentContentDAO.GetById(this.filter, new EmrDocumentContentFilterQuery().Query());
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
