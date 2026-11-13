using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrConfig
{
    partial class EmrConfigGet : EntityBase
    {
        public EMR_CONFIG GetByKey(string key, EmrConfigSO search)
        {
            EMR_CONFIG result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(key);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.EMR_CONFIG.AsQueryable().Where(p => p.KEY == key);
                        if (search.listEmrConfigExpression != null && search.listEmrConfigExpression.Count > 0)
                        {
                            foreach (var item in search.listEmrConfigExpression)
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
                Logging(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => key), key) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => search), search), LogType.Error);
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }
    }
}
