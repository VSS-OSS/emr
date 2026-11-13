using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetEmrDocumentPairRuleBO.EmrDocumentPairRule.Ev
{
    class EmrDocumentPairRuleGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrDocumentPairRuleGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrDocumentPairRuleGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_DOCUMENT_PAIR_RULE result = null;
            try
            {
                result = DAOWorker.EmrDocumentPairRuleDAO.GetById(this.filter, new EmrDocumentPairRuleFilterQuery().Query());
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
