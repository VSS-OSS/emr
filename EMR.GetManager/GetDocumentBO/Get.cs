using EMR.GetManager.GetDocumentBO.EmrAttachment.Ev;
using EMR.GetManager.GetDocumentBO.EmrDocument.Ev;
using EMR.GetManager.GetDocumentBO.EmrDocumentContent.Ev;
using EMR.GetManager.GetDocumentBO.EmrDocumentGroup.Ev;
using EMR.GetManager.GetDocumentBO.EmrDocumentType.Ev;
using EMR.GetManager.GetDocumentBO.EmrOfflineSign.Ev;
using EMR.GetManager.GetDocumentBO.EmrRelation.Ev;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using EMR.GetManager.GetDocumentBO.EmrVersion.Ev;
using EMR.GetManager.GetDocumentBO.EmrMediaDocType.Ev;

using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.GetManager.GetDocumentBO.EmrSignerAuthToken.Ev;

namespace EMR.GetManager.GetDocumentBO
{
    class Get : BusinessBase
    {
        private object entity;

        internal Get(CommonParam param, object data)
            : base(param)
        {
            this.entity = data;
        }

        internal IGet Execute<T>()
        {
            IGet result = null;
            try
            {
                if (TypeCollection.EmrDocument.Contains(typeof(T)))
                {
                    result = EmrDocumentGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrDocumentType.Contains(typeof(T)))
                {
                    result = EmrDocumentTypeGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrSign.Contains(typeof(T)))
                {
                    result = EmrSignGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrVersion.Contains(typeof(T)))
                {
                    result = EmrVersionGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrRelation.Contains(typeof(T)))
                {
                    result = EmrRelationGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrOfflineSign.Contains(typeof(T)))
                {
                    result = EmrOfflineSignGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrDocumentGroup.Contains(typeof(T)))
                {
                    result = EmrDocumentGroupGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrAttachment.Contains(typeof(T)))
                {
                    result = EmrAttachmentGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrDocumentContent.Contains(typeof(T)))
                {
                    result = EmrDocumentContentGetBehaviorFactory.MakeIGet(param, this.entity);
                }
				else if (TypeCollection.EmrMediaDocType.Contains(typeof(T)))
                {
                    result = EmrMediaDocTypeGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.EmrSignerAuthToken.Contains(typeof(T)))
                {
                    result = EmrSignerAuthTokenGetBehaviorFactory.MakeIGet(param, this.entity);
                }
                else
                {
                    LogSystem.Warn("Type Do not in TypeCollection - GetDocumentBO." + (this.ClassName ?? "") + LogUtil.TraceData(". Type", typeof(T)));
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
