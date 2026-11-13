# Tài Liệu Nghiệp Vụ - EmrRelationController

## Quản lý danh mục mối quan hệ (Relation) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_RELATION** là bảng **danh mục mối quan hệ** - dùng để định nghĩa các loại quan hệ trong hệ thống bệnh án điện tử. Ví dụ: quan hệ giữa bệnh nhân với người thân (cha, mẹ, vợ, chồng, con...), quan hệ giữa các tài liệu, v.v.

> **Ví dụ dễ hiểu**: Giống như dropdown "Mối quan hệ với bệnh nhân" khi nhập thông tin người nhà. Danh sách các lựa chọn ("Cha", "Mẹ", "Vợ", "Chồng", "Con"...) chính là dữ liệu trong bảng EMR_RELATION. Module này quản lý **danh sách các loại quan hệ** đó.

### Controller này có bao nhiêu API?

Tổng cộng **6 API**, cấu trúc CRUD danh mục chuẩn:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách mối quan hệ (filter, keyword search, phân trang) |
| **Tạo mới** | Create | Thêm loại quan hệ mới |
| **Cập nhật** | Update | Sửa thông tin loại quan hệ |
| **Khóa/Mở** | Lock | Khóa loại quan hệ |
| | Unlock | Mở khóa loại quan hệ |
| **Xóa** | Delete | Xóa loại quan hệ (xóa mềm - Truncate) |

### Điểm đặc biệt

1. **Entity đơn giản**: Chỉ có 2 field nghiệp vụ (CODE + NAME) + audit fields
2. **RELATION_CODE là UNIQUE KEY**: Mã quan hệ phải duy nhất
3. **Thuộc DocumentBO**: Nằm trong DocumentBusinessObject (giống EmrAttachment, EmrMediaDocType...)
4. **Filter đặc biệt**: Hỗ trợ `RELATION_CODE__EXACT` (lọc chính xác theo mã)
5. **Keyword search**: Tìm kiếm trên CODE, NAME, CREATOR...
6. **Get by Code**: Tra cứu bằng RELATION_CODE (ngoài ID)
7. **Delete tạo entity wrapper**: Controller tạo `new EMR_RELATION { ID = param.ApiData }` trước khi gọi Manager

---

## 2. Sơ đồ kiến trúc tổng quan

```
┌─────────────────────────────────────────────────────────────────────┐
│                          API LAYER                                  │
│  ┌─────────────────────────────┐  ┌──────────────────────────────┐  │
│  │  EmrRelationController      │  │  EmrRelationControllerGet    │  │
│  │  Create, Update, Lock,      │  │  Get                         │  │
│  │  Unlock, Delete             │  │                              │  │
│  └──────────────┬──────────────┘  └──────────────┬───────────────┘  │
└─────────────────┼────────────────────────────────┼──────────────────┘
                  │                                │
                  ▼                                ▼
┌─────────────────────────────────────────────────────────────────────┐
│  MANAGER → DocumentBusinessObject → Factory → Behavior → Validation│
│                                                                     │
│  GetManager → GetDocumentBusiness → GetBhvrFactory → GetBhvr       │
└─────────────────────────────────────────────┬───────────────────────┘
                                              ▼
┌─────────────────────────────────────────────────────────────────────┐
│  DAO LAYER: EmrRelationDAO                                          │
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

## 3. Data Model

### 3.1. EMR_RELATION - Bảng danh mục

Entity **đơn giản**, chỉ có 2 field nghiệp vụ chính:

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng (PK) | Tự động |
| `RELATION_CODE` | `string` | **Mã quan hệ** (UNIQUE) | **Có** |
| `RELATION_NAME` | `string` | **Tên quan hệ** | **Có** |
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = khóa | Mặc định 1 |
| `IS_DELETE` | `short?` | `1` = đã xóa | Mặc định null |
| `GROUP_CODE` | `string` | Mã nhóm tổ chức | Không |
| `CREATE_TIME` | `long?` | Thời gian tạo | Hệ thống |
| `MODIFY_TIME` | `long?` | Thời gian sửa cuối | Hệ thống |
| `CREATOR` | `string` | Người tạo | Hệ thống |
| `MODIFIER` | `string` | Người sửa cuối | Hệ thống |
| `APP_CREATOR` | `string` | Ứng dụng tạo | Hệ thống |
| `APP_MODIFIER` | `string` | Ứng dụng sửa cuối | Hệ thống |

### 3.2. Ví dụ dữ liệu

| ID | RELATION_CODE | RELATION_NAME |
|----|---------------|---------------|
| 1 | CHA | Cha |
| 2 | ME | Mẹ |
| 3 | VO | Vợ |
| 4 | CHONG | Chồng |
| 5 | CON | Con |
| 6 | ANH_CHI_EM | Anh/Chị/Em |
| 7 | ONG_BA | Ông/Bà |
| 8 | KHAC | Khác |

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
              │     │  ✓ Được phép Lock         │     │
              │     └─────┬──────────┬──────────┘     │
              │           │          │                │
              │   API Lock│          │API Delete      │ API Unlock
              │           │          │(Xóa mềm)      │
              │           ▼          ▼                │
              │  ┌──────────────┐  ┌────────────────┐ │
              │  │  ĐÃ KHÓA    │  │  ĐÃ XÓA MỀM   │ │
              │  │ (IS_ACTIVE=0)│  │ (IS_DELETE=1)  │ │
              │  │              │  │                │ │
              │  │ ✗ Ko Update  │  │ Bản ghi vẫn   │ │
              │  │ ✗ Ko Delete  │  │ còn trong DB   │ │
              │  │ Phải Unlock  │  │                │ │
              │  │ trước        │  └────────────────┘ │
              └──┤              │                     │
                 └──────┬───────┘                     │
                        └─────────────────────────────┘
```

> **Lưu ý**: API Delete ở controller tạo **entity wrapper** `new EMR_RELATION { ID = param.ApiData }` rồi gọi Manager. Manager gọi **Truncate** (xóa mềm).

---

## 5. Luồng xử lý chi tiết

### 5.1. GET - Lấy danh sách

**Cách gọi**: `GET api/EmrRelation/Get?IS_ACTIVE=1&RELATION_CODE__EXACT=CHA`

**Tham số filter**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `ID` / `IDs` | Lọc theo ID | `?ID=1` hoặc `?IDs=1,2,3` |
| `RELATION_CODE__EXACT` | **Lọc chính xác** theo mã quan hệ | `?RELATION_CODE__EXACT=CHA` |
| `IS_ACTIVE` | Lọc trạng thái | `?IS_ACTIVE=1` |
| `KEY_WORD` | **Tìm keyword** trên CODE, NAME, CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, GROUP_CODE | `?KEY_WORD=cha` |
| `CREATOR` / `MODIFIER` | Lọc theo người tạo/sửa | `?CREATOR=admin` |
| `GROUP_CODE` | Lọc theo nhóm | `?GROUP_CODE=EMR` |
| `CREATE_TIME_FROM` / `CREATE_TIME_TO` | Khoảng thời gian | `?CREATE_TIME_FROM=1700000000` |
| `ORDER_FIELD` / `ORDER_DIRECTION` | Sắp xếp | `?ORDER_FIELD=RELATION_NAME` |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=50` |

**Factory hỗ trợ 4 kiểu input**: FilterQuery, ID, ListId, **Code** (tra cứu bằng RELATION_CODE).

### 5.2. CREATE

```
  VALIDATE:
    ✓ RELATION_CODE not empty           (CheckVerifyValidData)
    ✓ RELATION_NAME not empty           (CheckVerifyValidData)
    ✓ CODE chưa tồn tại                (CheckVerifyExistsCode)
       ▼
    ✅ INSERT → Nếu thất bại → Truncate rollback
```

### 5.3. UPDATE

```
  VALIDATE:
    ✓ Bản ghi tồn tại                  (CheckVerifyId)
    ✓ CODE + NAME not empty             (CheckVerifyValidData)
    ✓ IS_ACTIVE == 1                    (CheckVerifyIsUnlock)
    ✓ CODE unique nếu đổi              (CheckVerifyExistsCode, trừ ID hiện tại)
       ▼
    ✅ UPDATE → Nếu thất bại → rollback giá trị cũ
```

### 5.4. LOCK / UNLOCK

- **Lock**: tồn tại + IS_ACTIVE == 1 → IS_ACTIVE = 0
- **Unlock**: tồn tại + IS_ACTIVE == 0 → IS_ACTIVE = 1

### 5.5. DELETE (Truncate - xóa mềm)

**Cách gọi**: `POST api/EmrRelation/Delete` với body `{ "ApiData": 123 }`

Controller tạo entity wrapper: `new EMR_RELATION { ID = 123 }` → gọi Manager.Delete → Truncate.

```
  VALIDATE:
    ✓ Bản ghi tồn tại
    ✓ IS_ACTIVE == 1 (mở khóa)
    ✓ Constraint check (TODO - chưa implement)
       ▼
    ✅ TRUNCATE (xóa mềm - đánh dấu IS_DELETE)
```

---

## 6. Sơ đồ Validation

```
╔══════════════════════════════════════════════════════════════════════════╗
║  CREATE                                                                  ║
║    ✓ RELATION_CODE not empty          (CheckVerifyValidData)              ║
║    ✓ RELATION_NAME not empty          (CheckVerifyValidData)              ║
║    ✓ CODE chưa tồn tại               (CheckVerifyExistsCode)             ║
║        ▼                                                                 ║
║    ✅ OK → INSERT                                                         ║
╠══════════════════════════════════════════════════════════════════════════╣
║  UPDATE                                                                  ║
║    ✓ Bản ghi tồn tại                 (CheckVerifyId)                      ║
║    ✓ CODE + NAME not empty             (CheckVerifyValidData)              ║
║    ✓ IS_ACTIVE == 1                    (CheckVerifyIsUnlock)               ║
║    ✓ CODE unique nếu đổi              (CheckVerifyExistsCode)             ║
║        ▼                                                                 ║
║    ✅ OK → UPDATE                                                         ║
╠══════════════════════════════════════════════════════════════════════════╣
║  LOCK:   ✓ tồn tại + IS_ACTIVE == 1 → IS_ACTIVE = 0                     ║
║  UNLOCK: ✓ tồn tại + IS_ACTIVE == 0 → IS_ACTIVE = 1                     ║
╠══════════════════════════════════════════════════════════════════════════╣
║  DELETE (Truncate - xóa mềm)                                            ║
║    ✓ Bản ghi tồn tại                                                     ║
║    ✓ IS_ACTIVE == 1                    (phải mở khóa)                     ║
║    ✓ Constraint check                  (TODO - chưa implement)           ║
║        ▼                                                                 ║
║    ✅ OK → TRUNCATE (đánh dấu IS_DELETE)                                  ║
╚══════════════════════════════════════════════════════════════════════════╝
```

---

## 7. Sơ đồ Factory & Behavior

```
  DocumentBusinessObject                GetDocumentBusiness
  (Xử lý tạo/sửa/xóa/khóa)             (Xử lý đọc)
       │                                      │
       ├──→ CreateFactory                      └──→ GetBehaviorFactory
       │      ├─→ CreateBehaviorEv                    │
       │      └─→ CreateBhvrListEv                    ├─→ GetBhvrFilterQuery
       │                                              │    (Lọc + keyword + CODE__EXACT)
       ├──→ UpdateFactory                              │
       │      ├─→ UpdateBehaviorEv                    ├─→ GetBhvrId
       │      └─→ UpdateBhvrListEv                    │
       │                                              ├─→ GetBhvrListId
       ├──→ DeleteFactory                              │
       │      ├─→ DeleteBehaviorEv                    └─→ GetBhvrCode
       │      └─→ DeleteBhvrListEv                         (Lấy theo RELATION_CODE)
       │
       ├──→ TruncateFactory
       │      ├─→ TruncateBehaviorEv
       │      ├─→ TruncateBehaviorId
       │      ├─→ TruncateBhvrListEv
       │      └─→ TruncateBhvrListId
       │
       ├──→ LockFactory
       │      ├─→ LockBehaviorEv
       │      └─→ LockBehaviorId
       │
       └──→ UnlockFactory
              ├─→ UnlockBehaviorEv
              └─→ UnlockBehaviorId
```

---

## 8. Bảng tổng hợp API

| # | API | HTTP Method | URI | Gửi lên (Input) | Nhận về (Output) |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrRelation/Get` | Query string (filter + keyword) | `List<EMR_RELATION>` |
| 2 | Create | **POST** | `api/EmrRelation/Create` | JSON: `EMR_RELATION` | `EMR_RELATION` |
| 3 | Update | **POST** | `api/EmrRelation/Update` | JSON: `EMR_RELATION` | `EMR_RELATION` |
| 4 | Lock | **POST** | `api/EmrRelation/Lock` | JSON: `EMR_RELATION` (ID) | `EMR_RELATION` |
| 5 | Unlock | **POST** | `api/EmrRelation/Unlock` | JSON: `EMR_RELATION` (ID) | `EMR_RELATION` |
| 6 | Delete | **POST** | `api/EmrRelation/Delete` | JSON: `long` (ID) | `true` / `false` |

---

## 9. Ví dụ Request / Response

### 9.1. GET

```
GET api/EmrRelation/Get?IS_ACTIVE=1&ORDER_FIELD=RELATION_NAME
```

Response:
```json
{
  "Success": true,
  "Count": 8,
  "Data": [
    {
      "ID": 6,
      "RELATION_CODE": "ANH_CHI_EM",
      "RELATION_NAME": "Anh/Chị/Em",
      "IS_ACTIVE": 1
    },
    {
      "ID": 1,
      "RELATION_CODE": "CHA",
      "RELATION_NAME": "Cha",
      "IS_ACTIVE": 1
    },
    {
      "ID": 4,
      "RELATION_CODE": "CHONG",
      "RELATION_NAME": "Chồng",
      "IS_ACTIVE": 1
    },
    {
      "ID": 5,
      "RELATION_CODE": "CON",
      "RELATION_NAME": "Con",
      "IS_ACTIVE": 1
    }
  ]
}
```

### 9.2. GET - Tìm chính xác theo CODE

```
GET api/EmrRelation/Get?RELATION_CODE__EXACT=CHA
```

### 9.3. CREATE

```json
{
  "ApiData": {
    "RELATION_CODE": "CHAU",
    "RELATION_NAME": "Cháu"
  }
}
```

### 9.4. UPDATE

```json
{
  "ApiData": {
    "ID": 9,
    "RELATION_CODE": "CHAU",
    "RELATION_NAME": "Cháu (nội/ngoại)",
    "IS_ACTIVE": 1
  }
}
```

### 9.5. LOCK / UNLOCK / DELETE

```json
// Lock / Unlock
{ "ApiData": { "ID": 9 } }

// Delete
{ "ApiData": 9 }
```

---

## 10. Error Codes (Mã lỗi)

| Bug Code | Ý nghĩa | Khi nào xảy ra? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | CODE hoặc NAME rỗng |
| `Common__MaDaTonTaiTrenHeThong` | Mã đã tồn tại | RELATION_CODE trùng |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Update/Delete bản ghi đã Lock |
| `Common__DuLieuDangMoKhoa` | Dữ liệu đang mở khóa | Cố Unlock bản ghi đã mở |
| `Common__FactoryKhoiTaoDoiTuongThatBai` | Factory tạo đối tượng thất bại | Truyền sai kiểu dữ liệu |

---

## 11. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: CODE + NAME bắt buộc, CODE phải unique
`RELATION_CODE` và `RELATION_NAME` đều **phải có giá trị**. CODE phải **duy nhất** (không tính bản ghi đã xóa - IS_DELETE != 1).

### Quy tắc 2: Thuộc DocumentBO
Module này nằm trong **DocumentBusinessObject** - cùng nhóm với EmrAttachment, EmrMediaDocType, EmrDocumentType...

### Quy tắc 3: Delete tạo entity wrapper
Controller tạo `new EMR_RELATION { ID = param.ApiData }` trước khi gọi Manager. Đây là pattern chuẩn trong các module DocumentBO.

### Quy tắc 4: Constraint check chưa implement
`CheckVerifyConstraint` hiện **rỗng (TODO)**. Nếu có entity khác tham chiếu RELATION_CODE/RELATION_ID, hệ thống **không ngăn xóa**.

### Quy tắc 5: Phải mở khóa mới sửa/xóa
Bản ghi đã Lock (IS_ACTIVE=0) không thể Update hoặc Delete.

### Quy tắc 6: Filter hỗ trợ RELATION_CODE__EXACT
Hậu tố `__EXACT` nghĩa là lọc bằng chính xác (`==`), khác với `KEY_WORD` tìm gần đúng (`Contains`).

### Quy tắc 7: Keyword search trên nhiều field
API Get hỗ trợ `KEY_WORD` tìm trên: RELATION_CODE, RELATION_NAME, CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, GROUP_CODE.

---

## 12. So sánh các module danh mục đơn giản

| Tiêu chí | EmrMediaDocType | EmrRecordType | EmrRelation |
|-----------|-----------------|--------------|-------------|
| **Chức năng** | Loại media | Loại hồ sơ | **Loại quan hệ** |
| **Business Object** | DocumentBO | RecordBO | **DocumentBO** |
| **Field nghiệp vụ** | CODE + NAME | CODE + NAME | **CODE + NAME** |
| **Code unique** | Có | Có | **Có** |
| **Keyword search** | Không | Có | **Có** |
| **Get by Code** | Có | Có | **Có** |
| **Filter đặc biệt** | Không | Không | **RELATION_CODE__EXACT** |
| **Delete** | Xóa cứng | Xóa cứng | **Xóa mềm** (Truncate) |
| **Constraint check** | Có (DocGroup) | TODO | **TODO** |
| **View support** | Không | Có | **Có** (V_EMR_RELATION) |

> **EmrRelation rất giống EmrMediaDocType và EmrRecordType** - đều là danh mục đơn giản (CODE + NAME). Điểm khác biệt: thuộc DocumentBO, có filter `__EXACT`, và Delete là xóa mềm.

---

## 13. Lỗi thường gặp (FAQ)

### Lỗi 1: "Mã đã tồn tại trên hệ thống" khi Create
**Nguyên nhân**: RELATION_CODE trùng.
**Cách sửa**: Dùng mã khác. ExistsCode chỉ kiểm tra bản ghi chưa bị xóa (IS_DELETE != 1).

### Lỗi 2: Get trả về rỗng dù dữ liệu có trong DB
**Nguyên nhân**: Bản ghi có thể đã bị xóa mềm (IS_DELETE = 1) hoặc IS_ACTIVE = 0.
**Cách sửa**: Kiểm tra tham số filter, thử bỏ `IS_ACTIVE=1` để xem tất cả.

### Lỗi 3: RELATION_CODE__EXACT không tìm thấy
**Nguyên nhân**: `__EXACT` là so sánh **phân biệt hoa thường** (`==`).
**Cách sửa**: Đảm bảo mã truyền vào khớp chính xác (viết hoa/thường).

### Lỗi 4: "Dữ liệu đang bị khóa" khi Update
**Nguyên nhân**: IS_ACTIVE = 0.
**Cách sửa**: Gọi Unlock trước, rồi Update.

---

## 14. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrRelationController.cs              # Create, Update, Lock, Unlock, Delete
  └── EmrRelationControllerGet.cs           # Get

EMR.BusinessManager/
  ├── Manager/EmrRelationManager.cs
  └── DocumentBO/EmrRelation/               # ← DocumentBO (cùng với Attachment, MediaDocType...)
      ├── Create/
      │   ├── EmrRelationCreateFactory.cs
      │   ├── EmrRelationCreateBehaviorEv.cs
      │   └── EmrRelationCreateBehaviorListEv.cs
      ├── Update/
      │   ├── EmrRelationUpdateFactory.cs
      │   ├── EmrRelationUpdateBehaviorEv.cs
      │   └── EmrRelationUpdateBehaviorListEv.cs
      ├── Delete/
      │   ├── EmrRelationDeleteFactory.cs
      │   ├── EmrRelationDeleteBehaviorEv.cs
      │   └── EmrRelationDeleteBehaviorListEv.cs
      ├── Truncate/
      │   ├── EmrRelationTruncateFactory.cs
      │   ├── EmrRelationTruncateBehaviorEv.cs
      │   ├── EmrRelationTruncateBehaviorId.cs
      │   ├── EmrRelationTruncateBehaviorListEv.cs
      │   └── EmrRelationTruncateBehaviorListId.cs
      └── ChangeLock/
          ├── Lock/    # LockFactory, LockBehaviorEv, LockBehaviorId
          └── Unlock/  # UnlockFactory, UnlockBehaviorEv, UnlockBehaviorId

EMR.GetManager/
  ├── Manager/EmrRelationGetManager.cs
  └── GetDocumentBO/EmrRelation/Ev/         # ← GetDocumentBO
      ├── EmrRelationFilterQuery.cs              # Build LINQ + keyword + CODE__EXACT
      ├── EmrRelationGetBehaviorFactory.cs        # 4 behaviors: FQ, Id, ListId, Code
      ├── EmrRelationGetBehaviorFilterQuery.cs
      ├── EmrRelationGetBehaviorId.cs
      ├── EmrRelationGetBehaviorListId.cs
      └── EmrRelationGetBehaviorCode.cs           # Tra cứu bằng RELATION_CODE

EMR.CheckBusiness/EmrRelation/
  ├── EmrRelationCheckVerifyValidData.cs    # CODE + NAME required
  ├── EmrRelationCheckVerifyId.cs
  ├── EmrRelationCheckVerifyExistsCode.cs   # CODE unique (trừ IS_DELETE = 1)
  ├── EmrRelationCheckVerifyIsLock.cs
  ├── EmrRelationCheckVerifyIsUnlock.cs
  └── EmrRelationCheckVerifyConstraint.cs   # TODO - chưa implement

EMR.DAO/EmrRelation/
  ├── EmrRelationDAO.cs
  ├── EmrRelationDAOPlus_Full.cs            # GetView, GetViewById, GetViewByCode
  ├── EmrRelationDAOPlus_Full_NoCode.cs
  ├── EmrRelationDAOPlus_Full_NoView.cs     # GetByCode, GetDicByCode, ExistsCode
  ├── EmrRelationCreate.cs
  ├── EmrRelationUpdate.cs
  ├── EmrRelationGet.cs
  ├── EmrRelationDelete.cs
  ├── EmrRelationTruncate.cs
  ├── EmrRelationCheck.cs
  └── EmrRelationCheckExistsCode.cs

EMR.DAO/StagingObject/EmrRelationSO.cs
EMR.EFMODEL/DataModels/EMR_RELATION.cs
EMR.Filter/EmrRelationFilter.cs             # Có RELATION_CODE__EXACT
EMR.URI/EmrRelation.cs
```
