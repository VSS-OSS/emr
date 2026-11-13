using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrDocument.V
{
    class EmrDocumentGetViewBehaviorCode : BusinessBase, IGet
    {
        private string filter;

        internal EmrDocumentGetViewBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrDocumentGetViewBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            V_EMR_DOCUMENT result = null;
            try
            {
                result = DAOWorker.EmrDocumentDAO.GetViewByCode(this.filter, new EmrDocumentViewFilterQuery().Query());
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
