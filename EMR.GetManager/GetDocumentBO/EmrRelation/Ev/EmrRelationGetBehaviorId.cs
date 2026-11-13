using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrRelation.Ev
{
    class EmrRelationGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrRelationGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrRelationGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_RELATION result = null;
            try
            {
                result = DAOWorker.EmrRelationDAO.GetById(this.filter, new EmrRelationFilterQuery().Query());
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
