# Tài Liệu Nghiệp Vụ - EmrMediaDocTypeController

## Quản lý loại tài liệu media (Media Document Type) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_MEDIA_DOC_TYPE** là bảng **danh mục loại tài liệu media** - phân loại các loại hình ảnh/media trong hệ thống (X-quang, CT Scanner, Siêu âm, Xét nghiệm...). Bảng này được dùng để **gán loại media** cho các nhóm tài liệu (EMR_DOCUMENT_GROUP).

> **Ví dụ dễ hiểu**: Giống như danh mục "Loại file" trên máy tính - "Ảnh", "Video", "PDF"... Trong bệnh viện thì là "X-quang", "CT", "Siêu âm", "Xét nghiệm". Khi tạo nhóm tài liệu (Document Group), admin chọn 1 loại media từ danh mục này.

### Controller này có bao nhiêu API?

Tổng cộng **6 API**, cấu trúc CRUD danh mục chuẩn:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách loại media (filter, phân trang) |
| **Tạo mới** | Create | Thêm loại media mới |
| **Cập nhật** | Update | Sửa thông tin loại media |
| **Khóa/Mở** | Lock | Khóa loại media |
| | Unlock | Mở khóa loại media |
| **Xóa** | Delete | Xóa loại media (Truncate - xóa cứng) |

### Điểm đặc biệt

1. **Entity đơn giản**: Chỉ có 2 field nghiệp vụ (CODE + NAME) + audit fields
2. **Hằng số hệ thống**: Có 4 ID cố định (XQ=1, CT=2, SA=3, XN=4)
3. **Quan hệ với EMR_DOCUMENT_GROUP**: Là bảng cha, EMR_DOCUMENT_GROUP tham chiếu qua MEDIA_DOC_TYPE_ID
4. **Constraint check**: Không cho xóa nếu có Document Group đang tham chiếu

---

## 2. Sơ đồ Entity Relationship

```
┌──────────────────────────┐        ┌──────────────────────────┐
│  EMR_MEDIA_DOC_TYPE      │        │  EMR_DOCUMENT_GROUP      │
│  (Loại media - DM)       │        │  (Nhóm tài liệu)        │
├──────────────────────────┤        ├──────────────────────────┤
│ PK  ID                   │──┐     │ PK  ID                   │
│     MEDIA_DOC_TYPE_CODE  │  │     │ FK  MEDIA_DOC_TYPE_ID    │
│     MEDIA_DOC_TYPE_NAME  │  └───>│     DOCUMENT_GROUP_CODE  │
│     IS_ACTIVE            │  1   N│     DOCUMENT_GROUP_NAME  │
│     IS_DELETE            │        │     PARENT_ID            │
│     ...audit fields      │        │     IS_LEAF              │
└──────────────────────────┘        └──────────────────────────┘

Quan hệ:
  1 Loại media ──(có nhiều)──> Nhóm tài liệu

Ví dụ:
  "X-quang" (ID=1) → Nhóm "X-quang ngực", Nhóm "X-quang cột sống"...
  "Siêu âm" (ID=3) → Nhóm "Siêu âm tim", Nhóm "Siêu âm bụng"...
```

---

## 3. Data Model

### 3.1. EMR_MEDIA_DOC_TYPE - Bảng danh mục

Entity **rất đơn giản**, chỉ có 2 field nghiệp vụ chính:

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng | Tự động |
| `MEDIA_DOC_TYPE_CODE` | `string` | Mã loại media (**phải duy nhất**) | **Có** |
| `MEDIA_DOC_TYPE_NAME` | `string` | Tên loại media | **Có** |
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = khóa | Mặc định 1 |
| `IS_DELETE` | `short?` | `1` = đã xóa | Mặc định null |
| `GROUP_CODE` | `string` | Mã nhóm | Không |
| `CREATE_TIME` | `long?` | Thời gian tạo (**không sửa được**) | Hệ thống tự gán |
| `MODIFY_TIME` | `long?` | Thời gian sửa cuối | Hệ thống tự gán |
| `CREATOR` | `string` | Người tạo (**không sửa được**) | Hệ thống tự gán |
| `MODIFIER` | `string` | Người sửa cuối | Hệ thống tự gán |
| `APP_CREATOR` | `string` | Ứng dụng tạo (**không sửa được**) | Hệ thống tự gán |
| `APP_MODIFIER` | `string` | Ứng dụng sửa cuối | Hệ thống tự gán |

> **DenyUpdate**: `CREATOR`, `APP_CREATOR`, `CREATE_TIME` không thể sửa sau khi tạo.

### 3.2. Hằng số ID hệ thống

| ID | Constant | Ý nghĩa |
|---|---|---|
| 1 | `XQ` | X-quang (Radiography) |
| 2 | `CT` | CT Scanner (Computed Tomography) |
| 3 | `SA` | Siêu âm (Ultrasound) |
| 4 | `XN` | Xét nghiệm (Laboratory Test) |

> **Lưu ý**: Không nên xóa các loại media hệ thống vì có thể có code tham chiếu ID cố định.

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
              │     │    (nếu ko có DocGroup    │     │
              │     │     tham chiếu)            │     │
              │     │  ✓ Được phép Lock         │     │
              │     └─────┬──────────┬──────────┘     │
              │           │          │                │
              │   API Lock│          │API Delete      │ API Unlock
              │           │          │(Truncate)      │
              │           ▼          ▼                │
              │  ┌──────────────┐  ┌────────────────┐ │
              │  │  ĐÃ KHÓA    │  │  ĐÃ XÓA       │ │
              │  │ (IS_ACTIVE=0)│  │  (xóa cứng)   │ │
              │  │              │  │                │ │
              │  │ ✗ Ko Update  │  │  Điều kiện:    │ │
              │  │ ✗ Ko Delete  │  │  Không có      │ │
              │  │ Phải Unlock  │  │  EMR_DOCUMENT_ │ │
              │  │ trước        │  │  GROUP tham    │ │
              │  │              │  │  chiếu         │ │
              └──┤              │  └────────────────┘ │
                 └──────┬───────┘                     │
                        └─────────────────────────────┘
```

---

## 5. Luồng xử lý chi tiết

### 5.1. GET - Lấy danh sách

**Cách gọi**: `GET api/EmrMediaDocType/Get?IS_ACTIVE=1&ORDER_FIELD=MEDIA_DOC_TYPE_NAME`

**Tham số filter** (từ FilterBase):

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `ID` / `IDs` | Lọc theo ID | `?ID=1` hoặc `?IDs=1,2,3` |
| `IS_ACTIVE` | Lọc trạng thái | `?IS_ACTIVE=1` |
| `CREATOR` | Lọc theo người tạo | `?CREATOR=admin` |
| `GROUP_CODE` | Lọc theo nhóm | `?GROUP_CODE=EMR` |
| `ORDER_FIELD` / `ORDER_DIRECTION` | Sắp xếp | `?ORDER_FIELD=MEDIA_DOC_TYPE_NAME` |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=50` |

### 5.2. CREATE

```
  VALIDATE:
    ✓ MEDIA_DOC_TYPE_CODE not empty
    ✓ MEDIA_DOC_TYPE_NAME not empty
    ✓ CODE chưa tồn tại (ExistsCode)
       ▼
    ✅ INSERT → Nếu thất bại → Truncate
```

### 5.3. UPDATE

```
  VALIDATE:
    ✓ Bản ghi tồn tại (CheckVerifyId)
    ✓ CODE not empty, NAME not empty
    ✓ IS_ACTIVE == 1 (mở khóa)
    ✓ CODE unique nếu đổi (trừ ID hiện tại)
       ▼
    ✅ UPDATE (DenyUpdate: CREATOR, APP_CREATOR, CREATE_TIME)
    → Nếu thất bại → rollback giá trị cũ
```

### 5.4. LOCK / UNLOCK

- **Lock**: IS_ACTIVE == 1 → IS_ACTIVE = 0
- **Unlock**: IS_ACTIVE == 0 → IS_ACTIVE = 1

### 5.5. DELETE (Truncate - có constraint check)

**Cách gọi**: `POST api/EmrMediaDocType/Delete` với body `{ "ApiData": 123 }`

Controller tạo entity wrapper `{ ID = 123 }` → Manager gọi **Truncate**.

```
  VALIDATE:
    ✓ Bản ghi tồn tại
    ✓ IS_ACTIVE == 1 (mở khóa)
    ✓ Constraint: Không có EMR_DOCUMENT_GROUP tham chiếu
       ▼
    ✅ TRUNCATE (xóa cứng)
```

> **Nếu có Document Group tham chiếu** → trả lỗi `EmrMediaDocType__TonTaiDuLieu`

---

## 6. Sơ đồ Validation

```
╔══════════════════════════════════════════════════════════════════════╗
║  CREATE                                                              ║
║    ✓ MEDIA_DOC_TYPE_CODE not empty    (CheckVerifyValidData)         ║
║    ✓ MEDIA_DOC_TYPE_NAME not empty    (CheckVerifyValidData)         ║
║    ✓ CODE chưa tồn tại               (CheckVerifyExistsCode)        ║
║        ▼                                                             ║
║    ✅ OK → INSERT                                                     ║
╠══════════════════════════════════════════════════════════════════════╣
║  UPDATE                                                              ║
║    ✓ Bản ghi tồn tại                 (CheckVerifyId)                 ║
║    ✓ CODE + NAME not empty            (CheckVerifyValidData)         ║
║    ✓ IS_ACTIVE == 1                   (CheckVerifyIsUnlock)          ║
║    ✓ CODE unique nếu đổi             (CheckVerifyExistsCode)        ║
║        ▼                                                             ║
║    ✅ OK → UPDATE (DenyUpdate: CREATOR, APP_CREATOR, CREATE_TIME)     ║
╠══════════════════════════════════════════════════════════════════════╣
║  LOCK: ✓ tồn tại + IS_ACTIVE == 1 → IS_ACTIVE = 0                  ║
║  UNLOCK: ✓ tồn tại + IS_ACTIVE == 0 → IS_ACTIVE = 1                ║
╠══════════════════════════════════════════════════════════════════════╣
║  DELETE (Truncate)                                                   ║
║    ✓ Bản ghi tồn tại                                                ║
║    ✓ IS_ACTIVE == 1                                                  ║
║    ✓ Không có EMR_DOCUMENT_GROUP      (CheckVerifyConstraint)        ║
║      tham chiếu MEDIA_DOC_TYPE_ID      → Lỗi: TonTaiDuLieu         ║
║        ▼                                                             ║
║    ✅ OK → TRUNCATE (xóa cứng)                                       ║
╚══════════════════════════════════════════════════════════════════════╝
```

---

## 7. Bảng tổng hợp API

| # | API | HTTP Method | URI | Gửi lên (Input) | Nhận về (Output) |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrMediaDocType/Get` | Query string (filter) | `List<EMR_MEDIA_DOC_TYPE>` |
| 2 | Create | **POST** | `api/EmrMediaDocType/Create` | JSON: `EMR_MEDIA_DOC_TYPE` | `EMR_MEDIA_DOC_TYPE` |
| 3 | Update | **POST** | `api/EmrMediaDocType/Update` | JSON: `EMR_MEDIA_DOC_TYPE` | `EMR_MEDIA_DOC_TYPE` |
| 4 | Lock | **POST** | `api/EmrMediaDocType/Lock` | JSON: `EMR_MEDIA_DOC_TYPE` (ID) | `EMR_MEDIA_DOC_TYPE` |
| 5 | Unlock | **POST** | `api/EmrMediaDocType/Unlock` | JSON: `EMR_MEDIA_DOC_TYPE` (ID) | `EMR_MEDIA_DOC_TYPE` |
| 6 | Delete | **POST** | `api/EmrMediaDocType/Delete` | JSON: `long` (ID) | `true` / `false` |

---

## 8. Ví dụ Request / Response

### 8.1. GET

```
GET api/EmrMediaDocType/Get?IS_ACTIVE=1
```

Response:
```json
{
  "Success": true,
  "Count": 4,
  "Data": [
    {
      "ID": 1,
      "MEDIA_DOC_TYPE_CODE": "XQ",
      "MEDIA_DOC_TYPE_NAME": "X-quang",
      "IS_ACTIVE": 1
    },
    {
      "ID": 2,
      "MEDIA_DOC_TYPE_CODE": "CT",
      "MEDIA_DOC_TYPE_NAME": "CT Scanner",
      "IS_ACTIVE": 1
    },
    {
      "ID": 3,
      "MEDIA_DOC_TYPE_CODE": "SA",
      "MEDIA_DOC_TYPE_NAME": "Siêu âm",
      "IS_ACTIVE": 1
    },
    {
      "ID": 4,
      "MEDIA_DOC_TYPE_CODE": "XN",
      "MEDIA_DOC_TYPE_NAME": "Xét nghiệm",
      "IS_ACTIVE": 1
    }
  ]
}
```

### 8.2. CREATE

```json
{
  "ApiData": {
    "MEDIA_DOC_TYPE_CODE": "MRI",
    "MEDIA_DOC_TYPE_NAME": "Cộng hưởng từ (MRI)"
  }
}
```

### 8.3. UPDATE

```json
{
  "ApiData": {
    "ID": 5,
    "MEDIA_DOC_TYPE_CODE": "MRI",
    "MEDIA_DOC_TYPE_NAME": "Chụp cộng hưởng từ (MRI) - cập nhật",
    "IS_ACTIVE": 1
  }
}
```

### 8.4. LOCK / UNLOCK / DELETE

```json
// Lock / Unlock
{ "ApiData": { "ID": 5 } }

// Delete
{ "ApiData": 5 }
```

Delete response nếu **có Document Group tham chiếu**:
```json
{ "Success": false, "Data": false, "BugCodes": ["EmrMediaDocType__TonTaiDuLieu"] }
```

---

## 9. Error Codes

| Bug Code | Ý nghĩa | Khi nào xảy ra? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | CODE hoặc NAME rỗng |
| `Common__MaDaTonTaiTrenHeThong` | Mã đã tồn tại | MEDIA_DOC_TYPE_CODE trùng |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Update/Delete bản ghi đã Lock |
| `Common__DuLieuDangMoKhoa` | Dữ liệu đang mở khóa | Cố Unlock bản ghi đã mở |
| `EmrMediaDocType__TonTaiDuLieu` | **Còn dữ liệu tham chiếu** | Cố xóa loại media đang có Document Group sử dụng |

---

## 10. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: CODE + NAME bắt buộc, CODE phải unique
`MEDIA_DOC_TYPE_CODE` và `MEDIA_DOC_TYPE_NAME` đều **phải có giá trị**. CODE phải **duy nhất**.

### Quy tắc 2: Không xóa loại media đang được sử dụng
Trước khi xóa, hệ thống kiểm tra **EMR_DOCUMENT_GROUP** có tham chiếu `MEDIA_DOC_TYPE_ID` không. Nếu có → từ chối xóa.

### Quy tắc 3: Delete = Truncate (xóa cứng)
API Delete gọi Truncate - xóa vĩnh viễn khỏi DB.

### Quy tắc 4: Không xóa loại media hệ thống
XQ (1), CT (2), SA (3), XN (4) là các loại media hệ thống. Không nên xóa.

### Quy tắc 5: DenyUpdate fields
`CREATOR`, `APP_CREATOR`, `CREATE_TIME` không thể sửa sau khi tạo.

### Quy tắc 6: Phải mở khóa mới sửa/xóa
Bản ghi đã Lock (IS_ACTIVE=0) không thể Update hoặc Delete.

---

## 11. So sánh với các module danh mục khác

| Tiêu chí | EmrDocumentType | EmrDocumentGroup | EmrMediaDocType |
|-----------|-----------------|------------------|-----------------|
| **Chức năng** | Loại tài liệu | Nhóm tài liệu | **Loại media** |
| **Số field nghiệp vụ** | ~20 flag cấu hình | 7 (hierarchy) | **2** (CODE + NAME) |
| **Cấu trúc** | Phẳng | Phân cấp (cây) | **Phẳng** |
| **Required** | CODE + NAME | CODE + NAME | **CODE + NAME** |
| **Constraint** | TODO | EMR_DOCUMENT | **EMR_DOCUMENT_GROUP** |
| **Hằng số ID** | 10 IDs | Không | **4 IDs** (XQ,CT,SA,XN) |
| **Complexity** | Cao (nhiều flag) | Trung bình (cây) | **Thấp** (đơn giản nhất) |

> **EmrMediaDocType là module danh mục đơn giản nhất** - chỉ có CODE + NAME, không có logic phức tạp. Phù hợp để dev mới tham khảo cấu trúc chuẩn CRUD.

---

## 12. Lỗi thường gặp (FAQ)

### Lỗi 1: "EmrMediaDocType__TonTaiDuLieu" khi Delete
**Nguyên nhân**: Loại media đang có EMR_DOCUMENT_GROUP tham chiếu.
**Cách sửa**: Di chuyển Document Group sang loại media khác (sửa MEDIA_DOC_TYPE_ID), rồi mới xóa.

### Lỗi 2: "Mã đã tồn tại trên hệ thống"
**Nguyên nhân**: MEDIA_DOC_TYPE_CODE trùng.
**Cách sửa**: Dùng mã khác.

---

## 13. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrMediaDocTypeController.cs              # Create, Update, Lock, Unlock, Delete
  └── EmrMediaDocTypeControllerGet.cs           # Get

EMR.BusinessManager/
  ├── Manager/EmrMediaDocTypeManager.cs
  └── DocumentBO/EmrMediaDocType/
      ├── Create/
      │   ├── EmrMediaDocTypeCreateFactory.cs
      │   ├── EmrMediaDocTypeCreateBehaviorEv.cs
      │   └── EmrMediaDocTypeCreateBehaviorListEv.cs
      ├── Update/
      │   ├── EmrMediaDocTypeUpdateFactory.cs
      │   ├── EmrMediaDocTypeUpdateBehaviorEv.cs
      │   └── EmrMediaDocTypeUpdateBehaviorListEv.cs
      ├── Delete/
      │   ├── EmrMediaDocTypeDeleteFactory.cs
      │   ├── EmrMediaDocTypeDeleteBehaviorEv.cs
      │   └── EmrMediaDocTypeDeleteBehaviorListEv.cs
      ├── Truncate/
      │   ├── EmrMediaDocTypeTruncateFactory.cs
      │   ├── EmrMediaDocTypeTruncateBehaviorEv.cs
      │   ├── EmrMediaDocTypeTruncateBehaviorId.cs
      │   ├── EmrMediaDocTypeTruncateBehaviorListEv.cs
      │   └── EmrMediaDocTypeTruncateBehaviorListId.cs
      └── ChangeLock/
          ├── Lock/    # LockFactory, LockBehaviorEv, LockBehaviorId
          └── Unlock/  # UnlockFactory, UnlockBehaviorEv, UnlockBehaviorId

EMR.GetManager/
  ├── Manager/EmrMediaDocTypeGetManager.cs
  └── GetDocumentBO/EmrMediaDocType/Ev/
      ├── EmrMediaDocTypeFilterQuery.cs
      ├── EmrMediaDocTypeGetBehaviorFactory.cs
      ├── EmrMediaDocTypeGetBehaviorFilterQuery.cs
      ├── EmrMediaDocTypeGetBehaviorId.cs
      ├── EmrMediaDocTypeGetBehaviorCode.cs         # Tra cứu bằng CODE
      └── EmrMediaDocTypeGetBehaviorListId.cs

EMR.CheckBusiness/EmrMediaDocType/
  ├── EmrMediaDocTypeCheckVerifyValidData.cs        # CODE + NAME required
  ├── EmrMediaDocTypeCheckVerifyId.cs
  ├── EmrMediaDocTypeCheckVerifyExistsCode.cs       # CODE unique
  ├── EmrMediaDocTypeCheckVerifyConstraint.cs       # Kiểm tra EMR_DOCUMENT_GROUP tham chiếu
  ├── EmrMediaDocTypeCheckVerifyIsLock.cs
  └── EmrMediaDocTypeCheckVerifyIsUnlock.cs

EMR.DAO/EmrMediaDocType/
  ├── EmrMediaDocTypeDAO.cs
  ├── EmrMediaDocTypeDAOPlus_Full_NoView.cs         # GetByCode, GetDicByCode, ExistsCode
  ├── EmrMediaDocTypeCreate.cs
  ├── EmrMediaDocTypeUpdate.cs
  ├── EmrMediaDocTypeGet.cs
  ├── EmrMediaDocTypeGetByCode.cs
  ├── EmrMediaDocTypeGetDicByCode.cs
  ├── EmrMediaDocTypeDelete.cs
  ├── EmrMediaDocTypeTruncate.cs
  ├── EmrMediaDocTypeCheck.cs                       # ExistsCode, IsUnLock
  └── EmrMediaDocTypeCheckExistsCode.cs

EMR.DAO/StagingObject/EmrMediaDocTypeSO.cs
IMSys.DbConfig.EMR_RS/EMR_MEDIA_DOC_TYPE.cs        # Hằng số: XQ=1, CT=2, SA=3, XN=4
EMR.EFMODEL/DataModels/EMR_MEDIA_DOC_TYPE.cs
EMR.Filter/EmrMediaDocTypeFilter.cs
EMR.URI/EmrMediaDocType.cs
```
