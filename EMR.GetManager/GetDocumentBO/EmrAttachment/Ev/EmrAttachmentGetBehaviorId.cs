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
    class EmrAttachmentGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrAttachmentGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrAttachmentGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_ATTACHMENT result = null;
            try
            {
                result = DAOWorker.EmrAttachmentDAO.GetById(this.filter, new EmrAttachmentFilterQuery().Query());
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
