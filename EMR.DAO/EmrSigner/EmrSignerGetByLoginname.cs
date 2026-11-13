using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrSigner
{
    partial class EmrSignerGet : EntityBase
    {
        public EMR_SIGNER GetByLoginname(string loginname, EmrSignerSO search)
        {
            EMR_SIGNER result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(loginname);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.EMR_SIGNER.AsQueryable().Where(p => p.LOGINNAME == loginname);
                        if (search.listEmrSignerExpression != null && search.listEmrSignerExpression.Count > 0)
                        {
                            foreach (var item in search.listEmrSignerExpression)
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
                Logging(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => loginname), loginname) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => search), search), LogType.Error);
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }
    }
}
