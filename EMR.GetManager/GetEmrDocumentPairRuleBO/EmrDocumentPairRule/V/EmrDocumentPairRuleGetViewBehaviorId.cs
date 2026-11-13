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
    class EmrDocumentPairRuleGetViewBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrDocumentPairRuleGetViewBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrDocumentPairRuleGetViewBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            V_EMR_DOCUMENT_PAIR_RULE result = null;
            try
            {
                result = DAOWorker.EmrDocumentPairRuleDAO.GetViewById(this.filter, new EmrDocumentPairRuleViewFilterQuery().Query());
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
