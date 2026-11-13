using EMR.BusinessManager.DocumentBO.EmrAttachment.Delete;
using EMR.BusinessManager.DocumentBO.EmrDocument.Delete;
using EMR.BusinessManager.DocumentBO.EmrDocumentContent.Delete;
using EMR.BusinessManager.DocumentBO.EmrRelation.Delete;
using EMR.BusinessManager.DocumentBO.EmrSignerAuthToken.Delete;
using EMR.BusinessManager.DocumentBO.EmrVersion.Delete;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO
{
    class Delete : BusinessBase
    {
        private object entity;

        internal Delete(CommonParam param, object data)
            : base(param)
        {
            this.entity = data;
        }

        internal IExecute Execute<T>()
        {
            IExecute result = null;
            try
            {
                if (TypeCollection.EmrDocument.Contains(typeof(T)))
                {
                    result = EmrDocumentDeleteFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrRelation.Contains(typeof(T)))
                {
                    result = EmrRelationDeleteFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrDocumentContent.Contains(typeof(T)))
                {
                    result = EmrDocumentContentDeleteFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrVersion.Contains(typeof(T)))
                {
                    result = EmrVersionDeleteFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrAttachment.Contains(typeof(T)))
                {
                    result = EmrAttachmentDeleteFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrSignerAuthToken.Contains(typeof(T)))
                {
                    result = EmrSignerAuthTokenDeleteFactory.MakeIExecute(param, this.entity);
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
