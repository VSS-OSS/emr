# Tài Liệu Nghiệp Vụ - EmrSignerAuthTokenController

## Quản lý phiên xác thực ký số (Signer Auth Token) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_SIGNER_AUTH_TOKEN** là bảng lưu **phiên xác thực** (authentication session) của người ký số khi kết nối với hệ thống HSM (Hardware Security Module). Khi bác sĩ muốn ký số bệnh án, hệ thống cần **xác thực** với HSM trước - và thông tin phiên xác thực đó được lưu tại đây.

> **Ví dụ dễ hiểu**: Giống như khi bạn đăng nhập ngân hàng online, hệ thống cấp cho bạn 1 **session token** (phiên làm việc) có thời hạn. Trong thời gian đó, bạn không cần đăng nhập lại. Module này quản lý **token phiên** tương tự - khi bác sĩ xác thực với HSM lần đầu, token được lưu lại. Các lần ký tiếp theo trong phiên không cần xác thực lại (cho đến khi hết hạn).

### Controller này có bao nhiêu API?

Tổng cộng **6 API**, cấu trúc CRUD chuẩn:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách phiên xác thực (filter, phân trang) |
| **Tạo mới** | Create | Tạo phiên xác thực mới |
| **Cập nhật** | Update | Sửa thông tin phiên (gia hạn, cập nhật token...) |
| **Khóa/Mở** | Lock | Khóa phiên xác thực |
| | Unlock | Mở khóa phiên xác thực |
| **Xóa** | Delete | Xóa phiên (Truncate) |

### Điểm đặc biệt

1. **Phiên xác thực HSM**: Lưu thông tin session khi bác sĩ đăng nhập vào hệ thống ký số
2. **Có EXPIRED_TIME**: Phiên có **thời hạn sử dụng** - hết hạn phải xác thực lại
3. **AUTHORIZE_INFO lưu JSON**: Thông tin phiên lưu dạng JSON string
4. **HSM_TYPE**: Hỗ trợ nhiều loại HSM khác nhau
5. **SignerAuthProcessor**: Logic nghiệp vụ nội bộ tự động tạo/xóa phiên (ngoài API)
6. **Thuộc DocumentBO**: Nằm trong DocumentBusinessObject
7. **Không có Lock/Unlock behavior riêng**: Chỉ có Create, Update, Delete behaviors

---

## 2. Sơ đồ kiến trúc tổng quan

```
┌─────────────────────────────────────────────────────────────────────┐
│                          API LAYER                                  │
│  ┌─────────────────────────────────┐  ┌──────────────────────────┐  │
│  │  EmrSignerAuthTokenController   │  │  ...ControllerGet        │  │
│  │  Create, Update, Lock,          │  │  Get                     │  │
│  │  Unlock, Delete                 │  │                          │  │
│  └──────────────┬──────────────────┘  └────────────┬─────────────┘  │
└─────────────────┼──────────────────────────────────┼────────────────┘
                  │                                  │
                  ▼                                  ▼
┌─────────────────────────────────────────────────────────────────────┐
│  MANAGER → DocumentBusinessObject → Factory → Behavior → Validation│
│                                                                     │
│  ┌──────────────────────────────────────────────────────────────┐   │
│  │  SignerAuthProcessor (Logic nội bộ)                           │   │
│  │  GetAuthenJson() - Lấy phiên hợp lệ                         │   │
│  │  UpdateAuthen()  - Tạo/cập nhật phiên tự động               │   │
│  └──────────────────────────────────────────────────────────────┘   │
│                                                                     │
│  GetManager → GetDocumentBusiness → GetBhvrFactory → GetBhvr       │
└─────────────────────────────────────────────┬───────────────────────┘
                                              ▼
┌─────────────────────────────────────────────────────────────────────┐
│  DAO LAYER: EmrSignerAuthTokenDAO                                   │
│  Create / Update / Get / Delete / Truncate / Check workers          │
└─────────────────────────────────────────────┬───────────────────────┘
                                              ▼
                                    ┌──────────────┐
                                    │   Database   │
                                    │   (Oracle)   │
                                    └──────────────┘
```

---

## 3. Sơ đồ quan hệ với hệ thống ký số

```
┌──────────────────┐       ┌───────────────────────────┐       ┌──────────────────┐
│  EMR_SIGNER      │       │  EMR_SIGNER_AUTH_TOKEN    │       │  HSM Server      │
│  (Người ký)      │       │  (Phiên xác thực)         │       │  (Phần cứng      │
├──────────────────┤       ├───────────────────────────┤       │   bảo mật)       │
│     LOGINNAME    │──┐    │ PK  ID                    │       ├──────────────────┤
│     HSM_USER_CODE│  │    │     LOGINNAME             │       │  Xác thực        │
│     USERNAME     │  └──>│     HSM_TYPE              │──────>│  Cấp token       │
│                  │       │     AUTHORIZE_INFO (JSON) │<──────│  Ký số           │
│                  │       │     EXPIRED_TIME          │       └──────────────────┘
│                  │       │     IS_ACTIVE             │
│                  │       │     ...audit fields       │
└──────────────────┘       └───────────────────────────┘

Luồng xác thực:
  1. Bác sĩ muốn ký → Hệ thống kiểm tra có phiên hợp lệ không
  2. Nếu CÓ phiên (EXPIRED_TIME > now) → Dùng AUTHORIZE_INFO để ký
  3. Nếu KHÔNG CÓ → Xác thực với HSM → Lưu phiên mới
  4. Phiên hết hạn → Xóa phiên cũ → Xác thực lại
```

---

## 4. Data Model

### 4.1. EMR_SIGNER_AUTH_TOKEN - Bảng phiên xác thực

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng (PK) | Tự động |
| `LOGINNAME` | `string` | **Tên đăng nhập người ký** | Có (logic) |
| `HSM_TYPE` | `long?` | **Loại HSM** (phân biệt các hệ thống ký khác nhau) | Có (logic) |
| `AUTHORIZE_INFO` | `string` | **Thông tin phiên** (JSON chứa session token, credentials...) | Có (logic) |
| `EXPIRED_TIME` | `long?` | **Thời gian hết hạn** (unix timestamp) | Có (logic) |
| `IS_ACTIVE` | `short?` | `1` = hoạt động, `0` = khóa | Mặc định 1 |
| `IS_DELETE` | `short?` | `1` = đã xóa | Mặc định null |
| `GROUP_CODE` | `string` | Mã nhóm tổ chức | Không |
| `CREATE_TIME` | `long?` | Thời gian tạo (**không sửa được**) | Hệ thống |
| `MODIFY_TIME` | `long?` | Thời gian sửa cuối | Hệ thống |
| `CREATOR` | `string` | Người tạo (**không sửa được**) | Hệ thống |
| `MODIFIER` | `string` | Người sửa cuối | Hệ thống |
| `APP_CREATOR` | `string` | Ứng dụng tạo (**không sửa được**) | Hệ thống |
| `APP_MODIFIER` | `string` | Ứng dụng sửa cuối | Hệ thống |

> **DenyUpdate**: `CREATOR`, `APP_CREATOR`, `CREATE_TIME` không thể sửa sau khi tạo.

### 4.2. Ý nghĩa các field nghiệp vụ

| Field | Giải thích chi tiết |
|---|---|
| `LOGINNAME` | Tên đăng nhập của bác sĩ/nhân viên đang xác thực. Dùng để **tìm phiên** của đúng người. |
| `HSM_TYPE` | Loại hệ thống HSM (có thể có nhiều loại: HSM_CMC, HSM khác...). Mỗi loại HSM có phiên riêng. |
| `AUTHORIZE_INFO` | **JSON string** chứa thông tin xác thực từ HSM (session ID, access token, credentials...). Hệ thống dùng JSON này để gọi HSM ký mà không cần xác thực lại. |
| `EXPIRED_TIME` | Phiên hết hạn khi nào. Nếu `EXPIRED_TIME < thời gian hiện tại` → phiên hết hạn, cần xác thực lại. |

---

## 5. Sơ đồ State Machine

```
                         ┌──────────────────────────┐
                         │  XÁC THỰC VỚI HSM        │
                         │  (Đăng nhập HSM lần đầu) │
                         └────────────┬─────────────┘
                                      │
                                      ▼
                    ┌───────────────────────────────────┐
              ┌────>│   PHIÊN HỢP LỆ                    │
              │     │   (EXPIRED_TIME > now)              │
              │     │                                    │
              │     │   ✓ Dùng AUTHORIZE_INFO để ký      │
              │     │   ✓ Không cần xác thực lại          │
              │     │   ✓ Được phép Update (gia hạn)      │
              │     └────────┬──────────┬────────────────┘
              │              │          │
              │    Hết hạn   │          │ API Delete / Lock
              │  (EXPIRED_TIME│          │
              │    < now)    │          │
              │              ▼          ▼
              │    ┌──────────────┐  ┌──────────────────┐
              │    │  HẾT HẠN     │  │  ĐÃ KHÓA/XÓA    │
              │    │              │  │                  │
              │    │  Cần xác     │  │  Phiên không     │
              │    │  thực lại    │  │  còn sử dụng     │
              │    │  với HSM     │  │                  │
              │    └──────┬───────┘  └──────────────────┘
              │           │
              │    Xác thực lại
              │    (tạo phiên mới)
              └───────────┘

  ╔══════════════════════════════════════════════════════════════╗
  ║  SignerAuthProcessor (logic nội bộ):                        ║
  ║  - GetAuthenJson(): Tìm phiên hợp lệ cho LOGINNAME+HSM    ║
  ║  - UpdateAuthen(): Tạo phiên mới, xóa phiên cũ nếu cần   ║
  ║  → Processor chạy TỰ ĐỘNG khi ký số, không qua API        ║
  ╚══════════════════════════════════════════════════════════════╝
```

---

## 6. Luồng xử lý chi tiết

### 6.1. GET - Lấy danh sách phiên

**Cách gọi**: `GET api/EmrSignerAuthToken/Get?LOGINNAME=bsNguyen&IS_ACTIVE=1`

**Tham số filter**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `ID` / `IDs` | Lọc theo ID | `?ID=5` |
| `LOGINNAME` | Lọc theo người ký | `?LOGINNAME=bsNguyen` |
| `HSM_TYPE` | Lọc theo loại HSM | `?HSM_TYPE=1` |
| `EXPIRED_TIME_FROM` / `EXPIRED_TIME_TO` | Khoảng thời gian hết hạn | `?EXPIRED_TIME_FROM=1700000000` |
| `IS_ACTIVE` | Lọc trạng thái | `?IS_ACTIVE=1` |
| `CREATOR` / `MODIFIER` | Lọc theo người tạo/sửa | `?CREATOR=system` |
| `ORDER_FIELD` / `ORDER_DIRECTION` | Sắp xếp | `?ORDER_FIELD=EXPIRED_TIME&ORDER_DIRECTION=DESC` |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=20` |

### 6.2. CREATE - Tạo phiên xác thực mới

```
  VALIDATE:
    ✓ Entity != null                    (CheckVerifyValidData)
       ▼
    ✅ INSERT → Nếu thất bại → Truncate rollback
    ❌ Lỗi: EmrSignAuthToken__TaoThatBai
```

### 6.3. UPDATE - Cập nhật / gia hạn phiên

```
  VALIDATE:
    ✓ Entity != null                    (CheckVerifyValidData)
    ✓ Bản ghi tồn tại + chưa xóa      (CheckVerifyId)
    ✓ IS_ACTIVE == 1                    (CheckVerifyIsUnlock)
       ▼
    ✅ UPDATE → Nếu thất bại → rollback giá trị cũ
    ❌ Lỗi: EmrSignAuthToken__SuaThatBai
```

### 6.4. LOCK / UNLOCK

- **Lock**: tồn tại → IS_ACTIVE = 0
- **Unlock**: tồn tại → IS_ACTIVE = 1

### 6.5. DELETE (Truncate)

**Cách gọi**: `POST api/EmrSignerAuthToken/Delete` với body `{ "ApiData": 123 }`

> **Lưu ý**: Controller truyền thẳng `param.ApiData` (long) xuống Manager, **không tạo entity wrapper**.

```
  VALIDATE:
    ✓ Bản ghi tồn tại + chưa xóa      (CheckVerifyId)
    ✓ IS_ACTIVE == 1                    (CheckVerifyIsUnlock)
       ▼
    ✅ TRUNCATE → rollback bằng Update nếu thất bại
```

---

## 7. SignerAuthProcessor - Logic nội bộ (QUAN TRỌNG)

Ngoài 6 API trên, module này còn có **SignerAuthProcessor** - một lớp logic nội bộ chạy **tự động** khi ký số (không qua API).

### 7.1. GetAuthenJson(hsmType) - Lấy phiên hợp lệ

```
  1. Lấy LOGINNAME của người đang đăng nhập
  2. Tìm trong DB: phiên có LOGINNAME + HSM_TYPE khớp
  3. Kiểm tra: EXPIRED_TIME > thời gian hiện tại
  4. Nếu tìm thấy → Trả về AUTHORIZE_INFO (JSON)
  5. Nếu không tìm thấy → Trả về null (cần xác thực mới)
```

### 7.2. UpdateAuthen(jsonAuthen, expiredTime, hsmType, isDelete) - Tạo/cập nhật phiên

```
  1. Nếu isDelete = true:
     → Xóa tất cả phiên cũ cùng LOGINNAME + HSM_TYPE
  2. Tạo phiên mới:
     → LOGINNAME = người đang đăng nhập
     → HSM_TYPE = loại HSM
     → AUTHORIZE_INFO = JSON chứa token
     → EXPIRED_TIME = thời gian hết hạn
  3. Lưu vào DB
```

> **Processor được gọi bởi EmrSign (module ký số)** - khi bác sĩ ký bệnh án, hệ thống tự động kiểm tra và quản lý phiên xác thực HSM.

---

## 8. Sơ đồ Validation

```
╔══════════════════════════════════════════════════════════════════════════╗
║  CREATE                                                                  ║
║    ✓ Entity != null                   (CheckVerifyValidData)              ║
║        ▼                                                                 ║
║    ✅ OK → INSERT                                                         ║
║    ❌ Lỗi: EmrSignAuthToken__TaoThatBai                                   ║
╠══════════════════════════════════════════════════════════════════════════╣
║  UPDATE                                                                  ║
║    ✓ Entity != null                   (CheckVerifyValidData)              ║
║    ✓ Bản ghi tồn tại + chưa xóa      (CheckVerifyId)                     ║
║    ✓ IS_ACTIVE == 1                    (CheckVerifyIsUnlock)               ║
║        ▼                                                                 ║
║    ✅ OK → UPDATE (DenyUpdate: CREATOR, APP_CREATOR, CREATE_TIME)          ║
║    ❌ Lỗi: EmrSignAuthToken__SuaThatBai                                   ║
╠══════════════════════════════════════════════════════════════════════════╣
║  LOCK:   ✓ tồn tại → IS_ACTIVE = 0                                       ║
║  UNLOCK: ✓ tồn tại → IS_ACTIVE = 1                                       ║
╠══════════════════════════════════════════════════════════════════════════╣
║  DELETE (Truncate)                                                       ║
║    ✓ Bản ghi tồn tại + chưa xóa                                          ║
║    ✓ IS_ACTIVE == 1                    (phải mở khóa)                     ║
║        ▼                                                                 ║
║    ✅ OK → TRUNCATE                                                       ║
╚══════════════════════════════════════════════════════════════════════════╝
```

> **Lưu ý**: Validation **đơn giản hơn** nhiều module khác - chỉ kiểm tra null, tồn tại, và trạng thái khóa. Không có CheckVerifyExistsCode hay CheckVerifyConstraint.

---

## 9. Bảng tổng hợp API

| # | API | HTTP Method | URI | Gửi lên (Input) | Nhận về (Output) |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrSignerAuthToken/Get` | Query string (filter) | `List<EMR_SIGNER_AUTH_TOKEN>` |
| 2 | Create | **POST** | `api/EmrSignerAuthToken/Create` | JSON: `EMR_SIGNER_AUTH_TOKEN` | `EMR_SIGNER_AUTH_TOKEN` |
| 3 | Update | **POST** | `api/EmrSignerAuthToken/Update` | JSON: `EMR_SIGNER_AUTH_TOKEN` | `EMR_SIGNER_AUTH_TOKEN` |
| 4 | Lock | **POST** | `api/EmrSignerAuthToken/Lock` | JSON: `EMR_SIGNER_AUTH_TOKEN` (ID) | `EMR_SIGNER_AUTH_TOKEN` |
| 5 | Unlock | **POST** | `api/EmrSignerAuthToken/Unlock` | JSON: `EMR_SIGNER_AUTH_TOKEN` (ID) | `EMR_SIGNER_AUTH_TOKEN` |
| 6 | Delete | **POST** | `api/EmrSignerAuthToken/Delete` | JSON: `long` (ID) | `true` / `false` |

---

## 10. Ví dụ Request / Response

### 10.1. GET - Lấy phiên của 1 người ký

```
GET api/EmrSignerAuthToken/Get?LOGINNAME=bsNguyen&IS_ACTIVE=1
```

Response:
```json
{
  "Success": true,
  "Count": 1,
  "Data": [
    {
      "ID": 1,
      "LOGINNAME": "bsNguyen",
      "HSM_TYPE": 1,
      "AUTHORIZE_INFO": "{\"sessionId\":\"abc123\",\"accessToken\":\"xyz789\",\"certSerial\":\"HSM-001\"}",
      "EXPIRED_TIME": 20240115160000,
      "IS_ACTIVE": 1,
      "CREATE_TIME": 20240115143000,
      "CREATOR": "bsNguyen"
    }
  ]
}
```

### 10.2. CREATE - Tạo phiên mới

```json
{
  "ApiData": {
    "LOGINNAME": "bsNguyen",
    "HSM_TYPE": 1,
    "AUTHORIZE_INFO": "{\"sessionId\":\"new123\",\"accessToken\":\"newXyz\"}",
    "EXPIRED_TIME": 20240115180000
  }
}
```

### 10.3. UPDATE - Gia hạn phiên

```json
{
  "ApiData": {
    "ID": 1,
    "LOGINNAME": "bsNguyen",
    "HSM_TYPE": 1,
    "AUTHORIZE_INFO": "{\"sessionId\":\"abc123\",\"accessToken\":\"refreshed\"}",
    "EXPIRED_TIME": 20240115200000
  }
}
```

### 10.4. DELETE

```json
{ "ApiData": 1 }
```

---

## 11. Error Codes (Mã lỗi)

| Bug Code | Ý nghĩa | Khi nào xảy ra? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | Entity null |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại hoặc đã xóa |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Update/Delete bản ghi đã Lock |
| `EmrSignAuthToken__TaoThatBai` | Tạo phiên thất bại | INSERT vào DB thất bại |
| `EmrSignAuthToken__SuaThatBai` | Sửa phiên thất bại | UPDATE vào DB thất bại |

---

## 12. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: Phiên có thời hạn (EXPIRED_TIME)
Phiên xác thực **sẽ hết hạn**. Khi `EXPIRED_TIME < thời gian hiện tại` → phiên không còn hợp lệ, cần xác thực lại với HSM.

### Quy tắc 2: AUTHORIZE_INFO là JSON
Field `AUTHORIZE_INFO` lưu **JSON string** chứa thông tin phiên từ HSM. Format JSON phụ thuộc vào loại HSM (HSM_TYPE).

### Quy tắc 3: 1 người có thể có nhiều phiên
Mỗi LOGINNAME + HSM_TYPE tạo 1 phiên riêng. Nếu người dùng dùng nhiều loại HSM → có nhiều bản ghi.

### Quy tắc 4: SignerAuthProcessor quản lý tự động
Ngoài API, **SignerAuthProcessor** tự động tạo/xóa phiên khi ký số. Developer **không cần** gọi API Create/Delete thủ công khi implement luồng ký.

### Quy tắc 5: Thuộc DocumentBO
Module nằm trong **DocumentBusinessObject** - cùng nhóm với EmrSign, EmrAttachment...

### Quy tắc 6: DenyUpdate fields
`CREATOR`, `APP_CREATOR`, `CREATE_TIME` không thể sửa.

### Quy tắc 7: Validation đơn giản
Chỉ kiểm tra: null, tồn tại, trạng thái khóa. Không có ExistsCode hay Constraint check.

---

## 13. Mối quan hệ với EmrSign

EmrSignerAuthToken là **module hỗ trợ** cho EmrSign (ký số):

```
  Bác sĩ muốn ký bệnh án
       │
       ▼
  EmrSign.SignPdfHsm()           ← API ký số
       │
       ▼
  SignerAuthProcessor            ← Logic nội bộ
  .GetAuthenJson(hsmType)
       │
       ├── Tìm phiên hợp lệ trong EMR_SIGNER_AUTH_TOKEN
       │
       ├── Nếu CÓ → Dùng AUTHORIZE_INFO → Ký HSM → Thành công
       │
       └── Nếu KHÔNG → Yêu cầu xác thực HSM
                → Lưu phiên mới (UpdateAuthen)
                → Ký HSM → Thành công
```

---

## 14. So sánh với EmrPatientCertificate

| Tiêu chí | EmrPatientCertificate | EmrSignerAuthToken |
|-----------|----------------------|-------------------|
| **Đối tượng** | Chứng thư số **bệnh nhân** | Phiên xác thực **bác sĩ** |
| **Thời hạn** | Dài (năm) | **Ngắn** (giờ/ngày) |
| **Tích hợp HSM** | Check + Register | **Session management** |
| **CCCD/LOGINNAME** | CCCD_NUMBER (unique) | LOGINNAME |
| **Dữ liệu đặc biệt** | SIGN_IMAGE (binary) | **AUTHORIZE_INFO** (JSON) |
| **Processor nội bộ** | Không | **Có** (SignerAuthProcessor) |
| **Complexity** | Cao (Check, Register, X.509) | **Trung bình** |

---

## 15. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrSignerAuthTokenController.cs          # Create, Update, Lock, Unlock, Delete
  └── EmrSignerAuthTokenControllerGet.cs       # Get

EMR.BusinessManager/
  ├── Manager/EmrSignerAuthTokenManager.cs     # Create, Update, Lock, Unlock, Delete
  ├── Processor/SignerAuthProcessor.cs         # ← Logic nội bộ: GetAuthenJson, UpdateAuthen
  └── DocumentBO/EmrSignerAuthToken/
      ├── Create/
      │   ├── EmrSignerAuthTokenCreateFactory.cs
      │   ├── EmrSignerAuthTokenCreateBehaviorEv.cs
      │   └── EmrSignerAuthTokenCreateBehaviorListEv.cs
      ├── Update/
      │   ├── EmrSignerAuthTokenUpdateFactory.cs
      │   ├── EmrSignerAuthTokenUpdateBehaviorEv.cs
      │   └── EmrSignerAuthTokenUpdateBehaviorListEv.cs
      └── Delete/
          ├── EmrSignerAuthTokenDeleteFactory.cs
          ├── EmrSignerAuthTokenDeleteBehaviorEv.cs
          └── EmrSignerAuthTokenDeleteBehaviorListEv.cs

EMR.GetManager/
  ├── Manager/EmrSignerAuthTokenGetManager.cs
  └── GetDocumentBO/EmrSignerAuthToken/Ev/
      ├── EmrSignerAuthTokenFilterQuery.cs
      ├── EmrSignerAuthTokenGetBehaviorFactory.cs
      ├── EmrSignerAuthTokenGetBehaviorFilterQuery.cs
      ├── EmrSignerAuthTokenGetBehaviorId.cs
      └── EmrSignerAuthTokenGetBehaviorListId.cs

EMR.CheckBusiness/EmrSignerAuthToken/
  ├── EmrSignerAuthTokenCheckVerifyValidData.cs   # Entity != null
  ├── EmrSignerAuthTokenCheckVerifyId.cs           # Tồn tại + chưa xóa
  └── EmrSignerAuthTokenCheckVerifyIsUnlock.cs     # IS_ACTIVE == 1

EMR.DAO/EmrSignerAuthToken/
  ├── EmrSignerAuthTokenDAO.cs
  ├── EmrSignerAuthTokenCreate.cs
  ├── EmrSignerAuthTokenUpdate.cs
  ├── EmrSignerAuthTokenGet.cs
  ├── EmrSignerAuthTokenDelete.cs
  ├── EmrSignerAuthTokenTruncate.cs
  └── EmrSignerAuthTokenCheck.cs

EMR.DAO/StagingObject/EmrSignerAuthTokenSO.cs
EMR.EFMODEL/DataModels/EMR_SIGNER_AUTH_TOKEN.cs
EMR.Filter/EmrSignerAuthTokenFilter.cs

╔══════════════════════════════════════════════════════════════════╗
║  KHÔNG CÓ:                                                      ║
║  ✗ Lock/Unlock Behavior riêng (dùng chung DocumentBO)           ║
║  ✗ SDO riêng                                                    ║
║  ✗ URI constants                                                ║
║  ✗ Truncate Behavior riêng (Delete behavior gọi Truncate DAO)  ║
╚══════════════════════════════════════════════════════════════════╝
```
