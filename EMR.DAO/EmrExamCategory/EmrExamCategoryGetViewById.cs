using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrExamCategory
{
    partial class EmrExamCategoryGet : EntityBase
    {
        public V_EMR_EXAM_CATEGORY GetViewById(long id, EmrExamCategorySO search)
        {
            V_EMR_EXAM_CATEGORY result = null;
            try
            {
                bool valid = true;
                valid = valid && IsGreaterThanZero(id);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.V_EMR_EXAM_CATEGORY.AsQueryable().Where(p => p.ID == id);
                        if (search.listVEmrExamCategoryExpression != null && search.listVEmrExamCategoryExpression.Count > 0)
                        {
                            foreach (var item in search.listVEmrExamCategoryExpression)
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
