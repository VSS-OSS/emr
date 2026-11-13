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
    class EmrDocumentGroupGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrDocumentGroupGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrDocumentGroupGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_DOCUMENT_GROUP> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrDocumentGroupFilterQuery filterQuery = new EmrDocumentGroupFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrDocumentGroupDAO.Get(filterQuery.Query(), param);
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
