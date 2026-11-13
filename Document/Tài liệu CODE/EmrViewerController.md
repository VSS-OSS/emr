# Tài Liệu Nghiệp Vụ - EmrViewerController

## Quản lý yêu cầu xem hồ sơ bệnh án (Viewer Request) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_VIEWER** là bảng lưu **yêu cầu xem hồ sơ bệnh án**. Khi hồ sơ đã được **lưu trữ** (archived), nhân viên y tế muốn xem lại phải **gửi yêu cầu** và chờ **phê duyệt**. Module này quản lý toàn bộ quy trình: **yêu cầu → phê duyệt/từ chối → xem trong thời hạn**.

> **Ví dụ dễ hiểu**: Giống như khi muốn mượn hồ sơ đã lưu trữ trong kho. Bạn phải: (1) Viết phiếu yêu cầu "Tôi muốn xem hồ sơ BN Nguyễn Văn A, đợt điều trị 15/01/2024, đến ngày 30/01/2024" → (2) Trưởng kho xét duyệt → (3) Được duyệt → xem trong thời hạn. Module **EmrViewer** quản lý "phiếu yêu cầu" đó.

### Controller này có bao nhiêu API?

Tổng cộng **10 API**:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách yêu cầu (EMR_VIEWER) |
| | GetView | Lấy kèm thông tin BN + đợt điều trị (V_EMR_VIEWER) |
| **Tạo mới** | Create | Tạo 1 yêu cầu xem |
| | CreateList | Tạo nhiều yêu cầu cùng lúc |
| **Cập nhật** | Update | Sửa yêu cầu |
| **Phê duyệt** | **Approve** | **Duyệt yêu cầu** (cho phép xem) |
| | **Reject** | **Từ chối yêu cầu** |
| **Khóa/Mở** | Lock | Khóa yêu cầu |
| | Unlock | Mở khóa yêu cầu |
| **Xóa** | Delete | Xóa yêu cầu |

### Điểm đặc biệt

1. **Có workflow phê duyệt**: Approve + Reject - luồng duyệt yêu cầu xem hồ sơ
2. **Tự động gán người yêu cầu**: Create tự gán REQUEST_LOGINNAME/USERNAME từ token đăng nhập
3. **REQUEST_FINISH_TIME**: Thời hạn xem - sau thời hạn này không được xem nữa
4. **V_EMR_VIEWER phong phú**: View join thêm ~20 field từ EMR_TREATMENT (thông tin BN, chẩn đoán, thời gian...)
5. **Filter đặc biệt cho View**: IS_REQUEST, IS_APPROVAL, IS_DIS_APPROVAL (lọc theo trạng thái phê duyệt)
6. **Thuộc TreatmentBO**: Cùng Business Object với EmrTreatment

---

## 2. Sơ đồ Entity Relationship

```
┌──────────────────────┐       ┌──────────────────────────────────────┐
│  EMR_TREATMENT       │       │  EMR_VIEWER                          │
│  (Đợt điều trị)      │       │  (Yêu cầu xem hồ sơ)               │
├──────────────────────┤       ├──────────────────────────────────────┤
│ PK  ID               │──┐    │ PK  ID                               │
│     TREATMENT_CODE   │  │    │ FK  TREATMENT_ID                     │
│     PATIENT_CODE     │  └──>│                                      │
│     FIRST_NAME       │ 1   N│     REQUEST_LOGINNAME (ai yêu cầu)   │
│     STORE_TIME       │       │     REQUEST_USERNAME                  │
│     ...              │       │     DEPARTMENT_CODE / NAME            │
└──────────────────────┘       │     REQUEST_FINISH_TIME (thời hạn)   │
                               │                                      │
                               │     APPROVAL_TIME (khi nào duyệt)    │
                               │     APPROVAL_LOGINNAME (ai duyệt)    │
                               │     APPROVAL_USERNAME                 │
                               │     FINISH_TIME (hạn xem sau duyệt)  │
                               │                                      │
                               │     REJECT_TIME (khi nào từ chối)    │
                               │     REASON (lý do)                   │
                               │                                      │
                               │     IS_ACTIVE, IS_DELETE              │
                               └──────────────────────────────────────┘

V_EMR_VIEWER = EMR_VIEWER + thông tin từ TREATMENT:
  TREATMENT_CODE, PATIENT_CODE, FIRST_NAME, LAST_NAME, DOB, GENDER,
  CARD_CODE, HEIN_CARD_NUMBER, ICD_CODE, ICD_NAME,
  IN_TIME, OUT_TIME, STORE_TIME, DATA_STORE_CODE...
```

---

## 3. Data Model

### 3.1. EMR_VIEWER - Bảng yêu cầu xem

**Nhóm: Người yêu cầu**

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng (PK) | Tự động |
| `TREATMENT_ID` | `long` | **FK → EMR_TREATMENT** (xem hồ sơ nào) | **Có** (> 0) |
| `REQUEST_LOGINNAME` | `string` | Tên đăng nhập người yêu cầu | Hệ thống tự gán |
| `REQUEST_USERNAME` | `string` | Họ tên người yêu cầu | Hệ thống tự gán |
| `DEPARTMENT_CODE` / `NAME` | `string` | Khoa của người yêu cầu | Không |
| `REQUEST_FINISH_TIME` | `long` | **Thời hạn muốn xem đến** | **Có** (> 0) |

**Nhóm: Phê duyệt**

| Field | Type | Mô tả |
|---|---|---|
| `APPROVAL_TIME` | `long?` | Thời gian phê duyệt (null = chưa duyệt) |
| `APPROVAL_LOGINNAME` | `string` | Người phê duyệt |
| `APPROVAL_USERNAME` | `string` | Họ tên người phê duyệt |
| `FINISH_TIME` | `long?` | Thời hạn xem (gán khi duyệt) |

**Nhóm: Từ chối**

| Field | Type | Mô tả |
|---|---|---|
| `REJECT_TIME` | `long?` | Thời gian từ chối (null = chưa từ chối) |
| `REASON` | `string` | Lý do từ chối |

**Nhóm: Trạng thái & Audit**

| Field | Type | Mô tả |
|---|---|---|
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = khóa |
| `IS_DELETE` | `short?` | `1` = đã xóa |
| `GROUP_CODE` | `string` | Mã nhóm |
| `CREATE_TIME` / `MODIFY_TIME` | `long?` | Thời gian |
| `CREATOR` / `MODIFIER` | `string` | Người tạo/sửa |

### 3.2. V_EMR_VIEWER - View (join thêm thông tin BN + đợt điều trị)

Tất cả field của EMR_VIEWER + ~20 field từ EMR_TREATMENT:

| Field bổ sung | Mô tả |
|---|---|
| `TREATMENT_CODE` | Mã đợt điều trị |
| `PATIENT_CODE` | Mã bệnh nhân |
| `FIRST_NAME` / `LAST_NAME` | Họ tên BN |
| `DOB` / `GENDER_CODE` / `GENDER_NAME` | Ngày sinh, giới tính |
| `CARD_CODE` / `HEIN_CARD_NUMBER` | CMND, thẻ BHYT |
| `ICD_CODE` / `ICD_NAME` / `ICD_SUB_CODE` | Chẩn đoán |
| `IN_TIME` / `OUT_TIME` | Thời gian nhập/xuất viện |
| `STORE_TIME` / `STORE_DATE` | Thời gian lưu trữ |
| `DATA_STORE_CODE` / `DATA_STORE_NAME` | Kho lưu trữ |
| `VIR_PATIENT_NAME` | Họ tên đầy đủ |

---

## 4. Sơ đồ State Machine - Luồng phê duyệt

```
  ┌──────────────────────────┐
  │  TẠO YÊU CẦU             │
  │  (API Create/CreateList)  │
  │  REQUEST_LOGINNAME = user │
  │  REQUEST_FINISH_TIME = ?  │
  └────────────┬─────────────┘
               │
               ▼
  ┌───────────────────────────────┐
  │  CHỜ PHÊ DUYỆT (PENDING)     │
  │  APPROVAL_TIME = null          │
  │  REJECT_TIME = null            │
  │                                │
  │  ✓ Được phép: Update           │
  │  ✓ Được phép: Approve / Reject │
  │  ✓ Được phép: Lock / Delete    │
  └────┬──────────────────┬────────┘
       │                  │
  API Approve        API Reject
       │                  │
       ▼                  ▼
  ┌──────────────────┐  ┌──────────────────┐
  │  ĐÃ DUYỆT        │  │  ĐÃ TỪ CHỐI     │
  │  APPROVAL_TIME ≠ 0 │  │  REJECT_TIME ≠ 0 │
  │  APPROVAL_LOGINNAME│  │  REASON = "..."   │
  │  FINISH_TIME = ?    │  │                  │
  │                    │  │  Người yêu cầu   │
  │  Người yêu cầu    │  │  KHÔNG được xem   │
  │  ĐƯỢC XEM hồ sơ   │  │  hồ sơ           │
  │  đến FINISH_TIME   │  │                  │
  └──────────────────┘  └──────────────────┘

  ╔═══════════════════════════════════════════════════════╗
  ║  Quy tắc phê duyệt:                                  ║
  ║  - Chỉ duyệt/từ chối khi CHƯA duyệt VÀ CHƯA từ chối║
  ║  - Đã duyệt → KHÔNG thể từ chối (và ngược lại)      ║
  ║  - Approve tự gán APPROVAL_LOGINNAME từ token         ║
  ║  - Reject tự gán REJECT_TIME = thời gian hiện tại    ║
  ╚═══════════════════════════════════════════════════════╝
```

---

## 5. Luồng xử lý chi tiết

### 5.1. GET / GetView

**Cách gọi**:
- `GET api/EmrViewer/Get?TREATMENT_ID=100&IS_ACTIVE=1`
- `GET api/EmrViewer/GetView?IS_REQUEST=true&DEPARTMENT_CODE__EXACT=NOI`

**Filter Entity (Get)**:

| Tham số | Ý nghĩa |
|---------|---------|
| `TREATMENT_ID` / `TREATMENT_IDs` | Lọc theo đợt điều trị |
| `REQUEST_LOGINNAME__EXACT` | Lọc theo người yêu cầu |
| `APPROVAL_LOGINNAME__EXACT` | Lọc theo người duyệt |
| `DEPARTMENT_CODE__EXACT` | Lọc theo khoa |
| `REQUEST_FINISH_TIME_FROM` / `TO` | Khoảng thời hạn yêu cầu |
| `APPROVAL_TIME_FROM` / `TO` | Khoảng thời gian duyệt |
| `FINISH_TIME_FROM` / `TO` | Khoảng thời hạn xem |

**Filter View bổ sung (GetView)**:

| Tham số | Ý nghĩa |
|---------|---------|
| `TREATMENT_CODE__EXACT` | Lọc theo mã đợt điều trị |
| `DATA_STORE_CODE__EXACT` | Lọc theo kho lưu trữ |
| `IS_REQUEST` | `true` = **đang chờ duyệt** (APPROVAL_TIME=null AND REJECT_TIME=null) |
| `IS_APPROVAL` | `true` = **đã duyệt** (APPROVAL_TIME ≠ null) |
| `IS_DIS_APPROVAL` | `true` = **đã từ chối** (REJECT_TIME ≠ null) |

### 5.2. CREATE - Tạo yêu cầu xem

```
  VALIDATE:
    ✓ TREATMENT_ID > 0                   (phải chỉ định hồ sơ)
    ✓ REQUEST_FINISH_TIME > 0            (phải có thời hạn)
       ▼
    Tự động gán:
      REQUEST_LOGINNAME = token hiện tại
      REQUEST_USERNAME = token hiện tại
       ▼
    ✅ INSERT
```

### 5.3. APPROVE - Duyệt yêu cầu

```
  VALIDATE:
    ✓ Bản ghi tồn tại                   (CheckVerifyId)
    ✓ APPROVAL_TIME == null              (chưa duyệt)
    ✓ REJECT_TIME == null                (chưa từ chối)
    ✓ IS_ACTIVE == 1                     (mở khóa)
       ▼
    Tự động gán:
      APPROVAL_TIME = thời gian hiện tại
      APPROVAL_LOGINNAME = token hiện tại
      APPROVAL_USERNAME = token hiện tại
      FINISH_TIME = từ input data
       ▼
    ✅ UPDATE
```

### 5.4. REJECT - Từ chối yêu cầu

```
  VALIDATE:
    ✓ Bản ghi tồn tại                   (CheckVerifyId)
    ✓ APPROVAL_TIME == null              (chưa duyệt)
    ✓ REJECT_TIME == null                (chưa từ chối)
       ▼
    Tự động gán:
      REJECT_TIME = thời gian hiện tại
       ▼
    ✅ UPDATE
```

---

## 6. Bảng tổng hợp API

| # | API | HTTP | URI | Input | Output |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrViewer/Get` | Filter query | `List<EMR_VIEWER>` |
| 2 | GetView | **GET** | `api/EmrViewer/GetView` | View filter query | `List<V_EMR_VIEWER>` |
| 3 | Create | **POST** | `api/EmrViewer/Create` | `EMR_VIEWER` | `EMR_VIEWER` |
| 4 | CreateList | **POST** | `api/EmrViewer/CreateList` | `List<EMR_VIEWER>` | `List<EMR_VIEWER>` |
| 5 | Update | **POST** | `api/EmrViewer/Update` | `EMR_VIEWER` | `EMR_VIEWER` |
| 6 | **Approve** | **POST** | `api/EmrViewer/Approve` | `EMR_VIEWER` | `EMR_VIEWER` |
| 7 | **Reject** | **POST** | `api/EmrViewer/Reject` | `EMR_VIEWER` | `EMR_VIEWER` |
| 8 | Lock | **POST** | `api/EmrViewer/Lock` | `EMR_VIEWER` (ID) | `EMR_VIEWER` |
| 9 | Unlock | **POST** | `api/EmrViewer/Unlock` | `EMR_VIEWER` (ID) | `EMR_VIEWER` |
| 10 | Delete | **POST** | `api/EmrViewer/Delete` | `long` (ID) | `bool` |

---

## 7. Ví dụ Request / Response

### 7.1. GetView - Xem danh sách yêu cầu đang chờ duyệt

```
GET api/EmrViewer/GetView?IS_REQUEST=true&IS_ACTIVE=1
```

Response:
```json
{
  "Success": true,
  "Count": 2,
  "Data": [
    {
      "ID": 1,
      "TREATMENT_ID": 100,
      "TREATMENT_CODE": "DT-2024-001",
      "PATIENT_CODE": "BN001",
      "FIRST_NAME": "Nguyễn Văn A",
      "DOB": 19900115000000,
      "ICD_NAME": "Viêm phổi",
      "IN_TIME": 20240115000000,
      "OUT_TIME": 20240120000000,
      "STORE_TIME": 20240201000000,
      "DATA_STORE_CODE": "KHO01",
      "REQUEST_LOGINNAME": "bsNguyen",
      "REQUEST_USERNAME": "BS. Nguyễn Văn B",
      "DEPARTMENT_NAME": "Khoa Nội",
      "REQUEST_FINISH_TIME": 20240215000000,
      "APPROVAL_TIME": null,
      "REJECT_TIME": null,
      "IS_ACTIVE": 1
    }
  ]
}
```

### 7.2. CREATE - Gửi yêu cầu xem hồ sơ

```json
{
  "ApiData": {
    "TREATMENT_ID": 100,
    "DEPARTMENT_CODE": "NOI",
    "DEPARTMENT_NAME": "Khoa Nội",
    "REQUEST_FINISH_TIME": 20240215000000
  }
}
```

> `REQUEST_LOGINNAME` và `REQUEST_USERNAME` **tự động gán** từ token đăng nhập.

### 7.3. APPROVE - Duyệt yêu cầu

```json
{
  "ApiData": {
    "ID": 1,
    "FINISH_TIME": 20240215000000
  }
}
```

Response: Entity với APPROVAL_TIME, APPROVAL_LOGINNAME đã được gán.

### 7.4. REJECT - Từ chối yêu cầu

```json
{
  "ApiData": {
    "ID": 1,
    "REASON": "Không đủ quyền hạn xem hồ sơ khoa khác"
  }
}
```

---

## 8. Error Codes

| Bug Code | Ý nghĩa | Khi nào? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | TREATMENT_ID <= 0 hoặc REQUEST_FINISH_TIME <= 0 |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Update/Approve bản ghi đã Lock |
| `Common__NghiepVuDaDuocXuLy` | Nghiệp vụ đã xử lý | Cố Approve/Reject yêu cầu đã duyệt/từ chối |

---

## 9. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: TREATMENT_ID + REQUEST_FINISH_TIME bắt buộc
Mỗi yêu cầu phải chỉ định **hồ sơ nào** (TREATMENT_ID) và **xem đến khi nào** (REQUEST_FINISH_TIME).

### Quy tắc 2: Tự động gán người yêu cầu
Create tự gán `REQUEST_LOGINNAME` và `REQUEST_USERNAME` từ token đăng nhập. Client **không cần truyền**.

### Quy tắc 3: Chỉ duyệt/từ chối 1 lần
- Đã Approve → **KHÔNG thể** Reject (và ngược lại)
- Đã Approve → **KHÔNG thể** Approve lại
- Đã Reject → **KHÔNG thể** Reject lại

### Quy tắc 4: Approve tự gán thông tin người duyệt
Approve tự gán `APPROVAL_TIME`, `APPROVAL_LOGINNAME`, `APPROVAL_USERNAME` từ token. Client chỉ cần truyền `ID` + `FINISH_TIME`.

### Quy tắc 5: FINISH_TIME là thời hạn xem
Sau khi duyệt, người yêu cầu chỉ được xem hồ sơ **trong thời hạn** FINISH_TIME. EmrTreatment.CheckViewer kiểm tra FINISH_TIME khi xác thực quyền xem.

### Quy tắc 6: Liên kết với EmrTreatment.CheckViewer
Khi gọi `EmrTreatment/CheckViewer`, hệ thống kiểm tra EMR_VIEWER để xác thực quyền xem hồ sơ đã lưu trữ.

### Quy tắc 7: Thuộc TreatmentBO
Module nằm trong **TreatmentBusinessObject** - cùng nhóm với EmrTreatment.

### Quy tắc 8: View filter đặc biệt
- `IS_REQUEST=true` → chỉ yêu cầu **đang chờ** (chưa duyệt, chưa từ chối)
- `IS_APPROVAL=true` → chỉ yêu cầu **đã duyệt**
- `IS_DIS_APPROVAL=true` → chỉ yêu cầu **đã từ chối**

---

## 10. Mối quan hệ trong hệ thống

```
  EMR_TREATMENT (Đợt điều trị)
       │
       │ Khi STORE_TIME != null (đã lưu trữ)
       │ → Quyền xem bị hạn chế
       │
       │ 1:N
       ▼
  EMR_VIEWER (Yêu cầu xem)          ← MODULE NÀY
       │
       │ Được kiểm tra bởi:
       ▼
  EmrTreatment.CheckViewer()
       │
       │ Logic:
       │ 1. Nếu có STORE_TIME (đã lưu trữ)
       │ 2. Tìm EMR_VIEWER cho user + treatment
       │ 3. Kiểm tra APPROVAL_TIME != null (đã duyệt)
       │ 4. Kiểm tra FINISH_TIME > now (còn hạn)
       │ 5. Nếu OK → cho xem. Nếu không → từ chối
       └─→ true/false
```

---

## 11. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrViewerController.cs              # Create, CreateList, Update, Lock, Unlock, Delete, Approve, Reject
  └── EmrViewerControllerGet.cs           # Get, GetView

EMR.BusinessManager/
  ├── Manager/EmrViewerManager.cs         # Create, CreateT, Update, Lock, Unlock, Delete
  ├── Manager/EmrViewerManagerPlus.cs     # Approve, Reject
  └── TreatmentBO/EmrViewer/              # ← TreatmentBO (cùng với Treatment)
      ├── Create/
      │   ├── EmrViewerCreateFactory.cs
      │   ├── EmrViewerCreateBehaviorEv.cs     # Tự gán REQUEST_LOGINNAME
      │   └── EmrViewerCreateBehaviorListEv.cs
      ├── Update/
      │   ├── EmrViewerUpdateFactory.cs
      │   ├── EmrViewerUpdateBehaviorEv.cs
      │   └── EmrViewerUpdateBehaviorListEv.cs
      ├── Delete/ + Truncate/              # Delete, Truncate behaviors
      ├── ChangeLock/Lock/ + Unlock/       # Lock, Unlock behaviors
      ├── Approve/                          # ← Phê duyệt
      │   └── EmrViewerApproveBehaviorEv.cs # Gán APPROVAL_TIME/LOGINNAME
      └── Reject/                           # ← Từ chối
          └── EmrViewerRejectBehaviorEv.cs  # Gán REJECT_TIME

EMR.GetManager/
  ├── Manager/EmrViewerGetManager.cs       # Get + GetView
  └── GetTreatmentBO/EmrViewer/
      ├── Ev/                               # Entity behaviors + FilterQuery
      └── V/                                # View behaviors + ViewFilterQuery

EMR.CheckBusiness/EmrViewer/
  ├── EmrViewerCheckVerifyValidData.cs     # TREATMENT_ID > 0, REQUEST_FINISH_TIME > 0
  ├── EmrViewerCheckVerifyId.cs
  ├── EmrViewerCheckVerifyIsApproval.cs    # Chưa duyệt (APPROVAL_TIME == null)
  ├── EmrViewerCheckVerifyIsReject.cs      # Chưa từ chối (REJECT_TIME == null)
  ├── EmrViewerCheckVerifyIsLock.cs
  ├── EmrViewerCheckVerifyIsUnlock.cs
  └── EmrViewerCheckVerifyConstraint.cs    # TODO

EMR.DAO/EmrViewer/
  ├── EmrViewerDAO.cs + workers
  └── EmrViewerSO.cs (StagingObject)

EMR.EFMODEL/DataModels/EMR_VIEWER.cs
EMR.EFMODEL/DataModels/V_EMR_VIEWER.cs     # View: + thông tin BN + đợt điều trị
EMR.Filter/EmrViewerFilter.cs              # TREATMENT_ID, REQUEST_LOGINNAME, APPROVAL_LOGINNAME...
EMR.Filter/EmrViewerViewFilter.cs          # + IS_REQUEST, IS_APPROVAL, IS_DIS_APPROVAL
EMR.URI/EmrViewer.cs
```
