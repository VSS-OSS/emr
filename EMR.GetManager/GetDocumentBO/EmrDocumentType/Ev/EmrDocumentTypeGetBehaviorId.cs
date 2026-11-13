using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrDocumentType.Ev
{
    class EmrDocumentTypeGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrDocumentTypeGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrDocumentTypeGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_DOCUMENT_TYPE result = null;
            try
            {
                result = DAOWorker.EmrDocumentTypeDAO.GetById(this.filter, new EmrDocumentTypeFilterQuery().Query());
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
