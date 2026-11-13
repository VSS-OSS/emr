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
    class EmrRelationGetBehaviorCode : BusinessBase, IGet
    {
        private string filter;

        internal EmrRelationGetBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrRelationGetBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            EMR_RELATION result = null;
            try
            {
                result = DAOWorker.EmrRelationDAO.GetByCode(this.filter, new EmrRelationFilterQuery().Query());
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
