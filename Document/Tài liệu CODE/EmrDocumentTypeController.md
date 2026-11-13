# Tài Liệu Nghiệp Vụ - EmrDocumentTypeController

## Quản lý loại tài liệu (Document Type) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_DOCUMENT_TYPE** là bảng **danh mục loại tài liệu** trong hệ thống bệnh án điện tử. Mỗi bản ghi định nghĩa 1 loại tài liệu (ví dụ: "Toa thuốc", "Phiếu theo dõi", "Biên bản hội chẩn"...) kèm các cấu hình liên quan đến ký số, hiển thị, quyền bệnh nhân.

> **Ví dụ dễ hiểu**: Giống như bảng "Loại văn bản" trong hệ thống văn phòng - mỗi loại có mã, tên, và các quy tắc riêng (có cần ký không, ai ký, hiển thị zoom bao nhiêu...). Khi tạo tài liệu mới (EMR_DOCUMENT), phải chọn 1 loại từ danh mục này.

### Controller này có bao nhiêu API?

Tổng cộng **6 API**, cấu trúc CRUD danh mục chuẩn:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách loại tài liệu (filter, keyword, phân trang) |
| **Tạo mới** | Create | Thêm loại tài liệu mới vào danh mục |
| **Cập nhật** | Update | Sửa thông tin loại tài liệu |
| **Khóa/Mở** | Lock | Khóa loại tài liệu |
| | Unlock | Mở khóa loại tài liệu |
| **Xóa** | Delete | Xóa loại tài liệu (Truncate - xóa cứng) |

### Điểm đặc biệt

1. **Nhiều field cấu hình**: Entity có nhiều flag boolean cấu hình cho việc ký số, hiển thị, quyền bệnh nhân
2. **Hằng số ID hệ thống**: Có các ID cố định cho loại tài liệu hệ thống (Toa thuốc = 3, Phiếu theo dõi = 7...)
3. **CODE + NAME bắt buộc**: `DOCUMENT_TYPE_CODE` phải unique, `DOCUMENT_TYPE_NAME` bắt buộc
4. **DenyUpdate**: CREATOR, APP_CREATOR, CREATE_TIME không sửa được
5. **Hỗ trợ View**: Có V_EMR_DOCUMENT_TYPE (database view) cho truy vấn

---

## 2. Sơ đồ Entity Relationship

```
┌──────────────────────────┐        ┌──────────────────────┐
│  EMR_DOCUMENT_TYPE       │        │   EMR_DOCUMENT       │
│  (Loại tài liệu - DM)   │        │   (Tài liệu thực)    │
├──────────────────────────┤        ├──────────────────────┤
│ PK  ID                   │──┐     │ PK  ID               │
│     DOCUMENT_TYPE_CODE   │  │     │ FK  DOCUMENT_TYPE_ID │
│     DOCUMENT_TYPE_NAME   │  └───>│     DOCUMENT_NAME    │
│     IS_MULTI_SIGN        │  1   N│     ...               │
│     IS_SIGN_PARALLEL     │        │                      │
│     IS_MANDATORY         │        │                      │
│     PATIENT_MUST_SIGN    │        │                      │
│     ...                  │        │                      │
└──────────────────────────┘        └──────────────────────┘

Quan hệ:
  1 Loại tài liệu ──(có nhiều)──> Tài liệu (EMR_DOCUMENT)

  Ví dụ:
  "Toa thuốc" (ID=3) → Toa thuốc của BN Nguyễn A, Toa thuốc của BN Trần B...
  "Phiếu theo dõi" (ID=7) → Phiếu TD ngày 1, Phiếu TD ngày 2...
```

---

## 3. Data Model

### 3.1. EMR_DOCUMENT_TYPE - Bảng danh mục loại tài liệu

**Nhóm field cơ bản:**

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng | Tự động |
| `DOCUMENT_TYPE_CODE` | `string` | Mã loại tài liệu (**phải duy nhất**) | **Có** |
| `DOCUMENT_TYPE_NAME` | `string` | Tên loại tài liệu | **Có** |
| `NUM_ORDER` | `long?` | Thứ tự hiển thị | Không |

**Nhóm field cấu hình ký số:**

| Field | Type | Mô tả | Ý nghĩa giá trị |
|---|---|---|---|
| `IS_MULTI_SIGN` | `short?` | Cho phép nhiều người ký | `1` = có |
| `IS_SIGN_PARALLEL` | `short?` | Cho phép ký song song | `1` = có |
| `PATIENT_MUST_SIGN` | `short?` | Bệnh nhân bắt buộc ký | `1` = có |
| `PATIENT_SIGNATURE_DISPLAY_TYPE` | `long?` | Kiểu hiển thị chữ ký BN | Mã kiểu hiển thị |
| `SIGNER_EXCEPTION_LOGINNAME` | `string` | Người ký ngoại lệ | Danh sách loginname |

**Nhóm field cấu hình nghiệp vụ:**

| Field | Type | Mô tả | Ý nghĩa giá trị |
|---|---|---|---|
| `IS_HAS_ONE` | `short?` | Quan hệ 1-1 với treatment | `1` = mỗi treatment chỉ có 1 tài liệu loại này |
| `IS_SYSTEM` | `short?` | Loại tài liệu hệ thống | `1` = hệ thống tạo sẵn, không nên xóa |
| `IS_MANDATORY` | `short?` | Bắt buộc phải có | `1` = bệnh án phải có loại TL này |
| `IS_REQUIRED_TO_COMPLETE` | `short?` | Bắt buộc hoàn thành | `1` = phải hoàn thành trước khi đóng BA |
| `IS_ALLOW_DUPLICATE_HIS_CODE` | `short?` | Cho phép trùng mã HIS | `1` = có |
| `IS_ALLOW_PATIENT_ISSUE` | `short?` | Bệnh nhân được yêu cầu | `1` = BN có thể yêu cầu TL này |
| `IS_MEDICAL_PAYMENT_EVIDENCE` | `short?` | Chứng từ thanh toán y tế | `1` = có |
| `MUST_CANCEL_BEFORE_DELETE` | `short?` | Phải hủy trước khi xóa | `1` = có |
| `IS_WARNING_CHANGE_DEPARTMENT` | `short?` | Cảnh báo khi đổi khoa | `1` = có |
| `VIEW_ZOOM_PERCENT` | `long?` | Phần trăm zoom khi xem | Giá trị % (100 = 100%) |

**Nhóm field audit (hệ thống tự gán):**

| Field | Type | Mô tả | Sửa được? |
|---|---|---|---|
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = khóa | Có (qua Lock/Unlock) |
| `IS_DELETE` | `short?` | `1` = đã xóa | Có (qua Delete) |
| `GROUP_CODE` | `string` | Mã nhóm | Có |
| `CREATE_TIME` | `long?` | Thời gian tạo | **Không** |
| `MODIFY_TIME` | `long?` | Thời gian sửa cuối | Tự động |
| `CREATOR` | `string` | Người tạo | **Không** |
| `MODIFIER` | `string` | Người sửa cuối | Tự động |
| `APP_CREATOR` | `string` | Ứng dụng tạo | **Không** |
| `APP_MODIFIER` | `string` | Ứng dụng sửa cuối | Tự động |

### 3.2. Hằng số ID hệ thống

Một số loại tài liệu có **ID cố định** được hard-code trong hệ thống:

| ID | Constant | Ý nghĩa |
|---|---|---|
| 3 | `ID__PRESCRIPTION` | Toa thuốc |
| 7 | `ID__TRACKING` | Phiếu theo dõi |
| 8 | `ID__CARE` | Phiếu chăm sóc |
| 9 | `ID__INFUSION` | Phiếu truyền dịch |
| 10 | `ID__DHST` | Dấu hiệu sinh tồn |
| 11 | `ID__MEDI_REACT` | Phản ứng thuốc |
| 17 | `ID__DEBATE` | Biên bản hội chẩn |
| 21 | `ID__SERVICE_ASSIGN` | Chỉ định dịch vụ |
| 22 | `ID__SERVICE_RESULT` | Kết quả dịch vụ |
| 99 | `ID__TRANSFUSION` | Phiếu truyền máu |

> **Lưu ý**: Các loại tài liệu hệ thống (`IS_SYSTEM = 1`) **không nên xóa** vì nhiều nơi trong code tham chiếu đến ID cố định.

### 3.3. EmrDocumentTypeFilter - Filter dùng cho Get

| Field | Type | Mô tả |
|---|---|---|
| `DOCUMENT_TYPE_CODE__EXACT` | `string` | Lọc chính xác theo mã loại |
| `IS_ALLOW_PATIENT_ISSUE` | `bool?` | Lọc loại TL bệnh nhân được yêu cầu |
| `KEY_WORD` | `string` | Tìm kiếm trong CODE và NAME |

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
              │           │          │(Truncate)      │
              │           ▼          ▼                │
              │  ┌──────────────┐  ┌────────────────┐ │
              │  │  ĐÃ KHÓA    │  │  ĐÃ XÓA       │ │
              │  │ (IS_ACTIVE=0)│  │  (xóa cứng    │ │
              │  │              │  │   khỏi DB)     │ │
              │  │ ✗ Ko Update  │  │                │ │
              │  │ ✗ Ko Delete  │  │                │ │
              │  │ Phải Unlock  │  │                │ │
              │  │ trước        │  │                │ │
              └──┤              │  └────────────────┘ │
                 └──────┬───────┘                     │
                        └─────────────────────────────┘
```

---

## 5. Luồng xử lý chi tiết từng API

### 5.1. GET - Lấy danh sách loại tài liệu

**Cách gọi**: `GET api/EmrDocumentType/Get?KEY_WORD=toa&IS_ACTIVE=1`

**Tham số filter**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `DOCUMENT_TYPE_CODE__EXACT` | Tìm chính xác theo mã | `?DOCUMENT_TYPE_CODE__EXACT=PRESCRIPTION` |
| `IS_ALLOW_PATIENT_ISSUE` | Lọc loại BN được yêu cầu | `?IS_ALLOW_PATIENT_ISSUE=true` |
| `KEY_WORD` | Tìm trong CODE + NAME | `?KEY_WORD=toa` |
| `IS_ACTIVE` | Lọc trạng thái | `?IS_ACTIVE=1` |
| `ID` / `IDs` | Lọc theo ID | `?IDs=3,7,8` |
| `ORDER_FIELD` / `ORDER_DIRECTION` | Sắp xếp | `?ORDER_FIELD=NUM_ORDER&ORDER_DIRECTION=ASC` |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=50` |

---

### 5.2. CREATE - Tạo loại tài liệu mới

**Điều kiện**: CODE không rỗng + unique, NAME không rỗng.

```
  VALIDATE:
    ✓ DOCUMENT_TYPE_CODE not empty
    ✓ DOCUMENT_TYPE_NAME not empty
    ✓ CODE chưa tồn tại (CheckVerifyExistsCode)
       ▼
    ✅ INSERT → Nếu thất bại → Truncate bản ghi vừa tạo
```

---

### 5.3. UPDATE - Cập nhật loại tài liệu

**Điều kiện**: Bản ghi mở khóa, CODE + NAME hợp lệ, CODE unique nếu đổi.

```
  VALIDATE:
    ✓ Bản ghi tồn tại (CheckVerifyId)
    ✓ DOCUMENT_TYPE_CODE not empty
    ✓ DOCUMENT_TYPE_NAME not empty
    ✓ IS_ACTIVE == 1 (mở khóa)
    ✓ CODE unique nếu đổi (trừ ID hiện tại)
       ▼
    ✅ UPDATE (DenyUpdate: CREATOR, APP_CREATOR, CREATE_TIME)
    → Nếu thất bại → rollback giá trị cũ
```

---

### 5.4. LOCK / UNLOCK

- **Lock**: IS_ACTIVE == 1 → set IS_ACTIVE = 0
- **Unlock**: IS_ACTIVE == 0 → set IS_ACTIVE = 1

---

### 5.5. DELETE - Xóa loại tài liệu (Truncate)

**Cách gọi**: `POST api/EmrDocumentType/Delete` với body `{ "ApiData": 123 }`

Controller tạo entity wrapper `{ ID = 123 }` → Manager gọi **Truncate** (xóa cứng).

```
  VALIDATE:
    ✓ Bản ghi tồn tại
    ✓ IS_ACTIVE == 1 (mở khóa)
    ✓ Constraint check (hiện TODO)
       ▼
    ✅ TRUNCATE (xóa cứng khỏi DB)
```

> **Cảnh báo**: Không nên xóa loại tài liệu có `IS_SYSTEM = 1` vì nhiều nơi trong code hard-code ID.

---

## 6. Sơ đồ Validation

```
╔══════════════════════════════════════════════════════════════════════╗
║  CREATE                                                              ║
║    ✓ DOCUMENT_TYPE_CODE not empty    (CheckVerifyValidData)          ║
║    ✓ DOCUMENT_TYPE_NAME not empty    (CheckVerifyValidData)          ║
║    ✓ CODE chưa tồn tại              (CheckVerifyExistsCode)         ║
║        ▼                                                             ║
║    ✅ OK → INSERT                                                     ║
╠══════════════════════════════════════════════════════════════════════╣
║  UPDATE                                                              ║
║    ✓ Bản ghi tồn tại                (CheckVerifyId)                  ║
║    ✓ CODE not empty, NAME not empty  (CheckVerifyValidData)          ║
║    ✓ IS_ACTIVE == 1 (mở khóa)       (CheckVerifyIsUnlock)           ║
║    ✓ CODE unique nếu đổi            (CheckVerifyExistsCode, trừ ID) ║
║        ▼                                                             ║
║    ✅ OK → UPDATE (DenyUpdate: CREATOR, APP_CREATOR, CREATE_TIME)     ║
╠══════════════════════════════════════════════════════════════════════╣
║  LOCK: ✓ tồn tại + IS_ACTIVE == 1 → IS_ACTIVE = 0                  ║
║  UNLOCK: ✓ tồn tại + IS_ACTIVE == 0 → IS_ACTIVE = 1                ║
╠══════════════════════════════════════════════════════════════════════╣
║  DELETE (Truncate)                                                   ║
║    ✓ Bản ghi tồn tại + IS_ACTIVE == 1                               ║
║    ✓ Constraint check (hiện TODO)                                    ║
║        ▼                                                             ║
║    ✅ OK → TRUNCATE (xóa cứng)                                       ║
╚══════════════════════════════════════════════════════════════════════╝
```

---

## 7. Factory Pattern

```
╔══════════════════════════════════════════════════════════════════╗
║  CREATE FACTORY                                                  ║
║              ├── EMR_DOCUMENT_TYPE      ──> CreateBehaviorEv     ║
║              └── List<EMR_DOCUMENT_TYPE> ──> CreateBehaviorListEv║
╠══════════════════════════════════════════════════════════════════╣
║  UPDATE FACTORY                                                  ║
║              ├── EMR_DOCUMENT_TYPE      ──> UpdateBehaviorEv     ║
║              └── List<EMR_DOCUMENT_TYPE> ──> UpdateBehaviorListEv║
╠══════════════════════════════════════════════════════════════════╣
║  DELETE FACTORY                                                  ║
║              ├── EMR_DOCUMENT_TYPE      ──> DeleteBehaviorEv     ║
║              └── List<EMR_DOCUMENT_TYPE> ──> DeleteBehaviorListEv║
╠══════════════════════════════════════════════════════════════════╣
║  TRUNCATE FACTORY                                                ║
║              ├── EMR_DOCUMENT_TYPE      ──> TruncateBehaviorEv   ║
║              ├── long                   ──> TruncateBehaviorId   ║
║              ├── List<EMR_DOCUMENT_TYPE> ──> TruncateBhvrListEv  ║
║              └── List<long>             ──> TruncateBhvrListId   ║
╠══════════════════════════════════════════════════════════════════╣
║  LOCK / UNLOCK FACTORY                                           ║
║              ├── EMR_DOCUMENT_TYPE ──> Lock/UnlockBehaviorEv     ║
║              └── long              ──> Lock/UnlockBehaviorId     ║
╠══════════════════════════════════════════════════════════════════╣
║  GET BEHAVIOR FACTORY                                            ║
║              ├── EmrDocTypeFilterQuery ──> GetBhvrFilterQuery    ║
║              ├── long                 ──> GetBehaviorId          ║
║              ├── string               ──> GetBehaviorCode        ║
║              └── List<long>           ──> GetBehaviorListId      ║
╚══════════════════════════════════════════════════════════════════╝
```

---

## 8. Bảng tổng hợp API

| # | API | HTTP Method | URI | Gửi lên (Input) | Nhận về (Output) |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrDocumentType/Get` | Query string (filter) | `List<EMR_DOCUMENT_TYPE>` |
| 2 | Create | **POST** | `api/EmrDocumentType/Create` | JSON: `EMR_DOCUMENT_TYPE` | `EMR_DOCUMENT_TYPE` |
| 3 | Update | **POST** | `api/EmrDocumentType/Update` | JSON: `EMR_DOCUMENT_TYPE` | `EMR_DOCUMENT_TYPE` |
| 4 | Lock | **POST** | `api/EmrDocumentType/Lock` | JSON: `EMR_DOCUMENT_TYPE` (ID) | `EMR_DOCUMENT_TYPE` |
| 5 | Unlock | **POST** | `api/EmrDocumentType/Unlock` | JSON: `EMR_DOCUMENT_TYPE` (ID) | `EMR_DOCUMENT_TYPE` |
| 6 | Delete | **POST** | `api/EmrDocumentType/Delete` | JSON: `long` (ID) | `true` / `false` |

---

## 9. Ví dụ Request / Response

### 9.1. GET

```
GET api/EmrDocumentType/Get?IS_ACTIVE=1&ORDER_FIELD=NUM_ORDER&ORDER_DIRECTION=ASC
```

Response:
```json
{
  "Success": true,
  "Count": 3,
  "Data": [
    {
      "ID": 3,
      "DOCUMENT_TYPE_CODE": "PRESCRIPTION",
      "DOCUMENT_TYPE_NAME": "Toa thuốc",
      "NUM_ORDER": 1,
      "IS_MULTI_SIGN": 1,
      "IS_SIGN_PARALLEL": null,
      "IS_SYSTEM": 1,
      "IS_MANDATORY": 1,
      "PATIENT_MUST_SIGN": null,
      "IS_ALLOW_PATIENT_ISSUE": null,
      "VIEW_ZOOM_PERCENT": 100,
      "IS_ACTIVE": 1
    },
    {
      "ID": 7,
      "DOCUMENT_TYPE_CODE": "TRACKING",
      "DOCUMENT_TYPE_NAME": "Phiếu theo dõi",
      "NUM_ORDER": 2,
      "IS_MULTI_SIGN": null,
      "IS_SYSTEM": 1,
      "IS_MANDATORY": null,
      "IS_ACTIVE": 1
    },
    {
      "ID": 17,
      "DOCUMENT_TYPE_CODE": "DEBATE",
      "DOCUMENT_TYPE_NAME": "Biên bản hội chẩn",
      "NUM_ORDER": 5,
      "IS_MULTI_SIGN": 1,
      "IS_SIGN_PARALLEL": 1,
      "IS_SYSTEM": null,
      "IS_MANDATORY": null,
      "IS_ACTIVE": 1
    }
  ]
}
```

GET lọc loại tài liệu bệnh nhân được yêu cầu:
```
GET api/EmrDocumentType/Get?IS_ALLOW_PATIENT_ISSUE=true
```

### 9.2. CREATE

```
POST api/EmrDocumentType/Create
Content-Type: application/json
```
```json
{
  "ApiData": {
    "DOCUMENT_TYPE_CODE": "PHIEU_CAM_KET",
    "DOCUMENT_TYPE_NAME": "Phiếu cam kết phẫu thuật",
    "NUM_ORDER": 20,
    "IS_MULTI_SIGN": 1,
    "PATIENT_MUST_SIGN": 1,
    "PATIENT_SIGNATURE_DISPLAY_TYPE": 1,
    "IS_MANDATORY": null,
    "IS_REQUIRED_TO_COMPLETE": 1,
    "VIEW_ZOOM_PERCENT": 100
  }
}
```

### 9.3. UPDATE

```json
{
  "ApiData": {
    "ID": 50,
    "DOCUMENT_TYPE_CODE": "PHIEU_CAM_KET",
    "DOCUMENT_TYPE_NAME": "Phiếu cam kết phẫu thuật (cập nhật)",
    "NUM_ORDER": 20,
    "IS_MULTI_SIGN": 1,
    "PATIENT_MUST_SIGN": 1,
    "IS_REQUIRED_TO_COMPLETE": 1,
    "IS_WARNING_CHANGE_DEPARTMENT": 1,
    "IS_ACTIVE": 1
  }
}
```

### 9.4. LOCK / UNLOCK / DELETE

```json
// Lock / Unlock
{ "ApiData": { "ID": 50 } }

// Delete
{ "ApiData": 50 }
```

---

## 10. Error Codes

| Bug Code | Ý nghĩa | Khi nào xảy ra? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | CODE hoặc NAME bị rỗng |
| `Common__MaDaTonTaiTrenHeThong` | Mã đã tồn tại | DOCUMENT_TYPE_CODE bị trùng |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Update/Delete bản ghi đã Lock |
| `Common__DuLieuDangMoKhoa` | Dữ liệu đang mở khóa | Cố Unlock bản ghi đã mở |
| `EmrDocumentType__TaoThatBai` | Tạo loại TL thất bại | Lỗi INSERT |
| `EmrDocumentType__SuaThatBai` | Sửa loại TL thất bại | Lỗi UPDATE |

---

## 11. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: CODE + NAME bắt buộc, CODE phải unique
`DOCUMENT_TYPE_CODE` và `DOCUMENT_TYPE_NAME` đều **phải có giá trị**. CODE phải **duy nhất** trên toàn hệ thống.

### Quy tắc 2: Không xóa loại tài liệu hệ thống
Các loại có `IS_SYSTEM = 1` (ID: 3, 7, 8, 9, 10, 11, 17, 21, 22, 99) **không nên xóa** vì code hard-code ID.

### Quy tắc 3: Delete = Truncate (xóa cứng)
API Delete gọi **Truncate** bên trong - xóa vĩnh viễn khỏi DB.

### Quy tắc 4: DenyUpdate fields
`CREATOR`, `APP_CREATOR`, `CREATE_TIME` không thể sửa sau khi tạo.

### Quy tắc 5: Phải mở khóa mới sửa/xóa
Bản ghi đã Lock (IS_ACTIVE=0) không thể Update hoặc Delete.

### Quy tắc 6: Các field cấu hình ký số
- `IS_MULTI_SIGN = 1`: Cho phép nhiều người ký trên tài liệu
- `IS_SIGN_PARALLEL = 1`: Cho phép ký song song (không cần theo thứ tự)
- `PATIENT_MUST_SIGN = 1`: Bắt buộc bệnh nhân ký

### Quy tắc 7: IS_HAS_ONE
Nếu `IS_HAS_ONE = 1`: Mỗi đợt điều trị chỉ được tạo **1 tài liệu** thuộc loại này.

---

## 12. Giải thích ý nghĩa các field cấu hình

Phần này giúp dev hiểu mỗi flag có ý nghĩa gì trong nghiệp vụ bệnh viện:

| Field | Giá trị 1 (bật) | Ứng dụng thực tế |
|-------|-----------------|-------------------|
| `IS_MULTI_SIGN` | Nhiều người ký | Biên bản hội chẩn (nhiều BS ký) |
| `IS_SIGN_PARALLEL` | Ký song song | Không cần đợi lần lượt |
| `IS_HAS_ONE` | Mỗi treatment 1 TL | Phiếu nhập viện (chỉ có 1) |
| `IS_SYSTEM` | Loại hệ thống | Toa thuốc, Phiếu TD - không xóa |
| `IS_MANDATORY` | Bắt buộc có | BA phải có loại TL này |
| `IS_REQUIRED_TO_COMPLETE` | Phải hoàn thành | Phải xong trước khi đóng BA |
| `IS_ALLOW_PATIENT_ISSUE` | BN được yêu cầu | BN tự yêu cầu cấp giấy |
| `IS_MEDICAL_PAYMENT_EVIDENCE` | Chứng từ y tế | Dùng thanh toán BHYT |
| `MUST_CANCEL_BEFORE_DELETE` | Hủy trước khi xóa | Phải hủy TL trước rồi mới xóa |
| `IS_WARNING_CHANGE_DEPARTMENT` | Cảnh báo đổi khoa | Khi BN chuyển khoa, cảnh báo TL chưa xong |
| `PATIENT_MUST_SIGN` | BN phải ký | Phiếu cam kết, đồng ý phẫu thuật |
| `VIEW_ZOOM_PERCENT` | % zoom | 100 = zoom 100% khi xem |

---

## 13. Lỗi thường gặp (FAQ)

### Lỗi 1: "Mã đã tồn tại trên hệ thống"
**Nguyên nhân**: DOCUMENT_TYPE_CODE bị trùng.
**Cách sửa**: Dùng mã khác hoặc kiểm tra bằng `GET ?DOCUMENT_TYPE_CODE__EXACT=...`.

### Lỗi 2: Xóa loại tài liệu hệ thống gây lỗi ở nơi khác
**Nguyên nhân**: Code hard-code ID (vd: `ID__PRESCRIPTION = 3`). Xóa ID 3 → lỗi ở module toa thuốc.
**Cách sửa**: **Không xóa** loại tài liệu có IS_SYSTEM = 1. Nếu không dùng nữa, Lock thay vì Delete.

### Lỗi 3: Tạo tài liệu nhưng hệ thống báo "chỉ được 1"
**Nguyên nhân**: Loại tài liệu có `IS_HAS_ONE = 1` và treatment đã có 1 tài liệu loại này.
**Cách sửa**: Kiểm tra IS_HAS_ONE trước khi cho tạo tài liệu mới.

### Lỗi 4: Bệnh nhân không thấy loại tài liệu để yêu cầu
**Nguyên nhân**: `IS_ALLOW_PATIENT_ISSUE` chưa được set = 1.
**Cách sửa**: Update loại tài liệu, set IS_ALLOW_PATIENT_ISSUE = 1.

---

## 14. So sánh với các module danh mục khác

| Tiêu chí | EmrDocumentGroup | EmrDocumentType |
|-----------|-----------------|-----------------|
| **Chức năng** | Nhóm/thư mục tài liệu | **Loại/template** tài liệu |
| **Cấu trúc** | Phân cấp (cây) | **Phẳng** (flat) |
| **Required** | CODE + NAME | **CODE + NAME** |
| **Config fields** | Ít (NUM_ORDER, IS_LEAF) | **Nhiều** (20+ flag cấu hình) |
| **Hệ thống ID** | Không | **Có** (ID cố định hard-code) |
| **Constraint** | Kiểm tra EMR_DOCUMENT | **TODO** (chưa implement) |
| **Delete** | Truncate | **Truncate** |

---

## 15. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrDocumentTypeController.cs              # Create, Update, Lock, Unlock, Delete
  └── EmrDocumentTypeControllerGet.cs           # Get

EMR.BusinessManager/
  ├── Manager/EmrDocumentTypeManager.cs
  └── DocumentBO/EmrDocumentType/
      ├── Create/
      │   ├── EmrDocumentTypeCreateFactory.cs
      │   ├── EmrDocumentTypeCreateBehaviorEv.cs
      │   └── EmrDocumentTypeCreateBehaviorListEv.cs
      ├── Update/
      │   ├── EmrDocumentTypeUpdateFactory.cs
      │   ├── EmrDocumentTypeUpdateBehaviorEv.cs
      │   └── EmrDocumentTypeUpdateBehaviorListEv.cs
      ├── Delete/
      │   ├── EmrDocumentTypeDeleteFactory.cs
      │   ├── EmrDocumentTypeDeleteBehaviorEv.cs
      │   └── EmrDocumentTypeDeleteBehaviorListEv.cs
      ├── Truncate/
      │   ├── EmrDocumentTypeTruncateFactory.cs
      │   ├── EmrDocumentTypeTruncateBehaviorEv.cs
      │   ├── EmrDocumentTypeTruncateBehaviorId.cs
      │   ├── EmrDocumentTypeTruncateBehaviorListEv.cs
      │   └── EmrDocumentTypeTruncateBehaviorListId.cs
      └── ChangeLock/
          ├── Lock/    # LockFactory, LockBehaviorEv, LockBehaviorId
          └── Unlock/  # UnlockFactory, UnlockBehaviorEv, UnlockBehaviorId

EMR.GetManager/
  ├── Manager/EmrDocumentTypeGetManager.cs
  └── GetDocumentBO/EmrDocumentType/Ev/
      ├── EmrDocumentTypeFilterQuery.cs         # Filter + keyword + IS_ALLOW_PATIENT_ISSUE
      ├── EmrDocumentTypeGetBehaviorFactory.cs
      ├── EmrDocumentTypeGetBehaviorFilterQuery.cs
      ├── EmrDocumentTypeGetBehaviorId.cs
      ├── EmrDocumentTypeGetBehaviorCode.cs     # Tra cứu bằng CODE
      └── EmrDocumentTypeGetBehaviorListId.cs

EMR.CheckBusiness/EmrDocumentType/
  ├── EmrDocumentTypeCheckVerifyValidData.cs    # CODE + NAME required
  ├── EmrDocumentTypeCheckVerifyId.cs
  ├── EmrDocumentTypeCheckVerifyExistsCode.cs   # CODE unique
  ├── EmrDocumentTypeCheckVerifyIsLock.cs
  ├── EmrDocumentTypeCheckVerifyIsUnlock.cs
  └── EmrDocumentTypeCheckVerifyConstraint.cs   # (TODO)

EMR.DAO/EmrDocumentType/
  ├── EmrDocumentTypeDAO.cs
  ├── EmrDocumentTypeDAOPlus_Full.cs            # GetByCode, GetDicByCode, ExistsCode + View methods
  ├── EmrDocumentTypeCreate.cs
  ├── EmrDocumentTypeUpdate.cs
  ├── EmrDocumentTypeGet.cs
  ├── EmrDocumentTypeGetByCode.cs
  ├── EmrDocumentTypeGetDicByCode.cs
  ├── EmrDocumentTypeGetView.cs                 # Đọc từ V_EMR_DOCUMENT_TYPE
  ├── EmrDocumentTypeGetViewByCode.cs
  ├── EmrDocumentTypeDelete.cs
  ├── EmrDocumentTypeTruncate.cs
  ├── EmrDocumentTypeCheck.cs                   # ExistsCode, IsUnLock
  └── EmrDocumentTypeCheckExistsCode.cs

EMR.DAO/StagingObject/
  ├── EmrDocumentTypeSO.cs
  └── EmrDocumentTypeSO_Full.cs                 # Bao gồm V_EMR_DOCUMENT_TYPE expressions

IMSys.DbConfig.EMR_RS/EMR_DOCUMENT_TYPE.cs     # Hằng số ID hệ thống
EMR.EFMODEL/DataModels/EMR_DOCUMENT_TYPE.cs
EMR.Filter/EmrDocumentTypeFilter.cs
EMR.Filter/EmrDocumentTypeViewFilter.cs         # Filter cho View
EMR.URI/EmrDocumentType.cs
```
