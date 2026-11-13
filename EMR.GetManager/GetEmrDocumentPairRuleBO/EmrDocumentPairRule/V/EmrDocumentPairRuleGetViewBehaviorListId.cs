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
    class EmrDocumentPairRuleGetViewBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrDocumentPairRuleGetViewBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrDocumentPairRuleGetViewBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<V_EMR_DOCUMENT_PAIR_RULE> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrDocumentPairRuleViewFilterQuery filterQuery = new EmrDocumentPairRuleViewFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrDocumentPairRuleDAO.GetView(filterQuery.Query(), param);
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
