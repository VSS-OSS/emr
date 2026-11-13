using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrDocumentType.Ev
{
    class EmrDocumentTypeGetBehaviorCode : BusinessBase, IGet
    {
        private string filter;

        internal EmrDocumentTypeGetBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrDocumentTypeGetBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            EMR_DOCUMENT_TYPE result = null;
            try
            {
                result = DAOWorker.EmrDocumentTypeDAO.GetByCode(this.filter, new EmrDocumentTypeFilterQuery().Query());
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
