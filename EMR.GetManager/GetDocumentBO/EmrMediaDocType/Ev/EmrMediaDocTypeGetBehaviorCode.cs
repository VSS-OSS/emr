using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrMediaDocType.Ev
{
    class EmrMediaDocTypeGetBehaviorCode : BusinessBase, IGet
    {
        private string filter;

        internal EmrMediaDocTypeGetBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrMediaDocTypeGetBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            EMR_MEDIA_DOC_TYPE result = null;
            try
            {
                result = DAOWorker.EmrMediaDocTypeDAO.GetByCode(this.filter, new EmrMediaDocTypeFilterQuery().Query());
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
