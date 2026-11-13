# Tài Liệu Nghiệp Vụ - EmrSignTempController

## Quản lý mẫu ký số (Signing Template) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_SIGN_TEMP** là bảng **mẫu ký** (Signing Template) - định nghĩa **quy trình ký** cho từng loại tài liệu. Mỗi mẫu ký quy định **ai ký, ký theo thứ tự nào**. Khi tạo bệnh án mới, hệ thống dựa vào mẫu ký để tự động tạo danh sách người cần ký.

> **Ví dụ dễ hiểu**: Giống như "mẫu quy trình phê duyệt" trong công ty. Ví dụ: mẫu "Đề xuất mua hàng" quy định phải qua 3 bước: Nhân viên → Trưởng phòng → Giám đốc. Module **EmrSignTemp** quản lý "mẫu quy trình" đó, còn **EmrSignOrder** quản lý "từng bước trong quy trình".

### Controller này có bao nhiêu API?

Tổng cộng **6 API**:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách mẫu ký |
| **Tạo mới** | CreateBySdo | Tạo mẫu ký **kèm danh sách người ký** (SDO) |
| **Cập nhật** | UpdateBySdo | Sửa mẫu ký **kèm thay đổi danh sách ký** (SDO) |
| **Khóa/Mở** | Lock | Khóa mẫu ký |
| | Unlock | Mở khóa mẫu ký |
| **Xóa** | Delete | Xóa mẫu ký |

### Điểm đặc biệt

1. **Create/Update dùng SDO**: `EmrSignTempSDO` bao gồm thông tin mẫu + **danh sách SignOrders** → tạo/cập nhật cả mẫu ký lẫn thứ tự ký trong 1 lần gọi
2. **Entity đơn giản**: EMR_SIGN_TEMP chỉ có CODE + NAME, nhưng kèm theo collection EMR_SIGN_ORDER
3. **Thuộc SignTempBO**: Có Business Object riêng (`SignTempBO`)
4. **SIGN_TEMP_CODE unique**: Mã mẫu ký phải duy nhất
5. **Duplicate check trên SignOrders**: Không cho phép trùng SIGNER_ID hoặc NUM_ORDER
6. **Update SDO = Xóa SignOrders cũ + Tạo mới**: Khi update, hệ thống xóa tất cả SignOrder cũ rồi tạo lại từ SDO
7. **Delete kiểm tra Creator**: Chỉ người tạo mới được xóa mẫu ký

---

## 2. Sơ đồ Entity Relationship

```
┌──────────────────────┐       ┌────────────────────────────┐       ┌──────────────────────┐
│  EMR_SIGN_TEMP       │       │  EMR_SIGN_ORDER            │       │  EMR_SIGNER          │
│  (Mẫu ký)            │       │  (Thứ tự ký trong mẫu)    │       │  (Người ký)          │
├──────────────────────┤       ├────────────────────────────┤       ├──────────────────────┤
│ PK  ID               │──┐    │ PK  ID                     │    ┌──│ PK  ID               │
│ UQ  SIGN_TEMP_CODE   │  │    │ FK  SIGN_TEMP_ID           │    │  │ UQ  LOGINNAME        │
│     SIGN_TEMP_NAME   │  └──>│ FK  SIGNER_ID (nullable)───┼────┘  │     USERNAME         │
│     IS_ACTIVE        │ 1   N│     NUM_ORDER              │ N   1│     TITLE            │
│     IS_DELETE        │       │     IS_PATIENT_SIGN        │       │     DEPARTMENT_NAME  │
│     ...audit fields  │       │     IS_ACTIVE              │       └──────────────────────┘
└──────────────────────┘       └────────────────────────────┘

Ví dụ: Mẫu ký "Bệnh án nội khoa"
  EMR_SIGN_TEMP: CODE="BA_NOI_KHOA", NAME="Bệnh án nội khoa"
    ├── SIGN_ORDER: NUM_ORDER=1, SIGNER_ID=1  (BS điều trị)
    ├── SIGN_ORDER: NUM_ORDER=2, SIGNER_ID=2  (Trưởng khoa)
    └── SIGN_ORDER: NUM_ORDER=3, IS_PATIENT_SIGN=1 (Bệnh nhân)
```

---

## 3. Data Model

### 3.1. EMR_SIGN_TEMP - Bảng mẫu ký

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng (PK) | Tự động |
| `SIGN_TEMP_CODE` | `string` | **Mã mẫu ký** (UNIQUE) | **Có** |
| `SIGN_TEMP_NAME` | `string` | **Tên mẫu ký** | **Có** |
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = khóa | Mặc định 1 |
| `IS_DELETE` | `short?` | `1` = đã xóa | Mặc định null |
| `GROUP_CODE` | `string` | Mã nhóm | Không |
| `CREATE_TIME` / `MODIFY_TIME` | `long?` | Thời gian (**CREATE_TIME không sửa được**) | Hệ thống |
| `CREATOR` / `MODIFIER` | `string` | Người tạo/sửa (**CREATOR không sửa được**) | Hệ thống |
| `APP_CREATOR` / `APP_MODIFIER` | `string` | Ứng dụng (**APP_CREATOR không sửa được**) | Hệ thống |

### 3.2. EmrSignTempSDO - Dùng cho CreateBySdo / UpdateBySdo

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `SignTempId` | `long?` | ID mẫu ký (chỉ dùng cho Update) | Update: **Có** |
| `SignTempCode` | `string` | Mã mẫu ký | **Có** |
| `SignTempName` | `string` | Tên mẫu ký | **Có** |
| `SignOrders` | `List<EmrSignOrderSDO>` | **Danh sách người ký + thứ tự** | **Có** (≥ 1 phần tử) |

### 3.3. EmrSignOrderSDO - Từng vị trí ký trong SDO

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `SignerId` | `long?` | ID người ký | **Có nếu** IsPatientSign = false |
| `NumOrder` | `long` | Thứ tự ký (1, 2, 3...) | **Có** (> 0) |
| `IsPatientSign` | `bool` | Vị trí bệnh nhân ký? | **Có nếu** SignerId = null |

**Quy tắc**: Mỗi vị trí ký phải có **đúng 1 trong 2**: `SignerId` (nhân viên ký) HOẶC `IsPatientSign = true` (bệnh nhân ký). Không được cả 2 cùng có hoặc cùng null.

---

## 4. Luồng xử lý chi tiết

### 4.1. GET - Lấy danh sách mẫu ký

**Cách gọi**: `GET api/EmrSignTemp/Get?IS_ACTIVE=1&KEY_WORD=noi_khoa`

**Tham số filter**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `ID` / `IDs` | Lọc theo ID | `?ID=1` |
| `IS_ACTIVE` | Lọc trạng thái | `?IS_ACTIVE=1` |
| `KEY_WORD` | Tìm trên CODE, NAME, CREATOR, MODIFIER, GROUP_CODE, APP_CREATOR, APP_MODIFIER | `?KEY_WORD=noi_khoa` |
| `CREATOR` / `MODIFIER` | Lọc theo người tạo/sửa | `?CREATOR=admin` |
| `GROUP_CODE` | Lọc theo nhóm | `?GROUP_CODE=EMR` |
| `CREATE_TIME_FROM` / `CREATE_TIME_TO` | Khoảng thời gian | |
| `ORDER_FIELD` / `ORDER_DIRECTION` | Sắp xếp | `?ORDER_FIELD=SIGN_TEMP_NAME` |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=20` |

### 4.2. CreateBySdo - Tạo mẫu ký kèm danh sách người ký

**Cách gọi**: `POST api/EmrSignTemp/CreateBySdo`

```
Client          Controller       Manager       SignTempBizObj CreateFactory   BhvrSDO          Validation        DAO            Database
  │                 │                │              │              │              │                │              │                │
  │ POST /CreateBySdo               │              │              │              │                │              │                │
  │ {EmrSignTempSDO}│                │              │              │              │                │              │                │
  │────────────────>│───────────────>│─────────────>│─────────────>│              │                │              │                │
  │                 │                │              │  BhvrSDO     │              │                │              │                │
  │                 │                │              │<─────────────│              │                │              │                │
  │                 │                │              │──────────────────────────>│                │              │                │
  │                 │                │              │              │              │ VALIDATE:      │              │                │
  │                 │                │              │              │              │───────────────>│              │                │
  │                 │                │              │              │              │  ✓ SignTempCode not empty     │                │
  │                 │                │              │              │              │  ✓ SignTempName not empty     │                │
  │                 │                │              │              │              │  ✓ SignOrders not null/empty  │                │
  │                 │                │              │              │              │  ✓ Mỗi order: NumOrder > 0   │                │
  │                 │                │              │              │              │  ✓ Mỗi order: SignerId XOR    │                │
  │                 │                │              │              │              │    IsPatientSign              │                │
  │                 │                │              │              │              │  ✓ CODE chưa tồn tại         │                │
  │                 │                │              │              │              │  ✓ Không trùng SIGNER_ID      │                │
  │                 │                │              │              │              │  ✓ Không trùng NUM_ORDER      │                │
  │                 │                │              │              │              │                │              │                │
  │                 │                │              │              │              │ STEP 1: Tạo EMR_SIGN_TEMP    │                │
  │                 │                │              │              │              │────────────────────────────>│  INSERT TEMP   │
  │                 │                │              │              │              │                │              │───────────────>│
  │                 │                │              │              │              │                │              │  success       │
  │                 │                │              │              │              │                │              │<───────────────│
  │                 │                │              │              │              │                │              │                │
  │                 │                │              │              │              │ STEP 2: Tạo EMR_SIGN_ORDER   │                │
  │                 │                │              │              │              │  Map SDO → entities          │                │
  │                 │                │              │              │              │  Gán SIGN_TEMP_ID            │                │
  │                 │                │              │              │              │────────────────────────────>│  INSERT ORDERS │
  │                 │                │              │              │              │                │              │───────────────>│
  │                 │                │              │              │              │                │              │  success       │
  │                 │                │              │              │              │                │              │<───────────────│
  │                 │                │              │              │              │                │              │                │
  │  ApiResult {Data: EMR_SIGN_TEMP}│              │              │              │                │              │                │
  │<────────────────│                │              │              │              │                │              │                │
```

### 4.3. UpdateBySdo - Cập nhật mẫu ký + thay thế danh sách ký

**Cách gọi**: `POST api/EmrSignTemp/UpdateBySdo`

```
  VALIDATE:
    ✓ SignTempCode, SignTempName not empty
    ✓ SignOrders not null/empty + valid
    ✓ SignTempId tồn tại + chưa xóa     (CheckVerifyId)
    ✓ IS_ACTIVE == 1                     (CheckVerifyIsUnlock)
    ✓ CODE unique trừ ID hiện tại        (CheckVerifyExistsCode)
    ✓ Không trùng SIGNER_ID              (CheckVerifyDuplicate)
    ✓ Không trùng NUM_ORDER              (CheckVerifyDuplicate)
       ▼
    STEP 1: UPDATE EMR_SIGN_TEMP (CODE, NAME)
    STEP 2: DELETE tất cả SIGN_ORDER cũ (theo SIGN_TEMP_ID)
    STEP 3: CREATE SIGN_ORDER mới từ SDO
```

> **Quan trọng**: Update SDO **xóa hết SignOrder cũ rồi tạo lại**. Không phải merge/patch.

### 4.4. LOCK / UNLOCK

- **Lock**: tồn tại + IS_ACTIVE == 1 → IS_ACTIVE = 0
- **Unlock**: tồn tại + IS_ACTIVE == 0 → IS_ACTIVE = 1

### 4.5. DELETE

**Cách gọi**: `POST api/EmrSignTemp/Delete` với `{ "ApiData": 123 }`

```
  VALIDATE:
    ✓ Bản ghi tồn tại + chưa xóa
    ✓ IS_ACTIVE == 1 (mở khóa)
    ✓ CREATOR == người đang đăng nhập    (CheckVerifyIsCreator!)
    ✓ Constraint check                   (TODO)
       ▼
    ✅ Soft delete (IS_DELETE = 1)
```

> **Đặc biệt**: Chỉ **người tạo** mới được xóa mẫu ký.

---

## 5. Sơ đồ Validation

```
╔══════════════════════════════════════════════════════════════════════════╗
║  CreateBySdo (EmrSignTempSDO)                                            ║
║                                                                          ║
║  Bước 1: Validate mẫu ký                                                ║
║    ✓ SignTempCode not empty                                               ║
║    ✓ SignTempName not empty                                               ║
║    ✓ CODE chưa tồn tại               (CheckVerifyExistsCode)             ║
║                                                                          ║
║  Bước 2: Validate danh sách ký                                           ║
║    ✓ SignOrders not null + ≥ 1 phần tử                                    ║
║    ✓ Mỗi order: NumOrder > 0                                             ║
║    ✓ Mỗi order: SignerId XOR IsPatientSign (phải có đúng 1)             ║
║    ✓ Không trùng SIGNER_ID            (CheckVerifyDuplicate)             ║
║      → Lỗi: "Một tài khoản được thiết lập ký hai lần"                   ║
║    ✓ Không trùng NUM_ORDER            (CheckVerifyDuplicate)             ║
║      → Lỗi: "Tồn tại số thứ tự ký trùng nhau"                          ║
║        ▼                                                                 ║
║    ✅ OK → INSERT SIGN_TEMP + INSERT SIGN_ORDERs                          ║
╠══════════════════════════════════════════════════════════════════════════╣
║  UpdateBySdo                                                             ║
║    ✓ Tất cả validation của Create                                         ║
║    ✓ SignTempId tồn tại + chưa xóa    (CheckVerifyId)                     ║
║    ✓ IS_ACTIVE == 1                    (CheckVerifyIsUnlock)               ║
║    ✓ CODE unique trừ ID hiện tại                                          ║
║        ▼                                                                 ║
║    ✅ OK → UPDATE TEMP + DELETE OLD ORDERS + INSERT NEW ORDERS            ║
╠══════════════════════════════════════════════════════════════════════════╣
║  LOCK:   ✓ tồn tại + IS_ACTIVE == 1 → IS_ACTIVE = 0                     ║
║  UNLOCK: ✓ tồn tại + IS_ACTIVE == 0 → IS_ACTIVE = 1                     ║
╠══════════════════════════════════════════════════════════════════════════╣
║  DELETE (Soft delete)                                                    ║
║    ✓ Tồn tại + mở khóa                                                   ║
║    ✓ CREATOR == người đang đăng nhập   (CheckVerifyIsCreator)            ║
║    ✓ Constraint check                  (TODO)                            ║
║        ▼                                                                 ║
║    ✅ OK → IS_DELETE = 1                                                  ║
╚══════════════════════════════════════════════════════════════════════════╝
```

---

## 6. Bảng tổng hợp API

| # | API | HTTP | URI | Input | Output |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrSignTemp/Get` | Filter query | `List<EMR_SIGN_TEMP>` |
| 2 | **CreateBySdo** | **POST** | `api/EmrSignTemp/CreateBySdo` | `EmrSignTempSDO` | `EMR_SIGN_TEMP` |
| 3 | **UpdateBySdo** | **POST** | `api/EmrSignTemp/UpdateBySdo` | `EmrSignTempSDO` | `EMR_SIGN_TEMP` |
| 4 | Lock | **POST** | `api/EmrSignTemp/Lock` | `EMR_SIGN_TEMP` (ID) | `EMR_SIGN_TEMP` |
| 5 | Unlock | **POST** | `api/EmrSignTemp/Unlock` | `EMR_SIGN_TEMP` (ID) | `EMR_SIGN_TEMP` |
| 6 | Delete | **POST** | `api/EmrSignTemp/Delete` | `long` (ID) | `true` / `false` |

> **Lưu ý**: Create/Update dùng `EmrSignTempSDO` (tên API là `CreateBySdo`/`UpdateBySdo`), Lock/Unlock dùng entity, Delete dùng long.

---

## 7. Ví dụ Request / Response

### 7.1. GET

```
GET api/EmrSignTemp/Get?IS_ACTIVE=1&ORDER_FIELD=SIGN_TEMP_NAME
```

Response:
```json
{
  "Success": true,
  "Count": 2,
  "Data": [
    {
      "ID": 1,
      "SIGN_TEMP_CODE": "BA_NOI_KHOA",
      "SIGN_TEMP_NAME": "Bệnh án nội khoa",
      "IS_ACTIVE": 1,
      "CREATOR": "admin"
    },
    {
      "ID": 2,
      "SIGN_TEMP_CODE": "BA_NGOAI_KHOA",
      "SIGN_TEMP_NAME": "Bệnh án ngoại khoa",
      "IS_ACTIVE": 1,
      "CREATOR": "admin"
    }
  ]
}
```

### 7.2. CreateBySdo - Tạo mẫu ký mới

```json
{
  "ApiData": {
    "SignTempCode": "BA_SAN_KHOA",
    "SignTempName": "Bệnh án sản khoa",
    "SignOrders": [
      {
        "SignerId": 1,
        "NumOrder": 1,
        "IsPatientSign": false
      },
      {
        "SignerId": 3,
        "NumOrder": 2,
        "IsPatientSign": false
      },
      {
        "SignerId": null,
        "NumOrder": 3,
        "IsPatientSign": true
      }
    ]
  }
}
```

**Giải thích**: Tạo mẫu "Bệnh án sản khoa" với 3 vị trí ký:
1. Người ký ID=1 ký trước
2. Người ký ID=3 ký thứ hai
3. **Bệnh nhân** ký cuối cùng

### 7.3. UpdateBySdo - Sửa mẫu ký (thay đổi danh sách ký)

```json
{
  "ApiData": {
    "SignTempId": 3,
    "SignTempCode": "BA_SAN_KHOA",
    "SignTempName": "Bệnh án sản khoa - Cập nhật",
    "SignOrders": [
      {
        "SignerId": 1,
        "NumOrder": 1,
        "IsPatientSign": false
      },
      {
        "SignerId": 5,
        "NumOrder": 2,
        "IsPatientSign": false
      }
    ]
  }
}
```

> **Lưu ý**: Danh sách SignOrders **thay thế hoàn toàn** SignOrder cũ. Ví dụ trên bỏ vị trí bệnh nhân ký + đổi người ký thứ 2.

### 7.4. Lock / Unlock / Delete

```json
// Lock / Unlock
{ "ApiData": { "ID": 3 } }

// Delete
{ "ApiData": 3 }
```

---

## 8. Error Codes

| Bug Code | Ý nghĩa | Khi nào? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | CODE/NAME rỗng, SignOrders null/empty |
| `EmrSignTemp__MaMauDaTonTai` | Mã mẫu đã tồn tại | SIGN_TEMP_CODE trùng |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Update/Delete bản ghi đã Lock |
| `Common__DuLieuDoNguoiKhacTao` | Dữ liệu do người khác tạo | Delete bởi người không phải CREATOR |
| `EmrSignTemp__TaoThatBai` | Tạo thất bại | INSERT DB lỗi |
| `EmrSignTemp__SuaThatBai` | Sửa thất bại | UPDATE DB lỗi |

---

## 9. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: CODE + NAME bắt buộc, CODE unique
`SIGN_TEMP_CODE` và `SIGN_TEMP_NAME` **phải có giá trị**. CODE phải **duy nhất**.

### Quy tắc 2: Create/Update dùng SDO (kèm SignOrders)
Không dùng entity trực tiếp cho Create/Update. SDO bao gồm thông tin mẫu + **danh sách thứ tự ký**. Hệ thống tạo/cập nhật cả 2 bảng (SIGN_TEMP + SIGN_ORDER) trong 1 lần.

### Quy tắc 3: Update SDO = Xóa cũ + Tạo mới
Khi UpdateBySdo, hệ thống **xóa tất cả SignOrder cũ** rồi **tạo lại từ SDO**. Không phải merge/patch.

### Quy tắc 4: SignOrder validation
- `NumOrder > 0` (bắt buộc)
- `SignerId` XOR `IsPatientSign` (phải có đúng 1)
- Không trùng `SignerId` trong cùng mẫu
- Không trùng `NumOrder` trong cùng mẫu

### Quy tắc 5: Chỉ CREATOR mới được Delete
Khác với các module khác, Delete kiểm tra **CheckVerifyIsCreator** → chỉ người tạo mẫu ký mới có quyền xóa.

### Quy tắc 6: Delete = Soft delete
API Delete đánh dấu `IS_DELETE = 1` (xóa mềm), không phải xóa cứng.

### Quy tắc 7: Thuộc SignTempBO
Module thuộc **SignTempBusinessObject** - cùng nhóm với EmrSignOrder.

### Quy tắc 8: Mẫu ký → EMR_SIGN
Khi tạo bệnh án mới, hệ thống dùng mẫu ký (SignTemp + SignOrder) để **tự động tạo EMR_SIGN** tương ứng. SignTemp là "khuôn mẫu", EMR_SIGN là "thực tế".

---

## 10. Mối quan hệ trong hệ thống ký số

```
  EMR_SIGN_TEMP (Mẫu ký)           ──────→  EMR_SIGN (Ký thực tế trên BA)
       │                                          │
       │ 1:N                                      │ 1:N
       ▼                                          ▼
  EMR_SIGN_ORDER (Thứ tự ký mẫu)          (Mỗi SIGN = 1 người ký)
       │
       │ N:1
       ▼
  EMR_SIGNER (Người ký)
       │
       │ 1:N
       ▼
  EMR_SIGNER_FLOW (Gán vào luồng)

  Luồng tạo bệnh án:
  1. Admin tạo SIGN_TEMP (mẫu) + SIGN_ORDER (thứ tự)  ← Module này
  2. BS tạo bệnh án (EMR_DOCUMENT)
  3. Hệ thống dựa vào mẫu → tạo EMR_SIGN cho từng người
  4. Từng người ký theo thứ tự
```

---

## 11. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrSignTempController.cs              # CreateBySdo, UpdateBySdo, Lock, Unlock, Delete
  └── EmrSignTempControllerGet.cs           # Get

EMR.BusinessManager/
  ├── Manager/EmrSignTempManager.cs
  └── SignTempBO/EmrSignTemp/               # ← SignTempBO
      ├── SignTempBusinessObject.cs
      ├── Create/
      │   ├── EmrSignTempCreateFactory.cs
      │   ├── EmrSignTempCreateBehaviorEv.cs
      │   ├── EmrSignTempCreateBehaviorListEv.cs
      │   └── EmrSignTempCreateBehaviorSDO.cs      # ← SDO: tạo TEMP + ORDERS
      ├── Update/
      │   ├── EmrSignTempUpdateFactory.cs
      │   ├── EmrSignTempUpdateBehaviorEv.cs
      │   ├── EmrSignTempUpdateBehaviorListEv.cs
      │   └── EmrSignTempUpdateBehaviorSDO.cs      # ← SDO: update TEMP + replace ORDERS
      ├── Delete/
      │   ├── EmrSignTempDeleteFactory.cs
      │   ├── EmrSignTempDeleteBehaviorEv.cs       # Kiểm tra IsCreator
      │   └── EmrSignTempDeleteBehaviorListEv.cs
      ├── Truncate/
      │   ├── EmrSignTempTruncateFactory.cs
      │   ├── EmrSignTempTruncateBehaviorEv.cs
      │   ├── EmrSignTempTruncateBehaviorId.cs
      │   ├── EmrSignTempTruncateBehaviorListEv.cs
      │   └── EmrSignTempTruncateBehaviorListId.cs
      └── ChangeLock/
          ├── Lock/    # LockFactory, BehaviorEv, BehaviorId
          └── Unlock/  # UnlockFactory, BehaviorEv, BehaviorId

EMR.GetManager/
  ├── Manager/EmrSignTempGetManager.cs
  └── GetSignTempBO/EmrSignTemp/Ev/
      ├── EmrSignTempFilterQuery.cs
      ├── EmrSignTempGetBehaviorFactory.cs  # 4 behaviors: FQ, Id, ListId, Code
      ├── EmrSignTempGetBehaviorFilterQuery.cs
      ├── EmrSignTempGetBehaviorId.cs
      ├── EmrSignTempGetBehaviorListId.cs
      └── EmrSignTempGetBehaviorCode.cs     # Tra cứu bằng SIGN_TEMP_CODE

EMR.CheckBusiness/EmrSignTemp/
  ├── EmrSignTempCheckVerifyValidData.cs    # CODE + NAME + SignOrders validation
  ├── EmrSignTempCheckVerifyExistsCode.cs   # CODE unique + VerifyPlus (trả creator)
  ├── EmrSignTempCheckVerifyId.cs
  ├── EmrSignTempCheckVerifyCode.cs
  ├── EmrSignTempCheckVerifyIsCreator.cs    # Chỉ creator mới xóa được
  ├── EmrSignTempCheckVerifyIsLock.cs
  ├── EmrSignTempCheckVerifyIsUnlock.cs
  └── EmrSignTempCheckVerifyConstraint.cs   # TODO

EMR.DAO/EmrSignTemp/
  ├── EmrSignTempDAO.cs + DAOPlus_Full_NoView.cs
  ├── EmrSignTempCreate.cs, Update.cs, Delete.cs, Truncate.cs
  ├── EmrSignTempGet.cs, GetByCode.cs, GetDicByCode.cs
  ├── EmrSignTempCheck.cs, CheckExistsCode.cs
  └── EmrSignTempSO.cs (StagingObject)

EMR.SDO/EmrSignTempSDO.cs                  # SDO: SignTempCode + SignTempName + SignOrders
EMR.SDO/EmrSignOrderSDO.cs                 # SDO: SignerId + NumOrder + IsPatientSign
EMR.Filter/EmrSignTempFilter.cs
```
