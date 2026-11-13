using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetDocumentBO.EmrVersion.Ev
{
    class EmrVersionGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrVersionGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrVersionGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_VERSION> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrVersionFilterQuery filterQuery = new EmrVersionFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrVersionDAO.Get(filterQuery.Query(), param);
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
