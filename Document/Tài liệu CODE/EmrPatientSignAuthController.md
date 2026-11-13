# Tài Liệu Nghiệp Vụ - EmrPatientSignAuthController

## Quản lý xác thực ký số của bệnh nhân (Patient Sign Authorization) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_PATIENT_SIGN_AUTH** là bảng lưu **trạng thái xác thực ký số** của bệnh nhân. Khi bệnh nhân cần ký vào bệnh án điện tử, hệ thống ghi lại **ai đã được ủy quyền ký, trạng thái ủy quyền thế nào** (đang chờ, thành công, thất bại).

> **Ví dụ dễ hiểu**: Giống như khi bạn làm giao dịch ngân hàng online, ngân hàng ghi lại lịch sử "Ai đã xác thực giao dịch này? Trạng thái xác thực là gì? (Thành công / Đang chờ / Thất bại)". Module này làm việc tương tự nhưng cho **việc ký số bệnh án**.

### Controller này có bao nhiêu API?

**Chỉ có 1 API duy nhất**: **Get** (đọc dữ liệu).

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách xác thực ký số (filter, phân trang) |

### Điểm đặc biệt - Tại sao chỉ có API Get?

Đây là module **READ-ONLY qua API**. Không có API Create/Update/Delete/Lock/Unlock.

**Lý do**: Dữ liệu xác thực ký số được **tạo và cập nhật bởi hệ thống backend nội bộ** (qua các module ký số khác như EmrSign, EmrSignerFlow...), không phải từ client gọi trực tiếp. Client chỉ cần **đọc** trạng thái xác thực để hiển thị trên giao diện.

> **Tóm lại**: Module này giống như "bảng theo dõi" - bạn chỉ được xem, không được sửa trực tiếp. Dữ liệu được cập nhật tự động bởi hệ thống khi có sự kiện ký số xảy ra.

### Lưu ý quan trọng về Controller

Có **2 file controller** với code giống nhau:
- `EmrPatientSignAuthController.cs` - class `EmrPatientSignAuthController`
- `EmrPatientSignAuthControllerGet.cs` - class `EmrPatientSignAuthControllerGet`

Cả hai đều có method `Get()` giống nhau. Trong thực tế, routing sẽ dùng 1 trong 2 tùy cấu hình WebAPI.

---

## 2. Sơ đồ kiến trúc tổng quan (Layer Architecture)

Vì chỉ có API Get nên kiến trúc **đơn giản hơn** các module khác - không có tầng BusinessManager, không có Factory/Behavior cho Create/Update/Delete.

```
┌─────────────────────────────────────────────────────────────────────┐
│                          API LAYER                                  │
│  Nhiệm vụ: Nhận HTTP GET request, parse filter, trả response       │
│                                                                     │
│  ┌───────────────────────────────────────────────────────────────┐  │
│  │  EmrPatientSignAuthController / EmrPatientSignAuthCtrlGet     │  │
│  │  (Chỉ có 1 method: Get)                                      │  │
│  └──────────────────────────────┬────────────────────────────────┘  │
└─────────────────────────────────┼──────────────────────────────────┘
                                  │ ManagerContainer
                                  ▼
┌─────────────────────────────────────────────────────────────────────┐
│                        GET MANAGER LAYER                            │
│  Nhiệm vụ: Nhận filter, gọi xuống GetPatientBusiness               │
│                                                                     │
│  ┌───────────────────────────────────────────────────────────────┐  │
│  │  EmrPatientSignAuthGetManager                                 │  │
│  │  + Get<T>(data) → T                                           │  │
│  └──────────────────────────────┬────────────────────────────────┘  │
└─────────────────────────────────┼──────────────────────────────────┘
                                  ▼
┌─────────────────────────────────────────────────────────────────────┐
│                    BUSINESS LOGIC LAYER                              │
│  Nhiệm vụ: Gọi Factory chọn Behavior phù hợp cho Get               │
│                                                                     │
│  ┌───────────────────────────────────────────────────────────────┐  │
│  │  GetPatientBusiness                                           │  │
│  │  (Chỉ đọc dữ liệu, không ghi)                                │  │
│  └──────────────────────────────┬────────────────────────────────┘  │
└─────────────────────────────────┼──────────────────────────────────┘
                                  ▼
┌─────────────────────────────────────────────────────────────────────┐
│                    FACTORY + BEHAVIOR LAYER                          │
│  Nhiệm vụ: Chọn cách truy vấn phù hợp theo kiểu filter            │
│                                                                     │
│  ┌─────────────────────────────┐                                    │
│  │  GetBehaviorFactory          │                                    │
│  │  Nếu data là FilterQuery → GetBhvrFilterQuery                    │
│  │  Nếu data là long (ID)  → GetBhvrId                             │
│  │  Nếu data là List<long>  → GetBhvrListId                        │
│  └──────────────────────────────┘                                    │
└─────────────────────────────────┬───────────────────────────────────┘
                                  ▼
┌─────────────────────────────────────────────────────────────────────┐
│                         DAO LAYER                                    │
│  ┌───────────────────────────────────────────────────────────────┐  │
│  │  EmrPatientSignAuthDAO                                        │  │
│  │  + Get(search, param) → List   Lấy danh sách theo filter     │  │
│  │  + GetById(id) → Entity        Lấy 1 bản ghi theo ID        │  │
│  └──────────────────────────────┬────────────────────────────────┘  │
└─────────────────────────────────┼──────────────────────────────────┘
                                  ▼
                        ┌──────────────┐
                        │   Database   │
                        │   (Oracle)   │
                        └──────────────┘

  ╔══════════════════════════════════════════════════════════╗
  ║  LƯU Ý: Không có BusinessManager Layer cho module này!  ║
  ║  → Không có Create/Update/Delete/Lock/Unlock API        ║
  ║  → Dữ liệu chỉ được ghi bởi hệ thống nội bộ           ║
  ╚══════════════════════════════════════════════════════════╝
```

---

## 3. Sơ đồ Entity Relationship (Quan hệ giữa các bảng)

EMR_PATIENT_SIGN_AUTH là bảng **độc lập** (không có FK), nhưng có liên kết logic qua các field code:

```
┌──────────────────────┐       ┌──────────────────────────────────┐       ┌──────────────────┐
│  PATIENT              │       │  EMR_PATIENT_SIGN_AUTH            │       │  EMR_SIGN_STT    │
│  (Bệnh nhân)         │       │  (Xác thực ký số)                │       │  (Trạng thái ký) │
├──────────────────────┤       ├──────────────────────────────────┤       ├──────────────────┤
│     PERSON_CODE      │──┐    │ PK  ID                            │    ┌─│ ID  1=Success    │
│     PATIENT_NAME     │  │    │     PERSON_CODE                   │    │ │ ID  2=Waiting    │
│                      │  └──>│     TREATMENT_CODE                │    │ │ ID  3=Failed     │
│                      │       │     CONTENT                       │    │ └──────────────────┘
│                      │       │     APP_CODE                      │    │
│                      │       │     HIS_CODE                      │    │
└──────────────────────┘       │     AUTH_STATUS ──────────────────┘    │
                               │     IS_ACTIVE                     │
┌──────────────────────┐       │     IS_DELETE                     │
│  TREATMENT            │       │     GROUP_CODE                    │
│  (Đợt điều trị)      │       │     CREATE_TIME                   │
├──────────────────────┤       │     MODIFY_TIME                   │
│     TREATMENT_CODE   │──────>│     CREATOR                       │
│     PATIENT_CODE     │       │     MODIFIER                      │
│                      │       │     APP_CREATOR                   │
└──────────────────────┘       │     APP_MODIFIER                  │
                               └──────────────────────────────────┘

Liên kết logic (không phải FK):
  PERSON_CODE    → Bệnh nhân nào
  TREATMENT_CODE → Thuộc đợt điều trị nào
  AUTH_STATUS    → Trạng thái (1=Thành công, 2=Đang chờ, 3=Thất bại)
  HIS_CODE       → Mã từ hệ thống HIS bên ngoài
  APP_CODE       → Ứng dụng nào gửi yêu cầu xác thực
```

---

## 4. Data Model (Mô hình dữ liệu)

### 4.1. EMR_PATIENT_SIGN_AUTH - Bảng chính

| Field | Type | DB Type | Mô tả |
|---|---|---|---|
| `ID` | `long` | NUMBER(19) | Mã tự tăng (Primary Key) |
| `PERSON_CODE` | `string` | VARCHAR2(20) | Mã bệnh nhân / cá nhân |
| `TREATMENT_CODE` | `string` | VARCHAR2(20) | Mã đợt điều trị |
| `CONTENT` | `string` | VARCHAR2(500) | Nội dung ủy quyền / mô tả |
| `APP_CODE` | `string` | VARCHAR2(50) | Mã ứng dụng gửi yêu cầu |
| `HIS_CODE` | `string` | VARCHAR2(200) | Mã từ hệ thống HIS |
| `AUTH_STATUS` | `short?` | NUMBER(2) | **Trạng thái xác thực** (xem bảng dưới) |
| `IS_ACTIVE` | `short?` | NUMBER | `1` = hoạt động, `0` = không hoạt động |
| `IS_DELETE` | `short?` | NUMBER | `1` = đã xóa mềm |
| `GROUP_CODE` | `string` | VARCHAR2(50) | Mã nhóm tổ chức |
| `CREATE_TIME` | `long?` | NUMBER(14) | Thời gian tạo |
| `MODIFY_TIME` | `long?` | NUMBER(14) | Thời gian sửa cuối |
| `CREATOR` | `string` | VARCHAR2(50) | Người tạo |
| `MODIFIER` | `string` | VARCHAR2(50) | Người sửa cuối |
| `APP_CREATOR` | `string` | VARCHAR2(50) | Ứng dụng tạo |
| `APP_MODIFIER` | `string` | VARCHAR2(50) | Ứng dụng sửa cuối |

### 4.2. AUTH_STATUS - Giá trị trạng thái xác thực

| Giá trị | Constant | Ý nghĩa tiếng Việt | Mô tả |
|---------|----------|---------------------|--------|
| **1** | `EMR_SIGN_STT.ID__SUCCESS` | **Thành công** | Bệnh nhân đã xác thực ký số thành công |
| **2** | `EMR_SIGN_STT.ID__WAITING` | **Đang chờ** | Yêu cầu xác thực đã gửi, đang chờ bệnh nhân phản hồi |
| **3** | `EMR_SIGN_STT.ID__FAILED` | **Thất bại** | Xác thực thất bại (bệnh nhân từ chối, hết hạn, lỗi...) |

> **Ví dụ**: Khi hệ thống gửi yêu cầu ký số cho bệnh nhân qua app, AUTH_STATUS = 2 (Đang chờ). Khi bệnh nhân xác nhận, AUTH_STATUS chuyển thành 1 (Thành công). Nếu bệnh nhân từ chối hoặc hết thời gian, AUTH_STATUS = 3 (Thất bại).

### 4.3. EmrPatientSignAuthFilter - Tham số filter cho API Get

Kế thừa từ `FilterBase`, bổ sung 3 field lọc chính xác:

| Field | Type | Mô tả |
|---|---|---|
| `TREATMENT_CODE__EXACT` | `string` | Lọc chính xác theo mã đợt điều trị |
| `PERSON_CODE__EXACT` | `string` | Lọc chính xác theo mã bệnh nhân |
| `HIS_CODE__EXACT` | `string` | Lọc chính xác theo mã HIS |

> **Lưu ý**: Hậu tố `__EXACT` nghĩa là lọc **bằng chính xác** (dùng `==`), không phải `LIKE` hay `CONTAINS`.

---

## 5. Sơ đồ State Machine (Vòng đời trạng thái)

Vì module này **chỉ đọc** qua API, trạng thái được quản lý bởi hệ thống nội bộ:

```
┌──────────────────────────────┐
│  Hệ thống gửi yêu cầu       │
│  xác thực ký số cho BN       │
└──────────────┬───────────────┘
               │
               ▼
     ┌──────────────────┐
     │  ĐANG CHỜ         │
     │  AUTH_STATUS = 2   │
     │  (Waiting)         │
     └────┬──────────┬────┘
          │          │
   BN xác nhận   BN từ chối /
          │      hết hạn / lỗi
          ▼          ▼
┌──────────────┐  ┌──────────────┐
│  THÀNH CÔNG  │  │  THẤT BẠI    │
│  AUTH_STATUS  │  │  AUTH_STATUS  │
│  = 1 (Success)│  │  = 3 (Failed) │
└──────────────┘  └──────────────┘

  ╔═══════════════════════════════════════════════════════╗
  ║  CLIENT CHỈ ĐƯỢC ĐỌC trạng thái qua API Get          ║
  ║  Hệ thống nội bộ TỰ THAY ĐỔI trạng thái             ║
  ║  (qua module EmrSign, EmrSignerFlow...)               ║
  ╚═══════════════════════════════════════════════════════╝
```

---

## 6. Luồng xử lý chi tiết API Get

### 6.1. GET - Lấy danh sách xác thực ký số

**Mục đích**: Client muốn xem danh sách trạng thái xác thực ký số. Thường gọi khi cần hiển thị "Bệnh nhân đã ký chưa?" trên giao diện.

**Cách gọi**: `GET api/EmrPatientSignAuth/Get?TREATMENT_CODE__EXACT=DT001&IS_ACTIVE=1`

**Luồng đi của dữ liệu**:
1. Client gửi request GET với filter trên query string
2. Controller dùng `[ApiParamFilter]` parse query string → `EmrPatientSignAuthFilterQuery`
3. FilterQuery build LINQ expressions từ các tham số filter
4. DAO chạy query với WHERE + ORDER BY + SKIP/TAKE
5. Trả về danh sách kết quả

```
Client          Controller          ManagerCtn         GetManager        GetPatientBiz      GetBhvrFactory     GetBhvrFQ          FilterQuery        DAO                Database
  │                 │                   │                  │                  │                  │                  │                  │                  │                  │
  │ GET /Get?params │                   │                  │                  │                  │                  │                  │                  │                  │
  │────────────────>│                   │                  │                  │                  │                  │                  │                  │                  │
  │                 │ Parse query       │                  │                  │                  │                  │                  │                  │                  │
  │                 │ string → FilterQry│                  │                  │                  │                  │                  │                  │                  │
  │                 │──────────────────>│                  │                  │                  │                  │                  │                  │                  │
  │                 │                   │ Get<List>()      │                  │                  │                  │                  │                  │                  │
  │                 │                   │─────────────────>│                  │                  │                  │                  │                  │                  │
  │                 │                   │                  │─────────────────>│                  │                  │                  │                  │                  │
  │                 │                   │                  │                  │ MakeIGet()       │                  │                  │                  │                  │
  │                 │                   │                  │                  │─────────────────>│                  │                  │                  │                  │
  │                 │                   │                  │                  │  GetBhvrFQ       │                  │                  │                  │                  │
  │                 │                   │                  │                  │<─────────────────│                  │                  │                  │                  │
  │                 │                   │                  │                  │                  │                  │                  │                  │                  │
  │                 │                   │                  │                  │ Get()             │                  │                  │                  │                  │
  │                 │                   │                  │                  │─────────────────────────────────────>│                  │                  │                  │
  │                 │                   │                  │                  │                  │                  │ Query()           │                  │                  │
  │                 │                   │                  │                  │                  │                  │─────────────────>│                  │                  │
  │                 │                   │                  │                  │                  │                  │                  │ Build LINQ       │                  │
  │                 │                   │                  │                  │                  │                  │                  │ expressions      │                  │
  │                 │                   │                  │                  │                  │                  │  SO              │                  │                  │
  │                 │                   │                  │                  │                  │                  │<─────────────────│                  │                  │
  │                 │                   │                  │                  │                  │                  │                  │                  │                  │
  │                 │                   │                  │                  │                  │                  │ Get(SO, param)    │                  │                  │
  │                 │                   │                  │                  │                  │                  │─────────────────────────────────────>│                  │
  │                 │                   │                  │                  │                  │                  │                  │                  │  SELECT ...       │
  │                 │                   │                  │                  │                  │                  │                  │                  │  WHERE + ORDER BY │
  │                 │                   │                  │                  │                  │                  │                  │                  │  + SKIP/TAKE      │
  │                 │                   │                  │                  │                  │                  │                  │                  │─────────────────>│
  │                 │                   │                  │                  │                  │                  │                  │                  │  List<Entity>     │
  │                 │                   │                  │                  │                  │                  │                  │                  │<─────────────────│
  │                 │                   │                  │                  │                  │                  │  List<Entity>     │                  │                  │
  │  ApiResult      │                   │                  │                  │                  │                  │                  │                  │                  │
  │  {Data,Success, │                   │                  │                  │                  │                  │                  │                  │                  │
  │   Count}        │                   │                  │                  │                  │                  │                  │                  │                  │
  │<────────────────│                   │                  │                  │                  │                  │                  │                  │                  │
```

**Các tham số filter có thể dùng**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `ID` / `IDs` | Lọc theo ID | `?ID=5` hoặc `?IDs=1,2,3` |
| `TREATMENT_CODE__EXACT` | **Lọc chính xác** theo đợt điều trị | `?TREATMENT_CODE__EXACT=DT001` |
| `PERSON_CODE__EXACT` | **Lọc chính xác** theo mã bệnh nhân | `?PERSON_CODE__EXACT=BN001` |
| `HIS_CODE__EXACT` | **Lọc chính xác** theo mã HIS | `?HIS_CODE__EXACT=HIS123` |
| `IS_ACTIVE` | Lọc theo trạng thái hoạt động | `?IS_ACTIVE=1` |
| `CREATOR` | Lọc theo người tạo | `?CREATOR=system` |
| `CREATE_TIME_FROM` / `CREATE_TIME_TO` | Khoảng thời gian tạo | `?CREATE_TIME_FROM=1700000000` |
| `ORDER_FIELD` / `ORDER_DIRECTION` | Sắp xếp | `?ORDER_FIELD=CREATE_TIME&ORDER_DIRECTION=DESC` |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=20` |

---

## 7. Sơ đồ Factory - Cách hệ thống chọn Behavior đọc

```
  GetPatientBusiness
       │
       └──→ EmrPatientSignAuthGetBehaviorFactory
              │
              │  Nếu data là EmrPatientSignAuthFilterQuery
              ├─────→ GetBhvrFilterQuery
              │       (Lọc theo nhiều tiêu chí + phân trang)
              │       → DAOWorker.EmrPatientSignAuthDAO.Get(SO, param)
              │
              │  Nếu data là long (ID)
              ├─────→ GetBhvrId
              │       (Lấy 1 bản ghi theo ID)
              │       → DAOWorker.EmrPatientSignAuthDAO.GetById(id, SO)
              │
              │  Nếu data là List<long>
              └─────→ GetBhvrListId
                      (Lấy nhiều bản ghi theo danh sách IDs)
                      → DAOWorker.EmrPatientSignAuthDAO.Get(SO, param)
```

---

## 8. Sơ đồ luồng dữ liệu tổng quan (Data Flow)

```
                                                  ┌─────────────────────────────────┐
                                                  │  HỆ THỐNG NỘI BỘ               │
                                                  │  (EmrSign, EmrSignerFlow...)     │
                                                  │                                 │
                                                  │  Tự động GHI dữ liệu vào       │
                                                  │  EMR_PATIENT_SIGN_AUTH          │
                                                  │  khi có sự kiện ký số           │
                                                  └─────────────┬───────────────────┘
                                                                │
                                                                │ INSERT / UPDATE
                                                                ▼
┌─────────────────┐     ┌──────────────────┐     ┌──────────────────────────┐
│  CLIENT          │     │  CONTROLLER      │     │      Database            │
│                  │     │                  │     │      (Oracle)             │
│  Giao diện hiển  │ GET │  Parse filter    │     │                          │
│  thị trạng thái ──────>│  → GetManager   ──────>│  EMR_PATIENT_SIGN_AUTH  │
│  ký số của BN    │     │  → DAO.Get()    │     │  (Bảng chỉ đọc qua API) │
│                  │<────│  → PackResult   │<────│                          │
│  "BN đã ký chưa?"│     │                  │     └──────────────────────────┘
│  "Trạng thái?"   │     │                  │
└─────────────────┘     └──────────────────┘

  Luồng GHI:  Hệ thống nội bộ ──→ Database (client KHÔNG thể ghi)
  Luồng ĐỌC:  Client ──→ Controller ──→ Database ──→ Client
```

---

## 9. Bảng tổng hợp API

| # | API | HTTP Method | URI | Gửi lên (Input) | Nhận về (Output) |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrPatientSignAuth/Get` | Query string (filter) | `List<EMR_PATIENT_SIGN_AUTH>` |

> **Chỉ có 1 API duy nhất**. Không có Create, Update, Delete, Lock, Unlock.

---

## 10. Ví dụ Request / Response

### 10.1. Lấy trạng thái xác thực của 1 đợt điều trị

```
GET api/EmrPatientSignAuth/Get?TREATMENT_CODE__EXACT=DT001&IS_ACTIVE=1
```

Response:
```json
{
  "Success": true,
  "Count": 2,
  "Data": [
    {
      "ID": 1,
      "PERSON_CODE": "BN001",
      "TREATMENT_CODE": "DT001",
      "CONTENT": "Xac nhan ky benh an noi khoa",
      "APP_CODE": "EMR_MOBILE",
      "HIS_CODE": "HIS-2024-00456",
      "AUTH_STATUS": 1,
      "IS_ACTIVE": 1,
      "CREATE_TIME": 20240115143000,
      "CREATOR": "system"
    },
    {
      "ID": 2,
      "PERSON_CODE": "BN001",
      "TREATMENT_CODE": "DT001",
      "CONTENT": "Xac nhan ky phieu xet nghiem",
      "APP_CODE": "EMR_MOBILE",
      "HIS_CODE": "HIS-2024-00457",
      "AUTH_STATUS": 2,
      "IS_ACTIVE": 1,
      "CREATE_TIME": 20240115150000,
      "CREATOR": "system"
    }
  ]
}
```

**Đọc kết quả bằng ngôn ngữ tự nhiên:**
- Bệnh nhân BN001 trong đợt điều trị DT001 có 2 yêu cầu ký số
- Yêu cầu 1: "Ký bệnh án nội khoa" → **Thành công** (AUTH_STATUS = 1)
- Yêu cầu 2: "Ký phiếu xét nghiệm" → **Đang chờ** (AUTH_STATUS = 2)

### 10.2. Lấy theo mã bệnh nhân

```
GET api/EmrPatientSignAuth/Get?PERSON_CODE__EXACT=BN001&ORDER_FIELD=CREATE_TIME&ORDER_DIRECTION=DESC
```

### 10.3. Lấy theo mã HIS

```
GET api/EmrPatientSignAuth/Get?HIS_CODE__EXACT=HIS-2024-00456
```

---

## 11. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: READ-ONLY qua API
Module này **chỉ có API Get**. Không có cách nào tạo/sửa/xóa dữ liệu qua API. Dữ liệu được quản lý bởi hệ thống backend.

### Quy tắc 2: Filter dùng hậu tố __EXACT
Ba field filter chính (`TREATMENT_CODE__EXACT`, `PERSON_CODE__EXACT`, `HIS_CODE__EXACT`) dùng **so sánh bằng chính xác** (`==`), không phải tìm kiếm gần đúng (LIKE).

### Quy tắc 3: AUTH_STATUS có 3 giá trị
- `1` = Thành công (Success) - bệnh nhân đã xác thực ký
- `2` = Đang chờ (Waiting) - yêu cầu đã gửi, chờ bệnh nhân
- `3` = Thất bại (Failed) - bệnh nhân từ chối hoặc lỗi

### Quy tắc 4: Thuộc PatientBO
Module nằm trong **GetPatientBO** (không phải GetDocumentBO). Vì đây là thông tin xác thực của **bệnh nhân**, không phải tài liệu.

### Quy tắc 5: Không có Validation/CheckBusiness
Vì không có API ghi, nên không cần CheckBusiness (validation). Tuy nhiên, DAO vẫn có sẵn các method Create/Update/Delete/Truncate để hệ thống nội bộ sử dụng.

### Quy tắc 6: Không có FK nhưng có liên kết logic
Bảng không có Foreign Key trong database, nhưng `PERSON_CODE` và `TREATMENT_CODE` liên kết logic với bệnh nhân và đợt điều trị.

---

## 12. So sánh với EmrPatientCertificate

| Tiêu chí | EmrPatientCertificate | EmrPatientSignAuth |
|-----------|----------------------|-------------------|
| **Chức năng** | Quản lý **chứng thư số** | Theo dõi **trạng thái xác thực ký** |
| **Số API** | 8 (Get, CRUD, Lock/Unlock, Check, Register) | **1** (chỉ Get) |
| **Client có thể ghi?** | **Có** (Create, Update, Delete...) | **Không** (chỉ đọc) |
| **Tích hợp HSM** | **Có** (Check, Register) | Không |
| **UNIQUE KEY** | CCCD_NUMBER | Không |
| **Trạng thái đặc biệt** | Không | AUTH_STATUS (1/2/3) |
| **Ghi dữ liệu bởi** | Client + HSM | **Hệ thống nội bộ** |
| **BusinessManager** | **Có** (PatientBO) | **Không có** |
| **CheckBusiness** | **Có** (5 file) | **Không có** |
| **Complexity** | Cao (HSM, X.509, Base64) | **Thấp** (chỉ đọc) |

> **EmrPatientSignAuth là module đơn giản nhất** trong hệ thống EMR - chỉ 1 API Get, không có business logic phía API.

---

## 13. Lỗi thường gặp (FAQ)

### Lỗi 1: Không tìm thấy dữ liệu khi Get
**Nguyên nhân**: Filter sai hoặc chưa có dữ liệu. Kiểm tra:
- `TREATMENT_CODE__EXACT` phải khớp **chính xác** (phân biệt hoa thường)
- `PERSON_CODE__EXACT` phải khớp chính xác
- `IS_ACTIVE` có đang lọc không

### Lỗi 2: Muốn tạo/sửa dữ liệu nhưng không có API
**Giải thích**: Module này chỉ có API Get. Dữ liệu được tạo tự động bởi hệ thống khi có sự kiện ký số. Nếu cần tạo/sửa thủ công, phải gọi DAO trực tiếp từ backend (không qua API).

### Lỗi 3: AUTH_STATUS luôn là 2 (Đang chờ)
**Nguyên nhân**: Bệnh nhân chưa phản hồi yêu cầu ký số, hoặc hệ thống chưa cập nhật trạng thái.
**Cách kiểm tra**: Xem log module EmrSign/EmrSignerFlow để biết quá trình ký.

---

## 14. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrPatientSignAuthController.cs          # Get (bản gốc)
  └── EmrPatientSignAuthControllerGet.cs       # Get (bản duplicate)

EMR.GetManager/
  ├── Manager/EmrPatientSignAuthGetManager.cs  # GetManager - chỉ đọc
  └── GetPatientBO/EmrPatientSignAuth/Ev/      # ← GetPatientBO
      ├── EmrPatientSignAuthFilterQuery.cs           # Build LINQ filter
      ├── EmrPatientSignAuthGetBehaviorFactory.cs    # Chọn behavior
      ├── EmrPatientSignAuthGetBehaviorFilterQuery.cs # Đọc theo filter
      ├── EmrPatientSignAuthGetBehaviorId.cs          # Đọc theo 1 ID
      └── EmrPatientSignAuthGetBehaviorListId.cs      # Đọc theo list ID

EMR.DAO/EmrPatientSignAuth/
  ├── EmrPatientSignAuthDAO.cs           # DAO chính
  ├── EmrPatientSignAuthCreate.cs        # Worker tạo (dùng nội bộ)
  ├── EmrPatientSignAuthUpdate.cs        # Worker sửa (dùng nội bộ)
  ├── EmrPatientSignAuthGet.cs           # Worker đọc
  ├── EmrPatientSignAuthTruncate.cs      # Worker xóa mềm (dùng nội bộ)
  ├── EmrPatientSignAuthDelete.cs        # Worker xóa cứng (dùng nội bộ)
  └── EmrPatientSignAuthCheck.cs         # Worker kiểm tra (IsUnLock)

EMR.DAO/StagingObject/EmrPatientCertificateSO.cs  # Chứa SO class cho cả 2 module
EMR.EFMODEL/DataModels/EMR_PATIENT_SIGN_AUTH.cs
EMR.Filter/EmrPatientSignAuthFilter.cs
IMSys.DbConfig.EMR_RS/EMR_SIGN_STT.cs              # Hằng số trạng thái (1/2/3)

╔══════════════════════════════════════════════════════════════════╗
║  KHÔNG CÓ:                                                      ║
║  ✗ EMR.BusinessManager/PatientBO/EmrPatientSignAuth/            ║
║  ✗ EMR.CheckBusiness/EmrPatientSignAuth/                        ║
║  ✗ EMR.SDO/EmrPatientSignAuth*.cs                               ║
║  ✗ EMR.URI/EmrPatientSignAuth.cs                                ║
║                                                                  ║
║  → Vì module này chỉ đọc, không cần business logic phía API    ║
╚══════════════════════════════════════════════════════════════════╝
```
