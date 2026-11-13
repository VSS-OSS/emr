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
    class EmrDocumentGetViewBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrDocumentGetViewBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrDocumentGetViewBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<V_EMR_DOCUMENT> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrDocumentViewFilterQuery filterQuery = new EmrDocumentViewFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrDocumentDAO.GetView(filterQuery.Query(), param);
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
