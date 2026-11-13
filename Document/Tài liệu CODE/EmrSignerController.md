# Tài Liệu Nghiệp Vụ - EmrSignerController

## Quản lý danh mục người ký số (Signer) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_SIGNER** là bảng **danh mục người ký số** - lưu thông tin của những người có quyền ký số trên bệnh án điện tử (bác sĩ, trưởng khoa, điều dưỡng...). Mỗi người ký có **tên đăng nhập, chức danh, khoa, ảnh chữ ký, mã HSM**, v.v.

> **Ví dụ dễ hiểu**: Giống như "danh sách nhân viên được cấp con dấu" trong công ty. Mỗi người có tên, chức vụ, phòng ban, và mẫu chữ ký riêng. Khi cần ký văn bản, hệ thống kiểm tra xem người đó có trong danh sách không, chữ ký của họ là gì. Module **EmrSigner** quản lý "danh sách" đó.

### Controller này có bao nhiêu API?

Tổng cộng **8 API**, nhiều hơn module danh mục thông thường:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách người ký (filter, phân trang) |
| **Tạo mới** | Create | Tạo 1 người ký (kèm ảnh chữ ký Base64) |
| | CreateList | Tạo nhiều người ký cùng lúc |
| **Cập nhật** | Update | Sửa thông tin người ký (kèm ảnh chữ ký) |
| **Khóa/Mở** | Lock | Khóa người ký |
| | Unlock | Mở khóa người ký |
| **Xóa** | Delete | Xóa người ký (Truncate) |
| **Đặc biệt** | AutoUpdateSignImage | **Tự động cập nhật ảnh chữ ký** từ HSM |

### Điểm đặc biệt

1. **Dùng EmrSignerSDO** cho Create/Update: Kèm `ImgBase64Data` (ảnh chữ ký dạng Base64)
2. **LOGINNAME là UNIQUE KEY**: Mỗi tên đăng nhập chỉ có 1 người ký
3. **Thuộc SignerBO**: Có **Business Object riêng** (`SignerBO`) - không phải DocumentBO hay RecordBO
4. **Tích hợp HSM**: `HSM_USER_CODE` (8 chữ số, mã hóa) để kết nối với HSM
5. **SIGN_IMAGE (byte[])**: Ảnh chữ ký lưu binary trong DB, truyền qua API dạng Base64
6. **AutoUpdateSignImage**: API đặc biệt tự động lấy ảnh chữ ký từ hệ thống HSM
7. **Constraint check**: Không xóa được nếu có EMR_SIGNER_FLOW tham chiếu
8. **Get by Loginname**: Factory hỗ trợ tra cứu bằng LOGINNAME (ngoài ID)

---

## 2. Sơ đồ kiến trúc tổng quan

```
┌─────────────────────────────────────────────────────────────────────┐
│                          API LAYER (8 APIs)                         │
│  ┌──────────────────────────────────┐  ┌──────────────────────────┐ │
│  │  EmrSignerController             │  │  EmrSignerControllerGet  │ │
│  │  Create(SDO), CreateList(SDOs)   │  │  Get                     │ │
│  │  Update(SDO), Lock, Unlock       │  │                          │ │
│  │  Delete, AutoUpdateSignImage     │  │                          │ │
│  └──────────────┬───────────────────┘  └────────────┬─────────────┘ │
└─────────────────┼──────────────────────────────────┼────────────────┘
                  │                                  │
                  ▼                                  ▼
┌─────────────────────────────────────────────────────────────────────┐
│  MANAGER → SignerBusinessObject → Factory → Behavior → Validation  │
│                                                                     │
│  GetManager → GetSignerBusiness → GetBhvrFactory → GetBhvr         │
│                                   (ID, ListId, Loginname, FQ)      │
└─────────────────────────────────────────────────────────────────────┘
                  │
                  ▼
┌─────────────────────────────────────────────────────────────────────┐
│  DAO: EmrSignerDAO                                                  │
│  + ExistsLoginname, GetByLoginname, GetDicByLoginname               │
└─────────────────────────────────────────────────────────────────────┘
                  │
            ┌─────┴──────┐
            │            │
            ▼            ▼
  ┌──────────────┐  ┌──────────────────┐
  │   Database   │  │  HSM Server      │
  │   (Oracle)   │  │  (Ảnh chữ ký,   │
  │              │  │   mã HSM user)   │
  └──────────────┘  └──────────────────┘
```

---

## 3. Sơ đồ Entity Relationship

```
┌──────────────────────────┐       ┌──────────────────────┐
│  EMR_SIGNER              │       │  EMR_SIGN            │
│  (Người ký - danh mục)   │       │  (Chữ ký trên BA)   │
├──────────────────────────┤       ├──────────────────────┤
│ PK  ID                   │       │ PK  ID               │
│ UQ  LOGINNAME            │──────>│     LOGINNAME        │
│     USERNAME             │ 1   N │     DOCUMENT_ID      │
│     TITLE                │       │     SIGN_TIME        │
│     DEPARTMENT_CODE      │       │     ...              │
│     DEPARTMENT_NAME      │       └──────────────────────┘
│     NUM_ORDER            │
│     SIGN_IMAGE (binary)  │       ┌──────────────────────┐
│     PCA_SERIAL           │       │  EMR_SIGN_ORDER      │
│     CMND_NUMBER          │       │  (Thứ tự ký mẫu)    │
│     EMAIL                │       ├──────────────────────┤
│     PHONE                │       │ PK  ID               │
│     HSM_USER_CODE        │──────>│ FK  SIGNER_ID        │
│     SCA_SERIAL           │ 1   N │     SIGN_TEMP_ID     │
│     SIGNATURE_DISPLAY_TYPE│       │     NUM_ORDER        │
│     SIGNALTURE_IMAGE_WIDTH│       └──────────────────────┘
│     PASSWORD             │
│     SECRET_KEY           │       ┌──────────────────────┐
│     MEDI_ORG_CODE        │       │  EMR_SIGNER_FLOW     │
│     IS_SYNC_CLOUD        │       │  (Luồng ký)         │
│     IS_ACTIVE            │       ├──────────────────────┤
│     IS_DELETE             │       │ PK  ID               │
│     ...audit fields      │──────>│ FK  SIGNER_ID        │
└──────────────────────────┘ 1   N │     FLOW_ID          │
                                   │     ...              │
                                   └──────────────────────┘

Quan hệ:
  1 Người ký ──(ký nhiều)──> Chữ ký trên bệnh án (EMR_SIGN)
  1 Người ký ──(có nhiều)──> Thứ tự ký mẫu (EMR_SIGN_ORDER)
  1 Người ký ──(thuộc nhiều)──> Luồng ký (EMR_SIGNER_FLOW) ← Constraint!
```

---

## 4. Data Model

### 4.1. EMR_SIGNER - Bảng danh mục người ký

**Nhóm 1: Định danh & thông tin cá nhân**

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng (PK) | Tự động |
| `LOGINNAME` | `string` | **Tên đăng nhập** (UNIQUE KEY) | **Có** |
| `USERNAME` | `string` | **Họ tên hiển thị** | **Có** |
| `TITLE` | `string` | **Chức danh** (BS, ĐD, TK...) | **Có** |
| `DEPARTMENT_CODE` | `string` | **Mã khoa** | **Có** |
| `DEPARTMENT_NAME` | `string` | **Tên khoa** | **Có** |
| `NUM_ORDER` | `long?` | Thứ tự mặc định khi ký | Không |
| `EMAIL` | `string` | Email | Không |
| `PHONE` | `string` | Số điện thoại | Không |
| `CMND_NUMBER` | `string` | Số CMND/CCCD | Không |
| `MEDI_ORG_CODE` | `string` | Mã cơ sở y tế | Không |

**Nhóm 2: Chữ ký & bảo mật**

| Field | Type | Mô tả |
|---|---|---|
| `SIGN_IMAGE` | `byte[]` | **Ảnh chữ ký** (binary) - truyền qua API dạng Base64 |
| `SIGNATURE_DISPLAY_TYPE` | `long?` | Kiểu hiển thị chữ ký |
| `SIGNALTURE_IMAGE_WIDTH` | `decimal?` | Chiều rộng ảnh chữ ký |
| `PASSWORD` | `string` | Mật khẩu ký |
| `SECRET_KEY` | `string` | Khóa bí mật |

**Nhóm 3: HSM & chứng thư số**

| Field | Type | Mô tả |
|---|---|---|
| `HSM_USER_CODE` | `string` | **Mã người dùng HSM** (8 chữ số, mã hóa) |
| `PCA_SERIAL` | `string` | Serial chứng thư số cá nhân (Personal CA) |
| `SCA_SERIAL` | `string` | Serial chứng thư số server (Server CA) |
| `IS_SYNC_CLOUD` | `short?` | Đã đồng bộ lên cloud chưa |

**Nhóm 4: Audit & trạng thái**

| Field | Type | Mô tả |
|---|---|---|
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = khóa |
| `IS_DELETE` | `short?` | `1` = đã xóa |
| `GROUP_CODE` | `string` | Mã nhóm |
| `CREATE_TIME` / `MODIFY_TIME` | `long?` | Thời gian |
| `CREATOR` / `MODIFIER` | `string` | Người tạo/sửa |

### 4.2. EmrSignerSDO - Dùng cho Create/Update

| Field | Type | Mô tả |
|---|---|---|
| `EmrSigner` | `EMR_SIGNER` | Entity đầy đủ |
| `ImgBase64Data` | `string` | **Ảnh chữ ký dạng Base64** |

> **Tại sao dùng SDO?** Vì `SIGN_IMAGE` là `byte[]` (binary) không truyền trực tiếp qua JSON được. Client gửi ảnh dạng Base64 string trong `ImgBase64Data`, server convert sang `byte[]` rồi lưu vào `SIGN_IMAGE`.

---

## 5. Sơ đồ State Machine

```
                         ┌──────────────────────────┐
                         │  TẠO MỚI                  │
                         │  (API Create/CreateList)   │
                         │  + Upload ảnh chữ ký       │
                         └────────────┬──────────────┘
                                      │
                                      ▼
                    ┌───────────────────────────────────┐
              ┌────>│   MỞ KHÓA (IS_ACTIVE=1)           │<────┐
              │     │                                    │     │
              │     │  ✓ Được phép Update (kèm ảnh mới) │     │
              │     │  ✓ Được phép Delete                │     │
              │     │    (nếu ko có SignerFlow tham chiếu)│     │
              │     │  ✓ Được phép Lock                  │     │
              │     │  ✓ Được phép AutoUpdateSignImage   │     │
              │     └────┬──────────┬────────────────────┘     │
              │          │          │                          │
              │  API Lock│          │API Delete                │ API Unlock
              │          │          │(Truncate)                │
              │          ▼          ▼                          │
              │ ┌──────────────┐  ┌──────────────────────┐    │
              │ │  ĐÃ KHÓA    │  │  ĐÃ XÓA              │    │
              │ │ (IS_ACTIVE=0)│  │                      │    │
              │ │              │  │  Điều kiện:           │    │
              │ │ ✗ Ko Update  │  │  Không có             │    │
              │ │ ✗ Ko Delete  │  │  EMR_SIGNER_FLOW     │    │
              │ │ Phải Unlock  │  │  tham chiếu           │    │
              │ │ trước        │  └──────────────────────┘    │
              └─┤              │                              │
                └──────┬───────┘                              │
                       └──────────────────────────────────────┘
```

---

## 6. Luồng xử lý chi tiết

### 6.1. GET - Lấy danh sách người ký

**Cách gọi**: `GET api/EmrSigner/Get?LOGINNAME__EXACT=bsNguyen&IS_ACTIVE=1`

**Tham số filter**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `ID` / `IDs` | Lọc theo ID | `?ID=5` |
| `LOGINNAME__EXACT` | **Lọc chính xác** theo tên đăng nhập | `?LOGINNAME__EXACT=bsNguyen` |
| `DEPARTMENT_CODE__EXACT` | Lọc chính xác theo khoa | `?DEPARTMENT_CODE__EXACT=NOI` |
| `LOGINNAMEs` | Lọc nhiều tên đăng nhập | `?LOGINNAMEs=bsNguyen,bsTran` |
| `IS_ACTIVE` | Lọc trạng thái | `?IS_ACTIVE=1` |
| `KEY_WORD` | Tìm keyword | `?KEY_WORD=nguyen` |
| `ORDER_FIELD` / `ORDER_DIRECTION` | Sắp xếp | `?ORDER_FIELD=USERNAME` |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=20` |

**Factory hỗ trợ 4 kiểu input**: FilterQuery, ID, ListId, **Loginname** (string).

### 6.2. CREATE - Tạo người ký (kèm ảnh chữ ký)

**Cách gọi**: `POST api/EmrSigner/Create` với body `EmrSignerSDO`

```
Client          Controller       Manager       SignerBizObj  CreateFactory   BhvrSDO          Validation        DAO            Database
  │                 │                │              │              │              │                │              │                │
  │ POST /Create    │                │              │              │              │                │              │                │
  │ {EmrSignerSDO}  │                │              │              │              │                │              │                │
  │────────────────>│───────────────>│─────────────>│─────────────>│              │                │              │                │
  │                 │                │              │  BhvrSDO     │              │                │              │                │
  │                 │                │              │<─────────────│              │                │              │                │
  │                 │                │              │──────────────────────────>│                │              │                │
  │                 │                │              │              │              │ VALIDATE:      │              │                │
  │                 │                │              │              │              │───────────────>│              │                │
  │                 │                │              │              │              │  ✓ LOGINNAME not empty        │                │
  │                 │                │              │              │              │  ✓ USERNAME not empty         │                │
  │                 │                │              │              │              │  ✓ TITLE not empty            │                │
  │                 │                │              │              │              │  ✓ DEPARTMENT_CODE not empty  │                │
  │                 │                │              │              │              │  ✓ DEPARTMENT_NAME not empty  │                │
  │                 │                │              │              │              │  ✓ LOGINNAME chưa tồn tại     │                │
  │                 │                │              │              │              │  ✓ HSM_USER_CODE valid (8 chữ số nếu HSM enabled)│
  │                 │                │              │              │              │                │              │                │
  │                 │                │              │              │              │ Convert Base64 → byte[]:      │                │
  │                 │                │              │              │              │ ImgBase64Data → SIGN_IMAGE    │                │
  │                 │                │              │              │              │                │              │                │
  │                 │                │              │              │              │ Encrypt HSM_USER_CODE (nếu có)│                │
  │                 │                │              │              │              │                │              │                │
  │                 │                │              │              │              │ INSERT:        │              │                │
  │                 │                │              │              │              │────────────────────────────>│  INSERT INTO   │
  │                 │                │              │              │              │                │              │───────────────>│
  │                 │                │              │              │              │                │              │  success       │
  │                 │                │              │              │              │                │              │<───────────────│
  │                 │                │              │              │              │                │              │                │
  │  ApiResult {Data: EmrSignerSDO} │              │              │              │                │              │                │
  │<────────────────│                │              │              │              │                │              │                │
```

### 6.3. UPDATE - Cập nhật (kèm ảnh chữ ký mới)

Giống Create nhưng thêm validation:
- Bản ghi phải tồn tại (CheckVerifyId)
- Bản ghi phải mở khóa (CheckVerifyIsUnlock)
- LOGINNAME unique trừ ID hiện tại (ExistsLoginname)

### 6.4. AutoUpdateSignImage - Tự động cập nhật ảnh chữ ký

**Cách gọi**: `POST api/EmrSigner/AutoUpdateSignImage` với body `{ "ApiData": 123 }`

> **API đặc biệt**: Hệ thống tự động lấy ảnh chữ ký từ HSM server rồi cập nhật vào SIGN_IMAGE. Không cần client gửi ảnh.

### 6.5. DELETE (Truncate)

**Cách gọi**: `POST api/EmrSigner/Delete` với body `{ "ApiData": 123 }`

Controller tạo entity wrapper `new EMR_SIGNER { ID = 123 }` → Manager.Delete.

```
  VALIDATE:
    ✓ Bản ghi tồn tại + mở khóa
    ✓ Không có EMR_SIGNER_FLOW tham chiếu  (CheckVerifyConstraint)
       ▼
    ✅ TRUNCATE
```

---

## 7. Sơ đồ Validation

```
╔══════════════════════════════════════════════════════════════════════════╗
║  CREATE (EmrSignerSDO)                                                   ║
║    ✓ LOGINNAME not empty              (CheckVerifyValidData)              ║
║    ✓ USERNAME not empty               (CheckVerifyValidData)              ║
║    ✓ TITLE not empty                  (CheckVerifyValidData)              ║
║    ✓ DEPARTMENT_CODE not empty        (CheckVerifyValidData)              ║
║    ✓ DEPARTMENT_NAME not empty        (CheckVerifyValidData)              ║
║    ✓ LOGINNAME chưa tồn tại          (CheckVerifyExistsLoginname)        ║
║    ✓ HSM_USER_CODE = 8 chữ số        (CheckVerifyValidHsmUserCode)       ║
║      (chỉ khi HSM_ESIGNCLOUD enabled)  → mã hóa trước khi lưu          ║
║        ▼                                                                 ║
║    Convert ImgBase64Data → SIGN_IMAGE (byte[])                           ║
║    ✅ OK → INSERT                                                         ║
╠══════════════════════════════════════════════════════════════════════════╣
║  UPDATE (EmrSignerSDO)                                                   ║
║    ✓ Bản ghi tồn tại                 (CheckVerifyId)                      ║
║    ✓ IS_ACTIVE == 1                    (CheckVerifyIsUnlock)               ║
║    ✓ 5 required fields not empty       (CheckVerifyValidData)              ║
║    ✓ LOGINNAME unique trừ ID hiện tại  (CheckVerifyExistsLoginname)       ║
║    ✓ HSM_USER_CODE valid               (CheckVerifyValidHsmUserCode)       ║
║        ▼                                                                 ║
║    Convert ImgBase64Data → SIGN_IMAGE (byte[])                           ║
║    ✅ OK → UPDATE                                                         ║
╠══════════════════════════════════════════════════════════════════════════╣
║  LOCK:   ✓ tồn tại + IS_ACTIVE == 1 → IS_ACTIVE = 0                     ║
║  UNLOCK: ✓ tồn tại + IS_ACTIVE == 0 → IS_ACTIVE = 1                     ║
╠══════════════════════════════════════════════════════════════════════════╣
║  DELETE (Truncate)                                                       ║
║    ✓ Bản ghi tồn tại + mở khóa                                           ║
║    ✓ Không có EMR_SIGNER_FLOW tham chiếu  (CheckVerifyConstraint)        ║
║        ▼                                                                 ║
║    ✅ OK → TRUNCATE                                                       ║
╚══════════════════════════════════════════════════════════════════════════╝
```

---

## 8. Bảng tổng hợp API

| # | API | HTTP | URI | Input | Output |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrSigner/Get` | Filter query | `List<EMR_SIGNER>` |
| 2 | Create | **POST** | `api/EmrSigner/Create` | `EmrSignerSDO` | `EmrSignerSDO` |
| 3 | CreateList | **POST** | `api/EmrSigner/CreateList` | `List<EmrSignerSDO>` | `List<EmrSignerSDO>` |
| 4 | Update | **POST** | `api/EmrSigner/Update` | `EmrSignerSDO` | `EmrSignerSDO` |
| 5 | Lock | **POST** | `api/EmrSigner/Lock` | `EMR_SIGNER` (ID) | `EMR_SIGNER` |
| 6 | Unlock | **POST** | `api/EmrSigner/Unlock` | `EMR_SIGNER` (ID) | `EMR_SIGNER` |
| 7 | Delete | **POST** | `api/EmrSigner/Delete` | `long` (ID) | `true` / `false` |
| 8 | AutoUpdateSignImage | **POST** | `api/EmrSigner/AutoUpdateSignImage` | `long` (ID) | `EMR_SIGNER` |

> **Lưu ý input khác nhau**: Create/Update dùng `EmrSignerSDO`, Lock/Unlock dùng `EMR_SIGNER`, Delete/AutoUpdate dùng `long`.

---

## 9. Ví dụ Request / Response

### 9.1. GET

```
GET api/EmrSigner/Get?DEPARTMENT_CODE__EXACT=NOI&IS_ACTIVE=1
```

Response:
```json
{
  "Success": true,
  "Count": 2,
  "Data": [
    {
      "ID": 1,
      "LOGINNAME": "bsNguyen",
      "USERNAME": "Nguyễn Văn A",
      "TITLE": "Bác sĩ",
      "DEPARTMENT_CODE": "NOI",
      "DEPARTMENT_NAME": "Khoa Nội",
      "NUM_ORDER": 1,
      "EMAIL": "bsnguyen@bv.vn",
      "PHONE": "0901234567",
      "HSM_USER_CODE": "encrypted_value",
      "IS_ACTIVE": 1
    },
    {
      "ID": 2,
      "LOGINNAME": "tkTran",
      "USERNAME": "Trần Văn B",
      "TITLE": "Trưởng khoa",
      "DEPARTMENT_CODE": "NOI",
      "DEPARTMENT_NAME": "Khoa Nội",
      "NUM_ORDER": 2,
      "IS_ACTIVE": 1
    }
  ]
}
```

### 9.2. CREATE (kèm ảnh chữ ký)

```json
{
  "ApiData": {
    "EmrSigner": {
      "LOGINNAME": "bsLe",
      "USERNAME": "Lê Văn C",
      "TITLE": "Bác sĩ",
      "DEPARTMENT_CODE": "NGOAI",
      "DEPARTMENT_NAME": "Khoa Ngoại",
      "EMAIL": "bsle@bv.vn",
      "HSM_USER_CODE": "12345678"
    },
    "ImgBase64Data": "iVBORw0KGgoAAAANSUhEUg..."
  }
}
```

### 9.3. AutoUpdateSignImage

```json
{ "ApiData": 1 }
```

Response: Entity đã cập nhật SIGN_IMAGE từ HSM.

---

## 10. Error Codes (Mã lỗi)

| Bug Code | Ý nghĩa | Khi nào xảy ra? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | 5 field required rỗng |
| `Common__MaDaTonTaiTrenHeThong` | Mã đã tồn tại | LOGINNAME trùng |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Update/Delete bản ghi đã Lock |
| `EmrSigner__TonTaiDuLieu` | Còn dữ liệu tham chiếu | Cố xóa người ký đang có SignerFlow |

---

## 11. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: 5 field bắt buộc
`LOGINNAME`, `USERNAME`, `TITLE`, `DEPARTMENT_CODE`, `DEPARTMENT_NAME` đều **phải có giá trị**.

### Quy tắc 2: LOGINNAME unique
Mỗi tên đăng nhập chỉ có **1 người ký duy nhất**. ExistsLoginname kiểm tra trên bản ghi chưa xóa.

### Quy tắc 3: Create/Update dùng EmrSignerSDO
Không dùng entity trực tiếp. SDO bao gồm entity + `ImgBase64Data`. Server tự convert Base64 → byte[].

### Quy tắc 4: HSM_USER_CODE phải 8 chữ số
Khi HSM_ESIGNCLOUD enabled, `HSM_USER_CODE` phải đúng 8 ký tự số. Hệ thống **mã hóa** trước khi lưu DB.

### Quy tắc 5: Constraint check khi Delete
Không xóa được nếu có **EMR_SIGNER_FLOW** tham chiếu → lỗi `EmrSigner__TonTaiDuLieu`. Phải xóa SignerFlow trước.

### Quy tắc 6: Thuộc SignerBO riêng
Module này có **Business Object riêng** - không phải DocumentBO, RecordBO, hay PatientBO.

### Quy tắc 7: AutoUpdateSignImage
API đặc biệt - hệ thống tự lấy ảnh chữ ký từ HSM. Cấu hình qua `EmrSignerCFG.AUTO_UPDATE_SIGN_IMAGE`.

### Quy tắc 8: Lock/Unlock dùng EMR_SIGNER entity
Khác với Create/Update (dùng SDO), Lock/Unlock dùng **entity trực tiếp**.

---

## 12. So sánh với các module liên quan đến ký số

| Tiêu chí | EmrSigner | EmrSign | EmrSignerAuthToken |
|-----------|----------|---------|-------------------|
| **Vai trò** | **Danh mục người ký** | Chữ ký trên BA | Phiên xác thực HSM |
| **Số API** | 8 | 16 | 6 |
| **Business Object** | **SignerBO** | DocumentBO | DocumentBO |
| **SDO** | **EmrSignerSDO** (ảnh Base64) | 6 SDOs | Không |
| **Unique key** | **LOGINNAME** | Không | Không |
| **SIGN_IMAGE** | **Có** (byte[]) | Có (byte[]) | Không |
| **HSM integration** | HSM_USER_CODE + AutoUpdate | SignPdf HSM/USB/SIM | Session management |
| **Constraint** | **SignerFlow** | Không | Không |
| **Complexity** | Trung bình | Rất cao | Thấp |

---

## 13. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrSignerController.cs              # Create, CreateList, Update, Lock, Unlock, Delete, AutoUpdateSignImage
  └── EmrSignerControllerGet.cs           # Get

EMR.BusinessManager/
  ├── Manager/EmrSignerManager.cs         # Create, Update, Lock, Unlock, Delete, AutoUpdateSignImage
  └── SignerBO/EmrSigner/                 # ← SignerBO riêng biệt
      ├── Create/
      │   ├── EmrSignerCreateFactory.cs
      │   ├── EmrSignerCreateBehaviorEv.cs
      │   ├── EmrSignerCreateBehaviorListEv.cs
      │   └── EmrSignerCreateBehaviorSDO.cs        # SDO: kèm ảnh Base64
      ├── Update/
      │   ├── EmrSignerUpdateFactory.cs
      │   ├── EmrSignerUpdateBehaviorEv.cs
      │   ├── EmrSignerUpdateBehaviorListEv.cs
      │   └── EmrSignerUpdateBehaviorSDO.cs        # SDO: kèm ảnh Base64
      ├── Delete/
      │   ├── EmrSignerDeleteFactory.cs
      │   ├── EmrSignerDeleteBehaviorEv.cs
      │   └── EmrSignerDeleteBehaviorListEv.cs
      ├── Truncate/
      │   ├── EmrSignerTruncateFactory.cs
      │   ├── EmrSignerTruncateBehaviorEv.cs
      │   ├── EmrSignerTruncateBehaviorId.cs
      │   ├── EmrSignerTruncateBehaviorListEv.cs
      │   └── EmrSignerTruncateBehaviorListId.cs
      ├── ChangeLock/
      │   ├── Lock/    # LockFactory, BehaviorEv, BehaviorId
      │   └── Unlock/  # UnlockFactory, BehaviorEv, BehaviorId
      └── AutoUpdate/
          ├── EmrSignerAutoUpdateFactory.cs
          └── EmrSignerAutoUpdateSignImageBehavior.cs  # Lấy ảnh từ HSM

EMR.GetManager/
  ├── Manager/EmrSignerGetManager.cs
  └── GetSignerBO/EmrSigner/Ev/           # ← GetSignerBO riêng biệt
      ├── EmrSignerFilterQuery.cs
      ├── EmrSignerGetBehaviorFactory.cs    # 4 behaviors: FQ, Id, ListId, Loginname
      ├── EmrSignerGetBehaviorFilterQuery.cs
      ├── EmrSignerGetBehaviorId.cs
      ├── EmrSignerGetBehaviorListId.cs
      └── EmrSignerGetBehaviorLoginname.cs  # Tra cứu bằng LOGINNAME

EMR.CheckBusiness/EmrSigner/
  ├── EmrSignerCheckVerifyValidData.cs      # 5 fields required
  ├── EmrSignerCheckVerifyExistsLoginname.cs # LOGINNAME unique
  ├── EmrSignerCheckVerifyValidHsmUserCode.cs # HSM_USER_CODE 8 chữ số
  ├── EmrSignerCheckVerifyId.cs
  ├── EmrSignerCheckVerifyLoginname.cs
  ├── EmrSignerCheckVerifyIsLock.cs
  ├── EmrSignerCheckVerifyIsUnlock.cs
  └── EmrSignerCheckVerifyConstraint.cs     # Kiểm tra EMR_SIGNER_FLOW tham chiếu

EMR.DAO/EmrSigner/
  ├── EmrSignerDAO.cs + DAOPlus*.cs
  ├── EmrSignerCreate.cs, Update.cs, Delete.cs, Truncate.cs
  ├── EmrSignerGet.cs
  └── EmrSignerCheck.cs                    # ExistsLoginname, IsUnLock

EMR.SDO/EmrSignerSDO.cs                    # SDO: EmrSigner + ImgBase64Data
EMR.Filter/EmrSignerFilter.cs              # LOGINNAME__EXACT, DEPARTMENT_CODE__EXACT, LOGINNAMEs
EMR.ConfigManager/EmrSignerCFG.cs          # Config: AUTO_UPDATE_SIGN_IMAGE
```
