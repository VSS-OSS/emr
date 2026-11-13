# Log việc — Triển khai bảng chiếu EMR_DOCUMENT_PENDING_SIGNER

> Nội dung để tạo việc trên hệ thống quản lý công việc. Mỗi mục V1–V8 là **một việc độc lập, tự đủ** — người nhận chỉ cần đọc việc + tài liệu thiết kế là làm được, không cần ngữ cảnh khác.
> **Tài liệu thiết kế (nguồn sự thật, đọc trước khi làm)**: `EMR\Document\Tài liệu CODE\EmrDocument_PendingSigner_Projection_Design.md`
> Trạng thái thiết kế: đã soạn xong 2026-08-21, chờ duyệt (đặc biệt quyết định D2 — dùng trigger, cần DBA đồng thuận trước khi bắt đầu V2).

## Việc cha (Epic)

**Tiêu đề**: Tăng tốc EmrDocument/GetView lọc NEXT_SIGNER bằng bảng chiếu chờ ký

**Mô tả**: API `EmrDocument/GetView` với `NEXT_SIGNER__EXACT` đã tối ưu SQL tới hạn (pre-fetch 2 bước, hint, COUNT OVER, phân trang 2 tầng) nhưng vẫn ~2,4s với user nặng vì phải suy diễn "ai được ký tiếp" lúc đọc từ 3 bảng (`EMR_DOCUMENT`/`EMR_SIGN`/`EMR_SIGN_FLOW_USER`, user nặng ~45k dòng EMR_SIGN pending). Giải pháp căn cơ: vật chất hóa trạng thái thành bảng `EMR_DOCUMENT_PENDING_SIGNER` do trigger DB duy trì, app chỉ đổi đường đọc. Chi tiết: tài liệu thiết kế nêu trên.

**Mục tiêu nghiệm thu toàn cục**: pre-fetch < 100ms (hiện ~2.400ms user nặng); kết quả nghiệp vụ **y hệt** đường cũ (dual-read không lệch ≥ 3–5 ngày làm việc); rollback tức thì bằng config về 0.

**Nguyên tắc bắt buộc**:
1. Thứ tự cứng: **DB trước app** — V1 → V2 → V3 → V4 xong mới bật gì đó ở app (V5 code trước được nhưng config mặc định 0).
2. Backfill (V4) chỉ chạy **SAU khi trigger đã bật** (V3) — đảo lại là có cửa sổ mất dữ liệu.
3. Pilot trọn vẹn V1→V7 ở **1 viện** trước, rồi mới nhân rộng (V8).

**Việc liên quan (đã tách riêng, đang chạy song song — không chặn epic)**:
- Fix `EmrSign/Cancel` không tính lại NEXT_SIGNER — đã có hàm chung `EmrDocumentUtil.UpdateTDL` (15/15 luồng dùng chung, build xanh). Xác nhận đã merge + deploy trước khi bắt đầu V6 để giai đoạn quan sát không nhiễu.
- Thống nhất `IS_ACTIVE` khi tạo `EMR_SIGN_FLOW_USER` (3 đường tạo ra 3 giá trị 1/0/NULL) — phương án đang chờ duyệt. Nếu có data-fix: chạy khi trigger đang bật thì bảng chiếu tự cập nhật; nếu chạy kiểu bulk có disable trigger thì phải chạy lại `REBUILD_RECENT` (xem V4).

---

## V1 — [DBA] Kiểm tra index tiền đề + ước lượng kích thước bảng chiếu

**Vai trò**: DBA · **Phụ thuộc**: duyệt thiết kế · **Ước lượng**: 0,5 ngày

**Mô tả**: Recompute của bảng chiếu đi chiều *văn bản → chữ ký → flow user*, ngược với query hiện tại (đi từ user), nên cần index chiều mới. Đồng thời đo trước bảng chiếu sẽ to cỡ nào ở viện pilot.

**Đầu việc** (theo thiết kế §4.2, §8.3):
- [ ] Chạy script liệt kê index của `EMR_SIGN`, `EMR_SIGN_FLOW_USER` (§4.2). Xác nhận có index theo `EMR_SIGN(DOCUMENT_ID)`.
- [ ] Nếu `EMR_SIGN_FLOW_USER(SIGN_ID)` chưa có → tạo `EMR_SIGN_FLOW_USER_IDX_SIGN` (online, ngoài giờ).
- [ ] Chạy script ước lượng §8.3 (đếm số dòng dự kiến + số user).

**Nghiệm thu**: báo cáo ngắn đính kèm việc: danh sách index hiện có, index đã bổ sung (nếu có), số dòng/user dự kiến của bảng chiếu.

---

## V2 — [DBA] Tạo bảng EMR_DOCUMENT_PENDING_SIGNER + package PKG_EMR_PENDING_SIGNER

**Vai trò**: DBA (phối hợp 1 backend dev đối chiếu logic) · **Phụ thuộc**: V1 · **Ước lượng**: 1–2 ngày

**Mô tả**: Tạo bảng chiếu (bất biến: tồn tại dòng (DOCUMENT_ID, LOGINNAME) ⟺ user khớp ≥1 trong 5 nhánh của `BuildPendingIdSubQuery` hiện tại) và package chứa toàn bộ logic recompute — trigger/backfill/đối soát sau này đều gọi package này, không viết logic ở chỗ nào khác.

**Đầu việc**:
- [ ] DDL bảng + PK + FK ON DELETE CASCADE + index đọc `(LOGINNAME, DOCUMENT_CREATE_DATE, DOCUMENT_ID)` — đúng §4.1.
- [ ] Package spec + body theo §4.3: `REFRESH_DOCS` (FOR UPDATE khóa theo ORDER BY ID → DELETE → INSERT 5 nhánh GROUP BY), `REFRESH_ONE`, `REBUILD_RECENT`, `REBUILD_FULL`, hàm `CHANGED` NULL-safe (VARCHAR2 + NUMBER).
- [ ] **Đối chiếu từng điều kiện với bảng ánh xạ §3** — chú ý 3 điểm dễ sai: thêm `LOGINNAME IS NOT NULL` ở B2–B5; giữ verbatim giá trị giả `#@!@#<PATIENT_CODE>` ở B1; điều kiện `IS_DELETE IS NULL OR = 0` (không phải `<> 1`).
- [ ] Test đơn vị PL/SQL: chọn ~10 văn bản thật đủ 5 nhánh (tuần tự, song song, multi-sign, flow, đã từ chối, đã xóa), gọi `REFRESH_ONE`, so kết quả với subquery 5 nhánh gốc lọc theo từng văn bản.

**Nghiệm thu**: package compile sạch; test 10 văn bản khớp 100%; script bàn giao lưu kèm việc (repo không quản lý file .sql).

---

## V3 — [DBA] Tạo 3 compound trigger duy trì bảng chiếu

**Vai trò**: DBA · **Phụ thuộc**: V2 · **Ước lượng**: 1–2 ngày

**Mô tả**: 3 compound trigger trên `EMR_SIGN`, `EMR_DOCUMENT`, `EMR_SIGN_FLOW_USER` — chỉ gom DOCUMENT_ID rồi gọi `REFRESH_DOCS` ở AFTER STATEMENT. **Bắt buộc** guard so sánh `:OLD`/`:NEW` NULL-safe từng cột (app dùng EF update toàn hàng nên `UPDATE OF` một mình sẽ khai hỏa ở cả update không liên quan — xem §4.4).

**Đầu việc**:
- [ ] Trigger `TRG_EMR_SIGN_PENDING_SYNC` (mẫu đầy đủ trong §4.4, cột: LOGINNAME, SIGN_TIME, IS_SIGNING, DOCUMENT_ID, REJECT_TIME).
- [ ] Trigger `TRG_EMR_DOCUMENT_PENDING_SYNC` (8 cột theo §4.4; KHÔNG cần trigger DELETE — FK cascade lo).
- [ ] Trigger `TRG_EMR_SFU_PENDING_SYNC` (gom SIGN_ID, ánh xạ sang DOCUMENT_ID ở AFTER STATEMENT).
- [ ] Không tạo trigger trên `EMR_TREATMENT` — STORE_TIME xử lý ở main query, xem giải thích cuối §4.4.
- [ ] Smoke test trên môi trường test theo §9 bước 3: tạo văn bản, ký từng người, ký song song, từ chối, hủy ký, xóa văn bản → sau mỗi thao tác kiểm tra dòng bảng chiếu đổi đúng.
- [ ] Đo overhead ghi: trace thời gian 1 lượt ký trước/sau khi bật trigger (kỳ vọng thêm vài ms).

**Nghiệm thu**: bảng smoke test (thao tác → dòng chiếu kỳ vọng → kết quả); số đo overhead trước/sau; trigger status ENABLED.

---

## V4 — [DBA] Backfill toàn bộ + verify lệch = 0

**Vai trò**: DBA · **Phụ thuộc**: V3 (trigger PHẢI bật trước) · **Ước lượng**: 0,5–1 ngày (chạy ngoài giờ)

**Đầu việc**:
- [ ] Chạy `REBUILD_FULL` theo lô (tập ứng viên + cách chạy: §7).
- [ ] Chạy script verify §8.2 toàn phần: đếm dòng THỪA/THIẾU giữa bảng chiếu và subquery 5 nhánh.
- [ ] Nếu lệch ≠ 0: điều tra từng dòng (cột SOURCE_BRANCH + REFRESH_TIME hỗ trợ debug), sửa package/trigger, chạy lại. **Không qua V5–V6 khi còn lệch không giải thích được.**
- [ ] Nếu data-fix IS_ACTIVE của `EMR_SIGN_FLOW_USER` (việc riêng) chạy sau thời điểm này kiểu bulk/disable-trigger → chạy lại `REBUILD_RECENT` sau data-fix.

**Nghiệm thu**: verify lệch = 0 (hoặc biên bản giải thích từng dòng lệch); thời gian chạy backfill ghi lại để lập kế hoạch nhân rộng.

---

## V5 — [Backend] Config + đường đọc mới trong FetchPendingDocumentIds

**Vai trò**: Backend dev · **Phụ thuộc**: duyệt thiết kế (code được song song với V1–V4; chỉ BẬT khi V4 xong) · **Ước lượng**: 1–2 ngày

**Mô tả**: App chỉ đổi đúng 1 chỗ đọc; toàn bộ main query/filter/phân trang giữ nguyên. Code sketch đầy đủ trong §6.

**Đầu việc**:
- [ ] Thêm config `EMR.EMR_DOCUMENT.PENDING_SIGNER.OPTION` vào `EmrDocumentCFG` (0 cũ — mặc định / 1 bảng chiếu / 2 dual-read), kèm `Reload()` — đúng pattern CFG hiện có (§6.1).
- [ ] Tách thân `FetchPendingDocumentIds` hiện tại thành `FetchPendingDocumentIdsLegacy` (giữ nguyên từng ký tự); thêm `FetchPendingDocumentIdsProjection` + rẽ nhánh theo mode (§6.2).
- [ ] ⚠️ Oracle Managed Driver **bind theo VỊ TRÍ**: dict param của câu đọc mới phải add đúng thứ tự `:PS_USER` → `:PS_CDF` → `:PS_CDT` như SQL.
- [ ] Mode 2: chạy cả 2 nguồn, so bằng HashSet, lệch thì `LogSystem.Warn` prefix `PENDING_SIGNER_DIFF` (kèm loginname + tối đa ~50 id mỗi chiều), **trả kết quả cũ**.
- [ ] Test: mode 0 hành vi y hệt hiện tại (regression); mode 1 trên DB test đã backfill cho cùng kết quả với mode 0 trên vài user/khoảng ngày; mode 2 log đúng định dạng khi cố tình làm lệch 1 dòng.

**Nghiệm thu**: build xanh; bằng chứng 3 test trên; config mặc định 0 (deploy app không đổi hành vi khi DB chưa sẵn sàng — an toàn thứ tự release).

---

## VT — [QA] Kiểm thử bảng chiếu chờ ký (chạy trên môi trường test, sau V4 + V5)

**Vai trò**: QA/Tester · **Phụ thuộc**: V4 + V5 xong trên môi trường test (DB đã có bảng/trigger/backfill, app đã có config) · **Ước lượng**: 1,5–2 ngày · **Là điều kiện vào V6**

**Mô tả**: Kiểm chứng bất biến "danh sách chờ ký từ bảng chiếu (mode 1) y hệt đường cũ (mode 0)", vòng đời trạng thái ký cập nhật tức thì, rollback an toàn, và hiệu năng đạt mục tiêu. Tham chiếu: tài liệu thiết kế §3 (5 nhánh), §9 (rollout). Cách đổi mode: config `EMR.EMR_DOCUMENT.PENDING_SIGNER.OPTION` trong `EMR_RS.EMR_CONFIG` + Reload/restart.

**Testcase**:

*Nhóm 1 — Tương đương kết quả mode 0 vs mode 1 (cùng user, cùng filter, so từng ID + tổng count):*

| Mã | Kịch bản | Kỳ vọng |
|---|---|---|
| TC01 | User có văn bản chờ hỗn hợp (tuần tự + song song + multi-sign + flow) — gọi GetView 2 mode | Danh sách + count giống hệt nhau |
| TC02 | Lọc `CREATE_DATE_FROM/TO` (có/không có từng đầu mút) | 2 mode giống nhau |
| TC03 | Phân trang: trang đầu, trang giữa, trang cuối, trang vượt tổng | Count đúng ở mọi trang; trang vượt tổng trả rỗng + count đúng, không lỗi |
| TC04 | User không có văn bản chờ | Rỗng, count = 0, phản hồi nhanh (early-exit) |
| TC05 | Kết hợp filter khác (loại văn bản, mã điều trị, khoa...) + ORDER_FIELD | 2 mode giống nhau, đúng thứ tự |

*Nhóm 2 — Vòng đời trạng thái (mode 1; sau MỖI thao tác, danh sách chờ ký của những người liên quan phải đổi NGAY khi tải lại):*

| Mã | Kịch bản | Kỳ vọng |
|---|---|---|
| TC06 | Trình ký tuần tự A→B; A ký (USB/HSM/SimCA — mỗi loại 1 lần) | Văn bản rời danh sách A, xuất hiện ở B |
| TC07 | Ký song song A,B,C; B ký trước | Cả 3 thấy trước khi ký; sau đó B mất, A/C còn |
| TC08 | Multi-sign: A ký nhưng chưa hoàn thành (đang ký dở) | A vẫn thấy văn bản trong danh sách chờ |
| TC09 | Ký theo nghiệp vụ (flow): lượt hiện tại có nhóm user | Đúng nhóm lượt hiện tại thấy; 1 người ký → chuyển sang nhóm lượt kế |
| TC10 | Từ chối ký | Văn bản biến khỏi danh sách chờ của tất cả |
| TC11 | Hủy ký (`EmrSign/Cancel`) sau khi đã ký | Văn bản quay lại danh sách chờ của người bị hủy (kiểm chứng luôn fix SignCancel) |
| TC12 | Xóa / hủy văn bản (`Delete`, `Cancel`, `DeleteByCode` từ MOS nếu test được) | Biến khỏi danh sách của tất cả |
| TC13 | Ký bệnh nhân/người nhà | Danh sách chờ của nhân viên không lẫn dòng bệnh nhân |
| TC14 | Bệnh án đã lưu trữ: 1 văn bản thường + 1 văn bản loại `IS_ALLOW_EDIT_WHEN_STORED = 1` | Văn bản thường ẩn; loại ngoại lệ vẫn hiện để ký tiếp |
| TC15 | Văn bản bị đánh dấu ký lại thất bại (`COUNT_RESIGN_FAILED > 0`) | Không hiện trong danh sách chờ |

*Nhóm 3 — Dual-read, rollback, hiệu năng, chịu lỗi:*

| Mã | Kịch bản | Kỳ vọng |
|---|---|---|
| TC16 | Mode 2; nhờ DBA xóa tay 1 dòng bảng chiếu để tạo lệch | Log có `PENDING_SIGNER_DIFF` (đúng user, đúng ID); API vẫn trả kết quả đường cũ; chạy `REFRESH_ONE` → hết lệch |
| TC17 | Đang mode 1, đổi về 0 + Reload | Hành vi cũ trở lại ngay, không lỗi, không phải deploy gì |
| TC18 | Hiệu năng đọc: user nặng nhất, không lọc ngày, mode 1 vs mode 0 | Pre-fetch < 100ms; ghi số đo cả 2 mode vào biên bản |
| TC19 | Hiệu năng ghi: bấm giờ 1 lượt ký trước/sau bật trigger (10 lần lấy trung bình) | Chênh lệch trong ngưỡng team chốt (gợi ý ≤ 50ms) |
| TC20 | Bật nhầm mode 1 ở môi trường DB chưa deploy bảng | API không sập: trả rỗng + log error (hành vi try/catch có sẵn) |

**Nghiệm thu**: 20/20 pass (hoặc fail có phân tích + fix + retest); biên bản kèm số đo TC18/TC19 đính vào việc; bàn giao biên bản làm đầu vào V6.

---

## V6 — [Vận hành + Backend] Bật dual-read (mode 2), quan sát 3–5 ngày

**Vai trò**: Vận hành viện pilot + backend trực log · **Phụ thuộc**: V4 + V5 + VT đạt (+ fix EmrSign/Cancel đã deploy) · **Ước lượng**: 3–5 ngày lịch (công trực ~0,5 ngày)

**Đầu việc**:
- [ ] Đặt config = 2 tại viện pilot, `Reload`/restart app pool.
- [ ] Hằng ngày grep `PENDING_SIGNER_DIFF` trong LogSystem; mỗi diff → đối chiếu văn bản cụ thể (SOURCE_BRANCH giúp khoanh nhánh), phân loại: bug package/trigger (sửa → về V4 verify lại) hay lệch thoáng qua chấp nhận được (cửa sổ giữa 2 statement — §5).
- [ ] Lưu ý: mode 2 chạy cả 2 nguồn nên API **chưa nhanh hơn** trong giai đoạn này — đúng dự kiến, không phải lỗi.

**Nghiệm thu**: ≥ 3–5 ngày làm việc liên tiếp không có diff (hoặc mọi diff đã giải thích là transient); biên bản tổng hợp đính kèm việc.

---

## V7 — [Vận hành/DBA] Chuyển mode 1 + job đối soát đêm + nghiệm thu hiệu năng

**Vai trò**: Vận hành + DBA · **Phụ thuộc**: V6 đạt · **Ước lượng**: 0,5 ngày

**Đầu việc**:
- [ ] Đặt config = 1, Reload/restart.
- [ ] Đăng ký `DBMS_SCHEDULER` job hằng đêm 01:30 gọi `REBUILD_RECENT` cửa sổ 3 ngày (§8.1).
- [ ] Đo hiệu năng thực tế: pre-fetch với user nặng nhất (< 100ms), tổng thời gian API trước/sau, ghi vào Phụ lục B của tài liệu thiết kế.
- [ ] Xác nhận quy trình rollback với đội vận hành: config về 0 là xong (đường cũ còn nguyên).
- [ ] Bổ sung vào checklist vận hành DBA: DML hàng loạt chủ đích phải theo §8.4 (disable trigger → chạy → enable → REBUILD).

**Nghiệm thu**: số đo trước/sau ghi vào tài liệu; job đêm chạy thành công ≥ 2 đêm; không phản hồi nghiệp vụ lệch trong 1 tuần đầu.

---

## V8 — Nhân rộng các viện còn lại

**Vai trò**: DBA + vận hành · **Phụ thuộc**: V7 ổn định 2–4 tuần ở viện pilot · **Ước lượng**: ~0,5–1 ngày/viện

**Đầu việc**: mỗi viện lặp checklist rút gọn: V1 (index + ước lượng) → deploy script V2+V3 → V4 (backfill + verify) → config 2 quan sát 2–3 ngày → config 1 + job đêm. Script và biên bản mẫu lấy từ viện pilot.

**Nghiệm thu**: danh sách viện đã chuyển, mỗi viện có verify lệch = 0 và số đo hiệu năng.

---

## Backlog (KHÔNG log ngay — chỉ ghi nhận, đánh giá sau V7 ổn định 2–4 tuần)

Theo D10 của tài liệu thiết kế: (1) API đếm/badge chuyển sang bảng chiếu; (2) notification processor đọc bảng chiếu; (3) nhúng semi-join thay IN-literal trong main query; (4) job vệ sinh EMR_SIGN pending rác (~45k/user); (5) xóa code legacy (`FetchPendingDocumentIdsLegacy`, `BuildPendingIdSubQuery`, 2 hint index) sau ≥ 1 quý mode 1 toàn bộ các viện.
