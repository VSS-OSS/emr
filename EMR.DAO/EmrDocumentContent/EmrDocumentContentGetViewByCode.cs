using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrDocumentContent
{
    partial class EmrDocumentContentGet : EntityBase
    {
        public V_EMR_DOCUMENT_CONTENT GetViewByCode(string code, EmrDocumentContentSO search)
        {
            V_EMR_DOCUMENT_CONTENT result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.V_EMR_DOCUMENT_CONTENT.AsQueryable().Where(p => p.DOCUMENT_CONTENT_CODE == code);
                        if (search.listVEmrDocumentContentExpression != null && search.listVEmrDocumentContentExpression.Count > 0)
                        {
                            foreach (var item in search.listVEmrDocumentContentExpression)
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
