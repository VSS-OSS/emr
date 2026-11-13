using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrDocumentGroup.Ev
{
    class EmrDocumentGroupGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrDocumentGroupGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrDocumentGroupGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_DOCUMENT_GROUP result = null;
            try
            {
                result = DAOWorker.EmrDocumentGroupDAO.GetById(this.filter, new EmrDocumentGroupFilterQuery().Query());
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
