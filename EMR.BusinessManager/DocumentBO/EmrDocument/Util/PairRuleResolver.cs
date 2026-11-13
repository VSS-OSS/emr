using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.Util
{
    public static class PairRuleResolver
    {
        private static ConcurrentDictionary<string, List<EMR_DOCUMENT_PAIR_RULE>> cache
            = new ConcurrentDictionary<string, List<EMR_DOCUMENT_PAIR_RULE>>();

        public static void Resolve(string hisCode, string groupCode, out string pairKey, out long? examCategoryId)
        {
            pairKey = null;
            examCategoryId = null;

            try
            {
                var rules = GetRulesByGroupCode(groupCode);
                if (rules == null || rules.Count == 0) return;

                foreach (var rule in rules)
                {
                    if (IsMatch(hisCode, rule))
                    {
                        pairKey = ExtractKey(hisCode, rule);
                        examCategoryId = rule.EXAM_CATEGORY_ID;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private static bool IsMatch(string hisCode, EMR_DOCUMENT_PAIR_RULE rule)
        {
            if (String.IsNullOrWhiteSpace(hisCode) || String.IsNullOrWhiteSpace(rule.PATTERN))
                return false;

            switch (rule.MATCH_TYPE)
            {
                case "REGEX":
                    return Regex.IsMatch(hisCode, rule.PATTERN);
                case "PREFIX":
                    return hisCode.StartsWith(rule.PATTERN);
                case "CONTAINS":
                    return hisCode.Contains(rule.PATTERN);
                case "EXACT":
                    return hisCode.Equals(rule.PATTERN);
                default:
                    return false;
            }
        }

        private static string ExtractKey(string hisCode, EMR_DOCUMENT_PAIR_RULE rule)
        {
            if (String.IsNullOrWhiteSpace(rule.KEY_EXTRACTOR))
                return hisCode;

            try
            {
                var match = Regex.Match(hisCode, rule.KEY_EXTRACTOR);
                return match.Success && match.Groups.Count > 1
                    ? match.Groups[1].Value
                    : hisCode;
            }
            catch
            {
                return hisCode;
            }
        }

        private static List<EMR_DOCUMENT_PAIR_RULE> GetRulesByGroupCode(string groupCode)
        {
            string key = groupCode ?? "";
            return cache.GetOrAdd(key, k =>
            {
                try
                {
                    var param = new CommonParam();
                    var search = new EMR.DAO.StagingObject.EmrDocumentPairRuleSO();
                    var all = DAOWorker.EmrDocumentPairRuleDAO.Get(search, param);
                    if (all == null) return new List<EMR_DOCUMENT_PAIR_RULE>();
                    return all
                        .Where(r => (r.GROUP_CODE ?? "") == k
                            && r.IS_ACTIVE.HasValue && r.IS_ACTIVE.Value == 1
                            && (!r.IS_DELETE.HasValue || r.IS_DELETE.Value != 1))
                        .OrderBy(r => r.NUM_ORDER)
                        .ToList();
                }
                catch (Exception ex)
                {
                    LogSystem.Error(ex);
                    return new List<EMR_DOCUMENT_PAIR_RULE>();
                }
            });
        }

        public static void InvalidateCache(string groupCode)
        {
            string key = groupCode ?? "";
            List<EMR_DOCUMENT_PAIR_RULE> removed;
            cache.TryRemove(key, out removed);
        }

        public static void InvalidateAll()
        {
            cache.Clear();
        }

        public static void Backfill(string groupCode, int batchSize, out long totalProcessed, out long totalUpdated, out long totalSkipped, out long totalError)
        {
            totalProcessed = 0;
            totalUpdated = 0;
            totalSkipped = 0;
            totalError = 0;

            try
            {
                InvalidateAll();

                var paramCommon = new CommonParam();
                var searchType = new EMR.DAO.StagingObject.EmrDocumentTypeSO();
                var allTypes = DAOWorker.EmrDocumentTypeDAO.Get(searchType, paramCommon);
                var docTypes = allTypes != null
                    ? allTypes.Where(dt => dt.SORT_MODE == "PAIR").ToList()
                    : new List<EMR_DOCUMENT_TYPE>();

                if (docTypes.Count == 0) return;

                var pairTypeIds = docTypes.Select(dt => dt.ID).ToList();
                var docTypeDict = docTypes.ToDictionary(dt => dt.ID);

                string idList = String.Join(",", pairTypeIds);
                string sql = String.Format(
                    "SELECT * FROM EMR_DOCUMENT WHERE DOCUMENT_TYPE_ID IN ({0}) AND (IS_DELETE IS NULL OR IS_DELETE != 1)",
                    idList);

                if (!String.IsNullOrWhiteSpace(groupCode))
                {
                    sql += " AND GROUP_CODE = :p0";
                }

                var documents = !String.IsNullOrWhiteSpace(groupCode)
                    ? new EMR.DAO.Sql.SqlDAO().GetSql<EMR_DOCUMENT>(sql, groupCode)
                    : new EMR.DAO.Sql.SqlDAO().GetSql<EMR_DOCUMENT>(sql);

                if (documents == null || documents.Count == 0) return;

                var updateBatch = new List<EMR_DOCUMENT>();

                foreach (var doc in documents)
                {
                    totalProcessed++;
                    try
                    {
                        if (!doc.DOCUMENT_TYPE_ID.HasValue || !docTypeDict.ContainsKey(doc.DOCUMENT_TYPE_ID.Value))
                        {
                            totalSkipped++;
                            continue;
                        }

                        var docType = docTypeDict[doc.DOCUMENT_TYPE_ID.Value];
                        doc.DOC_ROLE = docType.DOC_ROLE_TAG;
                        doc.PAIR_KEY = null;
                        doc.EXAM_CATEGORY_ID = null;

                        if (!String.IsNullOrWhiteSpace(doc.HIS_CODE))
                        {
                            string pk;
                            long? ecId;
                            Resolve(doc.HIS_CODE, doc.GROUP_CODE, out pk, out ecId);
                            doc.PAIR_KEY = pk;
                            doc.EXAM_CATEGORY_ID = ecId;
                        }

                        updateBatch.Add(doc);

                        if (updateBatch.Count >= batchSize)
                        {
                            if (DAOWorker.EmrDocumentDAO.UpdateList(updateBatch))
                                totalUpdated += updateBatch.Count;
                            else
                                totalError += updateBatch.Count;
                            updateBatch.Clear();
                        }
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error(ex);
                        totalError++;
                    }
                }

                if (updateBatch.Count > 0)
                {
                    try
                    {
                        if (DAOWorker.EmrDocumentDAO.UpdateList(updateBatch))
                            totalUpdated += updateBatch.Count;
                        else
                            totalError += updateBatch.Count;
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error(ex);
                        totalError += updateBatch.Count;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
