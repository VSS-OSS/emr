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

namespace EMR.GetManager.GetDocumentBO.EmrDocument.V
{
    class EmrDocumentGetViewBehaviorFilterQuery : BusinessBase, IGet
    {
        private EmrDocumentViewFilterQuery filterQuery;

        internal EmrDocumentGetViewBehaviorFilterQuery(EmrDocumentViewFilterQuery filter)
            : base()
        {
            this.filterQuery = filter;
        }

        internal EmrDocumentGetViewBehaviorFilterQuery(CommonParam param, EmrDocumentViewFilterQuery filter)
            : base(param)
        {
            this.filterQuery = filter;
        }

        object IGet.Get()
        {
            List<EmrDocumentViewDTO> data = null;
            List<V_EMR_DOCUMENT> result = null;

            try
            {
                // Chặn truy vấn không có điều kiện lọc (việc 55610). Check cũ "where.Conditions rỗng" không đủ:
                // client gửi {"IS_DELETE":false} + ORDER_FIELD* vẫn sinh điều kiện cờ nên lọt qua và quét toàn bộ
                // V_EMR_DOCUMENT (Limit 9999). Xem EmrDocumentViewFilterQuery.HasFilterCondition.
                if (!filterQuery.HasFilterCondition())
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__YeuCauBoSungNoiDungTimKiem);
                    Inventec.Common.Logging.LogSystem.Warn("EmrDocumentGetViewBehaviorFilterQuery: chan truy van khong co dieu kien loc. User: "
                        + Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName());
                    if (param.Start.HasValue) param.Count = 0;
                    return result;
                }

                // ===== BUILD WHERE (bind variable)
                EMR.DAO.Sql.SqlBuildResult where = filterQuery.ToQueryBuild();

                // ===== BASE SQL (tách riêng để tái sử dụng)
                StringBuilder sqlBase = new StringBuilder();
                sqlBase.AppendLine("FROM V_EMR_DOCUMENT D");
                sqlBase.AppendLine("WHERE 1 = 1");

                // ===== CONDITIONS FROM FILTER
                if (where.Conditions != null && where.Conditions.Count > 0)
                {
                    sqlBase.Append("AND ");
                    sqlBase.AppendLine(string.Join(" AND ", where.Conditions));
                }

                // ===== FIX NGHIEP VU: VAN BAN TOI KY (Gồm cả chuẩn bị ký và đang ký)
                // PRE-FETCH 2 BƯỚC thay vì nhúng subquery vào main query. Ràng buộc (đo bằng
                // DBMS_XPLAN.DISPLAY_CURSOR trên DB test 2026-07-31): khi nhúng, SQL Plan Directive
                // + dynamic sampling bẻ plan runtime của các nhánh sang quét-theo-CREATE_DATE +
                // hash join (~7,7s); cùng subquery chạy RIÊNG giữ được plan index-theo-user (~2,4s)
                // và main query với ID literal chỉ ~0,55s. Tách 2 bước còn cho early-exit khi user
                // không có văn bản chờ (khỏi chạy main query + view).
                // ID kiểu long nên IN literal an toàn (không có nguy cơ SQL injection); danh sách
                // >1000 phần tử được tách thành nhiều cụm IN nối OR (ORA-01795 giới hạn 1000/cụm).
                if (!string.IsNullOrWhiteSpace(filterQuery.NEXT_SIGNER__EXACT))
                {
                    List<long> pendingIds = FetchPendingDocumentIds(filterQuery);
                    if (!IsNotNullOrEmpty(pendingIds))
                    {
                        if (param.Start.HasValue) param.Count = 0;
                        return result;
                    }

                    sqlBase.AppendLine(@"
                        AND D.REJECTER IS NULL
                        AND (D.IS_DELETE IS NULL OR D.IS_DELETE <> 1)
                        AND " + BuildStoreTimeCondition("D.STORE_TIME", "D.DOCUMENT_TYPE_ID") + @"
                        AND (D.COUNT_RESIGN_FAILED IS NULL OR D.COUNT_RESIGN_FAILED <= 0)
                        AND (" + BuildIdInChunks("D.ID", pendingIds) + @")");
                }
                var order = BuildOrderBy(filterQuery);

                // baseSQL cho nhánh COUNT fallback: PHẢI chốt TRƯỚC khi thêm ORDER BY,
                // vì "SELECT COUNT(*) ... ORDER BY <cột thường>" là câu sai cú pháp Oracle (ORA-00937).
                string baseSQL = sqlBase.ToString();

                if (!string.IsNullOrEmpty(order))
                    sqlBase.AppendLine("ORDER BY " + order);

                // Giới hạn cột SELECT thay cho "*": chỉ lấy đúng các cột list-view cần ->
                // tránh kéo cột rộng/LOB của V_EMR_DOCUMENT, giảm I/O & network.
                // Danh sách cột định nghĩa tập trung ở EmrDocumentViewFilterQuery.SELECT_COLUMNS,
                // map 1-1 (đúng tên) với EmrDocumentPendingSignDto.
                string columnSelect = "D.*";
                if (IsNotNullOrEmpty(filterQuery.ColumnParams))
                {
                    columnSelect = "D." + string.Join(",D.", filterQuery.ColumnParams);
                }

                if (param.Start.HasValue && param.Limit.HasValue)
                {
                    sqlBase.AppendLine("OFFSET :OFFSET ROWS FETCH NEXT :LIMIT ROWS ONLY");
                    where.Parameters["OFFSET"] = param.Start.Value;
                    where.Parameters["LIMIT"] = param.Limit.Value;

                    // GỘP SELECT + COUNT về 1 query (COUNT(*) OVER () tính tổng trên toàn tập
                    // sau WHERE, trước OFFSET/FETCH), nhưng TÁCH 2 TẦNG:
                    // - Tầng trong chỉ SELECT ID + TOTAL_COUNT rồi ORDER BY + OFFSET/FETCH ->
                    //   chỉ dòng "hẹp" đi qua window sort; các LEFT JOIN theo PK của view mà
                    //   tầng này không tham chiếu cột sẽ được Oracle join-eliminate.
                    // - Tầng ngoài join lại V_EMR_DOCUMENT theo PK cho <= LIMIT dòng của trang
                    //   để lấy cột rộng (D.* ~107 cột) -> không kéo cột rộng qua sort.
                    // Tầng ngoài KHÔNG thêm bind -> thứ tự bind-by-position giữ nguyên
                    // (toàn bộ bind nằm ở tầng trong, OFFSET/LIMIT vẫn là 2 bind cuối).
                    string sqlSelect = "SELECT " + columnSelect + ", X.TOTAL_COUNT"
                        + " FROM (SELECT D.ID AS PAGE_ID, CAST(COUNT(*) OVER () AS NUMBER(19)) AS TOTAL_COUNT "
                        + sqlBase.ToString()
                        + ") X JOIN V_EMR_DOCUMENT D ON D.ID = X.PAGE_ID"
                        + (string.IsNullOrEmpty(order) ? "" : " ORDER BY " + order);
                    Inventec.Common.Logging.LogSystem.Info("EmrDocumentGetViewBehaviorFilterQuery.sqlSelect: " + sqlSelect);

                    data = DAOWorker.SqlDAO.GetSql<EmrDocumentViewDTO>(sqlSelect, where.Parameters);

                    // Skip COUNT khi chắc chắn total = 0 (trang đầu + result rỗng)
                    if (param.Start.Value == 0 && !IsNotNullOrEmpty(data))
                    {
                        param.Count = 0;
                        return result;
                    }

                    if (IsNotNullOrEmpty(data))
                    {
                        // Tổng lấy "miễn phí" từ cột TOTAL_COUNT đã đính kèm mỗi dòng -> hết 1 round-trip COUNT.
                        param.Count = (int)data[0].TOTAL_COUNT;
                    }
                    else
                    {
                        // Tới đây = trang > trang đầu nhưng rỗng (vượt quá trang cuối, hiếm):
                        // COUNT(*) OVER () không có dòng nào để mang tổng -> phục hồi bằng 1 count phụ,
                        // tái dùng baseSQL (subquery D.ID IN (...) chạy lại đúng 1 lần). Chỉ rơi vào
                        // nhánh hiếm này nên không ảnh hưởng đường đi chính (vẫn 1 SQL).
                        string sqlCount = "SELECT COUNT(*) " + baseSQL;
                        var countParams = new Dictionary<string, object>(where.Parameters);
                        countParams.Remove("OFFSET");
                        countParams.Remove("LIMIT");
                        param.Count = DAOWorker.SqlDAO.GetSqlSingle<int>(sqlCount, countParams);
                    }
                }
                else
                {
                    // Không phân trang -> gọi trực tiếp (sqlBase = FROM/WHERE + ORDER BY)
                    string sqlSelect = "SELECT " + columnSelect + " " + sqlBase.ToString();

                    Inventec.Common.Logging.LogSystem.Info("EmrDocumentGetViewBehaviorFilterQuery.sqlSelect: " + sqlSelect);

                    data = DAOWorker.SqlDAO.GetSql<EmrDocumentViewDTO>(sqlSelect, where.Parameters);
                }

                AutoMapper.Mapper.CreateMap<EmrDocumentViewDTO, V_EMR_DOCUMENT>();
                result = AutoMapper.Mapper.Map<List<V_EMR_DOCUMENT>>(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }

            return result;
        }

        /// <summary>
        /// Điều kiện lọc theo trạng thái lưu trữ cho danh sách "văn bản chờ ký".
        ///
        /// Trước đây loại bỏ TOÀN BỘ văn bản thuộc bệnh án đã lưu trữ (STORE_TIME IS NULL) ->
        /// hệ quả: văn bản hành chính tạo sau khi bệnh án đã lưu trữ không hiện trong danh sách
        /// chờ ký của những người ký tiếp theo, nên chỉ người tạo (đang xem trực tiếp) mới ký được.
        ///
        /// Bổ sung NGOẠI LỆ: vẫn hiển thị (để người ký tiếp theo vào ký được) đối với loại văn bản
        /// cho phép tạo/sửa/ký khi bệnh án đã lưu trữ (EMR_DOCUMENT_TYPE.IS_ALLOW_EDIT_WHEN_STORED = 1).
        /// Đồng bộ đúng với nghiệp vụ ký EmrTreatmentCheckVerifyHasStoreWithKeyConfig (đã cho phép ký
        /// các loại văn bản này khi bệnh án đã lưu trữ).
        ///
        /// Lưu ý: literal "1" cố định -> an toàn, không có nguy cơ SQL injection.
        /// </summary>
        /// <param name="storeTimeCol">Cột STORE_TIME, vd "D.STORE_TIME" (main query) hoặc "T.STORE_TIME" (light count)</param>
        /// <param name="docTypeCol">Cột DOCUMENT_TYPE_ID, vd "D.DOCUMENT_TYPE_ID"</param>
        private string BuildStoreTimeCondition(string storeTimeCol, string docTypeCol)
        {
            return "(" + storeTimeCol + " IS NULL OR EXISTS ("
                 + "SELECT 1 FROM EMR_DOCUMENT_TYPE DT WHERE DT.ID = " + docTypeCol
                 + " AND DT.IS_ALLOW_EDIT_WHEN_STORED = 1))";
        }

        /// <summary>
        /// Chọn ĐƯỜNG ĐỌC danh sách văn bản chờ ký theo config
        /// EMR.EMR_DOCUMENT.PENDING_SIGNER.OPTION (xem EmrDocumentPendingSignerCFG):
        ///   0 (mặc định) -> suy diễn từ 3 bảng như cũ (FetchPendingDocumentIdsLegacy);
        ///   1            -> đọc bảng chiếu DOC_PENDING_SIGNER_EMR (do trigger DB duy trì);
        ///   2            -> dual-read: chạy CẢ 2 nguồn, log lệch PENDING_SIGNER_DIFF, TRẢ kết quả
        ///                   đường cũ. Ở mode 2 API CHƯA nhanh hơn (đúng dự kiến, không phải lỗi):
        ///                   đây là giai đoạn quan sát để chứng minh 2 nguồn cho kết quả y hệt.
        /// Đây là ĐIỂM ĐỔI DUY NHẤT phía app: main query/filter/phân trang phía sau KHÔNG đổi vì
        /// cả 2 đường đọc chỉ trả về danh sách DOCUMENT_ID. Rollback = đặt config về 0.
        ///
        /// Mode 1 mà câu đọc bảng chiếu LỖI thì tự quay về đường cũ (log
        /// PENDING_SIGNER_PROJECTION_FALLBACK): chậm nhưng không để user mất sạch văn bản chờ ký.
        /// "Lỗi" ở đây nhận biết bằng DAO trả về null, KHÔNG phải bằng exception — xem ghi chú
        /// trong FetchPendingDocumentIdsProjection.
        /// </summary>
        private List<long> FetchPendingDocumentIds(EmrDocumentViewFilterQuery filter)
        {
            int option = EmrDocumentPendingSignerCFG.OPTION;

            bool projectionFailed;

            if (option == EmrDocumentPendingSignerCFG.OPTION__PROJECTION)
            {
                List<long> ids = FetchPendingDocumentIdsProjection(filter, out projectionFailed);
                if (!projectionFailed)
                {
                    return ids;
                }

                // Bảng chiếu LỖI (chưa tạo bảng, ORA-00942, mất quyền SELECT...) -> KHÔNG trả rỗng
                // (user sẽ mất sạch văn bản chờ ký) mà tự quay về đường cũ: chậm nhưng đúng.
                // Chỉ fallback khi DAO báo LỖI (trả null), KHÔNG fallback khi bảng chiếu trả 0 dòng
                // (0 dòng là câu trả lời hợp lệ) -> fallback không che được lỗi logic của
                // package/trigger.
                Inventec.Common.Logging.LogSystem.Warn("PENDING_SIGNER_PROJECTION_FALLBACK LOGINNAME="
                    + filter.NEXT_SIGNER__EXACT + "; doc bang chieu that bai -> chay lai duong cu");
                return FetchPendingDocumentIdsLegacy(filter);
            }

            if (option == EmrDocumentPendingSignerCFG.OPTION__DUAL_READ)
            {
                List<long> legacyIds = FetchPendingDocumentIdsLegacy(filter);
                List<long> projectionIds = FetchPendingDocumentIdsProjection(filter, out projectionFailed);

                // Bảng chiếu lỗi -> BỎ QUA so sánh, nếu không sẽ log ra 1 diff giả "thiếu toàn bộ".
                // Bản thân lỗi đã được log ở FetchPendingDocumentIdsProjection.
                if (!projectionFailed)
                {
                    LogPendingSignerDiff(filter, legacyIds, projectionIds);
                }

                return legacyIds;
            }

            return FetchPendingDocumentIdsLegacy(filter);
        }

        /// <summary>
        /// Đọc danh sách DOCUMENT_ID chờ/đang ký của loginname TRỰC TIẾP từ bảng chiếu
        /// DOC_PENDING_SIGNER_EMR (bất biến: tồn tại dòng (DOCUMENT_ID, LOGINNAME) khi và chỉ
        /// khi user khớp >= 1 trong 5 nhánh của BuildPendingIdSubQuery). Bảng do 3 compound trigger
        /// trên EMR_SIGN/EMR_DOCUMENT/EMR_SIGN_FLOW_USER duy trì nên đọc KHÔNG phải suy diễn lại:
        /// 1 index range scan theo (LOGINNAME, DOCUMENT_CREATE_DATE, DOCUMENT_ID).
        ///
        /// DOCUMENT_CREATE_DATE = EMR_DOCUMENT.CREATE_DATE (đúng cột mà 5 nhánh đường cũ lọc theo
        /// CREATE_DATE_FROM/TO). Các điều kiện REJECTER/IS_DELETE/COUNT_RESIGN_FAILED/STORE_TIME
        /// vẫn do main query áp y như đường cũ -> KHÔNG lặp lại ở đây.
        ///
        /// LƯU Ý QUAN TRỌNG: tham số out 'failed' được đặt dựa trên GIÁ TRỊ TRẢ VỀ của DAO
        /// (null = lỗi), không phải dựa vào exception — tầng EMR.DAO nuốt hết exception nên khối
        /// catch ở đây gần như không bao giờ chạy.
        ///
        /// Oracle Managed Driver bind by POSITION -> PHẢI add param vào dict THEO ĐÚNG THỨ TỰ xuất
        /// hiện trong SQL: :PS_USER -> :PS_CDF -> :PS_CDT.
        /// Lỗi khi chạy trả về danh sách rỗng (đã log) -> caller trả kết quả rỗng an toàn, giống
        /// hành vi sẵn có của đường cũ.
        /// </summary>
        private List<long> FetchPendingDocumentIdsProjection(EmrDocumentViewFilterQuery filter, out bool failed)
        {
            failed = false;
            try
            {
                var parameters = new Dictionary<string, object>();

                StringBuilder sql = new StringBuilder();
                // TEN BANG CO CHU DINH KHONG BAT DAU BANG "EMR_": bo script bao tri dinh ky cua
                // du an (Database/EMR_RS/*/97.sql, 98.sql) quet MOI bang khop mau 'EMR_%' roi tu
                // sinh trigger BEFORE INSERT tham chieu :new.ID, :new.CREATE_TIME, :new.CREATOR...
                // va sequence <ten bang>_SEQ. Bang chieu khong co cac cot do -> trigger sinh ra se
                // INVALID -> moi INSERT vao bang chieu nem ORA-04098 -> REFRESH_ONE hong -> moi
                // UPDATE len EMR_SIGN/EMR_DOCUMENT/EMR_SIGN_FLOW_USER hong theo -> CHET LUONG KY.
                // Doi ten bang thi PHAI doi dong bo ca Database/EMR_RS/0112.0/*.sql.
                sql.AppendLine("SELECT P.DOCUMENT_ID FROM DOC_PENDING_SIGNER_EMR P");
                sql.AppendLine("WHERE P.LOGINNAME = :PS_USER");
                parameters["PS_USER"] = filter.NEXT_SIGNER__EXACT;

                if (filter.CREATE_DATE_FROM.HasValue)
                {
                    sql.AppendLine("AND P.DOCUMENT_CREATE_DATE >= :PS_CDF");
                    parameters["PS_CDF"] = filter.CREATE_DATE_FROM.Value;
                }

                if (filter.CREATE_DATE_TO.HasValue)
                {
                    sql.AppendLine("AND P.DOCUMENT_CREATE_DATE <= :PS_CDT");
                    parameters["PS_CDT"] = filter.CREATE_DATE_TO.Value;
                }

                Inventec.Common.Logging.LogSystem.Info("EmrDocumentGetViewBehaviorFilterQuery.preFetchPendingIdsProjection: " + sql.ToString());
                List<long> ids = DAOWorker.SqlDAO.GetSql<long>(sql.ToString(), parameters);

                // PHÂN BIỆT "LỖI" VỚI "KHÔNG CÓ DÒNG NÀO" BẰNG GIÁ TRỊ TRẢ VỀ, KHÔNG BẰNG EXCEPTION:
                // tầng DAO NUỐT HẾT exception nên khối catch dưới đây gần như không bao giờ chạy.
                //   EMR.DAO/Sql/SqlExecute.cs GetSql<RAW>(string, Dictionary): catch -> result = null -> return null
                //   EMR.DAO/Sql/SqlDAO.cs     GetSql<RAW>(string, Dictionary): result = SqlWorker.GetSql(...)
                //     -> phép gán đè cả new List<RAW>() khởi tạo ban đầu, và catch ở tầng này KHÔNG BAO GIỜ
                //        chạy vì tầng dưới đã bắt hết -> null thoát thẳng ra ngoài.
                // => null CHỈ xảy ra khi lỗi (ORA-00942 thiếu bảng, mất quyền SELECT, sai cột...);
                //    truy vấn chạy được mà không có dòng nào thì trả về List RỖNG, không phải null.
                // Nếu dựa vào catch như trước, mode 1 gặp lỗi sẽ âm thầm trả danh sách rỗng =>
                // user thấy 0 văn bản chờ ký mà KHÔNG có cảnh báo nào và KHÔNG kích hoạt fallback.
                if (ids == null)
                {
                    failed = true;
                    return new List<long>();
                }

                // PK (DOCUMENT_ID, LOGINNAME) nên không thể có ID trùng; giữ Distinct() để hợp đồng
                // trả về giống hệt đường cũ (rẻ, danh sách đã nhỏ).
                return ids.Distinct().ToList();
            }
            catch (Exception ex)
            {
                // Giữ lại cho các lỗi NGOÀI tầng DAO (build SQL, ép kiểu tham số...).
                // failed = true -> caller phân biệt được "lỗi" với "không có dòng nào".
                failed = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                return new List<long>();
            }
        }

        /// <summary>Số ID tối đa in ra MỖI CHIỀU khi log lệch dual-read (tránh log khổng lồ).</summary>
        private const int PENDING_SIGNER_DIFF__MAX_ID_LOG = 50;

        /// <summary>
        /// So sánh kết quả 2 đường đọc ở mode 2; lệch thì log WARN với prefix PENDING_SIGNER_DIFF
        /// (grep được) kèm loginname, khoảng CREATE_DATE, số lượng 2 bên và tối đa
        /// PENDING_SIGNER_DIFF__MAX_ID_LOG id mỗi chiều:
        ///   MISSING = có ở đường cũ nhưng THIẾU ở bảng chiếu (nặng: user mất văn bản chờ ký);
        ///   EXTRA   = có ở bảng chiếu nhưng KHÔNG có ở đường cũ (thừa: hiện văn bản chưa đến lượt).
        /// LỌC NHIỄU: phát hiện lệch xong thì ĐỌC LẠI CẢ 2 NGUỒN một lần nữa và chỉ WARN những id
        /// CÒN lệch. Lý do: một thao tác ký là NHIỀU giao dịch (ghi EMR_SIGN commit trước, ghi
        /// EMR_DOCUMENT.NEXT_SIGNER commit sau), nên request đọc trúng khoảng giữa 2 commit chắc
        /// chắn thấy lệch — lệch đó tự hết sau vài chục ms và KHÔNG phải bug. Không lọc thì log
        /// giai đoạn quan sát đầy nhiễu và không ai dám chuyển sang mode 1.
        ///   - Lệch tự hết  -> LogSystem.Info prefix PENDING_SIGNER_DIFF_TRANSIENT (chỉ để đo tần suất).
        ///   - Lệch còn lại -> LogSystem.Warn prefix PENDING_SIGNER_DIFF, kèm TRANSIENT_DA_LOC.
        /// Mỗi WARN phải đối chiếu văn bản cụ thể (cột SOURCE_BRANCH/REFRESH_TIME của bảng chiếu
        /// giúp khoanh nhánh): bug package/trigger (sửa -> backfill + verify lại), hay dữ liệu
        /// NGUỒN đã sai sẵn (UpdateTDL thất bại — xem ghi chú đầu file 07_V3_triggers.sql).
        /// Việc so sánh KHÔNG được làm hỏng request: mọi exception đều bị bắt và chỉ log.
        /// </summary>
        private void LogPendingSignerDiff(EmrDocumentViewFilterQuery filter, List<long> legacyIds, List<long> projectionIds)
        {
            try
            {
                var legacySet = new HashSet<long>(legacyIds ?? new List<long>());
                var projectionSet = new HashSet<long>(projectionIds ?? new List<long>());

                if (legacySet.SetEquals(projectionSet))
                    return;

                List<long> missing = legacySet.Where(id => !projectionSet.Contains(id)).ToList();
                List<long> extra = projectionSet.Where(id => !legacySet.Contains(id)).ToList();

                // ===== LỌC NHIỄU "CỬA SỔ GIỮA 2 COMMIT" =====
                // Một thao tác ký KHÔNG phải một giao dịch: app ghi EMR_SIGN (commit) rồi mới ghi
                // EMR_DOCUMENT.NEXT_SIGNER (commit) — xem ghi chú đầu file 07_V3_triggers.sql.
                // Nếu request này đọc đúng vào khoảng giữa 2 lần commit đó, 2 đường đọc CHẮC CHẮN
                // lệch nhau, nhưng lệch ấy TỰ HẾT vài chục ms đến vài giây sau và KHÔNG phải bug.
                // Không lọc thì log giai đoạn quan sát sẽ đầy nhiễu -> không ai dám sang mode 1.
                // Cách lọc: đọc lại CẢ HAI nguồn một lần nữa và chỉ giữ những id CÒN lệch.
                // Lần đọc lại rẻ (chỉ chạy khi đã phát hiện lệch, mode 2 vốn chỉ bật trong giai
                // đoạn quan sát) và không đổi kết quả trả về cho user.
                bool recheckFailed;
                List<long> legacyAgain = FetchPendingDocumentIdsLegacy(filter);
                List<long> projectionAgain = FetchPendingDocumentIdsProjection(filter, out recheckFailed);

                string transient = "KHONG_XAC_MINH_LAI";
                if (!recheckFailed)
                {
                    var legacySet2 = new HashSet<long>(legacyAgain ?? new List<long>());
                    var projectionSet2 = new HashSet<long>(projectionAgain ?? new List<long>());

                    // Chỉ giữ id vẫn còn lệch ở lần đọc thứ hai.
                    List<long> missingStill = missing.Where(id => legacySet2.Contains(id) && !projectionSet2.Contains(id)).ToList();
                    List<long> extraStill = extra.Where(id => projectionSet2.Contains(id) && !legacySet2.Contains(id)).ToList();

                    int transientCount = (missing.Count - missingStill.Count) + (extra.Count - extraStill.Count);

                    if (missingStill.Count == 0 && extraStill.Count == 0)
                    {
                        // Toàn bộ lệch đã tự hết -> chỉ ghi INFO để đo TẦN SUẤT, không phải WARN.
                        // Prefix khác hẳn để grep PENDING_SIGNER_DIFF không dính phải loại này.
                        Inventec.Common.Logging.LogSystem.Info("PENDING_SIGNER_DIFF_TRANSIENT"
                            + " LOGINNAME=" + filter.NEXT_SIGNER__EXACT
                            + "; TRANSIENT_COUNT=" + transientCount);
                        return;
                    }

                    missing = missingStill;
                    extra = extraStill;
                    transient = transientCount.ToString();
                }

                Inventec.Common.Logging.LogSystem.Warn("PENDING_SIGNER_DIFF"
                    + " LOGINNAME=" + filter.NEXT_SIGNER__EXACT
                    + "; CREATE_DATE_FROM=" + (filter.CREATE_DATE_FROM.HasValue ? filter.CREATE_DATE_FROM.Value.ToString() : "")
                    + "; CREATE_DATE_TO=" + (filter.CREATE_DATE_TO.HasValue ? filter.CREATE_DATE_TO.Value.ToString() : "")
                    + "; LEGACY_COUNT=" + legacySet.Count
                    + "; PROJECTION_COUNT=" + projectionSet.Count
                    + "; TRANSIENT_DA_LOC=" + transient
                    + "; MISSING_COUNT=" + missing.Count
                    + "; MISSING_IDS=" + string.Join(",", missing.Take(PENDING_SIGNER_DIFF__MAX_ID_LOG))
                    + "; EXTRA_COUNT=" + extra.Count
                    + "; EXTRA_IDS=" + string.Join(",", extra.Take(PENDING_SIGNER_DIFF__MAX_ID_LOG)));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Chạy RIÊNG subquery 5 nhánh (BuildPendingIdSubQuery) lấy danh sách DOCUMENT_ID
        /// đang chờ/đang ký của loginname — KHÔNG nhúng vào main query. Ràng buộc: khi nhúng,
        /// SQL Plan Directive + dynamic sampling đổi plan runtime của các nhánh sang
        /// quét-theo-CREATE_DATE + hash join, chậm gấp ~3 lần so với chạy riêng.
        /// Lỗi khi chạy trả về danh sách rỗng (đã log) -> caller trả kết quả rỗng an toàn.
        /// </summary>
        private List<long> FetchPendingDocumentIdsLegacy(EmrDocumentViewFilterQuery filter)
        {
            try
            {
                // Dict riêng cho subquery; BuildPendingIdSubQuery add param vào dict theo
                // ĐÚNG thứ tự xuất hiện trong SQL (Oracle Managed Driver bind by position).
                var parameters = new Dictionary<string, object>();
                string sql = "SELECT ID FROM (" + BuildPendingIdSubQuery(filter, parameters) + ")";

                Inventec.Common.Logging.LogSystem.Info("EmrDocumentGetViewBehaviorFilterQuery.preFetchPendingIds: " + sql);
                var ids = DAOWorker.SqlDAO.GetSql<long>(sql, parameters);

                // UNION ALL giữa các nhánh có thể trả ID trùng -> khử trùng phía C#
                // (rẻ hơn SORT UNIQUE trên DB, và giữ SQL text IN literal gọn).
                return ids == null ? new List<long>() : ids.Distinct().ToList();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return new List<long>();
            }
        }

        /// <summary>
        /// Ghép điều kiện "col IN (...)" từ danh sách ID literal; tách cụm 1000 phần tử
        /// (ORA-01795 giới hạn 1000 phần tử cho MỖI danh sách IN) nối bằng OR.
        /// </summary>
        private string BuildIdInChunks(string col, List<long> ids)
        {
            var parts = new List<string>();
            for (int i = 0; i < ids.Count; i += 1000)
            {
                int len = Math.Min(1000, ids.Count - i);
                parts.Add(col + " IN (" + string.Join(",", ids.GetRange(i, len)) + ")");
            }
            return string.Join(" OR ", parts);
        }

        /// <summary>
        /// Build subquery lấy DOCUMENT_ID mà loginname này đang chờ/đang ký (logic new_18),
        /// được FetchPendingDocumentIds chạy RIÊNG (không nhúng vào main query).
        /// Nguồn: 5 trường hợp (NEXT_SIGNER trực tiếp; ký song song qua EMR_SIGN;
        /// đang ký chưa hoàn thành; nghiệp vụ ký tiếp theo qua EMR_SIGN_FLOW_USER;
        /// ký song song + flow user chưa ký).
        ///
        /// Oracle Managed Driver bind by POSITION (không bind by name) -> PHẢI add param vào dict
        /// 'parameters' THEO ĐÚNG THỨ TỰ xuất hiện trong SQL. Thứ tự trong subquery:
        ///   :NS_USER1, [date_A], :NS_USER2, [date_B], :NS_USER3, [date_C], :NS_USER4, [date_D], :NS_USER5, [date_E]
        /// Mỗi nhánh dùng hậu tố A/B/C/D/E để tên param là duy nhất (không tái dùng key trong dict),
        /// và tên :NS_USERn trong SQL phải khớp đúng vị trí add vào dict (bind theo vị trí,
        /// nhưng tên lệch vị trí sẽ thành bẫy khi bảo trì hoặc nếu bật BindByName).
        ///
        /// Lưu ý: 'parameters' là dict RIÊNG của subquery (FetchPendingDocumentIds tạo mới),
        /// không dùng chung với where.Parameters của main query.
        /// Các filter IS_ACTIVE/DOCUMENT_TYPE_ID/TREATMENT_ID/DOCUMENT_DATE... vẫn được áp ở outer
        /// WHERE (ToQueryBuild) trên V_EMR_DOCUMENT nên không cần lặp lại trong subquery; subquery chỉ
        /// đẩy thêm CREATE_DATE để thu hẹp tập kết quả từng nhánh.
        /// </summary>
        private string BuildPendingIdSubQuery(EmrDocumentViewFilterQuery filter, Dictionary<string, object> parameters)
        {
            // Helper: build điều kiện CREATE_DATE cho 1 branch (alias = "" hoặc "D."),
            // add param vào dict THEO THỨ TỰ xuất hiện trong SQL.
            Func<string, string, string> dateFilter = (alias, suffix) =>
            {
                var conds = new List<string>();
                if (filter.CREATE_DATE_FROM.HasValue)
                {
                    string p = "PF_CDF_" + suffix;
                    conds.Add(alias + "CREATE_DATE >= :" + p);
                    parameters[p] = filter.CREATE_DATE_FROM.Value;
                }
                if (filter.CREATE_DATE_TO.HasValue)
                {
                    string p = "PF_CDT_" + suffix;
                    conds.Add(alias + "CREATE_DATE <= :" + p);
                    parameters[p] = filter.CREATE_DATE_TO.Value;
                }
                return conds.Count > 0 ? " AND " + string.Join(" AND ", conds) : "";
            };

            // QUAN TRỌNG: add :NS_USERn TRƯỚC, rồi mới gọi dateFilter cho branch tương ứng,
            // để dict giữ đúng thứ tự positional khớp với SQL.
            parameters["NS_USER1"] = filter.NEXT_SIGNER__EXACT;
            string aF = dateFilter("", "A");

            parameters["NS_USER2"] = filter.NEXT_SIGNER__EXACT;
            string bF = dateFilter("D.", "B");

            parameters["NS_USER3"] = filter.NEXT_SIGNER__EXACT;
            string cF = dateFilter("D.", "C");

            parameters["NS_USER4"] = filter.NEXT_SIGNER__EXACT;
            string dF = dateFilter("D.", "D");

            parameters["NS_USER5"] = filter.NEXT_SIGNER__EXACT;
            string eF = dateFilter("D.", "E");

            // UNION ALL (không UNION): ID trùng giữa các nhánh được khử bằng Distinct() phía C#
            // -> bỏ được bước SORT UNIQUE khử trùng trên DB.
            // IS_DELETE nullable (NUMBER(2) DEFAULT 0, không NOT NULL) -> phải chấp nhận NULL
            // giống điều kiện outer (IS NULL OR <> 1), nếu không văn bản IS_DELETE NULL bị rơi
            // khỏi danh sách chờ ký.
            // HINT chỉ ghim 2 nhánh có access path LUÔN nhỏ bất kể dữ liệu/range:
            //   - Nhánh 1: INDEX27 (NEXT_SIGNER, CREATE_DATE) — access cả 2 cột.
            //   - Nhánh 3: INDEX10 với access (LOGINNAME, IS_SIGNING=1) — chỉ dòng đang ký.
            // Nhánh 2/4/5 KHÔNG ghim: user nặng lịch sử có ~45k dòng EMR_SIGN pending
            // (đo 2026-08-01) nên không tồn tại access path thắng mọi trường hợp
            // (theo-user 45k dòng vs theo-ngày 7,5k-224k dòng) — để optimizer chọn theo bind.
            // Index bị đổi tên/xóa thì hint tự vô hiệu, câu vẫn chạy đúng.
            return @"
            -- là người ký tiếp theo
            SELECT /*+ INDEX(EMR_DOCUMENT EMR_DOCUMENT_INDEX27) */ ID
              FROM EMR_DOCUMENT
             WHERE NEXT_SIGNER = :NS_USER1
               AND REJECTER IS NULL
               AND (IS_DELETE IS NULL OR IS_DELETE = 0)
               AND (COUNT_RESIGN_FAILED IS NULL OR COUNT_RESIGN_FAILED <= 0)" + aF + @"
            UNION ALL
            -- ký song song và chưa ký. KHÔNG ghim hint: user nặng lịch sử có tới ~45k dòng
            -- EMR_SIGN pending (đo 2026-08-01) nên đường theo-user không rẻ hơn đường
            -- theo-ngày; để optimizer tự chọn theo bind (range hẹp -> đi theo CREATE_DATE).
            SELECT D.ID
              FROM EMR_DOCUMENT D
              JOIN EMR_SIGN S ON S.DOCUMENT_ID = D.ID
             WHERE S.LOGINNAME = :NS_USER2
               AND D.IS_SIGN_PARALLEL = 1
               AND D.REJECTER IS NULL
               AND (D.IS_DELETE IS NULL OR D.IS_DELETE = 0)
               AND (D.COUNT_RESIGN_FAILED IS NULL OR D.COUNT_RESIGN_FAILED <= 0)
               AND (S.SIGN_TIME IS NULL OR S.IS_SIGNING = 1)" + bF + @"
            UNION ALL
            -- đang ký mà chưa hoàn thành(bao gồm cả ký theo lượt và ký theo nghiệp vụ
            SELECT /*+ LEADING(S D) USE_NL(D) INDEX(S EMR_SIGN_INDEX10) INDEX(D EMR_DOCUMENT_PK) */ D.ID
              FROM EMR_DOCUMENT D
              JOIN EMR_SIGN S ON S.DOCUMENT_ID = D.ID
             WHERE S.LOGINNAME = :NS_USER3
               AND S.IS_SIGNING = 1
               AND D.IS_MULTI_SIGN = 1
               AND D.REJECTER IS NULL
               AND (D.IS_DELETE IS NULL OR D.IS_DELETE = 0)
               AND (D.COUNT_RESIGN_FAILED IS NULL OR D.COUNT_RESIGN_FAILED <= 0)" + cF + @"
            UNION ALL
            -- nghiệp vụ ký tiếp theo. KHÔNG ghim hint (PK probe nhanh khi cache ấm nhưng
            -- 10-36s khi lạnh; để optimizer chọn theo bind/trạng thái thống kê).
            SELECT S.DOCUMENT_ID
              FROM EMR_SIGN_FLOW_USER F
              JOIN EMR_SIGN S ON S.ID = F.SIGN_ID
              JOIN EMR_DOCUMENT D ON D.ID = S.DOCUMENT_ID
             WHERE F.LOGINNAME = :NS_USER4
               AND F.IS_ACTIVE = 1
               AND D.NEXT_FLOW_ID = S.ID
               AND D.REJECTER IS NULL
               AND (D.IS_DELETE IS NULL OR D.IS_DELETE = 0)
               AND (D.COUNT_RESIGN_FAILED IS NULL OR D.COUNT_RESIGN_FAILED <= 0)" + dF + @"
            UNION ALL
            -- ký song song và nghiệp vụ ký tiếp theo chưa ký. KHÔNG ghim hint (như nhánh 2/4).
            SELECT S.DOCUMENT_ID
              FROM EMR_SIGN_FLOW_USER F
              JOIN EMR_SIGN S ON S.ID = F.SIGN_ID
              JOIN EMR_DOCUMENT D ON D.ID = S.DOCUMENT_ID
             WHERE F.LOGINNAME = :NS_USER5
               AND F.IS_ACTIVE = 1
               AND D.IS_SIGN_PARALLEL = 1
               AND D.REJECTER IS NULL
               AND (D.IS_DELETE IS NULL OR D.IS_DELETE = 0)
               AND (D.COUNT_RESIGN_FAILED IS NULL OR D.COUNT_RESIGN_FAILED <= 0)
               AND (S.SIGN_TIME IS NULL OR S.IS_SIGNING = 1)" + eF;
        }

        private string BuildOrderBy(EmrDocumentViewFilterQuery filter)
        {
            HashSet<string> allowFields = new HashSet<string> { 
                "CREATE_TIME", "DOCUMENT_DATE", "TREATMENT_CODE", "DOCUMENT_CODE", "VIR_PATIENT_NAME", "OUT_DATE",
                "NUM_ORDER", "DOCUMENT_TYPE_ID", "DOCUMENT_GROUP_NUM_ORDER", "DOCUMENT_GROUP_ID", "DOCUMENT_TIME", "MODIFY_TIME"
            };

            List<string> orders = new List<string>();

            AddOrder(orders, allowFields, filter.ORDER_FIELD, filter.ORDER_DIRECTION);
            AddOrder(orders, allowFields, filter.ORDER_FIELD1, filter.ORDER_DIRECTION1);
            AddOrder(orders, allowFields, filter.ORDER_FIELD2, filter.ORDER_DIRECTION2);
            AddOrder(orders, allowFields, filter.ORDER_FIELD3, filter.ORDER_DIRECTION3);
            AddOrder(orders, allowFields, filter.ORDER_FIELD4, filter.ORDER_DIRECTION4);

            if (!IsNotNullOrEmpty(orders))
            {
                orders.Add("MODIFY_TIME DESC");
            }

            return string.Join(",", orders);
        }

        private void AddOrder(List<string> orders, HashSet<string> allowFields, string field, string direction)
        {
            if (string.IsNullOrWhiteSpace(field) || string.IsNullOrWhiteSpace(direction))
                return;

            string fieldUpper = field.ToUpper();

            if (!allowFields.Contains(fieldUpper))
                return;

            string dirUpper = direction.ToUpper();
            if (dirUpper != "ASC" && dirUpper != "DESC")
                return;

            orders.Add(fieldUpper + " " + dirUpper);
        }
    }
}
