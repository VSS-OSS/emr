using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrDocument.Ev
{
    class EmrDocumentGetBehaviorCode : BusinessBase, IGet
    {
        private string filter;

        internal EmrDocumentGetBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrDocumentGetBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            EMR_DOCUMENT result = null;
            try
            {
                result = DAOWorker.EmrDocumentDAO.GetByCode(this.filter, new EmrDocumentFilterQuery().Query());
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
