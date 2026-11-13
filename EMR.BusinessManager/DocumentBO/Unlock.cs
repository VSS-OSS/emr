using EMR.BusinessManager.DocumentBO.EmrAttachment.ChangeLock.Unlock;
using EMR.BusinessManager.DocumentBO.EmrDocument.ChangeLock.Unlock;
using EMR.BusinessManager.DocumentBO.EmrDocumentContent.ChangeLock.Unlock;
using EMR.BusinessManager.DocumentBO.EmrDocumentGroup.ChangeLock.Unlock;
using EMR.BusinessManager.DocumentBO.EmrDocumentType.ChangeLock.Unlock;
using EMR.BusinessManager.DocumentBO.EmrOfflineSign.ChangeLock.Unlock;
using EMR.BusinessManager.DocumentBO.EmrRelation.ChangeLock.Unlock;
using EMR.BusinessManager.DocumentBO.EmrSign.ChangeLock.Unlock;
using EMR.BusinessManager.DocumentBO.EmrVersion.ChangeLock.Unlock;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO
{
    class Unlock : BusinessBase
    {
        private object entity;

        internal Unlock(CommonParam param, object data)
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
                    result = EmrDocumentUnlockFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrDocumentType.Contains(typeof(T)))
                {
                    result = EmrDocumentTypeUnlockFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrSign.Contains(typeof(T)))
                {
                    result = EmrSignUnlockFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrVersion.Contains(typeof(T)))
                {
                    result = EmrVersionUnlockFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrRelation.Contains(typeof(T)))
                {
                    result = EmrRelationUnlockFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrOfflineSign.Contains(typeof(T)))
                {
                    result = EmrOfflineSignUnlockFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrDocumentGroup.Contains(typeof(T)))
                {
                    result = EmrDocumentGroupUnlockFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrAttachment.Contains(typeof(T)))
                {
                    result = EmrAttachmentUnlockFactory.MakeIExecute(param, this.entity);
                }
                else if (TypeCollection.EmrDocumentContent.Contains(typeof(T)))
                {
                    result = EmrDocumentContentUnlockFactory.MakeIExecute(param, this.entity);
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
