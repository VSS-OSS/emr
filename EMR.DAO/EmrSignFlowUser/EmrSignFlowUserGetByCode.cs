using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrSignFlowUser
{
    partial class EmrSignFlowUserGet : EntityBase
    {
        public EMR_SIGN_FLOW_USER GetByCode(string code, EmrSignFlowUserSO search)
        {
            EMR_SIGN_FLOW_USER result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.EMR_SIGN_FLOW_USER.AsQueryable().Where(p => p.SIGN_FLOW_USER_CODE == code);
                        if (search.listEmrSignFlowUserExpression != null && search.listEmrSignFlowUserExpression.Count > 0)
                        {
                            foreach (var item in search.listEmrSignFlowUserExpression)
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
