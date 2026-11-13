using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetEmrDocumentPairRuleBO.EmrDocumentPairRule.V
{
    class EmrDocumentPairRuleGetViewBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrDocumentPairRuleViewFilterQuery filterQuery;

        internal EmrDocumentPairRuleGetViewBehaviorFilterQuery(EmrDocumentPairRuleViewFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrDocumentPairRuleGetViewBehaviorFilterQuery(CommonParam param, EmrDocumentPairRuleViewFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<V_EMR_DOCUMENT_PAIR_RULE> result = null;
            try
            {
                result = DAOWorker.EmrDocumentPairRuleDAO.GetView(this.filterQuery.Query(), param);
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
