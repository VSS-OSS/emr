using EMR.SDO;
using EMR.UTILITY;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace EMR.CheckBusiness.EmrDocumentPairRule
{
    /// <summary>
    /// Validate batch Rules trong request SaveAll. Chi validate item co ROW_STATE NEW/UPDATED.
    /// DELETED/UNCHANGED bo qua.
    /// </summary>
    public class EmrDocumentPairRuleCheckVerifySaveAll
    {
        // KEY_EXTRACTOR hop le: seg[1] hoac seg[2]+seg[5]. So nguyen >= 1.
        private static readonly Regex KeyExtractorPattern =
            new Regex(@"^seg\[\d+\](\+seg\[\d+\])?$", RegexOptions.Compiled);

        private static readonly HashSet<string> AllowedMatchTypes =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "PREFIX", "CONTAINS", "REGEX" };

        public static bool Verify(CommonParam param, EmrExamCategorySaveAllSDO request)
        {
            bool result = true;
            try
            {
                if (request == null)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                    return false;
                }
                var rules = request.Rules ?? new List<EmrDocumentPairRuleItemSDO>();
                var categories = request.Categories ?? new List<EmrExamCategoryItemSDO>();

                var activeRules = rules.Where(IsNewOrUpdated).ToList();

                // 1. Check field bat buoc + format
                // GROUP_CODE khong check o day: Behavior da normalize tu token neu FE thieu
                foreach (var r in activeRules)
                {
                    if (string.IsNullOrWhiteSpace(r.PATTERN))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                        Inventec.Common.Logging.LogSystem.Warn("EMR_DOCUMENT_PAIR_RULE thieu PATTERN");
                        return false;
                    }
                    if (string.IsNullOrWhiteSpace(r.MATCH_TYPE))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                        Inventec.Common.Logging.LogSystem.Warn("EMR_DOCUMENT_PAIR_RULE thieu MATCH_TYPE");
                        return false;
                    }
                    if (!AllowedMatchTypes.Contains(r.MATCH_TYPE))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuKhongChinhXac);
                        Inventec.Common.Logging.LogSystem.Warn("EMR_DOCUMENT_PAIR_RULE MATCH_TYPE khong hop le: " + r.MATCH_TYPE);
                        return false;
                    }
                    if (string.Equals(r.MATCH_TYPE, "REGEX", StringComparison.OrdinalIgnoreCase))
                    {
                        try { var _ = new Regex(r.PATTERN); }
                        catch (Exception)
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuKhongChinhXac);
                            Inventec.Common.Logging.LogSystem.Warn("EMR_DOCUMENT_PAIR_RULE PATTERN REGEX khong compile duoc: " + r.PATTERN);
                            return false;
                        }
                    }
                    if (string.IsNullOrWhiteSpace(r.KEY_EXTRACTOR))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                        Inventec.Common.Logging.LogSystem.Warn("EMR_DOCUMENT_PAIR_RULE thieu KEY_EXTRACTOR");
                        return false;
                    }
                    if (!KeyExtractorPattern.IsMatch(r.KEY_EXTRACTOR.Trim()))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuKhongChinhXac);
                        Inventec.Common.Logging.LogSystem.Warn("EMR_DOCUMENT_PAIR_RULE KEY_EXTRACTOR khong hop le format seg[N] hoac seg[N]+seg[M]: " + r.KEY_EXTRACTOR);
                        return false;
                    }
                    if (r.NUM_ORDER < 1)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuKhongChinhXac);
                        Inventec.Common.Logging.LogSystem.Warn("EMR_DOCUMENT_PAIR_RULE NUM_ORDER < 1");
                        return false;
                    }
                    if (!r.EXAM_CATEGORY_ID.HasValue)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                        Inventec.Common.Logging.LogSystem.Warn("EMR_DOCUMENT_PAIR_RULE thieu EXAM_CATEGORY_ID");
                        return false;
                    }
                }

                // 2. ID hop le voi ROW_STATE
                foreach (var r in rules)
                {
                    if (IsNew(r) && r.ID > 0)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuKhongChinhXac);
                        Inventec.Common.Logging.LogSystem.Warn("Rule ROW_STATE = NEW nhung ID > 0");
                        return false;
                    }
                    if ((IsUpdated(r) || IsDeleted(r)) && r.ID <= 0)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__IdDuLieuKhongChinhXac);
                        Inventec.Common.Logging.LogSystem.Warn("Rule ROW_STATE = UPDATED/DELETED nhung ID <= 0");
                        return false;
                    }
                }

                // 3. EXAM_CATEGORY_ID phai tham chieu category hop le:
                //    - Neu > 0 -> giao cho DAO check (Find() trong DAO se throw neu khong ton tai)
                //    - Neu < 0 (TEMP_ID) -> phai co category NEW co TEMP_ID = gia tri do trong batch
                var newCategoryTempIds = new HashSet<long>(
                    categories.Where(IsCategoryNew)
                              .Where(c => c.TEMP_ID.HasValue)
                              .Select(c => c.TEMP_ID.Value));
                var deletedCategoryIds = new HashSet<long>(
                    categories.Where(IsCategoryDeleted).Select(c => c.ID));

                foreach (var r in activeRules)
                {
                    if (r.EXAM_CATEGORY_ID.Value < 0)
                    {
                        if (!newCategoryTempIds.Contains(r.EXAM_CATEGORY_ID.Value))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuKhongChinhXac);
                            Inventec.Common.Logging.LogSystem.Warn("Rule tham chieu TEMP_ID khong ton tai trong batch: " + r.EXAM_CATEGORY_ID);
                            return false;
                        }
                    }
                    else if (r.EXAM_CATEGORY_ID.Value > 0)
                    {
                        // Khong cho update/them rule cua category bi xoa trong cung batch
                        if (deletedCategoryIds.Contains(r.EXAM_CATEGORY_ID.Value))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuKhongChinhXac);
                            Inventec.Common.Logging.LogSystem.Warn(string.Format(
                                "Rule tham chieu category dang bi xoa trong cung batch: EXAM_CATEGORY_ID = {0}",
                                r.EXAM_CATEGORY_ID));
                            return false;
                        }
                    }
                    else
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__IdDuLieuKhongChinhXac);
                        Inventec.Common.Logging.LogSystem.Warn("Rule co EXAM_CATEGORY_ID = 0 khong hop le");
                        return false;
                    }
                }

                // 4. NUM_ORDER khong trung trong cung EXAM_CATEGORY_ID
                var groupedByCat = activeRules.GroupBy(r => r.EXAM_CATEGORY_ID.Value);
                foreach (var grp in groupedByCat)
                {
                    var dup = grp.GroupBy(r => r.NUM_ORDER).FirstOrDefault(g => g.Count() > 1);
                    if (dup != null)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuKhongChinhXac);
                        Inventec.Common.Logging.LogSystem.Warn(string.Format(
                            "Rule NUM_ORDER trung trong EXAM_CATEGORY_ID {0}: {1}", grp.Key, dup.Key));
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        private static bool IsNew(EmrDocumentPairRuleItemSDO r)
        {
            return string.Equals(r.ROW_STATE, RowStateSDO.NEW, StringComparison.OrdinalIgnoreCase);
        }
        private static bool IsUpdated(EmrDocumentPairRuleItemSDO r)
        {
            return string.Equals(r.ROW_STATE, RowStateSDO.UPDATED, StringComparison.OrdinalIgnoreCase);
        }
        private static bool IsDeleted(EmrDocumentPairRuleItemSDO r)
        {
            return string.Equals(r.ROW_STATE, RowStateSDO.DELETED, StringComparison.OrdinalIgnoreCase);
        }
        private static bool IsNewOrUpdated(EmrDocumentPairRuleItemSDO r)
        {
            return IsNew(r) || IsUpdated(r);
        }
        private static bool IsCategoryNew(EmrExamCategoryItemSDO c)
        {
            return string.Equals(c.ROW_STATE, RowStateSDO.NEW, StringComparison.OrdinalIgnoreCase);
        }
        private static bool IsCategoryDeleted(EmrExamCategoryItemSDO c)
        {
            return string.Equals(c.ROW_STATE, RowStateSDO.DELETED, StringComparison.OrdinalIgnoreCase);
        }
    }
}
