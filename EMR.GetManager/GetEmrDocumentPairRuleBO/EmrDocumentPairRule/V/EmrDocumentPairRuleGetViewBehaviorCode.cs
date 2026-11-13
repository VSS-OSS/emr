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
    class EmrDocumentPairRuleGetViewBehaviorCode : BusinessBase, IGet
    {
        private string filter;

        internal EmrDocumentPairRuleGetViewBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrDocumentPairRuleGetViewBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            V_EMR_DOCUMENT_PAIR_RULE result = null;
            try
            {
                result = DAOWorker.EmrDocumentPairRuleDAO.GetViewByCode(this.filter, new EmrDocumentPairRuleViewFilterQuery().Query());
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
