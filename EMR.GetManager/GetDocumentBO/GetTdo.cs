using EMR.GetManager.GetDocumentBO.EmrDocument.Tdo.Patient;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetDocumentBO
{
    class GetTdo : BusinessBase
    {
        private object entity;

        internal GetTdo(CommonParam param, object data)
            : base(param)
        {
            this.entity = data;
        }

        internal IGet Execute<T>()
        {
            IGet result = null;
            try
            {
                if (TypeCollection.DocumentPatientTDO.Contains(typeof(T)))
                {
                    result = EmrDocumentGetPatientFactory.MakeIGet(param, this.entity);
                }
                else if (TypeCollection.DocumentTypeTDO.Contains(typeof(T)))
                {
                    result = EmrDocumentType.Tdo.EmrDocumentTypeGetTdoFactory.MakeIGet(param, this.entity);
                }
                else
                {
                    LogSystem.Warn("Type Do not in TypeCollection - GetDocumentBO." + (this.ClassName ?? "") + LogUtil.TraceData(". Type", typeof(T)));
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
