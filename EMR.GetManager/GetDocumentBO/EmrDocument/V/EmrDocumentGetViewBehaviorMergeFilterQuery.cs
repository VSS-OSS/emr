using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.SqlBO;
using EMR.UTILITY;
using Inventec.Common.Logging;

namespace EMR.GetManager.GetDocumentBO.EmrDocument.V
{
    class EmrDocumentGetViewBehaviorMergeFilterQuery : BusinessBase, IGet
    {
        private EmrDocumentMergeViewFilterQuery filterQuery;

        internal EmrDocumentGetViewBehaviorMergeFilterQuery(EmrDocumentMergeViewFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrDocumentGetViewBehaviorMergeFilterQuery(CommonParam param, EmrDocumentMergeViewFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<V_EMR_DOCUMENT> result = new List<V_EMR_DOCUMENT>();
            try
            {
                if ((this.filterQuery.IS_MERGE != true) && (this.filterQuery.IS_MERGE_NAME != true))
                {
                    // Chặn truy vấn không có điều kiện lọc (việc 55610): ngoài 3 trường dưới, filter chỉ còn các cờ
                    // IS_DELETE/HAS_* (khớp gần như toàn bộ V_EMR_DOCUMENT) -> trước đây {"ApiData":{}} quét cả bảng.
                    if (!this.filterQuery.TREATMENT_ID.HasValue && this.filterQuery.TREATMENT_IDs == null && !this.filterQuery.DOCUMENT_TYPE_ID.HasValue)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__YeuCauBoSungNoiDungTimKiem);
                        LogSystem.Warn("EmrDocumentGetViewBehaviorMergeFilterQuery: chan truy van khong co dieu kien loc. User: "
                            + Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName());
                        if (param.Start.HasValue) param.Count = 0;
                        return null;
                    }
                    result = DAOWorker.EmrDocumentDAO.GetView(this.filterQuery.Query(), param);
                }
                else if (this.filterQuery.TREATMENT_ID.HasValue || IsNotNullOrEmpty(this.filterQuery.TREATMENT_IDs))
                {
                    bool isMergeName = this.filterQuery.IS_MERGE_NAME == true;
                    string key_format = "{0}_{1}";
                    string doc_code = "DOC_CODE";
                    string merge_code = "MER_CODE";

                    Dictionary<string, V_EMR_DOCUMENT> dicMerge = new Dictionary<string, V_EMR_DOCUMENT>();
                    CommonParam p = new CommonParam();
                    EmrDocumentMergeViewFilterQuery newFilter = new EmrDocumentMergeViewFilterQuery();
                    if (this.filterQuery.TREATMENT_ID.HasValue)
                    {
                        newFilter.TREATMENT_ID = this.filterQuery.TREATMENT_ID.Value;
                    }
                    else
                    {
                        newFilter.TREATMENT_IDs = this.filterQuery.TREATMENT_IDs;
                    }
                    newFilter.ORDER_DIRECTION = this.filterQuery.ORDER_DIRECTION;
                    newFilter.ORDER_FIELD = this.filterQuery.ORDER_FIELD;
                    newFilter.ORDER_DIRECTION1 = this.filterQuery.ORDER_DIRECTION1;
                    newFilter.ORDER_FIELD1 = this.filterQuery.ORDER_FIELD1;
                    newFilter.ORDER_DIRECTION2 = this.filterQuery.ORDER_DIRECTION2;
                    newFilter.ORDER_FIELD2 = this.filterQuery.ORDER_FIELD2;
                    newFilter.ORDER_DIRECTION3 = this.filterQuery.ORDER_DIRECTION3;
                    newFilter.ORDER_FIELD3 = this.filterQuery.ORDER_FIELD3;
                    newFilter.ORDER_DIRECTION4 = this.filterQuery.ORDER_DIRECTION4;
                    newFilter.ORDER_FIELD4 = this.filterQuery.ORDER_FIELD4;

                    List<V_EMR_DOCUMENT> datas = DAOWorker.EmrDocumentDAO.GetView(newFilter.Query(), p);
                    if (IsNotNullOrEmpty(datas))
                    {
                        var Groups = datas.GroupBy(g => g.TREATMENT_ID).ToList();
                        foreach (var g in Groups)
                        {
                            List<V_EMR_DOCUMENT> listSub = g.ToList();
                            foreach (V_EMR_DOCUMENT item in listSub)
                            {
                                if (String.IsNullOrWhiteSpace(item.MERGE_CODE) || item.IS_DELETE == Constant.IS_TRUE || !String.IsNullOrWhiteSpace(item.REJECTER))
                                {
                                    item.MERGE_CODE = null;
                                    string key = String.Format(key_format, doc_code, item.DOCUMENT_CODE);
                                    dicMerge[key] = item;
                                }
                                else
                                {
                                    string key = String.Format(key_format, merge_code, item.MERGE_CODE);
                                    if (isMergeName)
                                        key = String.Format("{0}_{1}", key, item.DOCUMENT_NAME ?? "");
                                    if (dicMerge.ContainsKey(key))
                                    {
                                        continue;
                                    }
                                    else
                                    {
                                        List<V_EMR_DOCUMENT> groups = listSub.Where(o => o.MERGE_CODE == item.MERGE_CODE && o.IS_DELETE != Constant.IS_TRUE && String.IsNullOrWhiteSpace(o.REJECTER)).ToList();
                                        if (isMergeName)
                                            groups = groups.Where(o => o.DOCUMENT_NAME == item.DOCUMENT_NAME).ToList();
                                        V_EMR_DOCUMENT doc = null;
                                        if (groups.Any(a => !String.IsNullOrWhiteSpace(a.NEXT_SIGNER) || a.NEXT_FLOW_ID.HasValue))
                                        {
                                            doc = groups.Where(o => !String.IsNullOrWhiteSpace(o.NEXT_SIGNER) || o.NEXT_FLOW_ID.HasValue).OrderByDescending(d => d.DOCUMENT_CODE).FirstOrDefault();
                                        }
                                        else
                                        {
                                            doc = groups.OrderByDescending(o => o.DOCUMENT_CODE).FirstOrDefault();
                                        }
                                        key = String.Format(key_format, merge_code, item.MERGE_CODE);
                                        if (isMergeName)
                                            key = String.Format("{0}_{1}", key, item.DOCUMENT_NAME ?? "");
                                        dicMerge[key] = doc;
                                    }
                                }
                            }

                        }

                        result = dicMerge.Select(s => s.Value).ToList();
                        if (this.filterQuery.DOCUMENT_TYPE_ID.HasValue)
                        {
                            result = result.Where(o => o.DOCUMENT_TYPE_ID == this.filterQuery.DOCUMENT_TYPE_ID.Value).ToList();
                        }
                        if (this.filterQuery.HAS_NEXT_SIGNER.HasValue)
                        {
                            if (this.filterQuery.HAS_NEXT_SIGNER.Value)
                            {
                                result = result.Where(o => !String.IsNullOrWhiteSpace(o.NEXT_SIGNER) || o.NEXT_FLOW_ID.HasValue).ToList();
                            }
                            else
                            {
                                result = result.Where(o => String.IsNullOrWhiteSpace(o.NEXT_SIGNER) && !o.NEXT_FLOW_ID.HasValue).ToList();
                            }
                        }
                        if (this.filterQuery.HAS_REJECTER.HasValue)
                        {
                            if (this.filterQuery.HAS_REJECTER.Value)
                            {
                                result = result.Where(o => !String.IsNullOrWhiteSpace(o.REJECTER)).ToList();
                            }
                            else
                            {
                                result = result.Where(o => String.IsNullOrWhiteSpace(o.REJECTER)).ToList();
                            }
                        }
                        if (this.filterQuery.IS_DELETE.HasValue)
                        {
                            if (this.filterQuery.IS_DELETE.Value)
                            {
                                result = result.Where(o => o.IS_DELETE == Constant.IS_TRUE).ToList();
                            }
                            else
                            {
                                result = result.Where(o => o.IS_DELETE != Constant.IS_TRUE).ToList();
                            }
                        }

                        param.Count = result.Count;
                        int start = this.param.Start.HasValue ? this.param.Start.Value : 0;
                        int limit = this.param.Limit.HasValue ? this.param.Limit.Value : Int32.MaxValue;

                        result = result.Skip(start).Take(limit).ToList();
                    }
                }
                else
                {
                    LogSystem.Info("IsMerge is true but TreatmentId is null. \n" + LogUtil.TraceData("Filter", this.filterQuery));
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
