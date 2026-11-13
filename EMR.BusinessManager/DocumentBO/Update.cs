using EMR.BusinessManager.DocumentBO.EmrAttachment.Update;
using EMR.BusinessManager.DocumentBO.EmrDocument.Update;
using EMR.BusinessManager.DocumentBO.EmrDocumentContent.Update;
using EMR.BusinessManager.DocumentBO.EmrDocumentGroup.Update;
using EMR.BusinessManager.DocumentBO.EmrDocumentType.Update;
using EMR.BusinessManager.DocumentBO.EmrOfflineSign.Update;
using EMR.BusinessManager.DocumentBO.EmrRelation.Update;
using EMR.BusinessManager.DocumentBO.EmrSign.Update;
using EMR.BusinessManager.DocumentBO.EmrVersion.Update;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO
{
    class Update : BusinessBase
    {
        private object entity;
        private object before;

        internal Update(CommonParam param, object data, object beforeData)
            : base(param)
        {
            this.entity = data;
            this.before = beforeData;
        }

        internal IExecute Execute<T>()
        {
            IExecute result = null;
            try
            {
                if (TypeCollection.EmrDocument.Contains(typeof(T)))
                {
                    result = EmrDocumentUpdateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrDocumentType.Contains(typeof(T)))
                {
                    result = EmrDocumentTypeUpdateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrSign.Contains(typeof(T)))
                {
                    result = EmrSignUpdateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrVersion.Contains(typeof(T)))
                {
                    result = EmrVersionUpdateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrRelation.Contains(typeof(T)))
                {
                    result = EmrRelationUpdateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrOfflineSign.Contains(typeof(T)))
                {
                    result = EmrOfflineSignUpdateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrDocumentGroup.Contains(typeof(T)))
                {
                    result = EmrDocumentGroupUpdateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrAttachment.Contains(typeof(T)))
                {
                    result = EmrAttachmentUpdateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrDocumentContent.Contains(typeof(T)))
                {
                    result = EmrDocumentContentUpdateFactory.MakeIExecute(param, this.entity, this.before);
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
