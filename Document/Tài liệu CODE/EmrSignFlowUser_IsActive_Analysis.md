# Phân tích bất nhất IS_ACTIVE khi tạo EMR_SIGN_FLOW_USER

> **Trạng thái**: PHÂN TÍCH XONG — **CHỜ DUYỆT** phương án (chưa sửa code, chưa data-fix)
> **Ngày phân tích**: 2026-08-21
> **Nguồn phát hiện**: [EmrDocument_PendingSigner_Projection_Design.md](EmrDocument_PendingSigner_Projection_Design.md) — Phụ lục A.5 mục 2
> **Kết luận**: **BUG do tiến hóa code, KHÔNG phải chủ đích.** Không tồn tại bất kỳ luồng "kích hoạt sau" nào; giá trị đúng theo hợp đồng đọc của toàn hệ là `IS_ACTIVE = 1` ngay khi tạo.

---

## 1. Kết luận

Ba đường tạo `EMR_SIGN_FLOW_USER` gán `IS_ACTIVE` khác nhau (1 / 0 / NULL). Đã xác minh toàn bộ đường ghi và đường đọc của bảng này trong repo:

1. **Không có bất kỳ code nào UPDATE `EMR_SIGN_FLOW_USER` sau khi tạo** — không raw SQL, không behavior nào được gọi. Giả thuyết "tạo IS_ACTIVE=0/NULL rồi kích hoạt sau" **không có cơ sở tồn tại**: giá trị lúc INSERT là giá trị vĩnh viễn.
2. **Toàn bộ phía đọc đòi `IS_ACTIVE = 1`** — nhất quán qua ít nhất 3 thế hệ query (bản v1 backup, bản hiện tại, filter SIGNERS) và cả ngữ nghĩa framework (IsActiveDecorator mặc định 1, Lock/Unlock coi 1 = đang hiệu lực).
3. Lịch sử code cho thấy đường USB **từng gán 1** (hàm `InsertSignFlowUser`, call site đã bị comment) rồi bị thay bằng bản gán 0 không kèm lý do; đường HSM chèn qua EF navigation cascade nên **né toàn bộ decorator/validate ngoài ý muốn**.

→ Hệ quả nghiệp vụ: văn bản tạo qua `CreateAndSignUsb`/`CreateAndSignHsm` có slot ký theo luồng (FLOW) **không bao giờ xuất hiện trong danh sách chờ ký** (lọc `NEXT_SIGNER__EXACT`, nhánh B4/B5) của các ứng viên. Người dùng chỉ còn tìm thấy văn bản qua kênh khác (hộp thư phòng theo `NEXT_ROOM`, danh sách theo hồ sơ) — đây là lý do bug sống lâu mà không bị phát hiện.

---

## 2. Ma trận đường ghi (đã xác minh 2026-08-21)

| # | Đường (API → code) | Cách save | IS_ACTIVE | IS_DELETE | CREATE_TIME | CREATOR | Ghi chú |
|---|---|---|---|---|---|---|---|
| 1 | `EmrDocument/CreateByTdo` → `EmrDocumentCreateBehaviorTDO.cs` L400-426, save L445 | `EmrSignFlowUserBusinessObject.CreateBehavior` → BridgeDAO.CreateList (đủ decorator) | **1** (tường minh) | 0 | có | token login (decorator ghi đè) | Chuẩn. Có rollback (L608) |
| 2 | `EmrDocument/CreateAndSignUsb` (nhánh flows) → `EmrDocumentCreateAndSignUsbBehaviorTDO.cs` `CreateEmrSignFlowUser` L192-214 | như trên | **0** (tường minh) | 0 (decorator ép) | **NULL** | token login | Ứng viên = user flow trừ người ký hiện tại (L369-372). Bản thay thế của `InsertSignFlowUser` (IS_ACTIVE=1, call site comment tại L424-432) |
| 3 | `EmrDocument/CreateAndSignHsm` (cả 2 nhánh) → `EmrDocumentCreateAndSignHsmBehaviorTDO.cs` L425 & L505-508, save gián tiếp L548 | gán navigation `s.EMR_SIGN_FLOW_USER` → **EF cascade khi Create EMR_SIGN** | **NULL** | **NULL** | NULL | NULL | Né validate + toàn bộ decorator (BridgeDAO chỉ decorate entity cha). Nhánh flows KHÔNG loại người ký hiện tại dù comment nói có (L368 vs L500) |
| 4 | (chết) `InsertSignFlowUser` USB L503-520 | behavior chuẩn | 1 | 0 | có | có | Call site duy nhất đã comment (L430) — bằng chứng ý định gốc là 1 |

Cơ chế quyết định giá trị cuối (đã đọc code):

- `BridgeDAO.Create/CreateList` ([BridgeDAO.cs:245](../../EMR.DAO/Base/BridgeDAO.cs), L287) áp cho **từng entity truyền vào**: `IsActiveDecorator` — set 1 **chỉ khi đang null**; `IsDeleteDecorator` — **ép** 0; `CreatorDecorator` — ghi đè CREATOR/MODIFIER bằng token. Không decorator nào set CREATE_TIME.
- Vì `IsActiveDecorator` chỉ set-khi-null: nếu đường USB **không gán gì** thì đã tự thành 1. Chính dòng `IS_ACTIVE = 0` tường minh là thứ gây bệnh.
- EF cascade (đường 3) chèn entity con mà không qua vòng decorator → NULL toàn bộ cột mặc định. (EF6 INSERT tường minh cột = NULL nên DEFAULT của Oracle không kích hoạt — trừ khi DB có trigger tự điền, xem O2 §7.)

## 3. Không tồn tại luồng "kích hoạt sau" — bằng chứng

1. **API chết toàn phần**: cả 5 endpoint ghi của [EmrSignFlowUserController.cs](../../EMR.API/Controllers/EmrSignFlowUserController.cs) (Create/Update/Delete/Lock/Unlock) đều bị **comment ruột** — chỉ khởi tạo manager rồi trả kết quả rỗng. Tài liệu [EmrSignFlowUserController.md](EmrSignFlowUserController.md) xác nhận chỉ Get hoạt động.
2. **Manager cũng cụt**: `EmrSignFlowUserManager` — Create/Update comment nốt phần ruột (L28, L50); Lock/Unlock/Delete còn ruột nhưng **không ai gọi ngoài controller chết**.
3. **Không raw SQL**: grep `UPDATE EMR_SIGN_FLOW_USER` / `EMR_SIGN_FLOW_USER SET` toàn `EMR\*.cs` → **0 kết quả**.
4. **Caller in-process duy nhất của BO** là 3 điểm Create ở bảng §2 (grep `EmrSignFlowUserBusinessObject(`).
5. **SetTDL không đụng bảng này**: [EmrDocumentUtil.cs:18](../../EMR.BusinessManager/DocumentBO/EmrDocument/Util/EmrDocumentUtil.cs) suy toàn bộ TDL (NEXT_SIGNER/NEXT_FLOW_ID/NEXT_ROOM/SIGNERS/UN_SIGNERS) từ `EMR_SIGN`; các luồng ký (SignPdf/Reject/Cancel/Finish...) không tạo/sửa/xóa flow user.
6. Ngoài module: Phụ lục A.4 của thiết kế bảng chiếu đã xác minh không project nào khác có connection tới schema EMR.

## 4. Hợp đồng phía đọc — tất cả đòi `IS_ACTIVE = 1`

| Điểm đọc | Điều kiện | Hệ quả với dòng 0/NULL |
|---|---|---|
| Nhánh **B4** "nghiệp vụ ký tiếp theo" — [EmrDocumentGetViewBehaviorFilterQuery.cs:344-353](../../EMR.GetManager/GetDocumentBO/EmrDocument/V/EmrDocumentGetViewBehaviorFilterQuery.cs) | `F.IS_ACTIVE = 1 AND D.NEXT_FLOW_ID = S.ID` | Văn bản ký tuần tự đang chờ slot flow: ứng viên **không thấy** trong chờ ký |
| Nhánh **B5** song song — cùng file L356-366 | `F.IS_ACTIVE = 1 AND D.IS_SIGN_PARALLEL = 1 AND (SIGN_TIME IS NULL OR IS_SIGNING = 1)` | Như trên với ký song song |
| Filter **SIGNERS** ("văn bản tôi đã ký") — [EmrDocumentViewFilterQuery.cs:722-725](../../EMR.GetManager/GetDocumentBO/EmrDocument/V/EmrDocumentViewFilterQuery.cs) | EXISTS join `F.IS_ACTIVE = 1` | Vế flow-user của điều kiện không bao giờ khớp (vế S.LOGINNAME thường gánh được sau khi ký) |
| Bản query đời trước (backup, không compile — không có trong csproj): `EmrDocumentGetViewBehaviorFilterQueryv1.cs` L114-122, L375-383 | `F.IS_ACTIVE = 1` | Chứng minh điều kiện =1 **có từ trước** đợt tối ưu GetView, không phải do đợt tối ưu sinh ra |
| `api/EmrSignFlowUser/Get` (endpoint đọc duy nhất còn sống) | client tự lọc; tài liệu hướng dẫn mẫu `?IS_ACTIVE=1` | FE lọc active sẽ không thấy dòng của đường 2/3 |

Riêng B4/B5 **không xét `F.IS_DELETE`** — nên IS_DELETE NULL của đường HSM không tự gây lỗi ở nhánh này, nhưng lệch chuẩn dữ liệu.

Lưu ý kiến trúc: với slot flow, SetTDL để `NEXT_SIGNER = NULL, NEXT_FLOW_ID = ID slot` và doc-level `UN_SIGNERS` chỉ chứa **ID slot** (không phải loginname) → **B4/B5 là kênh duy nhất** đưa văn bản vào danh sách chờ của ứng viên flow. Không có đường vòng nào khác theo user.

## 5. Bác bỏ giả thuyết "chủ đích"

- *"USB gán 0 để tránh trùng danh sách khi ứng viên có cả slot cá nhân"* — không đứng vững: (a) dòng gắn vào chính slot flow cũng bị 0; (b) trùng giữa các nhánh vô hại (UNION ALL + Distinct phía C#); (c) trong nhánh flows của USB, `signs` chỉ gồm slot flow nên vế map sang slot cá nhân (`sign != null`) thực tế không bao giờ xảy ra.
- *"Flow user của CreateAndSign chỉ để ghi vết, không để chờ ký"* — mâu thuẫn với chính đường CreateByTdo (cùng một nghiệp vụ "văn bản có slot flow", tạo qua API khác thì được chờ ký); và nếu chỉ ghi vết thì không có lý do gì phía đọc lại join bảng này ở cả 2 nhánh pending.
- *"Sẽ kích hoạt ở bước ký/duyệt sau"* — §3 chứng minh không tồn tại code nào làm việc đó, kể cả dự phòng.

Ngược lại, dấu vết bug rất rõ: USB rewrite từ `InsertSignFlowUser` (IS_ACTIVE=1, đủ audit — nhưng gọi trước khi sign có ID, có lẽ vì vậy bị bỏ) sang bản dict thì flip 0 + quên CREATE_TIME; HSM dùng navigation cho tiện thì vô tình né decorator. Cả hai là tai nạn tiến hóa, mỗi đường một kiểu.

## 6. Phương án đề xuất (chờ duyệt)

| Mã | Quyết định đề xuất | Lý do |
|---|---|---|
| **D1** | Giá trị thống nhất khi tạo: `IS_ACTIVE = 1, IS_DELETE = 0`, đủ `CREATE_TIME` (CREATOR để decorator lo) | Khớp hợp đồng đọc §4, khớp mặc định framework, khớp đường CreateByTdo đang đúng |
| **D2** | **USB**: trong `CreateEmrSignFlowUser` (L200-205) đổi `IS_ACTIVE = 0` → `1`, bổ sung `CREATE_TIME`; xóa hàm chết `InsertSignFlowUser` + khối comment L424-432. Không đụng logic map SIGN_ID trong cùng đợt (P4 §8) | Sửa 1 điểm, hành vi mới khớp CreateByTdo |
| **D3** | **HSM**: bỏ gán navigation `s.EMR_SIGN_FLOW_USER`; sau `CreateEmrSign` thành công, build list `{SIGN_ID = s.ID, LOGINNAME, IS_ACTIVE=1, IS_DELETE=0, CREATE_TIME}` và tạo qua `EmrSignFlowUserBusinessObject.CreateBehavior`, giữ `IExecute` để rollback — mẫu y CreateByTdo (field L42, save L445, rollback L608; thứ tự rollback: flow user **trước** sign). Phương án tối thiểu (giữ cascade, gán đủ giá trị tại L425/L505) chỉ dùng nếu muốn diff nhỏ nhất — vẫn né validate/decorator, lệch chuẩn | Hết hẳn loại NULL; qua validate + decorator + rollback đối xứng |
| **D4** | **KHÔNG nới lỏng** điều kiện đọc (`IS_ACTIVE = 1` giữ nguyên ở B4/B5/SIGNERS) | Nới `IS NULL OR = 1` không cứu được dòng USB (=0), phá ngữ nghĩa Lock nếu sau này API sống lại, và lệch bất biến bảng chiếu đã chốt |
| **D5** | **Data-fix một lần** cho dữ liệu cũ (script §7), **phạm vi do nghiệp vụ chốt** sau khi chạy script đo — vì fix sẽ "đánh thức" văn bản tồn đọng lâu năm vào danh sách chờ ký của user (zombie pending). Khuyến nghị kỹ thuật: giới hạn theo thời gian tạo văn bản (bucket đo sẵn trong script), phần cũ hơn xử lý theo quyết định vận hành | Sửa code chỉ cứu dữ liệu mới; dòng cũ 0/NULL nằm vĩnh viễn nếu không fix |
| **D6** | Trình tự với bảng chiếu EMR_DOCUMENT_PENDING_SIGNER: **ưu tiên data-fix TRƯỚC backfill**. Nếu trigger đã bật/đã backfill: chạy sau vẫn được (UPDATE kích trigger trên EMR_SIGN_FLOW_USER tự refresh theo văn bản), kèm job đối soát xác nhận | Tránh backfill xong lại refresh hàng loạt |

Thứ tự thi hành đề xuất: **(1)** chạy script đo §7 (DBA) → **(2)** chốt D5 phạm vi với nghiệp vụ → **(3)** sửa code D2+D3 (một PR, kèm test tạo văn bản 3 đường đối chiếu giá trị) → **(4)** data-fix theo D5/D6.

## 7. Script bàn giao DBA (đo trước, fix sau — chưa chạy)

DDL/trigger nằm ngoài repo nên phân tích trên là **mức code**; bước đo bắt buộc trước khi chốt, đặc biệt để loại trừ trigger/default DB tự điền (O2).

```sql
-- 7.1 Phân bố theo "chữ ký" đường tạo (đối chiếu bảng §2)
SELECT IS_ACTIVE, IS_DELETE,
       CASE WHEN CREATE_TIME IS NULL THEN 0 ELSE 1 END AS HAS_CTIME,
       CASE WHEN CREATOR     IS NULL THEN 0 ELSE 1 END AS HAS_CREATOR,
       COUNT(*) AS CNT
  FROM EMR_SIGN_FLOW_USER
 GROUP BY IS_ACTIVE, IS_DELETE,
       CASE WHEN CREATE_TIME IS NULL THEN 0 ELSE 1 END,
       CASE WHEN CREATOR     IS NULL THEN 0 ELSE 1 END
 ORDER BY CNT DESC;
-- Kỳ vọng: (1,0,1,1)=CreateByTdo; (0,0,0,1)=CreateAndSignUsb; (NULL,NULL,0,0)=CreateAndSignHsm.
-- Nếu phân bố khác hẳn kỳ vọng → DB có trigger/default tự điền, dừng lại báo cáo (O2).

-- 7.2 Số văn bản đang "kẹt" khỏi chờ ký vì dòng 0/NULL — ký tuần tự (tương ứng B4)
SELECT COUNT(DISTINCT D.ID) AS DOC_KET_TUAN_TU
  FROM EMR_DOCUMENT D
  JOIN EMR_SIGN S            ON S.ID = D.NEXT_FLOW_ID
  JOIN EMR_SIGN_FLOW_USER F  ON F.SIGN_ID = S.ID
 WHERE (F.IS_ACTIVE IS NULL OR F.IS_ACTIVE = 0)
   AND D.REJECTER IS NULL
   AND (D.IS_DELETE IS NULL OR D.IS_DELETE = 0)
   AND (D.COUNT_RESIGN_FAILED IS NULL OR D.COUNT_RESIGN_FAILED <= 0);

-- 7.3 Như trên — ký song song (tương ứng B5)
SELECT COUNT(DISTINCT D.ID) AS DOC_KET_SONG_SONG
  FROM EMR_DOCUMENT D
  JOIN EMR_SIGN S            ON S.DOCUMENT_ID = D.ID
  JOIN EMR_SIGN_FLOW_USER F  ON F.SIGN_ID = S.ID
 WHERE (F.IS_ACTIVE IS NULL OR F.IS_ACTIVE = 0)
   AND D.IS_SIGN_PARALLEL = 1
   AND (S.SIGN_TIME IS NULL OR S.IS_SIGNING = 1)
   AND D.REJECTER IS NULL
   AND (D.IS_DELETE IS NULL OR D.IS_DELETE = 0)
   AND (D.COUNT_RESIGN_FAILED IS NULL OR D.COUNT_RESIGN_FAILED <= 0);

-- 7.4 Bucket theo tháng tạo văn bản (chốt phạm vi D5 / lượng zombie pending)
SELECT SUBSTR(TO_CHAR(D.CREATE_TIME), 1, 6) AS THANG, COUNT(DISTINCT D.ID) AS CNT
  FROM EMR_DOCUMENT D
  JOIN EMR_SIGN S           ON S.DOCUMENT_ID = D.ID
  JOIN EMR_SIGN_FLOW_USER F ON F.SIGN_ID = S.ID
 WHERE (F.IS_ACTIVE IS NULL OR F.IS_ACTIVE = 0)
   AND D.REJECTER IS NULL
   AND (D.IS_DELETE IS NULL OR D.IS_DELETE = 0)
   AND (S.SIGN_TIME IS NULL OR S.IS_SIGNING = 1)
 GROUP BY SUBSTR(TO_CHAR(D.CREATE_TIME), 1, 6)
 ORDER BY THANG;

-- 7.5 DATA-FIX (nháp — CHỈ chạy sau khi duyệt D5, đã chốt phạm vi; bọc điều kiện thời gian nếu chọn giới hạn)
UPDATE EMR_SIGN_FLOW_USER F
   SET F.IS_ACTIVE   = 1,
       F.IS_DELETE   = NVL(F.IS_DELETE, 0),
       F.MODIFY_TIME = TO_NUMBER(TO_CHAR(SYSDATE, 'YYYYMMDDHH24MISS')),
       F.MODIFIER    = 'DATAFIX_SFU_ISACTIVE'
 WHERE (F.IS_ACTIVE IS NULL OR F.IS_ACTIVE = 0);
-- MODIFIER đặt giá trị nhận diện để job đối soát/hồi cứu phân biệt được đợt fix.
-- Nếu giới hạn phạm vi: thêm EXISTS về EMR_SIGN/EMR_DOCUMENT theo bucket 7.4 đã chốt.
```

## 8. Phát hiện phụ (ghi nhận, KHÔNG gộp vào đợt sửa này)

- **P1** — USB **nhánh Signs** (client truyền `Signs[].FlowId`): không tạo dòng `EMR_SIGN_FLOW_USER` nào và không set `S.UN_SIGNERS` (L434-501) → slot flow "không ứng viên", kể cả sau fix D2 vẫn vô hình. Cần xác nhận FE có dùng kịch bản này không (O3).
- **P2** — HSM nhánh flows: comment "loại bỏ người ký hiện tại" nhưng code không loại (L499-508). Vô hại với pending (slot của người ký hiện tại có SIGN_TIME) nhưng nên thống nhất với USB khi làm D3.
- **P3** — HSM nhánh Signs: `item.UnSigners.Split(',')` (L422) không guard null → nguy cơ NullReferenceException làm hỏng cả CreateAndSign.
- **P4** — USB `CreateEmrSignFlowUser` map `SIGN_ID` sang slot cá nhân khi trùng LOGINNAME (L199-202): dead-in-practice ở nhánh flows, nhưng dễ gây nhầm — dọn khi thuận tiện.
- **P5** — Cùng lớp lỗi với đường HSM: `api/EmrSign/Create(List)` nhận thẳng entity EF, payload chứa mảng `EMR_SIGN_FLOW_USER` sẽ cascade-insert không qua validate/decorator. Cân nhắc null-hóa navigation trước khi create trong đợt D3.
- **P6** — `EmrDocumentGetViewBehaviorFilterQueryv1.cs` là file backup không nằm trong csproj (trùng tên class với bản hiện tại) — nên xóa hoặc đổi đuôi để khỏi gây nhiễu khi grep/đọc code.

## 9. Câu hỏi mở

- **O1**: FK `EMR_SIGN_FLOW_USER → EMR_SIGN` có ON DELETE CASCADE không? (Ảnh hưởng rollback HSM hiện trạng — truncate EMR_SIGN khi con đã chèn — và các luồng Truncate EmrSign ở A.1 thiết kế bảng chiếu.) → DBA xác nhận cùng lượt 7.1.
- **O2**: DB có trigger/default tự điền IS_ACTIVE không? → script 7.1 trả lời.
- **O3**: FE có gọi `api/EmrSignFlowUser/Get?IS_ACTIVE=1` và có dùng `CreateAndSignUsb` với `Signs[].FlowId` (P1) không? → kiểm tra repo frontend.
- **O4**: Phạm vi thời gian data-fix (zombie pending) → nghiệp vụ chốt trên số liệu 7.4.

---

*Link chéo: [EmrDocument_PendingSigner_Projection_Design.md](EmrDocument_PendingSigner_Projection_Design.md) (Phụ lục A.5.2, D6) · [EmrSignFlowUserController.md](EmrSignFlowUserController.md) (mô tả bảng + trạng thái API).*
