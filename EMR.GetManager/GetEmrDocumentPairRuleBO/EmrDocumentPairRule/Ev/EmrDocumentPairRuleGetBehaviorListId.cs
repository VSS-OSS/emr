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
    class EmrDocumentPairRuleGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrDocumentPairRuleGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrDocumentPairRuleGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_DOCUMENT_PAIR_RULE> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrDocumentPairRuleFilterQuery filterQuery = new EmrDocumentPairRuleFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrDocumentPairRuleDAO.Get(filterQuery.Query(), param);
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
