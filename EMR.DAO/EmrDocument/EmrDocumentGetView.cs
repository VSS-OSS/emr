using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.DAO.EmrDocument
{
    partial class EmrDocumentGet : EntityBase
    {
        public List<V_EMR_DOCUMENT> GetView(EmrDocumentSO search, CommonParam param)
        {
            List<V_EMR_DOCUMENT> list = new List<V_EMR_DOCUMENT>();
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.V_EMR_DOCUMENT.AsQueryable();
                        if (search.listVEmrDocumentExpression != null && search.listVEmrDocumentExpression.Count > 0)
                        {
                            foreach (var item in search.listVEmrDocumentExpression)
                            {
                                query = query.Where(item);
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(search.OrderField) && !string.IsNullOrWhiteSpace(search.OrderDirection))
                        {
                            if (param.Start.HasValue && param.Limit.HasValue)
                            {
                                param.Count = (from r in query select r).Count();
                            }

                            //Mac dinh luon thuc hien theo order_field, order_direction de tranh loi o ham Skip o phia duoi
                            query = query.OrderByProperty(search.OrderField, search.OrderDirection);

                            //Cac extra_order chi thuc hien khi co truyen vao
                            if (IsNotNullOrEmpty(search.OrderDirection1) && IsNotNullOrEmpty(search.OrderField1))
                            {
                                query = query.ThenByProperty(search.OrderField1, search.OrderDirection1);
                            }
                            if (IsNotNullOrEmpty(search.OrderDirection2) && IsNotNullOrEmpty(search.OrderField2))
                            {
                                query = query.ThenByProperty(search.OrderField2, search.OrderDirection2);
                            }
                            if (IsNotNullOrEmpty(search.OrderDirection3) && IsNotNullOrEmpty(search.OrderField3))
                            {
                                query = query.ThenByProperty(search.OrderField3, search.OrderDirection3);
                            }
                            if (IsNotNullOrEmpty(search.OrderDirection4) && IsNotNullOrEmpty(search.OrderField4))
                            {
                                query = query.ThenByProperty(search.OrderField4, search.OrderDirection4);
                            }

                            if (!param.Start.HasValue || !param.Limit.HasValue)
                            {
                                list = query.ToList();
                            }
                            else
                            {
                                list = query.Skip(param.Start.Value).Take(param.Limit.Value).ToList();
                            }
                        }
                        else
                        {
                            list = query.ToList();
                        }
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
    }
}
