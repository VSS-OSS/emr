using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrDocument.Ev
{
    class EmrDocumentGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrDocumentGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrDocumentGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_DOCUMENT result = null;
            try
            {
                result = DAOWorker.EmrDocumentDAO.GetById(this.filter, new EmrDocumentFilterQuery().Query());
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
