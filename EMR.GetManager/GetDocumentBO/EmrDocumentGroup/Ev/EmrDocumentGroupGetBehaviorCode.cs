using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrDocumentGroup.Ev
{
    class EmrDocumentGroupGetBehaviorCode : BusinessBase, IGet
    {
        private string filter;

        internal EmrDocumentGroupGetBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrDocumentGroupGetBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            EMR_DOCUMENT_GROUP result = null;
            try
            {
                result = DAOWorker.EmrDocumentGroupDAO.GetByCode(this.filter, new EmrDocumentGroupFilterQuery().Query());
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
