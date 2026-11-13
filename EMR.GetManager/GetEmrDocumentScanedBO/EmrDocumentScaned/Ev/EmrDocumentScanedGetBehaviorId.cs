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
    class EmrDocumentScanedGetBehaviorId : BusinessBase, IGet
    {
        private long filter;

        internal EmrDocumentScanedGetBehaviorId(long id)
            : base()
        {
            this.filter = id;
        }

        internal EmrDocumentScanedGetBehaviorId(CommonParam param, long id)
            : base(param)
        {
            this.filter = id;
        }

        object IGet.Get()
        {
            EMR_DOCUMENT_SCANED result = null;
            try
            {
                result = DAOWorker.EmrDocumentScanedDAO.GetById(this.filter, new EmrDocumentScanedFilterQuery().Query());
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
