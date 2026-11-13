using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrRecordData
{
    partial class EmrRecordDataGet : EntityBase
    {
        public EMR_RECORD_DATA GetByCode(string code, EmrRecordDataSO search)
        {
            EMR_RECORD_DATA result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.EMR_RECORD_DATA.AsQueryable().Where(p => p.RECORD_DATA_CODE == code);
                        if (search.listEmrRecordDataExpression != null && search.listEmrRecordDataExpression.Count > 0)
                        {
                            foreach (var item in search.listEmrRecordDataExpression)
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
