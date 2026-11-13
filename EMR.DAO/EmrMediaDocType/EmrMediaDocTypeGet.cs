using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrMediaDocType
{
    partial class EmrMediaDocTypeGet : EntityBase
    {
        public List<EMR_MEDIA_DOC_TYPE> Get(EmrMediaDocTypeSO search, CommonParam param)
        {
            List<EMR_MEDIA_DOC_TYPE> list = new List<EMR_MEDIA_DOC_TYPE>();
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.EMR_MEDIA_DOC_TYPE.AsNoTracking().AsQueryable();
                        if (search.listEmrMediaDocTypeExpression != null && search.listEmrMediaDocTypeExpression.Count > 0)
                        {
                            foreach (var item in search.listEmrMediaDocTypeExpression)
                            {
                                query = query.Where(item);
                            }
                        }
                        int start = param.Start.HasValue ? param.Start.Value : 0;
                        int limit = param.Limit.HasValue ? param.Limit.Value : Int32.MaxValue;
                        list = query.OrderByProperty(search.OrderField, search.OrderDirection).Skip(start).Take(limit).ToList();
                        param.Count = (from r in query select r).Count();
                    }
                }
            }
            catch (Exception ex)
            {
                Logging(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => search), search) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => param), param), LogType.Error);
                LogSystem.Error(ex);
                list.Clear();
            }
            return list;
        }

        public EMR_MEDIA_DOC_TYPE GetById(long id, EmrMediaDocTypeSO search)
        {
            EMR_MEDIA_DOC_TYPE result = null;
            try
            {
                bool valid = true;
                valid = valid && IsGreaterThanZero(id);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.EMR_MEDIA_DOC_TYPE.AsQueryable().Where(p => p.ID == id);
                        if (search.listEmrMediaDocTypeExpression != null && search.listEmrMediaDocTypeExpression.Count > 0)
                        {
                            foreach (var item in search.listEmrMediaDocTypeExpression)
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
                Logging(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => id), id) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => search), search), LogType.Error);
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }
    }
}
