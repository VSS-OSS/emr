# Tài Liệu Nghiệp Vụ - EmrDocumentGroupController

## Quản lý nhóm tài liệu (Document Group) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_DOCUMENT_GROUP** quản lý **nhóm tài liệu** theo cấu trúc **phân cấp (cây - tree)**. Mỗi nhóm có thể chứa nhiều nhóm con (thư mục lồng nhau), và các tài liệu (EMR_DOCUMENT) được gán vào nhóm tương ứng.

> **Ví dụ dễ hiểu**: Giống hệ thống thư mục trên máy tính:
> ```
> Hồ sơ bệnh án/              ← Nhóm gốc (PARENT_ID = null)
> ├── Xét nghiệm/             ← Nhóm con
> │   ├── Máu/                ← Nhóm lá (IS_LEAF = 1)
> │   └── Nước tiểu/          ← Nhóm lá
> ├── Chẩn đoán hình ảnh/     ← Nhóm con
> │   ├── X-quang/            ← Nhóm lá
> │   └── CT Scanner/         ← Nhóm lá
> └── Đơn thuốc/              ← Nhóm lá
> ```

### Controller này có bao nhiêu API?

Tổng cộng **6 API**, cấu trúc CRUD chuẩn:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách nhóm tài liệu (filter theo parent, leaf, keyword...) |
| **Tạo mới** | Create | Tạo 1 nhóm tài liệu mới |
| **Cập nhật** | Update | Sửa thông tin nhóm |
| **Khóa/Mở** | Lock | Khóa nhóm → không ai sửa/xóa được |
| | Unlock | Mở khóa nhóm |
| **Xóa** | Delete | Xóa nhóm (kiểm tra không có tài liệu con trước khi xóa) |

### Điểm đặc biệt so với các module khác

1. **Cấu trúc phân cấp (cây)**: Hỗ trợ PARENT_ID, PARENT_PATH, IS_LEAF để tạo cây thư mục
2. **Kiểm tra constraint trước khi xóa**: Không cho xóa nếu nhóm đang chứa tài liệu (EMR_DOCUMENT)
3. **Mã nhóm duy nhất**: DOCUMENT_GROUP_CODE phải unique trên toàn hệ thống
4. **Filter theo cấu trúc cây**: Hỗ trợ filter theo PARENT_ID, IS_LEAF
5. **Delete gọi Truncate**: API Delete bên trong thực chất gọi Truncate (xóa cứng)

---

## 2. Sơ đồ Entity Relationship

```
┌──────────────────────────────────────────────────────────────────┐
│                    EMR_DOCUMENT_GROUP (Tự tham chiếu)             │
│                                                                   │
│  ┌──────────────────┐                                            │
│  │ Nhóm CHA         │                                            │
│  │ (PARENT_ID=null)  │ ◄───── PARENT_ID                         │
│  │ "Hồ sơ bệnh án"  │                                            │
│  └────────┬─────────┘                                            │
│           │ 1:N                                                  │
│    ┌──────┴──────┐                                               │
│    │             │                                               │
│    ▼             ▼                                               │
│  ┌────────┐  ┌────────────────┐                                  │
│  │Nhóm con│  │ Nhóm con       │                                  │
│  │"Xét    │  │"Chẩn đoán     │                                  │
│  │ nghiệm"│  │ hình ảnh"     │                                  │
│  └───┬────┘  └───┬────────────┘                                  │
│      │ 1:N       │ 1:N                                           │
│   ┌──┴──┐     ┌──┴──┐                                           │
│   ▼     ▼     ▼     ▼                                           │
│ ┌────┐┌────┐┌─────┐┌────┐                                       │
│ │Máu ││Nước││X-ray││CT  │ ← IS_LEAF = 1 (nhóm lá)              │
│ │    ││tiểu││     ││    │                                       │
│ └──┬─┘└────┘└──┬──┘└────┘                                       │
└────┼────────────┼────────────────────────────────────────────────┘
     │            │
     ▼            ▼
┌────────────────────────────────────────┐
│         EMR_DOCUMENT (Tài liệu)        │
│  FK: DOCUMENT_GROUP_ID                  │
│                                         │
│  Nhiều tài liệu thuộc 1 nhóm           │
└─────────────────────────────────────────┘

Quan hệ:
  EMR_DOCUMENT_GROUP ──(tự tham chiếu 1:N)──> EMR_DOCUMENT_GROUP (nhóm con)
  EMR_DOCUMENT_GROUP ──(1:N)──> EMR_DOCUMENT (tài liệu trong nhóm)
```

---

## 3. Data Model

### 3.1. EMR_DOCUMENT_GROUP - Bảng nhóm tài liệu

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng | Tự động |
| `DOCUMENT_GROUP_CODE` | `string` | Mã nhóm (**phải duy nhất**) | **Có** |
| `DOCUMENT_GROUP_NAME` | `string` | Tên nhóm hiển thị | **Có** |
| `NUM_ORDER` | `long?` | Thứ tự sắp xếp | Không |
| `PARENT_ID` | `long?` | ID nhóm cha (null = nhóm gốc) | Không |
| `PARENT_PATH` | `string` | Đường dẫn phân cấp (vd: "1\|5\|10") | Không |
| `IS_LEAF` | `short?` | Nhóm lá? `1` = có (không có con) | Không |
| `VIR_PATH` | `string` | Đường dẫn ảo | Không |
| `MEDIA_DOC_TYPE_ID` | `long?` | FK → EMR_MEDIA_DOC_TYPE (loại tài liệu) | Không |
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = đã khóa | Mặc định 1 |
| `IS_DELETE` | `short?` | `1` = đã xóa mềm | Mặc định null |
| `GROUP_CODE` | `string` | Mã nhóm tổ chức | Không |
| `CREATE_TIME` | `long?` | Thời gian tạo | Hệ thống tự gán |
| `MODIFY_TIME` | `long?` | Thời gian sửa cuối | Hệ thống tự gán |
| `CREATOR` | `string` | Người tạo | Hệ thống tự gán |
| `MODIFIER` | `string` | Người sửa cuối | Hệ thống tự gán |
| `APP_CREATOR` | `string` | Ứng dụng tạo | Hệ thống tự gán |
| `APP_MODIFIER` | `string` | Ứng dụng sửa cuối | Hệ thống tự gán |

> **Giải thích cấu trúc cây**:
> - `PARENT_ID = null` → nhóm gốc (root)
> - `PARENT_ID = 5` → nhóm con của nhóm có ID = 5
> - `IS_LEAF = 1` → nhóm lá (không có nhóm con, chỉ chứa tài liệu)
> - `PARENT_PATH = "1|5|10"` → đường dẫn từ gốc: gốc(1) → con(5) → cháu(10)
>
> **Lưu ý**: Các field PARENT_PATH, IS_LEAF, VIR_PATH **phải do caller tự set** khi gọi API. Hệ thống **không tự tính toán** các giá trị này.

### 3.2. EmrDocumentGroupFilter - Filter dùng cho Get

| Field | Type | Mô tả |
|---|---|---|
| `DOCUMENT_GROUP_CODE__EXACT` | `string` | Lọc chính xác theo mã nhóm |
| `PARENT_ID` | `long?` | Lọc theo nhóm cha (lấy các con trực tiếp) |
| `PARENT_IDs` | `List<long>` | Lọc theo nhiều nhóm cha |
| `IS_LEAF` | `bool?` | Lọc nhóm lá (`true`) hoặc nhóm nhánh (`false`) |
| `KEY_WORD` | `string` | Tìm kiếm toàn văn (7 fields) |

---

## 4. Sơ đồ State Machine

```
                         ┌──────────────────┐
                         │   TẠO MỚI        │
                         │   (API Create)    │
                         └────────┬─────────┘
                                  │
                                  ▼
                    ┌───────────────────────────┐
              ┌────>│   MỞ KHÓA (IS_ACTIVE=1)  │<────┐
              │     │                           │     │
              │     │  ✓ Được phép Update       │     │
              │     │  ✓ Được phép Delete       │     │
              │     │    (nếu không có tài liệu │     │
              │     │     con tham chiếu)        │     │
              │     │  ✓ Được phép Lock         │     │
              │     └─────┬──────────┬──────────┘     │
              │           │          │                │
              │   API Lock│          │API Delete      │ API Unlock
              │           │          │(Truncate)      │
              │           ▼          ▼                │
              │  ┌──────────────┐  ┌────────────────┐ │
              │  │  ĐÃ KHÓA    │  │  ĐÃ XÓA       │ │
              │  │ (IS_ACTIVE=0)│  │  (xóa cứng    │ │
              │  │              │  │   khỏi DB)     │ │
              │  │ ✗ Ko Update  │  │                │ │
              │  │ ✗ Ko Delete  │  │  Điều kiện:    │ │
              │  │              │  │  Không có      │ │
              │  │ Phải Unlock  │  │  EMR_DOCUMENT  │ │
              │  │ trước        │  │  nào tham chiếu│ │
              └──┤              │  └────────────────┘ │
                 └──────┬───────┘                     │
                        └─────────────────────────────┘
```

---

## 5. Sơ đồ kiến trúc tổng quan

```
┌──────────────────────────────────────────────────────────────────────┐
│  API LAYER                                                            │
│  ┌──────────────────────────────┐  ┌──────────────────────────────┐  │
│  │ EmrDocumentGroupController   │  │ ...ControllerGet             │  │
│  │ Create, Update, Delete,      │  │ Get                          │  │
│  │ Lock, Unlock                 │  │                              │  │
│  └──────────────┬───────────────┘  └──────────────┬───────────────┘  │
└─────────────────┼──────────────────────────────────┼─────────────────┘
                  ▼                                  ▼
┌──────────────────────────────────────────────────────────────────────┐
│  MANAGER → DocumentBusinessObject → Factory → Behavior               │
│                                                                       │
│  ┌───────────┐┌───────────┐┌───────────┐┌──────────┐┌─────────────┐ │
│  │ Create    ││ Update    ││ Truncate  ││ Lock/    ││ GetBehavior │ │
│  │ Factory   ││ Factory   ││ Factory   ││ Unlock   ││   Factory   │ │
│  │ Ev/ListEv ││ Ev/ListEv ││ Ev/Id/   ││ Ev/Id   ││ FQ/Id/Code/ │ │
│  │           ││           ││ ListEv/  ││          ││ ListId      │ │
│  │           ││           ││ ListId   ││          ││             │ │
│  └─────┬─────┘└─────┬─────┘└─────┬─────┘└────┬─────┘└──────┬──────┘ │
└────────┼────────────┼────────────┼───────────┼──────────────┼────────┘
         ▼            ▼            ▼           ▼              │
┌────────────────────────────────────────────────────┐       │
│  VALIDATION LAYER                                   │       │
│                                                     │       │
│  ┌────────────────┐ ┌─────────────────────────┐    │       │
│  │VerifyValidData │ │ VerifyId                │    │       │
│  │✓ CODE required │ │                         │    │       │
│  │✓ NAME required │ ├─────────────────────────┤    │       │
│  ├────────────────┤ │ VerifyIsLock/IsUnlock   │    │       │
│  │VerifyExistsCode│ ├─────────────────────────┤    │       │
│  │✓ CODE unique   │ │ VerifyConstraint        │    │       │
│  │                │ │ ✓ Không có EMR_DOCUMENT │    │       │
│  │                │ │   con tham chiếu        │    │       │
│  └────────────────┘ └─────────────────────────┘    │       │
└────────────────────────┬───────────────────────────┘       │
                         ▼                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│  DAO LAYER                                                            │
│  EmrDocumentGroupDAO → Workers                                        │
│  + GetByCode, GetDicByCode, ExistsCode                                │
└──────────────────────────┬───────────────────────────────────────────┘
                           ▼
                  ┌──────────────┐
                  │   Database   │
                  └──────────────┘
```

---

## 6. Luồng xử lý chi tiết từng API

### 6.1. GET - Lấy danh sách nhóm tài liệu

**Cách gọi**: `GET api/EmrDocumentGroup/Get?PARENT_ID=5&IS_LEAF=true`

**Các tham số filter**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `DOCUMENT_GROUP_CODE__EXACT` | Tìm chính xác theo mã | `?DOCUMENT_GROUP_CODE__EXACT=XET_NGHIEM` |
| `PARENT_ID` | Lấy nhóm con trực tiếp của 1 nhóm | `?PARENT_ID=5` |
| `PARENT_IDs` | Lấy nhóm con của nhiều nhóm | `?PARENT_IDs=5,10` |
| `IS_LEAF` | Lọc nhóm lá / nhóm nhánh | `?IS_LEAF=true` |
| `KEY_WORD` | Tìm kiếm toàn văn | `?KEY_WORD=xet_nghiem` |
| `IS_ACTIVE` | Lọc trạng thái khóa | `?IS_ACTIVE=1` |
| `ORDER_FIELD` | Sắp xếp | `?ORDER_FIELD=NUM_ORDER` |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=50` |

> **Mẹo**: Để lấy toàn bộ nhóm gốc (root), dùng `?PARENT_ID=` (null) hoặc không truyền PARENT_ID.
> Để lấy tất cả nhóm lá, dùng `?IS_LEAF=true`.

---

### 6.2. CREATE - Tạo nhóm tài liệu mới

**Mục đích**: Thêm 1 nhóm mới vào cây thư mục.

**Cách gọi**: `POST api/EmrDocumentGroup/Create`

**Lưu ý**: Caller phải tự set PARENT_ID, PARENT_PATH, IS_LEAF. Hệ thống **không tự tính**.

```
Client          Controller       ManagerCtn    Manager       DocBizObj     CreateFactory   BehaviorEv       Validation       DAO            Database
  │                 │                │             │              │              │              │                │              │                │
  │ POST /Create    │                │             │              │              │              │                │              │                │
  │ {DocGroup}      │                │             │              │              │              │                │              │                │
  │────────────────>│───────────────>│────────────>│─────────────>│─────────────>│              │                │              │                │
  │                 │                │             │              │  BehaviorEv  │              │                │              │                │
  │                 │                │             │              │<─────────────│              │                │              │                │
  │                 │                │             │              │──────────────────────────>│                │              │                │
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │ VALIDATE:      │              │                │
  │                 │                │             │              │              │              │───────────────>│              │                │
  │                 │                │             │              │              │              │  ✓ DOCUMENT_GROUP_CODE        │                │
  │                 │                │             │              │              │              │    not empty                  │                │
  │                 │                │             │              │              │              │  ✓ DOCUMENT_GROUP_NAME        │                │
  │                 │                │             │              │              │              │    not empty                  │                │
  │                 │                │             │              │              │              │  ✓ CODE chưa tồn tại         │                │
  │                 │                │             │              │              │              │    trong hệ thống             │                │
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │ CREATE:         │              │                │
  │                 │                │             │              │              │              │────────────────────────────>│                │
  │                 │                │             │              │              │              │                │              │ INSERT INTO    │
  │                 │                │             │              │              │              │                │              │───────────────>│
  │                 │                │             │              │              │              │                │              │  success       │
  │                 │                │             │              │              │              │                │              │<───────────────│
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │  Nếu thất bại → Truncate     │                │
  │                 │                │             │              │              │              │  bản ghi vừa tạo              │                │
  │                 │                │             │              │              │              │                │              │                │
  │  ApiResult      │                │             │              │              │              │                │              │                │
  │  {DocGroup}     │                │             │              │              │              │                │              │                │
  │<────────────────│                │             │              │              │              │                │              │                │
```

---

### 6.3. UPDATE - Cập nhật nhóm tài liệu

**Điều kiện**: Bản ghi phải mở khóa, nếu đổi CODE thì CODE mới phải unique.

```
  VALIDATE:
    ✓ Bản ghi tồn tại (CheckVerifyId)
    ✓ DOCUMENT_GROUP_CODE not empty
    ✓ DOCUMENT_GROUP_NAME not empty
    ✓ IS_ACTIVE == 1 (mở khóa) ← CheckVerifyIsUnlock
    ✓ CODE unique nếu đổi (CheckVerifyExistsCode, trừ ID hiện tại)
       ▼
    ✅ UPDATE → Nếu thất bại → rollback (khôi phục giá trị cũ)
```

---

### 6.4. LOCK / UNLOCK

Giống các module khác:
- **Lock**: Kiểm tra tồn tại + đang mở → IS_ACTIVE = 0
- **Unlock**: Kiểm tra tồn tại + đang khóa → IS_ACTIVE = 1

---

### 6.5. DELETE - Xóa nhóm tài liệu (có kiểm tra constraint)

**Mục đích**: Xóa 1 nhóm tài liệu. Bên trong Manager gọi **Truncate** (xóa cứng).

**Cách gọi**: `POST api/EmrDocumentGroup/Delete` với body `{ "ApiData": 123 }`

**Điểm đặc biệt**: Trước khi xóa, hệ thống kiểm tra **không có EMR_DOCUMENT nào** đang tham chiếu đến nhóm này. Nếu có → từ chối xóa.

> **Nói đơn giản**: Không cho xóa thư mục đang chứa tài liệu. Phải di chuyển/xóa hết tài liệu bên trong trước.

```
Client          Controller                ManagerCtn    Manager       DocBizObj     Validation                        DAO            Database
  │                 │                          │             │              │              │                            │                │
  │ POST /Delete    │                          │             │              │              │                            │                │
  │ {ApiData: 123}  │                          │             │              │              │                            │                │
  │────────────────>│                          │             │              │              │                            │                │
  │                 │ Tạo entity wrapper:       │             │              │              │                            │                │
  │                 │ { ID = 123 }             │             │              │              │                            │                │
  │                 │─────────────────────────>│────────────>│              │              │                            │                │
  │                 │                          │             │ Truncate()   │              │                            │                │
  │                 │                          │             │─────────────>│              │                            │                │
  │                 │                          │             │              │              │                            │                │
  │                 │                          │             │              │ VALIDATE:    │                            │                │
  │                 │                          │             │              │──────────────>│                            │                │
  │                 │                          │             │              │  ✓ Bản ghi tồn tại                       │                │
  │                 │                          │             │              │  ✓ IS_ACTIVE == 1 (mở khóa)              │                │
  │                 │                          │             │              │                                           │                │
  │                 │                          │             │              │  CONSTRAINT CHECK:                        │                │
  │                 │                          │             │              │  ✓ SELECT * FROM EMR_DOCUMENT             │                │
  │                 │                          │             │              │    WHERE DOCUMENT_GROUP_ID = 123          │                │
  │                 │                          │             │              │                                           │                │
  │                 │                          │             │              │  Nếu CÓ tài liệu → LỖI:                 │                │
  │                 │                          │             │              │    "EmrDocument__TonTaiDuLieu"            │                │
  │                 │                          │             │              │    (Không xóa được, còn tài liệu!)        │                │
  │                 │                          │             │              │                                           │                │
  │                 │                          │             │              │  Nếu KHÔNG có tài liệu → OK:             │                │
  │                 │                          │             │              │  Truncate(entity) - xóa cứng             │                │
  │                 │                          │             │              │──────────────────────────────────────────>│                │
  │                 │                          │             │              │              │                            │ DELETE FROM    │
  │                 │                          │             │              │              │                            │───────────────>│
  │                 │                          │             │              │              │                            │  success/fail  │
  │                 │                          │             │              │              │                            │<───────────────│
  │  ApiResult      │                          │             │              │              │                            │                │
  │  {Data: bool}   │                          │             │              │              │                            │                │
  │<────────────────│                          │             │              │              │                            │                │
```

---

## 7. Sơ đồ Validation

```
╔══════════════════════════════════════════════════════════════════════════╗
║  CREATE                                                                  ║
║    ✓ DOCUMENT_GROUP_CODE not empty  (CheckVerifyValidData)               ║
║    ✓ DOCUMENT_GROUP_NAME not empty  (CheckVerifyValidData)               ║
║    ✓ CODE chưa tồn tại             (CheckVerifyExistsCode)              ║
║        ▼                                                                 ║
║    ✅ OK → INSERT                                                         ║
╠══════════════════════════════════════════════════════════════════════════╣
║  UPDATE                                                                  ║
║    ✓ Bản ghi tồn tại               (CheckVerifyId)                      ║
║    ✓ CODE not empty, NAME not empty (CheckVerifyValidData)               ║
║    ✓ IS_ACTIVE == 1 (mở khóa)      (CheckVerifyIsUnlock)                ║
║    ✓ CODE unique nếu đổi           (CheckVerifyExistsCode, trừ ID)      ║
║        ▼                                                                 ║
║    ✅ OK → UPDATE                                                         ║
╠══════════════════════════════════════════════════════════════════════════╣
║  DELETE (Truncate)                                                       ║
║    ✓ Bản ghi tồn tại               (CheckVerifyId)                      ║
║    ✓ IS_ACTIVE == 1 (mở khóa)      (CheckVerifyIsUnlock)                ║
║    ✓ Không có EMR_DOCUMENT          (CheckVerifyConstraint)              ║
║      tham chiếu đến nhóm này         → Lỗi: EmrDocument__TonTaiDuLieu  ║
║        ▼                                                                 ║
║    ✅ OK → TRUNCATE (xóa cứng)                                           ║
╠══════════════════════════════════════════════════════════════════════════╣
║  LOCK                                                                    ║
║    ✓ Bản ghi tồn tại + IS_ACTIVE == 1                                   ║
║        ▼                                                                 ║
║    ✅ OK → IS_ACTIVE = 0                                                  ║
╠══════════════════════════════════════════════════════════════════════════╣
║  UNLOCK                                                                  ║
║    ✓ Bản ghi tồn tại + IS_ACTIVE != 1                                   ║
║        ▼                                                                 ║
║    ✅ OK → IS_ACTIVE = 1                                                  ║
╚══════════════════════════════════════════════════════════════════════════╝
```

---

## 8. Factory Pattern

```
╔══════════════════════════════════════════════════════════════════╗
║  CREATE FACTORY                                                  ║
║  Input ──> Kiểu dữ liệu?                                        ║
║              ├── EMR_DOCUMENT_GROUP      ──> CreateBehaviorEv     ║
║              └── List<EMR_DOCUMENT_GROUP> ──> CreateBehaviorListEv║
╠══════════════════════════════════════════════════════════════════╣
║  UPDATE FACTORY                                                  ║
║              ├── EMR_DOCUMENT_GROUP      ──> UpdateBehaviorEv     ║
║              └── List<EMR_DOCUMENT_GROUP> ──> UpdateBehaviorListEv║
╠══════════════════════════════════════════════════════════════════╣
║  TRUNCATE FACTORY (Delete gọi Truncate)                          ║
║              ├── EMR_DOCUMENT_GROUP      ──> TruncateBehaviorEv   ║
║              ├── long                    ──> TruncateBehaviorId   ║
║              ├── List<EMR_DOCUMENT_GROUP> ──> TruncateBhvrListEv  ║
║              └── List<long>              ──> TruncateBhvrListId   ║
╠══════════════════════════════════════════════════════════════════╣
║  LOCK / UNLOCK FACTORY                                           ║
║              ├── EMR_DOCUMENT_GROUP ──> Lock/UnlockBehaviorEv     ║
║              └── long               ──> Lock/UnlockBehaviorId     ║
╠══════════════════════════════════════════════════════════════════╣
║  GET BEHAVIOR FACTORY                                            ║
║              ├── EmrDocGroupFilterQuery ──> GetBehaviorFilterQuery║
║              ├── long                  ──> GetBehaviorId          ║
║              ├── string                ──> GetBehaviorCode        ║
║              └── List<long>            ──> GetBehaviorListId      ║
╚══════════════════════════════════════════════════════════════════╝
```

---

## 9. Bảng tổng hợp API

| # | API | HTTP Method | URI | Gửi lên (Input) | Nhận về (Output) |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrDocumentGroup/Get` | Query string (filter) | `List<EMR_DOCUMENT_GROUP>` |
| 2 | Create | **POST** | `api/EmrDocumentGroup/Create` | JSON: `EMR_DOCUMENT_GROUP` | `EMR_DOCUMENT_GROUP` |
| 3 | Update | **POST** | `api/EmrDocumentGroup/Update` | JSON: `EMR_DOCUMENT_GROUP` | `EMR_DOCUMENT_GROUP` |
| 4 | Lock | **POST** | `api/EmrDocumentGroup/Lock` | JSON: `EMR_DOCUMENT_GROUP` (ID) | `EMR_DOCUMENT_GROUP` |
| 5 | Unlock | **POST** | `api/EmrDocumentGroup/Unlock` | JSON: `EMR_DOCUMENT_GROUP` (ID) | `EMR_DOCUMENT_GROUP` |
| 6 | Delete | **POST** | `api/EmrDocumentGroup/Delete` | JSON: `long` (ID) | `true` / `false` |

---

## 10. Ví dụ Request / Response

### 10.1. GET - Lấy nhóm con trực tiếp của nhóm gốc

```
GET api/EmrDocumentGroup/Get?PARENT_ID=1&ORDER_FIELD=NUM_ORDER&ORDER_DIRECTION=ASC
```

Response:
```json
{
  "Success": true,
  "Count": 3,
  "Data": [
    {
      "ID": 5,
      "DOCUMENT_GROUP_CODE": "XET_NGHIEM",
      "DOCUMENT_GROUP_NAME": "Xét nghiệm",
      "NUM_ORDER": 1,
      "PARENT_ID": 1,
      "PARENT_PATH": "1",
      "IS_LEAF": null,
      "IS_ACTIVE": 1
    },
    {
      "ID": 10,
      "DOCUMENT_GROUP_CODE": "CHAN_DOAN_HA",
      "DOCUMENT_GROUP_NAME": "Chẩn đoán hình ảnh",
      "NUM_ORDER": 2,
      "PARENT_ID": 1,
      "PARENT_PATH": "1",
      "IS_LEAF": null,
      "IS_ACTIVE": 1
    },
    {
      "ID": 15,
      "DOCUMENT_GROUP_CODE": "DON_THUOC",
      "DOCUMENT_GROUP_NAME": "Đơn thuốc",
      "NUM_ORDER": 3,
      "PARENT_ID": 1,
      "PARENT_PATH": "1",
      "IS_LEAF": 1,
      "IS_ACTIVE": 1
    }
  ]
}
```

### 10.2. GET - Chỉ lấy nhóm lá

```
GET api/EmrDocumentGroup/Get?IS_LEAF=true&IS_ACTIVE=1
```

### 10.3. CREATE

```
POST api/EmrDocumentGroup/Create
Content-Type: application/json
```
```json
{
  "ApiData": {
    "DOCUMENT_GROUP_CODE": "XET_NGHIEM_MAU",
    "DOCUMENT_GROUP_NAME": "Xét nghiệm máu",
    "NUM_ORDER": 1,
    "PARENT_ID": 5,
    "PARENT_PATH": "1|5",
    "IS_LEAF": 1,
    "MEDIA_DOC_TYPE_ID": 3
  }
}
```

> **Lưu ý**: Caller phải tự tính `PARENT_PATH` = "1|5" (path của nhóm cha) và set `IS_LEAF` = 1.

### 10.4. UPDATE

```json
{
  "ApiData": {
    "ID": 20,
    "DOCUMENT_GROUP_CODE": "XET_NGHIEM_MAU",
    "DOCUMENT_GROUP_NAME": "Xét nghiệm máu (cập nhật)",
    "NUM_ORDER": 1,
    "PARENT_ID": 5,
    "PARENT_PATH": "1|5",
    "IS_LEAF": 1,
    "IS_ACTIVE": 1
  }
}
```

### 10.5. LOCK

```json
{ "ApiData": { "ID": 20 } }
```

### 10.6. DELETE

```json
{ "ApiData": 20 }
```

Response nếu **có tài liệu con**:
```json
{
  "Success": false,
  "Data": false,
  "BugCodes": ["EmrDocument__TonTaiDuLieu"]
}
```

Response nếu **không có tài liệu con**:
```json
{
  "Success": true,
  "Data": true
}
```

---

## 11. Error Codes

| Bug Code | Ý nghĩa | Khi nào xảy ra? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | CODE hoặc NAME bị rỗng |
| `Common__MaDaTonTaiTrenHeThong` | Mã đã tồn tại | DOCUMENT_GROUP_CODE bị trùng |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Update/Delete bản ghi đã Lock |
| `Common__DuLieuDangMoKhoa` | Dữ liệu đang mở khóa | Cố Unlock bản ghi đã mở |
| `EmrDocument__TonTaiDuLieu` | **Còn tài liệu tham chiếu** | Cố xóa nhóm đang chứa EMR_DOCUMENT |
| `EmrDocumentGroup__TaoThatBai` | Tạo nhóm thất bại | Lỗi INSERT |
| `EmrDocumentGroup__SuaThatBai` | Sửa nhóm thất bại | Lỗi UPDATE |

---

## 12. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: CODE và NAME bắt buộc
Cả `DOCUMENT_GROUP_CODE` và `DOCUMENT_GROUP_NAME` đều **phải có giá trị**. CODE phải **unique**.

### Quy tắc 2: Không xóa nhóm đang chứa tài liệu
Trước khi xóa, hệ thống kiểm tra có EMR_DOCUMENT nào tham chiếu đến nhóm không. Nếu có → **từ chối xóa** (lỗi `EmrDocument__TonTaiDuLieu`). Phải di chuyển/xóa hết tài liệu trước.

### Quy tắc 3: Delete = Truncate (xóa cứng)
API Delete bên trong gọi **Truncate** - xóa vĩnh viễn khỏi DB (không phải xóa mềm).

### Quy tắc 4: Caller tự quản lý cấu trúc cây
Hệ thống **không tự tính** PARENT_PATH, IS_LEAF, VIR_PATH. Caller phải tự set các giá trị này khi gọi Create/Update.

### Quy tắc 5: Phải mở khóa mới sửa/xóa
Nhóm đã Lock (IS_ACTIVE=0) không thể Update hoặc Delete.

---

## 13. Lỗi thường gặp (FAQ)

### Lỗi 1: "EmrDocument__TonTaiDuLieu" khi Delete
**Nguyên nhân**: Nhóm đang chứa EMR_DOCUMENT.
**Cách sửa**: Di chuyển hoặc xóa hết tài liệu trong nhóm trước, rồi mới xóa nhóm.

### Lỗi 2: "Mã đã tồn tại trên hệ thống" khi Create
**Nguyên nhân**: DOCUMENT_GROUP_CODE bị trùng.
**Cách sửa**: Dùng mã khác hoặc kiểm tra bằng `GET ?DOCUMENT_GROUP_CODE__EXACT=...`.

### Lỗi 3: Cây thư mục bị sai cấu trúc
**Nguyên nhân**: Caller set sai PARENT_ID, PARENT_PATH, hoặc IS_LEAF.
**Cách sửa**: Hệ thống không tự validate cấu trúc cây. Caller phải tự đảm bảo:
- `PARENT_ID` trỏ đến nhóm cha đúng
- `PARENT_PATH` là path đúng từ gốc
- `IS_LEAF` đúng (1 nếu không có con, null nếu có con)

### Lỗi 4: Xóa nhóm cha nhưng nhóm con vẫn còn
**Nguyên nhân**: Constraint check chỉ kiểm tra EMR_DOCUMENT, **không kiểm tra nhóm con** (EMR_DOCUMENT_GROUP có PARENT_ID tham chiếu). Nếu xóa nhóm cha, nhóm con sẽ trở thành "orphan" (mồ côi).
**Cách sửa**: Kiểm tra và xóa/di chuyển nhóm con trước khi xóa nhóm cha.

---

## 14. So sánh với các module khác

| Tiêu chí | EmrDocumentContent | EmrDocumentGroup |
|-----------|-------------------|------------------|
| **Lưu gì** | Ảnh từng trang | Nhóm tài liệu (thư mục) |
| **Cấu trúc** | Phẳng (flat) | **Phân cấp (cây)** |
| **Required fields** | Chỉ not null | **CODE + NAME** |
| **Mã unique** | Không | **DOCUMENT_GROUP_CODE** |
| **Constraint check** | Không | **Có** (kiểm tra EMR_DOCUMENT) |
| **Delete** | Xóa mềm | **Xóa cứng (Truncate)** |
| **Storage** | FSS + MongoDB | Chỉ DB |

---

## 15. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrDocumentGroupController.cs             # Create, Update, Lock, Unlock, Delete
  └── EmrDocumentGroupControllerGet.cs          # Get

EMR.BusinessManager/
  ├── Manager/EmrDocumentGroupManager.cs
  └── DocumentBO/EmrDocumentGroup/
      ├── Create/
      │   ├── EmrDocumentGroupCreateFactory.cs
      │   ├── EmrDocumentGroupCreateBehaviorEv.cs
      │   └── EmrDocumentGroupCreateBehaviorListEv.cs
      ├── Update/
      │   ├── EmrDocumentGroupUpdateFactory.cs
      │   ├── EmrDocumentGroupUpdateBehaviorEv.cs
      │   └── EmrDocumentGroupUpdateBehaviorListEv.cs
      ├── Delete/
      │   ├── EmrDocumentGroupDeleteFactory.cs
      │   ├── EmrDocumentGroupDeleteBehaviorEv.cs
      │   └── EmrDocumentGroupDeleteBehaviorListEv.cs
      ├── Truncate/
      │   ├── EmrDocumentGroupTruncateFactory.cs
      │   ├── EmrDocumentGroupTruncateBehaviorEv.cs
      │   ├── EmrDocumentGroupTruncateBehaviorId.cs
      │   ├── EmrDocumentGroupTruncateBehaviorListEv.cs
      │   └── EmrDocumentGroupTruncateBehaviorListId.cs
      └── ChangeLock/
          ├── Lock/    # LockFactory, LockBehaviorEv, LockBehaviorId
          └── Unlock/  # UnlockFactory, UnlockBehaviorEv, UnlockBehaviorId

EMR.GetManager/
  ├── Manager/EmrDocumentGroupGetManager.cs
  └── GetDocumentBO/EmrDocumentGroup/Ev/
      ├── EmrDocumentGroupFilterQuery.cs        # Filter + keyword + hierarchy filter
      ├── EmrDocumentGroupGetBehaviorFactory.cs
      ├── EmrDocumentGroupGetBehaviorFilterQuery.cs
      ├── EmrDocumentGroupGetBehaviorId.cs
      ├── EmrDocumentGroupGetBehaviorCode.cs    # Tra cứu bằng CODE
      └── EmrDocumentGroupGetBehaviorListId.cs

EMR.CheckBusiness/EmrDocumentGroup/
  ├── EmrDocumentGroupCheckVerifyValidData.cs   # CODE + NAME required
  ├── EmrDocumentGroupCheckVerifyId.cs
  ├── EmrDocumentGroupCheckVerifyExistsCode.cs  # CODE unique
  ├── EmrDocumentGroupCheckVerifyConstraint.cs  # Kiểm tra EMR_DOCUMENT tham chiếu
  ├── EmrDocumentGroupCheckVerifyIsLock.cs
  └── EmrDocumentGroupCheckVerifyIsUnlock.cs

EMR.DAO/EmrDocumentGroup/
  ├── EmrDocumentGroupDAO.cs
  ├── EmrDocumentGroupDAOPlus_Full_NoView.cs    # GetByCode, GetDicByCode, ExistsCode
  ├── EmrDocumentGroupCreate.cs
  ├── EmrDocumentGroupUpdate.cs
  ├── EmrDocumentGroupGet.cs
  ├── EmrDocumentGroupGetByCode.cs
  ├── EmrDocumentGroupGetDicByCode.cs
  ├── EmrDocumentGroupDelete.cs
  ├── EmrDocumentGroupTruncate.cs
  └── EmrDocumentGroupCheck.cs                  # ExistsCode, IsUnLock

EMR.DAO/StagingObject/EmrDocumentGroupSO.cs
EMR.EFMODEL/DataModels/EMR_DOCUMENT_GROUP.cs
EMR.Filter/EmrDocumentGroupFilter.cs
EMR.URI/EmrDocumentGroup.cs
```
