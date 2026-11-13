using EMR.BusinessManager.DocumentBO.EmrAttachment.Truncate;
using EMR.BusinessManager.DocumentBO.EmrDocument.Truncate;
using EMR.BusinessManager.DocumentBO.EmrDocumentContent.Truncate;
using EMR.BusinessManager.DocumentBO.EmrDocumentGroup.Truncate;
using EMR.BusinessManager.DocumentBO.EmrDocumentType.Truncate;
using EMR.BusinessManager.DocumentBO.EmrOfflineSign.Truncate;
using EMR.BusinessManager.DocumentBO.EmrRelation.Truncate;
using EMR.BusinessManager.DocumentBO.EmrSign.Truncate;
using EMR.BusinessManager.DocumentBO.EmrVersion.Truncate;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO
{
    class Truncate : BusinessBase
    {
        private object before;
        private object entity;

        internal Truncate(CommonParam param, object data, object beforeUpdate)
            : base(param)
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal IExecute Execute<T>()
        {
            IExecute result = null;
            try
            {
                if (TypeCollection.EmrDocument.Contains(typeof(T)))
                {
                    result = EmrDocumentTruncateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrDocumentType.Contains(typeof(T)))
                {
                    result = EmrDocumentTypeTruncateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrSign.Contains(typeof(T)))
                {
                    result = EmrSignTruncateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrVersion.Contains(typeof(T)))
                {
                    result = EmrVersionTruncateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrRelation.Contains(typeof(T)))
                {
                    result = EmrRelationTruncateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrOfflineSign.Contains(typeof(T)))
                {
                    result = EmrOfflineSignTruncateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrDocumentGroup.Contains(typeof(T)))
                {
                    result = EmrDocumentGroupTruncateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrAttachment.Contains(typeof(T)))
                {
                    result = EmrAttachmentTruncateFactory.MakeIExecute(param, this.entity, this.before);
                }
                else if (TypeCollection.EmrDocumentContent.Contains(typeof(T)))
                {
                    result = EmrDocumentContentTruncateFactory.MakeIExecute(param, this.entity, this.before);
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
