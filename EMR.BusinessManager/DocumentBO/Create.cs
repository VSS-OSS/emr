using EMR.BusinessManager.DocumentBO.EmrAttachment.Create;
using EMR.BusinessManager.DocumentBO.EmrDocument.Create;
using EMR.BusinessManager.DocumentBO.EmrDocumentContent.Create;
using EMR.BusinessManager.DocumentBO.EmrDocumentGroup.Create;
using EMR.BusinessManager.DocumentBO.EmrDocumentType.Create;
using EMR.BusinessManager.DocumentBO.EmrOfflineSign.Create;
using EMR.BusinessManager.DocumentBO.EmrRelation.Create;
using EMR.BusinessManager.DocumentBO.EmrSign.Create;
using EMR.BusinessManager.DocumentBO.EmrSignerAuthToken.Create;
using EMR.BusinessManager.DocumentBO.EmrVersion.Create;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace EMR.BusinessManager.DocumentBO
{
    class Create : BusinessBase
    {
        private object entity;

        internal Create(CommonParam param, object data)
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
                    result = EmrDocumentCreateFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrDocumentType.Contains(typeof(T)))
                {
                    result = EmrDocumentTypeCreateFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrSign.Contains(typeof(T)))
                {
                    result = EmrSignCreateFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrVersion.Contains(typeof(T)))
                {
                    result = EmrVersionCreateFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrRelation.Contains(typeof(T)))
                {
                    result = EmrRelationCreateFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrOfflineSign.Contains(typeof(T)))
                {
                    result = EmrOfflineSignCreateFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrDocumentGroup.Contains(typeof(T)))
                {
                    result = EmrDocumentGroupCreateFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrAttachment.Contains(typeof(T)))
                {
                    result = EmrAttachmentCreateFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrDocumentContent.Contains(typeof(T)))
                {
                    result = EmrDocumentContentCreateFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrSignerAuthToken.Contains(typeof(T)))
                {
                    result = EmrSignerAuthTokenCreateFactory.MakeIExecute(param, this.entity);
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
