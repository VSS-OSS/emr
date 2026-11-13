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
    class EmrDocumentPairRuleGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrDocumentPairRuleFilterQuery filterQuery;

        internal EmrDocumentPairRuleGetBehaviorFilterQuery(EmrDocumentPairRuleFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrDocumentPairRuleGetBehaviorFilterQuery(CommonParam param, EmrDocumentPairRuleFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_DOCUMENT_PAIR_RULE> result = null;
            try
            {
                result = DAOWorker.EmrDocumentPairRuleDAO.Get(this.filterQuery.Query(), param);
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
