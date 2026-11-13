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
    class EmrDocumentScanedGetBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrDocumentScanedFilterQuery filterQuery;

        internal EmrDocumentScanedGetBehaviorFilterQuery(EmrDocumentScanedFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrDocumentScanedGetBehaviorFilterQuery(CommonParam param, EmrDocumentScanedFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EMR_DOCUMENT_SCANED> result = null;
            try
            {
                result = DAOWorker.EmrDocumentScanedDAO.Get(this.filterQuery.Query(), param);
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
