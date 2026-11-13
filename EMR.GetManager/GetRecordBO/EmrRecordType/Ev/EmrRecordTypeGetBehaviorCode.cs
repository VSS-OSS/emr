using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetRecordBO.EmrRecordType.Ev
{
    class EmrRecordTypeGetBehaviorCode : BusinessBase, IGet
    {
        private string filter;

        internal EmrRecordTypeGetBehaviorCode(string code)
            : base()
        {
            this.filter = code;
        }

        internal EmrRecordTypeGetBehaviorCode(CommonParam param, string code)
            : base(param)
        {
            this.filter = code;
        }

        object IGet.Get()
        {
            EMR_RECORD_TYPE result = null;
            try
            {
                result = DAOWorker.EmrRecordTypeDAO.GetByCode(this.filter, new EmrRecordTypeFilterQuery().Query());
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
