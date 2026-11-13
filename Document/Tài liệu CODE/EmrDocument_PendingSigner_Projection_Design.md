# Thiết kế — Bảng chiếu EMR_DOCUMENT_PENDING_SIGNER

## Vật chất hóa trạng thái "văn bản đang chờ ai ký" để thay subquery 5 nhánh của GetView

> **Trạng thái**: Thiết kế — chờ duyệt. Chưa triển khai.
> **Vấn đề**: `EmrDocument/GetView` lọc `NEXT_SIGNER__EXACT` chậm (~3s user nặng) do phải suy diễn "người ký tiếp theo" lúc đọc từ 3 bảng.
> **Liên quan**: `EMR.GetManager\GetDocumentBO\EmrDocument\V\EmrDocumentGetViewBehaviorFilterQuery.cs`, `EMR.BusinessManager\DocumentBO\EmrDocument\Util\EmrDocumentUtil.cs` (SetTDL).

---

## 1. Bối cảnh & chẩn đoán

### 1.1. Hiện trạng đã tối ưu tới hạn

Đường đọc hiện tại (`EmrDocumentGetViewBehaviorFilterQuery`) đã qua nhiều vòng tối ưu:

| Vòng | Kỹ thuật | Kết quả đo (comment trong code) |
|---|---|---|
| 1 | Pre-fetch 2 bước (chạy riêng subquery 5 nhánh, IN literal vào main query) | Né SQL Plan Directive bẻ plan: 7,7s → 2,4s + 0,55s |
| 2 | Ghim hint nhánh 1 (INDEX27) và nhánh 3 (INDEX10) | Ổn định plan 2 nhánh luôn-nhỏ |
| 3 | `COUNT(*) OVER ()` + phân trang 2 tầng (dòng hẹp qua sort, cột rộng join lại theo PK) | Bỏ 1 round-trip COUNT, không kéo 107 cột qua sort |
| 4 | Giới hạn cột SELECT (`ColumnParams`) | Giảm I/O cột rộng/LOB |

Chi phí còn lại nằm ở **bản chất thiết kế**, không phải ở câu SQL:

- "Ai được ký tiếp theo" là **trạng thái suy diễn lúc đọc**: mỗi request chạy UNION ALL 5 nhánh trên `EMR_DOCUMENT`, `EMR_SIGN`, `EMR_SIGN_FLOW_USER`.
- User nặng lịch sử có **~45k dòng EMR_SIGN pending** (đo 2026-08-01) → không tồn tại access path thắng mọi trường hợp cho nhánh 2/4/5, phải để optimizer đoán theo bind → dao động 2,4s–7,7s tùy plan.
- Nhánh 2/4/5 không ghim hint được vĩnh viễn → mỗi lần DB đổi thống kê/directive là một lần rủi ro tái phát.

### 1.2. Quan sát quyết định hướng đi

Hệ thống **đã denormalize** trạng thái này rồi — nhưng ở dạng không index được:

- `EMR_DOCUMENT.UN_SIGNERS` là **CSV** các loginname/flow-sign-id chưa ký, do `EmrDocumentUtil.SetTDL()` tính lại từ toàn bộ `EMR_SIGN` của văn bản mỗi khi trạng thái ký đổi.
- API đếm (`EmrDocumentGetCountBehaviorFilter`) đã phải dò CSV này bằng `INSTR(',' || UN_SIGNERS || ',', ...)` — đúng nghiệp vụ nhưng là full-scan, không tận dụng index được.

**Ý tưởng cốt lõi: nâng UN_SIGNERS từ CSV-trong-cột lên bảng quan hệ chuẩn** — mỗi cặp (văn bản, người được ký lúc này) là một dòng, có index theo người ký. Việc tính toán chuyển từ **lúc đọc** (hàng nghìn lần/ngày, quét 45k dòng) sang **lúc ghi** (mỗi lần ký/từ chối/tạo — tần suất thao tác người dùng, mỗi lần chỉ đụng 1 văn bản).

---

## 2. Quyết định thiết kế

| Mã | Quyết định |
|---|---|
| **D1** | Bảng chiếu mới **`EMR_DOCUMENT_PENDING_SIGNER`** với bất biến: *tồn tại dòng (DOCUMENT_ID, LOGINNAME) ⟺ loginname đó khớp ít nhất 1 trong 5 nhánh của `BuildPendingIdSubQuery` hiện tại* (§3) |
| **D2** | Duy trì bảng chiếu bằng **compound trigger tại DB** (đồng bộ, cùng transaction với DML gốc) — **không sửa bất kỳ write path nào của app** (lý do §2.1) |
| **D3** | Toàn bộ logic recompute nằm trong **một package PL/SQL** `PKG_EMR_PENDING_SIGNER` — trigger chỉ gom DOCUMENT_ID rồi gọi package; backfill/đối soát/sửa tay cũng gọi đúng package đó (một nguồn sự thật) |
| **D4** | Recompute theo nguyên tắc **rebuild-từ-sự-thật cho từng văn bản** (DELETE + INSERT lại toàn bộ dòng của văn bản đó), không cộng/trừ delta — idempotent, tự sửa sai |
| **D5** | Phía app **chỉ đổi đường đọc**: `FetchPendingDocumentIds` chọn nguồn theo config `EMR.EMR_DOCUMENT.PENDING_SIGNER.OPTION` = 0 (cũ, mặc định) / 1 (bảng chiếu) / 2 (dual-read so khớp, trả kết quả cũ) |
| **D6** | Main query, mọi filter khác, ORDER BY, phân trang 2 tầng, `COUNT(*) OVER()` **giữ nguyên không đổi**. Các điều kiện outer (REJECTER/IS_DELETE/STORE_TIME/COUNT_RESIGN_FAILED) giữ nguyên làm lớp phòng thủ thứ hai |
| **D7** | Bảng chiếu **không đưa vào EF model** (không đụng edmx/regenerate) — đọc bằng `DAOWorker.SqlDAO.GetSql<long>` như pre-fetch hiện tại |
| **D8** | **Job đối soát** hàng đêm (cửa sổ trượt theo MODIFY_TIME) + thủ tục rebuild toàn phần chạy tay — biến rủi ro "sót đường ghi" thành bất thường tự lành |
| **D9** | Backfill bằng chính `PKG_EMR_PENDING_SIGNER.REFRESH_DOCS` theo lô, chạy **sau khi trigger đã bật** (không có cửa sổ mất dữ liệu), idempotent + resume được |
| **D10** | Ngoài phạm vi (phase 2): API đếm/badge, notification processor, nhúng semi-join thay IN-literal, vệ sinh dữ liệu EMR_SIGN pending cũ |

### 2.1. Vì sao trigger DB thay vì gọi hàm trong app (D2)

Đã quét toàn bộ đường ghi của 3 bảng (danh mục đầy đủ: Phụ lục A). Kết luận: **không tồn tại chokepoint app-level phủ đủ**:

1. **Ghi không đồng nhất**: 14 luồng "chuẩn" đi `SetTDL` + **raw SQL** `UPDATE EMR_DOCUMENT SET REJECTER...` (khối lặp y hệt ở 13 chỗ); các luồng khác đi EF qua `BridgeDAO<RAW>` (mỗi method tự `new AppContext()` + `SaveChanges()` riêng); ngoài ra `SqlDAO.Execute` là cửa ghi tự do bất kỳ cột nào.
2. **Nhiều đường ghi KHÔNG recompute** (Phụ lục A nhóm B, ~24 điểm): `EmrDocumentUpdateBehaviorTDO` đổi `IS_SIGN_PARALLEL`; các API `EmrSign/Create|Update|Delete` bản Ev; toàn bộ luồng Delete/Cancel/Truncate văn bản; `PairRuleResolver.Backfill` UpdateList hàng loạt. (`EmrSignCancelBehaviorSDO` từng thuộc nhóm này — đã sửa 2026-08-21, xem A.5.1.)
3. **Ghi ngầm ngoài ý muốn**: `BridgeDAO.Update/UpdateList` set `EntityState.Modified` **toàn hàng** → mọi Update (kể cả Lock/Unlock, Issued/Disissued) ghi lại cả `NEXT_SIGNER/REJECTER/...` bằng giá trị in-memory; `IsDeleteDecorator` **force `IS_DELETE = 0`** ở mọi Update; đường CreateAndSignHsm chèn `EMR_SIGN_FLOW_USER` qua **EF navigation cascade** không đi qua behavior nào. Hook app-level không nhìn thấy các đường này.
4. **Không có transaction/UnitOfWork bao trùm**: mỗi statement là 1 transaction riêng, rollback bằng bù trừ thủ công (`RollbackData`) — app-hook đặt sau "commit" nào cũng có kẽ hở.
5. **Mọi tác động từ ngoài module (MOS/MOS123 gọi `EmrDocument/DeleteByCode`...) đều qua HTTP API của EMR — không service nào có connection tới schema EMR** → trigger trên schema là điểm chặn phủ 100%, kể cả DBA sửa tay và code viết sau này.
6. **Tiền lệ có sẵn**: `EMR_DOCUMENT.COUNT_RESIGN_FAILED`/`COUNT_RESIGN_WAIT` không có write path nào trong C# — đã đang được duy trì bởi trigger/job phía Oracle. Cơ chế DB-side không phải là ngoại lệ mới với hệ thống này.

Trigger đồng bộ trong cùng transaction còn cho **nhất quán tức thì**: ký xong → commit → dòng biến khỏi bảng chiếu → danh sách chờ ký cập nhật ngay, không có độ trễ worker.

*Phương án dự phòng nếu trigger bị phủ quyết (chính sách DBA)*: giữ nguyên bảng + package + đường đọc, thay 3 trigger bằng gọi `PKG_EMR_PENDING_SIGNER.REFRESH_ONE(:docId)` từ app theo 3 lớp: (i) chèn tại hàm chung `EmrDocumentUtil.UpdateTDL` (đã có từ 2026-08-21 — fix SignCancel; đã xác nhận đủ 15/15 luồng gọi chung, gồm 14 luồng cũ + SignCancel); (ii) chèn bổ sung ở các điểm nhóm B (Phụ lục A); (iii) hook trong `BridgeDAO` sau `SaveChanges()` khi `RAW ∈ {EMR_SIGN, EMR_SIGN_FLOW_USER}` để bắt đường EF ngầm. Chấp nhận rủi ro sót cao hơn (không bắt được `SqlDAO.Execute` tùy ý + sửa tay DB) và đặt job đối soát dày hơn (mỗi 15 phút thay vì hàng đêm).

---

## 3. Bất biến — ánh xạ 5 nhánh sang recompute

Recompute cho một tập văn bản `p_doc_ids` phải cho kết quả **y hệt** `BuildPendingIdSubQuery` hiện tại khi thu hẹp vào các văn bản đó. Đối chiếu từng nhánh:

| # | Nghiệp vụ (comment gốc) | Điều kiện khớp user hiện tại | Điều kiện trạng thái văn bản | LOGINNAME ghi vào bảng chiếu |
|---|---|---|---|---|
| B1 | Là người ký tiếp theo | `D.NEXT_SIGNER = :user` | `REJECTER IS NULL`, `IS_DELETE IS NULL OR = 0`, `COUNT_RESIGN_FAILED IS NULL OR <= 0` | `D.NEXT_SIGNER` (verbatim, kể cả giá trị giả `#@!@#<PATIENT_CODE>`) |
| B2 | Ký song song, chưa ký | `S.LOGINNAME = :user`, `S.SIGN_TIME IS NULL OR S.IS_SIGNING = 1` | như trên + `D.IS_SIGN_PARALLEL = 1` | `S.LOGINNAME` |
| B3 | Đang ký chưa hoàn thành (multi-sign) | `S.LOGINNAME = :user`, `S.IS_SIGNING = 1` | như trên + `D.IS_MULTI_SIGN = 1` | `S.LOGINNAME` |
| B4 | Nghiệp vụ ký tiếp theo (flow) | `F.LOGINNAME = :user`, `F.IS_ACTIVE = 1`, `F.SIGN_ID = S.ID`, `D.NEXT_FLOW_ID = S.ID` | như trên | `F.LOGINNAME` |
| B5 | Ký song song + flow user chưa ký | `F.LOGINNAME = :user`, `F.IS_ACTIVE = 1`, `S.SIGN_TIME IS NULL OR S.IS_SIGNING = 1` | như trên + `D.IS_SIGN_PARALLEL = 1` | `F.LOGINNAME` |

Ghi chú tương đương ngữ nghĩa:

- Hiện tại bind `:user` luôn khác NULL → dòng `S.LOGINNAME NULL` (ký bệnh nhân/ký nghiệp vụ) không bao giờ khớp B2/B3. Recompute phải thêm `S.LOGINNAME IS NOT NULL` (B2/B3) và `F.LOGINNAME IS NOT NULL` (B4/B5) để giữ đúng tập dòng (cột LOGINNAME của bảng chiếu là NOT NULL).
- Giá trị giả `#@!@#<PATIENT_CODE>` ở `NEXT_SIGNER` được lưu verbatim: filter API truyền loginname thật nên không bao giờ khớp — y hệt hành vi hiện tại.
- Lọc `CREATE_DATE_FROM/TO` từng nhánh hiện áp trên `EMR_DOCUMENT.CREATE_DATE` → bảng chiếu mang cột copy `DOCUMENT_CREATE_DATE`, lọc lúc đọc, không cần join lại.
- `UNION ALL` + `Distinct()` phía C# hiện tại ≡ `GROUP BY DOCUMENT_ID, LOGINNAME` trong recompute (PK bảng chiếu tự khử trùng).

---

## 4. Thiết kế DB

### 4.1. Bảng + index

```sql
CREATE TABLE EMR_DOCUMENT_PENDING_SIGNER (
    DOCUMENT_ID           NUMBER(19,0)   NOT NULL,
    LOGINNAME             VARCHAR2(50)   NOT NULL,  -- khớp EMR_DOCUMENT.NEXT_SIGNER / EMR_SIGN.LOGINNAME (varchar2(50))
    DOCUMENT_CREATE_DATE  NUMBER(14,0),             -- copy EMR_DOCUMENT.CREATE_DATE, phục vụ lọc range lúc đọc
    SOURCE_BRANCH         NUMBER(2,0),              -- 1..5, nhánh nhỏ nhất khớp — chỉ để debug/đối soát
    REFRESH_TIME          NUMBER(14,0),             -- yyyyMMddHHmmss lần recompute gần nhất — để debug drift
    CONSTRAINT EMR_DOC_PENDING_SIGNER_PK  PRIMARY KEY (DOCUMENT_ID, LOGINNAME),
    CONSTRAINT EMR_DOC_PENDING_SIGNER_FK  FOREIGN KEY (DOCUMENT_ID)
        REFERENCES EMR_DOCUMENT (ID) ON DELETE CASCADE
);

-- Index đọc: phủ toàn bộ câu pre-fetch (index-only, không table access)
CREATE INDEX EMR_DOC_PENDING_SIGNER_IDX1
    ON EMR_DOCUMENT_PENDING_SIGNER (LOGINNAME, DOCUMENT_CREATE_DATE, DOCUMENT_ID);
```

- PK `(DOCUMENT_ID, LOGINNAME)`: recompute DELETE theo `DOCUMENT_ID` dùng prefix PK; đồng thời khử trùng 5 nhánh.
- FK `ON DELETE CASCADE`: văn bản bị hard-delete (luồng Delete/Truncate) tự dọn dòng chiếu, khỏi cần trigger DELETE trên `EMR_DOCUMENT`.
- Dung lượng: dòng hẹp (~40 byte). Ước lượng trước bằng script §8.3 (kỳ vọng cỡ vài trăm nghìn đến vài triệu dòng/viện — tương đương tổng số phần tử trong các CSV `UN_SIGNERS` + số văn bản có `NEXT_SIGNER`).

### 4.2. Index tiền đề trên bảng nguồn (DBA kiểm tra trước khi deploy)

Recompute đi chiều **văn bản → chữ ký → flow user** (ngược với query hiện tại đi từ user):

| Bảng | Cột cần index | Kiểm tra |
|---|---|---|
| `EMR_SIGN` | `(DOCUMENT_ID)` | gần như chắc chắn có (join chủ đạo toàn hệ thống) |
| `EMR_SIGN_FLOW_USER` | `(SIGN_ID)` | **phải kiểm tra** — query hiện tại đi từ `LOGINNAME` nên có thể chưa có index chiều này |

```sql
SELECT index_name, column_name, column_position
  FROM user_ind_columns
 WHERE table_name IN ('EMR_SIGN', 'EMR_SIGN_FLOW_USER')
 ORDER BY table_name, index_name, column_position;
-- Thiếu thì bổ sung:
-- CREATE INDEX EMR_SIGN_FLOW_USER_IDX_SIGN ON EMR_SIGN_FLOW_USER (SIGN_ID);
```

### 4.3. Package `PKG_EMR_PENDING_SIGNER`

```sql
CREATE OR REPLACE PACKAGE PKG_EMR_PENDING_SIGNER AS
    -- Rebuild dòng chiếu cho một tập văn bản. Chạy trong transaction của caller.
    PROCEDURE REFRESH_DOCS (p_doc_ids IN SYS.ODCINUMBERLIST);
    PROCEDURE REFRESH_ONE  (p_doc_id  IN NUMBER);
    -- Đối soát: rebuild mọi văn bản có "dấu vết thay đổi" từ mốc thời gian (yyyyMMddHHmmss)
    PROCEDURE REBUILD_RECENT (p_modify_from IN NUMBER);
    -- Backfill / rebuild toàn phần theo lô, commit từng lô, resume được
    PROCEDURE REBUILD_FULL (p_batch_size IN PLS_INTEGER DEFAULT 1000);
END PKG_EMR_PENDING_SIGNER;
```

Lõi `REFRESH_DOCS` (phác thảo body):

```sql
PROCEDURE REFRESH_DOCS (p_doc_ids IN SYS.ODCINUMBERLIST) IS
BEGIN
    IF p_doc_ids IS NULL OR p_doc_ids.COUNT = 0 THEN RETURN; END IF;

    -- (1) Khóa các dòng văn bản THEO THỨ TỰ ID: tuần tự hóa recompute cùng văn bản
    --     giữa các session (chống write-skew trên dữ liệu suy diễn), tránh deadlock.
    FOR r IN (SELECT ID FROM EMR_DOCUMENT
               WHERE ID IN (SELECT COLUMN_VALUE FROM TABLE(p_doc_ids))
               ORDER BY ID
                 FOR UPDATE) LOOP NULL; END LOOP;

    -- (2) Xóa sạch dòng chiếu của các văn bản này
    DELETE FROM EMR_DOCUMENT_PENDING_SIGNER
     WHERE DOCUMENT_ID IN (SELECT COLUMN_VALUE FROM TABLE(p_doc_ids));

    -- (3) Chèn lại từ sự thật — đúng 5 nhánh §3, mỗi nhánh thêm "D.ID IN (tập văn bản)"
    INSERT INTO EMR_DOCUMENT_PENDING_SIGNER
        (DOCUMENT_ID, LOGINNAME, DOCUMENT_CREATE_DATE, SOURCE_BRANCH, REFRESH_TIME)
    SELECT DOCUMENT_ID, LOGINNAME, MAX(CREATE_DATE), MIN(BRANCH),
           TO_NUMBER(TO_CHAR(SYSDATE, 'YYYYMMDDHH24MISS'))
      FROM (
        -- B1: là người ký tiếp theo
        SELECT D.ID AS DOCUMENT_ID, D.NEXT_SIGNER AS LOGINNAME, D.CREATE_DATE, 1 AS BRANCH
          FROM EMR_DOCUMENT D
         WHERE D.ID IN (SELECT COLUMN_VALUE FROM TABLE(p_doc_ids))
           AND D.NEXT_SIGNER IS NOT NULL
           AND D.REJECTER IS NULL
           AND (D.IS_DELETE IS NULL OR D.IS_DELETE = 0)
           AND (D.COUNT_RESIGN_FAILED IS NULL OR D.COUNT_RESIGN_FAILED <= 0)
        UNION ALL
        -- B2: ký song song và chưa ký
        SELECT D.ID, S.LOGINNAME, D.CREATE_DATE, 2
          FROM EMR_DOCUMENT D JOIN EMR_SIGN S ON S.DOCUMENT_ID = D.ID
         WHERE D.ID IN (SELECT COLUMN_VALUE FROM TABLE(p_doc_ids))
           AND S.LOGINNAME IS NOT NULL
           AND D.IS_SIGN_PARALLEL = 1
           AND (S.SIGN_TIME IS NULL OR S.IS_SIGNING = 1)
           AND D.REJECTER IS NULL
           AND (D.IS_DELETE IS NULL OR D.IS_DELETE = 0)
           AND (D.COUNT_RESIGN_FAILED IS NULL OR D.COUNT_RESIGN_FAILED <= 0)
        UNION ALL
        -- B3: đang ký chưa hoàn thành (multi-sign)
        SELECT D.ID, S.LOGINNAME, D.CREATE_DATE, 3
          FROM EMR_DOCUMENT D JOIN EMR_SIGN S ON S.DOCUMENT_ID = D.ID
         WHERE D.ID IN (SELECT COLUMN_VALUE FROM TABLE(p_doc_ids))
           AND S.LOGINNAME IS NOT NULL
           AND S.IS_SIGNING = 1
           AND D.IS_MULTI_SIGN = 1
           AND D.REJECTER IS NULL
           AND (D.IS_DELETE IS NULL OR D.IS_DELETE = 0)
           AND (D.COUNT_RESIGN_FAILED IS NULL OR D.COUNT_RESIGN_FAILED <= 0)
        UNION ALL
        -- B4: nghiệp vụ ký tiếp theo (flow)
        SELECT D.ID, F.LOGINNAME, D.CREATE_DATE, 4
          FROM EMR_DOCUMENT D
          JOIN EMR_SIGN S            ON S.DOCUMENT_ID = D.ID AND D.NEXT_FLOW_ID = S.ID
          JOIN EMR_SIGN_FLOW_USER F  ON F.SIGN_ID = S.ID
         WHERE D.ID IN (SELECT COLUMN_VALUE FROM TABLE(p_doc_ids))
           AND F.LOGINNAME IS NOT NULL
           AND F.IS_ACTIVE = 1
           AND D.REJECTER IS NULL
           AND (D.IS_DELETE IS NULL OR D.IS_DELETE = 0)
           AND (D.COUNT_RESIGN_FAILED IS NULL OR D.COUNT_RESIGN_FAILED <= 0)
        UNION ALL
        -- B5: ký song song + flow user chưa ký
        SELECT D.ID, F.LOGINNAME, D.CREATE_DATE, 5
          FROM EMR_DOCUMENT D
          JOIN EMR_SIGN S            ON S.DOCUMENT_ID = D.ID
          JOIN EMR_SIGN_FLOW_USER F  ON F.SIGN_ID = S.ID
         WHERE D.ID IN (SELECT COLUMN_VALUE FROM TABLE(p_doc_ids))
           AND F.LOGINNAME IS NOT NULL
           AND F.IS_ACTIVE = 1
           AND D.IS_SIGN_PARALLEL = 1
           AND (S.SIGN_TIME IS NULL OR S.IS_SIGNING = 1)
           AND D.REJECTER IS NULL
           AND (D.IS_DELETE IS NULL OR D.IS_DELETE = 0)
           AND (D.COUNT_RESIGN_FAILED IS NULL OR D.COUNT_RESIGN_FAILED <= 0)
      )
     GROUP BY DOCUMENT_ID, LOGINNAME;
END REFRESH_DOCS;
```

Chi phí mỗi lần recompute 1 văn bản: vài index probe theo `DOCUMENT_ID` (một văn bản có vài–vài chục dòng sign) + DML nhỏ — không đáng kể so với thao tác ký (vốn là hành động người dùng, tần suất thấp).

### 4.4. Ba compound trigger

Trigger **chỉ** gom `DOCUMENT_ID` bị ảnh hưởng (khử trùng bằng associative array) rồi gọi `REFRESH_DOCS` ở `AFTER STATEMENT` — không chứa logic nghiệp vụ. Section `AFTER STATEMENT` được phép query bảng nguồn (không dính ORA-04091 mutating table — hạn chế đó chỉ áp cho section mức dòng).

**Bắt buộc guard "giá trị thực sự đổi" ở section mức dòng.** Lý do: `BridgeDAO.Update/UpdateList` của app set `EntityState.Modified` **toàn hàng** → EF đưa MỌI cột vào mệnh đề SET, nên `UPDATE OF <cột>` sẽ khai hỏa ở cả những update không liên quan (Lock/Unlock, UpdateInfo, Issued...). Recompute idempotent nên không sai, nhưng sẽ chạy vô ích rất nhiều lần. Guard bằng so sánh NULL-safe `:OLD`/`:NEW` từng cột điều kiện; INSERT/DELETE luôn gom.

```sql
-- Hàm so sánh NULL-safe dùng chung (đặt trong package):
-- FUNCTION CHANGED(a VARCHAR2, b VARCHAR2) RETURN BOOLEAN IS
-- BEGIN RETURN (a IS NULL AND b IS NOT NULL) OR (a IS NOT NULL AND b IS NULL) OR a <> b; END;
-- (overload thêm bản NUMBER)

-- (1) EMR_SIGN: mọi thay đổi dòng chữ ký
CREATE OR REPLACE TRIGGER TRG_EMR_SIGN_PENDING_SYNC
FOR INSERT OR DELETE OR UPDATE OF LOGINNAME, SIGN_TIME, IS_SIGNING, DOCUMENT_ID, REJECT_TIME
ON EMR_SIGN
COMPOUND TRIGGER
    TYPE t_id_set IS TABLE OF PLS_INTEGER INDEX BY VARCHAR2(40);
    g_ids t_id_set;

    AFTER EACH ROW IS
    BEGIN
        IF INSERTING THEN
            g_ids(TO_CHAR(:NEW.DOCUMENT_ID)) := 1;
        ELSIF DELETING THEN
            g_ids(TO_CHAR(:OLD.DOCUMENT_ID)) := 1;
        ELSIF PKG_EMR_PENDING_SIGNER.CHANGED(:OLD.LOGINNAME,  :NEW.LOGINNAME)
           OR PKG_EMR_PENDING_SIGNER.CHANGED(:OLD.SIGN_TIME,  :NEW.SIGN_TIME)
           OR PKG_EMR_PENDING_SIGNER.CHANGED(:OLD.IS_SIGNING, :NEW.IS_SIGNING)
           OR PKG_EMR_PENDING_SIGNER.CHANGED(:OLD.REJECT_TIME,:NEW.REJECT_TIME)
           OR PKG_EMR_PENDING_SIGNER.CHANGED(:OLD.DOCUMENT_ID,:NEW.DOCUMENT_ID) THEN
            g_ids(TO_CHAR(:NEW.DOCUMENT_ID)) := 1;
            g_ids(TO_CHAR(:OLD.DOCUMENT_ID)) := 1;  -- phòng đổi DOCUMENT_ID
        END IF;
    END AFTER EACH ROW;

    AFTER STATEMENT IS
        v_ids SYS.ODCINUMBERLIST := SYS.ODCINUMBERLIST();
        v_key VARCHAR2(40);
    BEGIN
        v_key := g_ids.FIRST;
        WHILE v_key IS NOT NULL LOOP
            v_ids.EXTEND; v_ids(v_ids.COUNT) := TO_NUMBER(v_key);
            v_key := g_ids.NEXT(v_key);
        END LOOP;
        PKG_EMR_PENDING_SIGNER.REFRESH_DOCS(v_ids);
    END AFTER STATEMENT;
END TRG_EMR_SIGN_PENDING_SYNC;
```

```sql
-- (2) EMR_DOCUMENT: chỉ các cột tham gia điều kiện 5 nhánh
CREATE OR REPLACE TRIGGER TRG_EMR_DOCUMENT_PENDING_SYNC
FOR INSERT OR UPDATE OF NEXT_SIGNER, NEXT_FLOW_ID, REJECTER, IS_DELETE,
                        COUNT_RESIGN_FAILED, IS_SIGN_PARALLEL, IS_MULTI_SIGN, CREATE_DATE
ON EMR_DOCUMENT
COMPOUND TRIGGER
    -- cùng khung như (1): INSERT luôn gom :NEW.ID;
    -- UPDATE chỉ gom khi CHANGED() trên ít nhất 1 trong 8 cột trên
    -- (BridgeDAO update toàn hàng nên UPDATE OF một mình không đủ chọn lọc).
    -- Lưu ý: COUNT_RESIGN_FAILED hiện do trigger/job Oracle khác ghi (không có write path C#)
    -- → trigger này bắt được luôn cả nguồn đó.
    ...
END;
-- DELETE văn bản: FK ON DELETE CASCADE tự dọn, không cần trigger DELETE.
```

```sql
-- (3) EMR_SIGN_FLOW_USER: gom SIGN_ID, ánh xạ sang DOCUMENT_ID ở AFTER STATEMENT
CREATE OR REPLACE TRIGGER TRG_EMR_SFU_PENDING_SYNC
FOR INSERT OR DELETE OR UPDATE OF LOGINNAME, IS_ACTIVE, SIGN_ID
ON EMR_SIGN_FLOW_USER
COMPOUND TRIGGER
    -- gom :NEW.SIGN_ID / :OLD.SIGN_ID vào tập;
    -- AFTER STATEMENT: SELECT DISTINCT DOCUMENT_ID FROM EMR_SIGN WHERE ID IN (tập SIGN_ID)
    --                  → PKG_EMR_PENDING_SIGNER.REFRESH_DOCS
    ...
END;
```

Chống đệ quy: recompute chỉ ghi vào `EMR_DOCUMENT_PENDING_SIGNER` (bảng không có trigger), không ghi ngược 3 bảng nguồn → không có vòng lặp.

**Vì sao KHÔNG trigger trên `EMR_TREATMENT` (STORE_TIME)?** `STORE_TIME` nằm ở `EMR_TREATMENT` (lộ qua `V_EMR_DOCUMENT`), có ảnh hưởng danh sách chờ ký nhưng **không thuộc 5 nhánh** — nó được áp ở điều kiện outer của main query (`BuildStoreTimeCondition`, giữ nguyên theo D6). Bệnh án lưu trữ/mở lưu trữ vì thế không cần đụng bảng chiếu — đúng như hành vi hiện tại của pre-fetch. Write path duy nhất của `STORE_TIME`: `EmrTreatmentCreateOrUpdateBehaviorEv.cs:246`.

---

## 5. Tính nhất quán & concurrency

| Tình huống | Hành vi | Đánh giá |
|---|---|---|
| 2 session ký 2 chữ ký khác nhau của **cùng văn bản** đồng thời | `FOR UPDATE` dòng `EMR_DOCUMENT` trong `REFRESH_DOCS` tuần tự hóa 2 recompute; session sau chạy lại sau khi session trước commit → kết quả cuối = trạng thái mới nhất. Khóa theo `ORDER BY ID` → không deadlock chéo văn bản | An toàn. Lưu ý: các luồng ký hiện tại vốn đã UPDATE dòng `EMR_DOCUMENT` (TDL) nên mức tranh chấp không tăng thêm đáng kể |
| Trong 1 luồng ký: UPDATE `EMR_SIGN` (statement 1) rồi UPDATE `EMR_DOCUMENT` (statement 2) — 2 transaction rời | Trigger chạy 2 lần; giữa 2 statement bảng chiếu phản ánh trạng thái "nửa chừng" trong tích tắc; recompute lần 2 chốt trạng thái cuối | Chấp nhận được — cửa sổ mili-giây, GetView đọc trúng cũng chỉ lệch 1 dòng thoáng qua, các điều kiện outer của main query (D6) lọc bớt, request sau tự đúng |
| Statement 2 (UPDATE EMR_DOCUMENT) **thất bại** sau khi statement 1 đã commit | Bảng chiếu = f(trạng thái lệch) — nhưng chính `NEXT_SIGNER`/TDL của hệ thống cũng đang lệch y như vậy (rủi ro có sẵn của kiến trúc hiện tại, có `RollbackData` bù trừ) | Không tệ hơn hiện trạng; job đối soát (D8) hội tụ về đúng |
| DML hàng loạt (sync EmrCloud, truncate, sửa tay UPDATE ... WHERE trúng nghìn dòng) | Compound trigger gom N `DOCUMENT_ID` trong 1 statement → 1 lần `REFRESH_DOCS` set-based | Chi phí tuyến tính theo số văn bản đụng tới; với lô cực lớn cân nhắc disable trigger + `REBUILD_FULL` sau (quy trình DBA §8.4) |
| Trigger bị disable/miss deploy ở một viện | Bảng chiếu đứng yên → mode 2 (dual-read) phát hiện lệch ngay trong log; mode 1 thì job đối soát đêm tự sửa | Có lưới; checklist deploy §9 bắt buộc verify trigger status |

---

## 6. Thay đổi phía app (chỉ đường đọc)

### 6.1. Config — `EMR.ConfigManager\EmrDocumentCFG.cs`

Theo đúng pattern hiện có (static cache + `Reload()`):

```csharp
private const string CONFIG_KEY__PENDING_SIGNER__OPTION = "EMR.EMR_DOCUMENT.PENDING_SIGNER.OPTION";

private static int? pendingSignerOption = null;
/// <summary>0 = subquery 5 nhánh (mặc định); 1 = bảng chiếu; 2 = dual-read so khớp, trả kết quả cũ</summary>
public static int PENDING_SIGNER__OPTION { get { ... ConfigUtil.GetIntConfig(...) ... } }
```

Lưu ý vận hành: cache static sống theo app lifetime — đổi config xong phải gọi Reload/restart app pool (như mọi CFG khác).

### 6.2. `EmrDocumentGetViewBehaviorFilterQuery.FetchPendingDocumentIds`

Giữ nguyên chữ ký hàm và toàn bộ phần còn lại của behavior. Thân hàm rẽ theo mode:

```csharp
private List<long> FetchPendingDocumentIds(EmrDocumentViewFilterQuery filter)
{
    int mode = EmrDocumentCFG.PENDING_SIGNER__OPTION;
    if (mode == 0) return FetchPendingDocumentIdsLegacy(filter);   // = code hiện tại (BuildPendingIdSubQuery)

    List<long> projIds = FetchPendingDocumentIdsProjection(filter);
    if (mode != 2) return projIds;

    // mode 2 — dual-read: chạy cả 2, log lệch, TRẢ KẾT QUẢ CŨ (an toàn khi quan sát)
    List<long> legacyIds = FetchPendingDocumentIdsLegacy(filter);
    LogDiffIfAny("PENDING_SIGNER_DIFF", filter.NEXT_SIGNER__EXACT, legacyIds, projIds);
    return legacyIds;
}

private List<long> FetchPendingDocumentIdsProjection(EmrDocumentViewFilterQuery filter)
{
    // Oracle Managed Driver bind by POSITION → add param theo ĐÚNG thứ tự xuất hiện trong SQL
    var parameters = new Dictionary<string, object>();
    var sql = new StringBuilder(
        "SELECT DOCUMENT_ID FROM EMR_DOCUMENT_PENDING_SIGNER WHERE LOGINNAME = :PS_USER");
    parameters["PS_USER"] = filter.NEXT_SIGNER__EXACT;
    if (filter.CREATE_DATE_FROM.HasValue)
    {
        sql.Append(" AND DOCUMENT_CREATE_DATE >= :PS_CDF");
        parameters["PS_CDF"] = filter.CREATE_DATE_FROM.Value;
    }
    if (filter.CREATE_DATE_TO.HasValue)
    {
        sql.Append(" AND DOCUMENT_CREATE_DATE <= :PS_CDT");
        parameters["PS_CDT"] = filter.CREATE_DATE_TO.Value;
    }
    var ids = DAOWorker.SqlDAO.GetSql<long>(sql.ToString(), parameters);
    return ids ?? new List<long>();   // PK khử trùng sẵn, khỏi Distinct
}
```

- Câu đọc mới đi trọn `EMR_DOC_PENDING_SIGNER_IDX1` (index-only scan) — một access path duy nhất, không còn chỗ cho plan directive phá.
- `LogDiffIfAny`: so 2 tập bằng HashSet, lệch thì `LogSystem.Warn` một dòng prefix `PENDING_SIGNER_DIFF` kèm user + 2 hiệu tập (cắt tối đa ~50 id mỗi chiều để log không phình) — grep được theo pattern quen thuộc của team.
- **Không đổi gì khác**: early-exit khi tập rỗng, `BuildIdInChunks`, điều kiện outer, ORDER BY, phân trang giữ nguyên.

---

## 7. Backfill

Chạy **sau khi trigger đã enable** (D9) — mọi thay đổi trong lúc backfill được trigger tự cập nhật, không có cửa sổ mất dữ liệu; `REFRESH_DOCS` idempotent nên chồng lệnh vô hại.

Tập văn bản ứng viên (superset mọi văn bản có thể có dòng chiếu):

```sql
-- REBUILD_FULL duyệt tập này theo lô p_batch_size, gọi REFRESH_DOCS + COMMIT từng lô
SELECT ID FROM EMR_DOCUMENT WHERE NEXT_SIGNER IS NOT NULL      -- B1
UNION
SELECT ID FROM EMR_DOCUMENT WHERE NEXT_FLOW_ID IS NOT NULL     -- B4
UNION
SELECT DISTINCT DOCUMENT_ID FROM EMR_SIGN
 WHERE SIGN_TIME IS NULL OR IS_SIGNING = 1;                    -- B2/B3/B5
```

Chạy ngoài giờ; ước lượng bằng script §8.3 trước. Resume: proc ghi mốc `DOCUMENT_ID` đã xong vào bảng log nhỏ (hoặc đơn giản chạy lại từ đầu — idempotent).

---

## 8. Đối soát, giám sát, tiện ích vận hành

### 8.1. Job đêm — `REBUILD_RECENT`

```sql
-- DBMS_SCHEDULER, hằng đêm 01:30, ví dụ cửa sổ 3 ngày:
-- PKG_EMR_PENDING_SIGNER.REBUILD_RECENT(TO_NUMBER(TO_CHAR(SYSDATE - 3, 'YYYYMMDDHH24MISS')));
-- Tập văn bản cần refresh = hợp của:
SELECT ID FROM EMR_DOCUMENT WHERE MODIFY_TIME >= :p_from
UNION SELECT DISTINCT DOCUMENT_ID FROM EMR_SIGN WHERE MODIFY_TIME >= :p_from
UNION SELECT DISTINCT S.DOCUMENT_ID
        FROM EMR_SIGN_FLOW_USER F JOIN EMR_SIGN S ON S.ID = F.SIGN_ID
       WHERE F.MODIFY_TIME >= :p_from;
```

### 8.2. Script verify độ lệch (chạy tay khi cần, và bắt buộc ở bước 5 rollout)

```sql
-- Dòng có trong bảng chiếu nhưng không còn đúng sự thật, và ngược lại:
WITH TRUTH AS ( /* đúng câu SELECT 5 nhánh trong REFRESH_DOCS, bỏ lọc p_doc_ids,
                   GROUP BY DOCUMENT_ID, LOGINNAME */ )
SELECT 'THUA' AS LOAI, P.DOCUMENT_ID, P.LOGINNAME
  FROM EMR_DOCUMENT_PENDING_SIGNER P
 WHERE NOT EXISTS (SELECT 1 FROM TRUTH T
                    WHERE T.DOCUMENT_ID = P.DOCUMENT_ID AND T.LOGINNAME = P.LOGINNAME)
UNION ALL
SELECT 'THIEU', T.DOCUMENT_ID, T.LOGINNAME
  FROM TRUTH T
 WHERE NOT EXISTS (SELECT 1 FROM EMR_DOCUMENT_PENDING_SIGNER P
                    WHERE P.DOCUMENT_ID = T.DOCUMENT_ID AND P.LOGINNAME = T.LOGINNAME);
```

### 8.3. Script ước lượng kích thước bảng chiếu (chạy trước khi quyết deploy từng viện)

```sql
SELECT COUNT(*) AS SO_DONG_DU_KIEN, COUNT(DISTINCT LOGINNAME) AS SO_USER
  FROM ( /* câu TRUTH ở 8.2 */ );
```

### 8.4. Quy ước cho DML hàng loạt chủ đích (DBA)

Sửa tay/migration đụng hàng trăm nghìn dòng: `ALTER TRIGGER ... DISABLE` → chạy lô → `ENABLE` → `REBUILD_RECENT`/`REBUILD_FULL`. Ghi vào checklist vận hành.

---

## 9. Rollout & rollback

| Bước | Việc | Tiêu chí qua bước |
|---|---|---|
| 1 | DBA kiểm tra index tiền đề (§4.2), đo ước lượng (§8.3) | Có index `EMR_SIGN_FLOW_USER(SIGN_ID)` hoặc đã bổ sung |
| 2 | Deploy bảng + package (§4.1, §4.3) | Compile sạch |
| 3 | Enable 3 trigger (§4.4); smoke test: ký/từ chối/hủy ký 1 văn bản test, xem dòng chiếu đổi đúng | Dòng chiếu khớp thao tác |
| 4 | Chạy backfill `REBUILD_FULL` (§7) ngoài giờ | Xong không lỗi |
| 5 | Chạy verify §8.2 | Lệch = 0 (hoặc giải thích được từng dòng) |
| 6 | Deploy app có config + nhánh đọc mới; bật **mode 2** (dual-read) | Log không có `PENDING_SIGNER_DIFF` bất thường trong ≥ 3–5 ngày làm việc |
| 7 | Chuyển **mode 1**; đăng ký job đêm §8.1 | Thời gian API giảm về kỳ vọng (pre-fetch < 100ms); không phản hồi nghiệp vụ lệch |
| 8 | Sau 2–4 tuần ổn định: đánh giá phase 2 (D10) | — |

**Rollback tức thì ở bất kỳ bước nào sau 6**: đặt config về 0 (+ Reload) — đường cũ còn nguyên (`FetchPendingDocumentIdsLegacy`). Trigger/bảng để lại vô hại (chỉ tốn chi phí duy trì nhỏ khi ghi); muốn gỡ hẳn: drop 3 trigger → drop package → drop bảng.

---

## 10. Rủi ro & đối sách

| Mã | Rủi ro | Đối sách |
|---|---|---|
| R1 | Sót đường ghi → bảng chiếu lệch | Trigger phủ mọi DML (kể cả raw SQL, sync, sửa tay); mode 2 phát hiện; job đêm tự lành; script verify §8.2 |
| R2 | Trigger làm chậm ghi | Recompute theo văn bản = vài index probe; đo lại bằng trace trước/sau ở bước 3. Thao tác ký là hành động người dùng, thêm vài ms không cảm nhận được |
| R3 | Khóa `FOR UPDATE` dòng văn bản gây chờ | Các luồng ký hiện tại vốn đã UPDATE dòng đó; khóa `ORDER BY ID` chống deadlock; phạm vi khóa chỉ trong transaction statement gốc |
| R4 | DML lô lớn qua trigger chậm | Set-based theo statement; quy trình disable-trigger cho migration chủ đích (§8.4) |
| R5 | Semantics 5 nhánh trôi (nghiệp vụ sửa `BuildPendingIdSubQuery` mà quên package) | Ghi chú chéo trong cả 2 file trỏ về tài liệu này; verify §8.2 sẽ phơi lệch; về dài hạn xóa hẳn legacy sau phase 2 |
| R6 | Viện chưa deploy DB nhưng app bật mode 1 | Mặc định config = 0; checklist deploy ràng buộc thứ tự DB trước app; mode 1 mà thiếu bảng → SQL lỗi → `FetchPendingDocumentIds` đã có try/catch trả rỗng + log error (hành vi hiện tại giữ nguyên) |
| R7 | Bảng chiếu phình vì dữ liệu pending rác (45k/user) | Không ảnh hưởng độ đúng; đọc theo (user, ngày) vẫn index scan hẹp. Vệ sinh EMR_SIGN là việc phase 2 độc lập, làm sẽ teo bảng chiếu tương ứng |

---

## 11. Phạm vi & phase 2 (D10 — ngoài phạm vi lần này)

1. **API đếm/badge** (`EmrDocumentGetCountBehaviorFilter`, `CountByHisCode`): thay `INSTR(UN_SIGNERS)` bằng join bảng chiếu — cùng bất biến, lãi thêm một API chậm nữa.
2. **Notification** (`SendEmailToSignProcessor`, `FireBaseNotificationProcessor`): đọc người-cần-ký từ bảng chiếu thay vì tự suy diễn.
3. **Bỏ IN-literal**: khi đã tin bảng chiếu, nhúng thẳng `AND D.ID IN (SELECT DOCUMENT_ID FROM EMR_DOCUMENT_PENDING_SIGNER WHERE LOGINNAME = :u ...)` vào main query — subquery 1 bảng + predicate đẳng thức không còn rủi ro plan directive như subquery 5 nhánh cũ, hết chi phí parse câu SQL 45k literal của user nặng, bớt 1 round-trip.
4. **Vệ sinh EMR_SIGN pending rác**: job đóng/lưu trữ các dòng chờ ký của văn bản không còn khả năng ký (cần chốt nghiệp vụ riêng).
5. **Xóa legacy**: sau ≥ 1 quý ổn định mode 1 toàn bộ các viện, xóa `FetchPendingDocumentIdsLegacy` + `BuildPendingIdSubQuery` + 2 hint index.

---

## Phụ lục A — Danh mục đường ghi ảnh hưởng trạng thái chờ ký

Kết quả quét toàn repo (2026-08-21). Mục đích: chứng minh D2 (trigger phủ 100%, app-hook không phủ nổi) và làm bản đồ khi cần chèn hook app-level (phương án dự phòng §2.1).

### A.1. Nhóm A — 15 luồng ĐÃ recompute TDL (qua hàm chung `EmrDocumentUtil.UpdateTDL`)

Khối `SetTDL + UPDATE` trước đây lặp y hệt ở 14 luồng đầu. 2026-08-21 đã gom về hàm chung `EmrDocumentUtil.UpdateTDL(document, signs)` và đã migrate đủ 15/15 luồng — không còn khối inline nào. Lưu ý: 2 luồng Truncate vẫn giữ câu raw `UPDATE EMR_DOCUMENT SET REJECTER...` thứ hai trong `Rollback` (khôi phục giá trị cũ, không có SetTDL đi kèm — ngoài phạm vi UpdateTDL).

| Luồng (file trong `EMR.BusinessManager\DocumentBO\`) | Bảng/cột đổi | UpdateTDL tại |
|---|---|---|
| `EmrSign\SignPdf\EmrSignUsbPdfBehaviorSDO.cs` | SIGN: LOGINNAME, SIGN_TIME, IS_SIGNING; DOC: TDL | L324 |
| `EmrSign\SignPdf\EmrSignHsmPdfBehaviorSDO.cs` | như trên | L1251 |
| `EmrSign\SignPdf\EmrSignSimCaPdfBehaviorSDO.cs` | như trên | L894 |
| `EmrSign\PatientSign\EmrSignByPatientBehaviorSDO.cs` | SIGN: **+dòng mới**, SIGN_TIME, IS_SIGNING; DOC: TDL | L267 |
| `EmrSign\PatientSign\EmrSignByPatientPdfBehaviorSDO.cs` | như trên | L1275 |
| `EmrSign\Reject\EmrSignRejectBehaviorSDO.cs` | SIGN: REJECT_TIME; DOC: **REJECTER** + TDL | L168 |
| `EmrSign\Update\EmrSignUpdateBehaviorSDO.cs` (`UpdateSdo`) | SIGN: +/− dòng, UpdateList/CreateList; DOC: TDL | L207 |
| `EmrSign\Truncate\EmrSignTruncateBehaviorId.cs` | SIGN: **xóa cứng** (⚠️ SetTDL chạy TRƯỚC khi xóa) | L114 |
| `EmrSign\Truncate\EmrSignTruncateBehaviorEv.cs` | như trên | L123 |
| `EmrSign\Finish\EmrSignFinishBehaviorId.cs` | SIGN: IS_SIGNING=null, SIGN_TIME; DOC: TDL | L127 |
| `EmrDocument\Update\EmrDocumentUpdatePatientSignBehavior.cs` | SIGN: SIGN_TIME, IS_SIGNING; DOC: TDL | L633 |
| `EmrDocument\Create\EmrDocumentCreateBehaviorTDO.cs` | DOC: +dòng, IS_SIGN_PARALLEL; SIGN: +dòng; **FLOW_USER: +dòng (IS_ACTIVE=1)** | L547 |
| `EmrDocument\CreateAndSign\EmrDocumentCreateAndSignUsbBehaviorTDO.cs` | đủ 3 bảng (⚠️ tạo FLOW_USER **IS_ACTIVE=0, SAU** UpdateDocument) | L684 |
| `EmrDocument\CreateAndSign\EmrDocumentCreateAndSignHsmBehaviorTDO.cs` | đủ 3 bảng (⚠️ FLOW_USER chèn qua **EF navigation cascade**, IS_ACTIVE=NULL) | L1514 |
| `EmrSign\SignCancel\EmrSignCancelBehaviorSDO.cs` | SIGN: CANCEL_TIME, SIGN_TIME=NULL; DOC: CANCELER + TDL | `UpdateTDL` cuối `UpdateDocument` (fix 2026-08-21 — trước đó thuộc nhóm B, xem A.5.1) |

### A.2. Nhóm B — đường ghi KHÔNG recompute (app-hook sẽ phải chèn từng chỗ; trigger phủ tự động)

| Đường ghi | Đổi gì | Ghi chú |
|---|---|---|
| 🔴 `EmrDocument\Update\EmrDocumentUpdateBehaviorTDO.cs` (L126) — API `EmrDocument/UpdateByTdo` | **IS_SIGN_PARALLEL** + toàn hàng | đổi ngữ nghĩa "ai đang chờ" mà không recompute |
| 🔴 `EmrSign\Create\EmrSignCreateBehavior(List)Ev.cs` — API `EmrSign/Create(List)` | SIGN: +dòng | |
| 🔴 `EmrSign\Update\EmrSignUpdateBehavior(List)Ev.cs` — API `EmrSign/Update(List)` | SIGN: toàn hàng (LOGINNAME/SIGN_TIME/IS_SIGNING/DOCUMENT_ID) | khác bản `UpdateSdo` (A.1) |
| 🔴 `EmrSign\Truncate\EmrSignTruncateBehaviorList(Ev|Id).cs` — API `EmrSign/Delete(List)` | SIGN: xóa cứng nhiều dòng | |
| 🔴 `EmrDocument\Delete\...(Ev|ListEv|ByCode)`, `EmrDocument\Cancel\EmrDocumentCancelBehaviorSdo.cs` | DOC: IS_DELETE=1 (Update trước, Delete sau) | DeleteByCode được **MOS gọi** qua API |
| 🔴 `EmrDocument\Util\PairRuleResolver.cs` (L190, 208) — API `EmrDocumentPairRule` backfill | DOC: **UpdateList hàng loạt toàn hàng** | nguy cơ clobber NEXT_SIGNER bằng giá trị in-memory cũ |
| ⚠️ `EmrDocument|EmrSign\ChangeLock\*`, `Update\Issued|Disissued`, `UpdateInfo` | toàn hàng qua BridgeDAO | kéo theo **IS_DELETE reset về 0** (IsDeleteDecorator) — un-delete ngầm |
| ⚠️ `EmrDocument\Create\EmrDocumentCreateBehavior(List)Ev.cs` (L89-95) | DOC: +dòng, IS_MULTI_SIGN | điểm hội tụ mọi đường tạo văn bản |
| ⚪ `EmrSignFlowUserBO\*` (Update/Delete/Truncate/Lock/Unlock) | FLOW_USER | manager có nhưng controller đã comment — dead từ API, vẫn gọi được in-process |

### A.3. Tầng nền (điểm ghi vật lý)

- `EMR.DAO\Base\BridgeDAO.cs` — điểm `SaveChanges()` duy nhất của mọi EF CRUD 3 bảng: `Create` L245/L287, `Update` L331/L379 (**toàn hàng**), `Delete` L34-154 (soft, IS_DELETE=1), `Truncate` L156-232 (xóa cứng). Decorator: `IsDeleteDecorator` force IS_DELETE=0 ở Create/Update; `DenyUpdateDecorator` chỉ chặn CREATOR/APP_CREATOR/CREATE_TIME.
- `EMR.DAO\Sql\SqlDAO.cs` + `SqlExecute.cs` — `Execute(...)` mở `AppContext` mới mỗi lần: cửa ghi raw SQL tự do (13 câu UPDATE TDL đi đường này).
- **Không có** DAO/Manager sinh sẵn cho 3 bảng trong `GENCODE\EMR\` (chỉ generator + EmrDocumentContent/Scaned) — code sinh đã check-in vào `EMR.DAO`/`EMR.BusinessManager\Manager`.

### A.4. Ngoài module EMR

- **Không project nào có connection tới schema EMR** (chỉ `EMR.API\Web.config` có `user id=EMR_RS`). Mọi tác động từ ngoài đi qua HTTP API: MOS/MOS123 gọi `api/EmrDocument/DeleteByCode` (`MOS*\MOS.MANAGER\EmrIntegrate\EmrDocumentManager.cs:73`); `api/EmrSign/SignXmlBhyt` không đổi cột mục tiêu. LIS có bảng `LIS_EMR_DOCUMENT_STT` riêng của LIS — trùng tên, không liên quan.
- `Sync\EmrCloud\DocumentCreate|DocumentDelete` ghi lên **DB của instance EMR Cloud** qua API — instance đó khi deploy thiết kế này cũng có trigger riêng của nó; DB local chỉ ghi `DOCUMENT_CLOUD_ID` (ngoài phạm vi).
- `SyncIntegrateProcessor`: **chỉ đọc** (xác nhận).

### A.5. Phát hiện kèm theo (có sẵn từ trước, NGOÀI phạm vi thiết kế này — cần xử lý riêng)

1. **`EmrSign/Cancel` không SetTDL**: bỏ ký xong `NEXT_SIGNER`/`UN_SIGNERS` không được tính lại → danh sách chờ ký hiện tại đã lệch ở ca này (bảng chiếu sẽ lệch *giống hệt* — đúng bất biến §3, không phải regression của thiết kế). **ĐÃ SỬA 2026-08-21**: thêm hàm chung `EmrDocumentUtil.UpdateTDL(document, signs)` (= SetTDL + raw UPDATE TDL, ném exception khi thất bại) và gọi `UpdateTDL(document, null)` cuối `UpdateDocument` của `EmrSignCancelBehaviorSDO`, **sau** UpdateBehavior CANCELER — nhờ Rollback của behavior khôi phục nguyên hàng từ bản before, lỗi ở `UpdateVersion` phía sau sẽ tự hoàn nguyên cả TDL. Căn cứ nghiệp vụ: `EmrSignController.md` §6.3 bước 4 ghi "Update EMR_DOCUMENT — Tính lại luồng ký" (code thiếu so với đặc tả, không phải chủ đích); validate Cancel bắt hủy theo thứ tự ngược nên sau hủy, người vừa hủy là dòng chưa ký có NUM_ORDER nhỏ nhất → SetTDL trả đúng họ về NEXT_SIGNER. Chưa có test tự động — cần smoke test riêng khi deploy fix: ký → hủy ký → văn bản hiện lại trong GetView `NEXT_SIGNER__EXACT` của người vừa hủy, và `SELECT NEXT_SIGNER, UN_SIGNERS, SIGNERS FROM EMR_DOCUMENT WHERE ID = :docId` khớp trạng thái EMR_SIGN.
2. **3 đường tạo `EMR_SIGN_FLOW_USER` cho 3 giá trị `IS_ACTIVE` khác nhau**: CreateByTdo = 1, CreateAndSignUsb = 0, CreateAndSignHsm = NULL (EF cascade không qua decorator). Nhánh B4/B5 đòi `IS_ACTIVE = 1` → flow user tạo từ 2 đường sau không bao giờ vào danh sách chờ ký cho tới khi có gì đó set lại. **→ Đã phân tích 2026-08-21, kết luận BUG — không tồn tại luồng "kích hoạt sau" (API ghi chết toàn phần, 0 raw SQL UPDATE): phương án sửa + data-fix tại [EmrSignFlowUser_IsActive_Analysis.md](EmrSignFlowUser_IsActive_Analysis.md).**
3. `EmrDocumentCreateAndSignHsmBehaviorTDO.UpdateDocumentNextFlowIdWhenCreate` (L555-565) gán `NEXT_FLOW_ID` in-memory rồi bị `SetTDL` ghi đè ngay — vô tác dụng (dead logic).
4. `BridgeDAO.Update` toàn hàng + không transaction bao trùm → race 2 luồng cùng update 1 văn bản có thể clobber TDL lẫn nhau (rủi ro có sẵn của kiến trúc, bảng chiếu không làm tệ hơn; job đối soát §8.1 sẽ kéo bảng chiếu về khớp trạng thái bảng gốc).

---

## Phụ lục B — Số đo hiện trạng (tham chiếu khi nghiệm thu)

| Chỉ số | Giá trị | Nguồn |
|---|---|---|
| Subquery 5 nhánh chạy riêng, user nặng | ~2,4s | comment code, đo DBMS_XPLAN 2026-07-31 |
| Main query với ID literal | ~0,55s | như trên |
| Khi nhúng subquery vào main query (plan bị directive bẻ) | ~7,7s | như trên |
| EMR_SIGN pending của user nặng nhất | ~45k dòng | đo 2026-08-01 |
| Kỳ vọng sau thiết kế này (pre-fetch) | < 100ms (index range scan hẹp) | mục tiêu nghiệm thu bước 7 |
