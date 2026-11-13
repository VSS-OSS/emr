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
    class EmrMediaDocTypeGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrMediaDocTypeGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrMediaDocTypeGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_MEDIA_DOC_TYPE> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrMediaDocTypeFilterQuery filterQuery = new EmrMediaDocTypeFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrMediaDocTypeDAO.Get(filterQuery.Query(), param);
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
