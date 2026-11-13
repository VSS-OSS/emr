using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrTreatment
{
    partial class EmrTreatmentGet : EntityBase
    {
        public V_EMR_TREATMENT GetViewByCode(string code, EmrTreatmentSO search)
        {
            V_EMR_TREATMENT result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.V_EMR_TREATMENT.AsQueryable().Where(p => p.TREATMENT_CODE == code);
                        if (search.listEmrTreatmentVExpression != null && search.listEmrTreatmentVExpression.Count > 0)
                        {
                            foreach (var item in search.listEmrTreatmentVExpression)
                            {
                                query = query.Where(item);
                            }
                        }
                        result = query.SingleOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
                Logging(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => code), code) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => search), search), LogType.Error);
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }
    }
}
