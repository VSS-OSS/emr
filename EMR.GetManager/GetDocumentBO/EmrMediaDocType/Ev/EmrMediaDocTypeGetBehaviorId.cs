using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrMediaDocType.Ev
{
    class EmrMediaDocTypeGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrMediaDocTypeGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrMediaDocTypeGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_MEDIA_DOC_TYPE result = null;
            try
            {
                result = DAOWorker.EmrMediaDocTypeDAO.GetById(this.filter, new EmrMediaDocTypeFilterQuery().Query());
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
