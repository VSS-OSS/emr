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
    class EmrDocumentPairRuleGetBehaviorCode : BusinessBase, IGet
    {
        private string filter;

        internal EmrDocumentPairRuleGetBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrDocumentPairRuleGetBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            EMR_DOCUMENT_PAIR_RULE result = null;
            try
            {
                result = DAOWorker.EmrDocumentPairRuleDAO.GetByCode(this.filter, new EmrDocumentPairRuleFilterQuery().Query());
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
