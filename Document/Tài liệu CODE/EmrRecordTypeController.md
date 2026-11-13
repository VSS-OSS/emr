# Tài Liệu Nghiệp Vụ - EmrRecordTypeController

## Quản lý danh mục loại hồ sơ bệnh án (Record Type) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_RECORD_TYPE** là bảng **danh mục loại hồ sơ bệnh án** - phân loại các hồ sơ trong hệ thống (nội khoa, ngoại khoa, sản khoa, nhi khoa...). Khi tạo hồ sơ bệnh án mới (EMR_RECORD), bắt buộc phải chọn 1 loại hồ sơ từ danh mục này.

> **Ví dụ dễ hiểu**: Giống như "thể loại sách" trong thư viện - "Tiểu thuyết", "Khoa học", "Lịch sử"... Mỗi cuốn sách (EMR_RECORD) phải thuộc 1 thể loại. Module này quản lý **danh sách các thể loại** đó.

### Controller này có bao nhiêu API?

Tổng cộng **6 API**, cấu trúc CRUD danh mục chuẩn:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách loại hồ sơ (filter, keyword search, phân trang) |
| **Tạo mới** | Create | Thêm loại hồ sơ mới |
| **Cập nhật** | Update | Sửa thông tin loại hồ sơ |
| **Khóa/Mở** | Lock | Khóa loại hồ sơ |
| | Unlock | Mở khóa loại hồ sơ |
| **Xóa** | Delete | Xóa loại hồ sơ (Truncate - xóa cứng) |

### Điểm đặc biệt

1. **Entity đơn giản**: Chỉ có 2 field nghiệp vụ (CODE + NAME) + audit fields
2. **RECORD_TYPE_CODE là UNIQUE KEY**: Mã loại hồ sơ phải duy nhất
3. **Thuộc RecordBO**: Cùng Business Object với EmrRecord và EmrRecordData
4. **Bảng cha của EMR_RECORD**: Loại hồ sơ là FK bắt buộc khi tạo hồ sơ
5. **Keyword search**: API Get hỗ trợ tìm kiếm trên CODE, NAME, CREATOR...
6. **Get by Code**: Hỗ trợ tra cứu bằng RECORD_TYPE_CODE (ngoài ID)
7. **Delete = Truncate = XÓA CỨNG**: Giống các module Record khác

---

## 2. Sơ đồ Entity Relationship

```
┌──────────────────────┐       ┌──────────────────────────┐       ┌──────────────────────┐
│  EMR_RECORD_TYPE     │       │  EMR_RECORD              │       │  EMR_RECORD_DATA     │
│  (Loại hồ sơ - DM)   │       │  (Hồ sơ bệnh án)        │       │  (Dữ liệu chi tiết)  │
├──────────────────────┤       ├──────────────────────────┤       ├──────────────────────┤
│ PK  ID               │──┐    │ PK  ID                   │──┐    │ PK  ID               │
│ UQ  RECORD_TYPE_CODE │  │    │ FK  RECORD_TYPE_ID       │  │    │ FK  RECORD_ID        │
│     RECORD_TYPE_NAME │  └──>│ UQ  RECORD_CODE          │  └──>│     KEY              │
│     IS_ACTIVE        │ 1   N│     TREATMENT_CODE       │ 1   N│     VALUE            │
│     IS_DELETE        │       │     IS_ACTIVE            │       │     VIR_UNIQUE       │
│     ...audit fields  │       │     ...audit fields      │       │     ...audit fields  │
└──────────────────────┘       └──────────────────────────┘       └──────────────────────┘

Cấu trúc 3 tầng:
  Loại hồ sơ ──(có nhiều)──> Hồ sơ bệnh án ──(có nhiều)──> Dữ liệu chi tiết

Ví dụ:
  "Nội khoa" (RecordType, ID=1)
    ├── Hồ sơ "BA-NKH-001" (Record, RECORD_TYPE_ID=1)
    │     ├── KEY="trieu_chung"  VALUE="Sốt cao"
    │     └── KEY="chan_doan"    VALUE="Viêm phổi"
    └── Hồ sơ "BA-NKH-002" (Record, RECORD_TYPE_ID=1)
          └── KEY="trieu_chung"  VALUE="Đau bụng"
```

---

## 3. Sơ đồ kiến trúc tổng quan

```
┌─────────────────────────────────────────────────────────────────────┐
│                          API LAYER                                  │
│  ┌─────────────────────────────┐  ┌──────────────────────────────┐  │
│  │  EmrRecordTypeController    │  │  EmrRecordTypeControllerGet  │  │
│  │  Create, Update, Lock,      │  │  Get                         │  │
│  │  Unlock, Delete             │  │                              │  │
│  └──────────────┬──────────────┘  └──────────────┬───────────────┘  │
└─────────────────┼────────────────────────────────┼──────────────────┘
                  │                                │
                  ▼                                ▼
┌─────────────────────────────────────────────────────────────────────┐
│  MANAGER → RecordBusinessObject → Factory → Behavior → Validation  │
│                                                          │         │
│  GetManager → GetRecordBusiness → GetBhvrFactory → GetBhvr         │
└──────────────────────────────────────────────────────────┼─────────┘
                                                           ▼
┌─────────────────────────────────────────────────────────────────────┐
│  DAO LAYER: EmrRecordTypeDAO                                        │
│  Create / Update / Get / Delete / Truncate / Check workers          │
│  + GetByCode, GetView, ExistsCode, GetDicByCode                     │
└─────────────────────────────────────────────┬───────────────────────┘
                                              ▼
                                    ┌──────────────┐
                                    │   Database   │
                                    │   (Oracle)   │
                                    └──────────────┘
```

---

## 4. Data Model

### 4.1. EMR_RECORD_TYPE - Bảng danh mục

Entity **đơn giản**, chỉ có 2 field nghiệp vụ chính:

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng (PK) | Tự động |
| `RECORD_TYPE_CODE` | `string` | **Mã loại hồ sơ** (UNIQUE) | **Có** |
| `RECORD_TYPE_NAME` | `string` | **Tên loại hồ sơ** | **Có** |
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = khóa | Mặc định 1 |
| `IS_DELETE` | `short?` | `1` = đã xóa | Mặc định null |
| `GROUP_CODE` | `string` | Mã nhóm | Không |
| `CREATE_TIME` | `long?` | Thời gian tạo (**không sửa được**) | Hệ thống |
| `MODIFY_TIME` | `long?` | Thời gian sửa cuối | Hệ thống |
| `CREATOR` | `string` | Người tạo (**không sửa được**) | Hệ thống |
| `MODIFIER` | `string` | Người sửa cuối | Hệ thống |
| `APP_CREATOR` | `string` | Ứng dụng tạo (**không sửa được**) | Hệ thống |
| `APP_MODIFIER` | `string` | Ứng dụng sửa cuối | Hệ thống |

> **DenyUpdate**: `CREATOR`, `APP_CREATOR`, `CREATE_TIME` không thể sửa sau khi tạo.

---

## 5. Sơ đồ State Machine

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
              │     │  ✓ Được phép Lock         │     │
              │     └─────┬──────────┬──────────┘     │
              │           │          │                │
              │   API Lock│          │API Delete      │ API Unlock
              │           │          │(Xóa cứng!)     │
              │           ▼          ▼                │
              │  ┌──────────────┐  ┌────────────────┐ │
              │  │  ĐÃ KHÓA    │  │  ĐÃ XÓA       │ │
              │  │ (IS_ACTIVE=0)│  │  (xóa cứng)   │ │
              │  │              │  │                │ │
              │  │ ✗ Ko Update  │  │  KHÔNG THỂ     │ │
              │  │ ✗ Ko Delete  │  │  KHÔI PHỤC!    │ │
              │  │ Phải Unlock  │  │                │ │
              │  │ trước        │  └────────────────┘ │
              └──┤              │                     │
                 └──────┬───────┘                     │
                        └─────────────────────────────┘
```

---

## 6. Luồng xử lý chi tiết

### 6.1. GET - Lấy danh sách loại hồ sơ

**Cách gọi**: `GET api/EmrRecordType/Get?IS_ACTIVE=1&KEY_WORD=noi_khoa&ORDER_FIELD=RECORD_TYPE_NAME`

**Tham số filter**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `ID` / `IDs` | Lọc theo ID | `?ID=1` hoặc `?IDs=1,2,3` |
| `IS_ACTIVE` | Lọc trạng thái | `?IS_ACTIVE=1` |
| `KEY_WORD` | **Tìm keyword** trên CODE, NAME, CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, GROUP_CODE | `?KEY_WORD=noi_khoa` |
| `CREATOR` / `MODIFIER` | Lọc theo người tạo/sửa | `?CREATOR=admin` |
| `GROUP_CODE` | Lọc theo nhóm | `?GROUP_CODE=EMR` |
| `CREATE_TIME_FROM` / `CREATE_TIME_TO` | Khoảng thời gian | `?CREATE_TIME_FROM=1700000000` |
| `ORDER_FIELD` / `ORDER_DIRECTION` | Sắp xếp | `?ORDER_FIELD=RECORD_TYPE_NAME` |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=50` |

**Factory hỗ trợ 4 kiểu input**: FilterQuery, ID, ListId, **Code** (tra cứu bằng RECORD_TYPE_CODE).

### 6.2. CREATE

```
  VALIDATE:
    ✓ RECORD_TYPE_CODE not empty        (CheckVerifyValidData)
    ✓ RECORD_TYPE_NAME not empty        (CheckVerifyValidData)
    ✓ CODE chưa tồn tại                (CheckVerifyExistsCode)
       ▼
    ✅ INSERT → Nếu thất bại → Truncate rollback
```

### 6.3. UPDATE

```
  VALIDATE:
    ✓ Bản ghi tồn tại + chưa xóa      (CheckVerifyId)
    ✓ CODE + NAME not empty             (CheckVerifyValidData)
    ✓ IS_ACTIVE == 1                    (CheckVerifyIsUnlock)
    ✓ CODE unique nếu đổi              (CheckVerifyExistsCode, trừ ID hiện tại)
       ▼
    ✅ UPDATE (DenyUpdate: CREATOR, APP_CREATOR, CREATE_TIME)
    → Nếu thất bại → rollback giá trị cũ
```

### 6.4. LOCK / UNLOCK

- **Lock**: tồn tại + IS_ACTIVE == 1 → IS_ACTIVE = 0
- **Unlock**: tồn tại + IS_ACTIVE == 0 → IS_ACTIVE = 1

### 6.5. DELETE (Truncate - XÓA CỨNG)

**Cách gọi**: `POST api/EmrRecordType/Delete` với body `{ "ApiData": 123 }`

```
  VALIDATE:
    ✓ Bản ghi tồn tại + chưa xóa
    ✓ IS_ACTIVE == 1 (mở khóa)
    ✓ Constraint check (TODO - chưa implement!)
       ▼
    ✅ TRUNCATE (xóa vĩnh viễn khỏi DB)
```

> **CẢNH BÁO**: Constraint check **chưa implement**. Nếu xóa RecordType mà vẫn còn EMR_RECORD tham chiếu → Record con sẽ thành "mồ côi". Cần xóa Record con trước!

---

## 7. Sơ đồ Validation

```
╔══════════════════════════════════════════════════════════════════════════╗
║  CREATE                                                                  ║
║    ✓ RECORD_TYPE_CODE not empty       (CheckVerifyValidData)              ║
║    ✓ RECORD_TYPE_NAME not empty       (CheckVerifyValidData)              ║
║    ✓ CODE chưa tồn tại               (CheckVerifyExistsCode)             ║
║        ▼                                                                 ║
║    ✅ OK → INSERT                                                         ║
╠══════════════════════════════════════════════════════════════════════════╣
║  UPDATE                                                                  ║
║    ✓ Bản ghi tồn tại + chưa xóa      (CheckVerifyId)                     ║
║    ✓ CODE + NAME not empty             (CheckVerifyValidData)              ║
║    ✓ IS_ACTIVE == 1                    (CheckVerifyIsUnlock)               ║
║    ✓ CODE unique nếu đổi              (CheckVerifyExistsCode)             ║
║        ▼                                                                 ║
║    ✅ OK → UPDATE (DenyUpdate: CREATOR, APP_CREATOR, CREATE_TIME)          ║
╠══════════════════════════════════════════════════════════════════════════╣
║  LOCK:   ✓ tồn tại + IS_ACTIVE == 1 → IS_ACTIVE = 0                     ║
║  UNLOCK: ✓ tồn tại + IS_ACTIVE == 0 → IS_ACTIVE = 1                     ║
╠══════════════════════════════════════════════════════════════════════════╣
║  DELETE (Truncate - XÓA CỨNG)                                            ║
║    ✓ Bản ghi tồn tại + chưa xóa                                          ║
║    ✓ IS_ACTIVE == 1                    (phải mở khóa)                     ║
║    ✓ Constraint check                  (TODO - CHƯA IMPLEMENT!)          ║
║        ▼                                                                 ║
║    ✅ OK → TRUNCATE (xóa vĩnh viễn)                                      ║
╚══════════════════════════════════════════════════════════════════════════╝
```

---

## 8. Bảng tổng hợp API

| # | API | HTTP Method | URI | Gửi lên (Input) | Nhận về (Output) |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrRecordType/Get` | Query string (filter + keyword) | `List<EMR_RECORD_TYPE>` |
| 2 | Create | **POST** | `api/EmrRecordType/Create` | JSON: `EMR_RECORD_TYPE` | `EMR_RECORD_TYPE` |
| 3 | Update | **POST** | `api/EmrRecordType/Update` | JSON: `EMR_RECORD_TYPE` | `EMR_RECORD_TYPE` |
| 4 | Lock | **POST** | `api/EmrRecordType/Lock` | JSON: `EMR_RECORD_TYPE` (ID) | `EMR_RECORD_TYPE` |
| 5 | Unlock | **POST** | `api/EmrRecordType/Unlock` | JSON: `EMR_RECORD_TYPE` (ID) | `EMR_RECORD_TYPE` |
| 6 | Delete | **POST** | `api/EmrRecordType/Delete` | JSON: `long` (ID) | `true` / `false` |

---

## 9. Ví dụ Request / Response

### 9.1. GET

```
GET api/EmrRecordType/Get?IS_ACTIVE=1&ORDER_FIELD=RECORD_TYPE_NAME
```

Response:
```json
{
  "Success": true,
  "Count": 4,
  "Data": [
    {
      "ID": 1,
      "RECORD_TYPE_CODE": "NOI_KHOA",
      "RECORD_TYPE_NAME": "Nội khoa",
      "IS_ACTIVE": 1,
      "CREATOR": "admin"
    },
    {
      "ID": 2,
      "RECORD_TYPE_CODE": "NGOAI_KHOA",
      "RECORD_TYPE_NAME": "Ngoại khoa",
      "IS_ACTIVE": 1,
      "CREATOR": "admin"
    },
    {
      "ID": 3,
      "RECORD_TYPE_CODE": "SAN_KHOA",
      "RECORD_TYPE_NAME": "Sản khoa",
      "IS_ACTIVE": 1,
      "CREATOR": "admin"
    },
    {
      "ID": 4,
      "RECORD_TYPE_CODE": "NHI_KHOA",
      "RECORD_TYPE_NAME": "Nhi khoa",
      "IS_ACTIVE": 1,
      "CREATOR": "admin"
    }
  ]
}
```

### 9.2. CREATE

```json
{
  "ApiData": {
    "RECORD_TYPE_CODE": "THAN_KINH",
    "RECORD_TYPE_NAME": "Thần kinh"
  }
}
```

### 9.3. UPDATE

```json
{
  "ApiData": {
    "ID": 5,
    "RECORD_TYPE_CODE": "THAN_KINH",
    "RECORD_TYPE_NAME": "Khoa Thần kinh - Cập nhật",
    "IS_ACTIVE": 1
  }
}
```

### 9.4. LOCK / UNLOCK / DELETE

```json
// Lock / Unlock
{ "ApiData": { "ID": 5 } }

// Delete
{ "ApiData": 5 }
```

---

## 10. Error Codes (Mã lỗi)

| Bug Code | Ý nghĩa | Khi nào xảy ra? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | CODE hoặc NAME rỗng |
| `Common__MaDaTonTaiTrenHeThong` | Mã đã tồn tại | RECORD_TYPE_CODE trùng |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại hoặc đã xóa |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Update/Delete bản ghi đã Lock |
| `Common__DuLieuDangMoKhoa` | Dữ liệu đang mở khóa | Cố Unlock bản ghi đã mở |
| `Common__DuLieuDoNguoiKhacTao` | Dữ liệu do người khác tạo | Người thao tác không phải người tạo |

---

## 11. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: CODE + NAME bắt buộc, CODE phải unique
`RECORD_TYPE_CODE` và `RECORD_TYPE_NAME` đều **phải có giá trị**. CODE phải **duy nhất** trong hệ thống (không tính bản ghi đã xóa).

### Quy tắc 2: Delete = Truncate = XÓA CỨNG
API Delete gọi Truncate - xóa **vĩnh viễn** khỏi database. Không thể khôi phục.

### Quy tắc 3: Constraint check chưa implement
`CheckVerifyConstraint` hiện tại **rỗng (TODO)**. Nghĩa là có thể xóa RecordType dù vẫn còn EMR_RECORD tham chiếu → **Record con sẽ thành mồ côi**. Cần cẩn thận!

### Quy tắc 4: DenyUpdate fields
`CREATOR`, `APP_CREATOR`, `CREATE_TIME` không thể sửa sau khi tạo.

### Quy tắc 5: Phải mở khóa mới sửa/xóa
Bản ghi đã Lock (IS_ACTIVE=0) không thể Update hoặc Delete.

### Quy tắc 6: Thuộc RecordBO
Module này thuộc **RecordBO** - cùng Business Object với EmrRecord và EmrRecordData.

### Quy tắc 7: Keyword search trên nhiều field
API Get hỗ trợ `KEY_WORD` tìm trên: RECORD_TYPE_CODE, RECORD_TYPE_NAME, CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, GROUP_CODE.

---

## 12. So sánh các module danh mục

| Tiêu chí | EmrMediaDocType | EmrRecordType | EmrDocumentType |
|-----------|-----------------|--------------|-----------------|
| **Chức năng** | Loại media | **Loại hồ sơ** | Loại tài liệu |
| **Business Object** | DocumentBO | **RecordBO** | DocumentBO |
| **Số field nghiệp vụ** | 2 (CODE + NAME) | **2 (CODE + NAME)** | ~20 (nhiều flag) |
| **Delete** | Xóa cứng | **Xóa cứng** | (tùy config) |
| **Keyword search** | Không | **Có** | Không |
| **Get by Code** | Có | **Có** | Có |
| **Constraint check** | Có (EMR_DOCUMENT_GROUP) | **TODO** | Có |
| **FK con** | EMR_DOCUMENT_GROUP | **EMR_RECORD** | EMR_DOCUMENT |
| **Complexity** | Thấp | **Thấp** | Cao |

> **EmrRecordType rất giống EmrMediaDocType** - cùng là danh mục đơn giản (CODE + NAME), nhưng thuộc RecordBO thay vì DocumentBO, và có thêm keyword search.

---

## 13. Lỗi thường gặp (FAQ)

### Lỗi 1: "Mã đã tồn tại trên hệ thống" khi Create
**Nguyên nhân**: RECORD_TYPE_CODE trùng.
**Cách sửa**: Dùng mã khác. ExistsCode chỉ kiểm tra bản ghi **chưa bị xóa** (IS_DELETE != 1).

### Lỗi 2: Xóa RecordType nhưng Record con vẫn còn
**Nguyên nhân**: Constraint check **chưa implement**. Hệ thống không ngăn xóa.
**Cách sửa**: Xóa hoặc chuyển tất cả EMR_RECORD sang RecordType khác trước khi xóa.

### Lỗi 3: Delete không khôi phục được
**Giải thích**: Delete = Truncate = xóa cứng. Không có undo.

### Lỗi 4: Update bị lỗi "Dữ liệu đã xóa"
**Nguyên nhân**: CheckVerifyId kiểm tra cả IS_DELETE. Bản ghi đã bị soft delete ở đâu đó.
**Cách sửa**: Tạo bản ghi mới thay vì update bản ghi đã xóa.

---

## 14. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrRecordTypeController.cs              # Create, Update, Lock, Unlock, Delete
  └── EmrRecordTypeControllerGet.cs           # Get

EMR.BusinessManager/
  ├── Manager/EmrRecordTypeManager.cs
  └── RecordBO/EmrRecordType/                 # ← RecordBO (cùng với Record, RecordData)
      ├── Create/
      │   ├── EmrRecordTypeCreateFactory.cs
      │   ├── EmrRecordTypeCreateBehaviorEv.cs
      │   └── EmrRecordTypeCreateBehaviorListEv.cs
      ├── Update/
      │   ├── EmrRecordTypeUpdateFactory.cs
      │   ├── EmrRecordTypeUpdateBehaviorEv.cs
      │   └── EmrRecordTypeUpdateBehaviorListEv.cs
      ├── Delete/
      │   ├── EmrRecordTypeDeleteFactory.cs
      │   ├── EmrRecordTypeDeleteBehaviorEv.cs
      │   └── EmrRecordTypeDeleteBehaviorListEv.cs
      ├── Truncate/
      │   ├── EmrRecordTypeTruncateFactory.cs
      │   ├── EmrRecordTypeTruncateBehaviorEv.cs
      │   ├── EmrRecordTypeTruncateBehaviorId.cs
      │   ├── EmrRecordTypeTruncateBehaviorListEv.cs
      │   └── EmrRecordTypeTruncateBehaviorListId.cs
      └── ChangeLock/
          ├── Lock/    # LockFactory, LockBehaviorEv, LockBehaviorId
          └── Unlock/  # UnlockFactory, UnlockBehaviorEv, UnlockBehaviorId

EMR.GetManager/
  ├── Manager/EmrRecordTypeGetManager.cs
  └── GetRecordBO/EmrRecordType/Ev/
      ├── EmrRecordTypeFilterQuery.cs              # Build LINQ + keyword search
      ├── EmrRecordTypeGetBehaviorFactory.cs        # 4 behaviors: FQ, Id, ListId, Code
      ├── EmrRecordTypeGetBehaviorFilterQuery.cs
      ├── EmrRecordTypeGetBehaviorId.cs
      ├── EmrRecordTypeGetBehaviorListId.cs
      └── EmrRecordTypeGetBehaviorCode.cs           # Tra cứu bằng RECORD_TYPE_CODE

EMR.CheckBusiness/EmrRecordType/
  ├── EmrRecordTypeCheckVerifyValidData.cs    # CODE + NAME required
  ├── EmrRecordTypeCheckVerifyId.cs           # Bản ghi tồn tại + chưa xóa
  ├── EmrRecordTypeCheckVerifyExistsCode.cs   # CODE unique
  ├── EmrRecordTypeCheckVerifyIsCreator.cs    # Kiểm tra người tạo
  ├── EmrRecordTypeCheckVerifyIsLock.cs
  ├── EmrRecordTypeCheckVerifyIsUnlock.cs
  └── EmrRecordTypeCheckVerifyConstraint.cs   # TODO - chưa implement

EMR.DAO/EmrRecordType/
  ├── EmrRecordTypeDAO.cs
  ├── EmrRecordTypeDAOPlus_Full.cs            # GetView, GetViewById, GetViewByCode
  ├── EmrRecordTypeDAOPlus_Full_NoCode.cs
  ├── EmrRecordTypeDAOPlus_Full_NoView.cs     # GetByCode, GetDicByCode, ExistsCode
  ├── EmrRecordTypeCreate.cs
  ├── EmrRecordTypeUpdate.cs
  ├── EmrRecordTypeGet.cs
  ├── EmrRecordTypeDelete.cs
  ├── EmrRecordTypeTruncate.cs
  ├── EmrRecordTypeCheck.cs
  └── EmrRecordTypeCheckExistsCode.cs

EMR.DAO/StagingObject/EmrRecordTypeSO.cs
EMR.EFMODEL/DataModels/EMR_RECORD_TYPE.cs
EMR.Filter/EmrRecordTypeFilter.cs
EMR.Filter/EmrRecordTypeViewFilter.cs
EMR.URI/EmrRecordType.cs
```
