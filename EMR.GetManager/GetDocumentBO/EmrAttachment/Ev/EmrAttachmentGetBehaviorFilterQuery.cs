using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrAttachment.Ev
{
    class EmrAttachmentGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrAttachmentFilterQuery filterQuery;

        internal EmrAttachmentGetBehaviorFilterQuery(EmrAttachmentFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrAttachmentGetBehaviorFilterQuery(CommonParam param, EmrAttachmentFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_ATTACHMENT> result = null;
            try
            {
                result = DAOWorker.EmrAttachmentDAO.Get(this.filterQuery.Query(), param);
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
