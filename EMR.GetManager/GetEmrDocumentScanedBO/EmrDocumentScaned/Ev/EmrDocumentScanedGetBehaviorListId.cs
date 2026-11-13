using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetEmrDocumentScanedBO.EmrDocumentScaned.Ev
{
    class EmrDocumentScanedGetBehaviorListId : BusinessBase, IGet
    {

        private List<long> filter;

        internal EmrDocumentScanedGetBehaviorListId(List<long> ids)
            : base()
        {
            this.filter = ids;
        }

        internal EmrDocumentScanedGetBehaviorListId(CommonParam param, List<long> ids)
            : base(param)
        {
            this.filter = ids;
        }

        object IGet.Get()
        {
            List<EMR_DOCUMENT_SCANED> result = null;
            try
            {
                if (this.filter != null)
                {
                    EmrDocumentScanedFilterQuery filterQuery = new EmrDocumentScanedFilterQuery();
                    filterQuery.IDs = this.filter;
                    result = DAOWorker.EmrDocumentScanedDAO.Get(filterQuery.Query(), param);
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
