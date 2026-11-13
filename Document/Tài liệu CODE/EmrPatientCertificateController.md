# Tài Liệu Nghiệp Vụ - EmrPatientCertificateController

## Quản lý chứng thư số (Digital Certificate) của bệnh nhân trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_PATIENT_CERTIFICATE** là bảng lưu **chứng thư số** (digital certificate) của bệnh nhân, dùng cho việc **ký số bệnh án điện tử**. Khi bệnh nhân cần ký số vào bệnh án, hệ thống cần có chứng thư số hợp lệ - và module này quản lý toàn bộ vòng đời của chứng thư đó.

> **Ví dụ dễ hiểu**: Giống như khi bạn mở tài khoản ngân hàng online, ngân hàng cấp cho bạn một "chữ ký số" (USB token hoặc OTP) để xác nhận giao dịch. Trong bệnh viện, bệnh nhân cũng cần "chữ ký số" để ký vào bệnh án điện tử. Module này quản lý việc **đăng ký, kiểm tra, lưu trữ** chữ ký số đó.

### Controller này có bao nhiêu API?

Tổng cộng **8 API**, chia làm 5 nhóm:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách chứng thư số (filter, phân trang) |
| **Tạo mới** | Create | Tạo bản ghi chứng thư trong DB |
| **Cập nhật** | Update | Sửa thông tin chứng thư |
| **Khóa/Mở** | Lock | Khóa chứng thư → không ai sửa/xóa được |
| | Unlock | Mở khóa chứng thư → cho phép sửa/xóa |
| **Xóa** | Delete | Xóa mềm chứng thư |
| **Đặc biệt** | Check | Kiểm tra chứng thư với hệ thống HSM (phần cứng bảo mật) |
| | Register | Đăng ký chứng thư mới qua HSM |

### Điểm đặc biệt so với các module khác

1. **Tích hợp HSM (Hardware Security Module)**: API Check và Register gọi đến hệ thống HSM_CMC bên ngoài để kiểm tra/đăng ký chứng thư số
2. **CCCD_NUMBER là UNIQUE KEY**: Mỗi số CCCD chỉ có 1 chứng thư duy nhất
3. **Lưu ảnh chữ ký**: SIGN_IMAGE lưu dạng binary (byte[]) trong DB
4. **Parse chứng thư X.509**: Trích xuất thông tin từ Distinguished Name (CN, L, ST)
5. **Thuộc PatientBO**: Không nằm trong DocumentBO như các module khác - vì đây là thông tin bệnh nhân, không phải tài liệu

### Luồng xử lý chung - dữ liệu đi qua những tầng nào?

Khi client gửi request lên, dữ liệu sẽ đi qua **7 tầng** theo thứ tự:

1. **Controller** - Nhận request từ client, parse dữ liệu đầu vào
2. **ManagerContainer** - Trung gian điều phối, dùng reflection để gọi đúng Manager
3. **Manager** - Quản lý, gọi tiếp xuống Business Object
4. **Business Object** - Điều phối logic nghiệp vụ, gọi Factory để chọn Behavior
5. **Factory** - Nhìn vào kiểu dữ liệu đầu vào, chọn đúng Behavior để xử lý
6. **Behavior** - Thực thi logic thật sự (validate, gọi HSM, gọi DAO...)
7. **DAO** - Tương tác trực tiếp với Database (INSERT, UPDATE, SELECT...)

> **Lưu ý**: Module này thuộc **PatientBO** (Patient Business Object), không phải DocumentBO như EmrAttachment, EmrDocumentType... Vì chứng thư số gắn với **bệnh nhân**, không phải tài liệu.

---

## 2. Sơ đồ kiến trúc tổng quan (Layer Architecture)

```
┌─────────────────────────────────────────────────────────────────────┐
│                          API LAYER                                  │
│  Nhiệm vụ: Nhận HTTP request, parse dữ liệu, trả HTTP response    │
│                                                                     │
│  ┌─────────────────────────────┐  ┌──────────────────────────────┐  │
│  │EmrPatientCertificateCtrl    │  │EmrPatientCertificateCtrlGet  │  │
│  │ Create, Update, Lock,       │  │ Get                          │  │
│  │ Unlock, Delete,             │  │                              │  │
│  │ Check, Register             │  │                              │  │
│  └──────────────┬──────────────┘  └──────────────┬───────────────┘  │
└─────────────────┼────────────────────────────────┼──────────────────┘
                  │ ManagerContainer               │ ManagerContainer
                  ▼                                ▼
┌─────────────────────────────────────────────────────────────────────┐
│                        MANAGER LAYER                                │
│  Nhiệm vụ: Nhận data từ Controller, gọi xuống Business Object      │
│                                                                     │
│  ┌─────────────────────────────┐  ┌──────────────────────────────┐  │
│  │EmrPatientCertificateManager │  │EmrPatientCertificateGetMgr   │  │
│  │ Create, Update, Lock,       │  │ Get                          │  │
│  │ Unlock, Delete,             │  │                              │  │
│  │ Check, Register             │  │                              │  │
│  └──────────────┬──────────────┘  └──────────────┬───────────────┘  │
└─────────────────┼────────────────────────────────┼──────────────────┘
                  ▼                                ▼
┌─────────────────────────────────────────────────────────────────────┐
│                    BUSINESS LOGIC LAYER                              │
│  Nhiệm vụ: Điều phối logic, gọi Factory để chọn Behavior phù hợp  │
│                                                                     │
│  ┌─────────────────────────────┐  ┌──────────────────────────────┐  │
│  │  PatientBusinessObject      │  │  GetPatientBusiness          │  │
│  │  (Tạo/Sửa/Xóa/Khóa/       │  │  (Chỉ đọc dữ liệu)          │  │
│  │   Check/Register)           │  │                              │  │
│  └──────────────┬──────────────┘  └──────────────┬───────────────┘  │
└─────────────────┼────────────────────────────────┼──────────────────┘
                  ▼                                ▼
┌─────────────────────────────────────────────────────────────────────┐
│                       FACTORY LAYER                                  │
│  Nhiệm vụ: Nhìn kiểu data đầu vào, chọn đúng Behavior để xử lý   │
│                                                                     │
│  ┌───────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌─────────┐ │
│  │CreateFctry│ │CheckFctry│ │RegisterF │ │Lock/     │ │GetBhvr  │ │
│  │           │ │          │ │          │ │Unlock F  │ │Factory  │ │
│  └─────┬─────┘ └────┬─────┘ └────┬─────┘ └────┬─────┘ └────┬────┘ │
└────────┼────────────┼────────────┼────────────┼────────────┼───────┘
         ▼            ▼            ▼            ▼            ▼
┌─────────────────────────────────────────────────────────────────────┐
│                      BEHAVIOR LAYER                                  │
│  Nhiệm vụ: Thực thi logic thật sự (validate, gọi HSM, gọi DAO)   │
│                                                                     │
│  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐ │
│  │CreateBhvr│ │CheckBhvr │ │RegisterB │ │Lock/Unlk │ │GetBhvr   │ │
│  │  Ev      │ │  Ev      │ │  Ev      │ │BhvrEv/Id │ │FQ/Id/    │ │
│  │          │ │(gọi HSM) │ │(gọi HSM) │ │          │ │ListId    │ │
│  └────┬─────┘ └────┬─────┘ └────┬─────┘ └────┬─────┘ └────┬─────┘ │
└───────┼────────────┼────────────┼────────────┼────────────┼────────┘
        │            │            │            │            │
        ▼            ▼            ▼            ▼            ▼
┌──────────────────────────────────────────────┐
│             VALIDATION LAYER                  │
│  ┌──────────────────┐ ┌───────────────────┐  │
│  │CheckVerifyValid  │ │ CheckVerifyId     │  │
│  │Data (CCCD_NUMBER)│ │                   │  │
│  ├──────────────────┤ ├───────────────────┤  │
│  │CheckVerifyIsLock │ │CheckVerifyIsUnlock│  │
│  ├──────────────────┤ ├───────────────────┤  │
│  │CheckVerify       │ │                   │  │
│  │Constraint        │ │                   │  │
│  └──────────────────┘ └───────────────────┘  │
└──────────────────────┬───────────────────────┘
                       │
                       ▼
┌─────────────────────────────────────────────────────────────────────┐
│                         DAO LAYER                                    │
│  ┌─────────────────────────────────────────────────────────────┐    │
│  │              EmrPatientCertificateDAO                         │    │
│  └─────┬──────────┬──────────┬───────────┬───────────┬─────────┘    │
│        ▼          ▼          ▼           ▼           ▼              │
│  ┌─────────┐┌──────────┐┌─────────┐┌──────────┐┌──────────┐        │
│  │ Create  ││ Update   ││  Get    ││ Truncate ││  Check   │        │
│  │ Worker  ││ Worker   ││ Worker  ││ (Xóa mềm)││ Worker   │        │
│  └─────────┘└──────────┘└─────────┘└──────────┘└──────────┘        │
└─────────────────────────┬───────────────────────────────────────────┘
                          │
                    ┌─────┴──────┐
                    │            │
                    ▼            ▼
          ┌──────────────┐  ┌──────────────────┐
          │   Database   │  │  HSM_CMC Server  │
          │   (Oracle)   │  │  (Phần cứng      │
          │              │  │   bảo mật)       │
          │ Lưu chứng   │  │                  │
          │ thư số       │  │ Đăng ký/Kiểm tra │
          │              │  │ chứng thư X.509  │
          └──────────────┘  └──────────────────┘
```

---

## 3. Sơ đồ Class Diagram

### 3.1. Controller & Manager

```
┌───────────────────────────────────┐
│       BaseApiController           │
├───────────────────────────────────┤
│ # commonParam: CommonParam        │
│ # PackResult<T>(data)             │
│   → ApiResultObject<T>            │
└──────────┬────────────────────────┘
           │ extends
     ┌─────┴──────────────────────────────────────┐
     │                                            │
     ▼                                            ▼
┌─────────────────────────────────┐   ┌───────────────────────────────┐
│ EmrPatientCertificateController │   │ EmrPatientCertificateCtrlGet  │
│ (File: Controller.cs)           │   │ (File: ControllerGet.cs)      │
├─────────────────────────────────┤   ├───────────────────────────────┤
│ + Create(Entity) → ApiResult    │   │ + Get(FilterQuery) → ApiResult│
│ + Update(Entity) → ApiResult    │   └───────────────┬───────────────┘
│ + Lock(Entity)   → ApiResult    │                   │ gọi đến
│ + Unlock(Entity) → ApiResult    │                   ▼
│ + Delete(long)   → ApiResult    │   ┌───────────────────────────────┐
│ + Check(CheckSDO)→ ApiResult    │   │ EmrPatientCertificateGetMgr   │
│ + Register(RegSDO)→ ApiResult   │   ├───────────────────────────────┤
└──────────────┬──────────────────┘   │ + Get<T>(data) → T            │
               │ gọi đến             └───────────────────────────────┘
               ▼
┌─────────────────────────────────┐
│ EmrPatientCertificateManager    │
├─────────────────────────────────┤
│ + Create(data) → object         │
│ + Update(data) → object         │
│ + Lock(data) → object           │
│ + Unlock(data) → object         │
│ + Delete(data) → bool           │
│ + Check(data) → object          │  ← API đặc biệt - gọi HSM
│ + Register(data) → object       │  ← API đặc biệt - gọi HSM
└─────────────────────────────────┘
```

### 3.2. Factory & Behavior - Cách hệ thống chọn logic xử lý

```
  PatientBusinessObject                   GetPatientBusiness
  (Xử lý tạo/sửa/xóa/khóa/check/reg)     (Xử lý đọc)
       │                                       │
       ├──→ CreateFactory                       └──→ GetBehaviorFactory
       │      │                                        │
       │      │  Nếu data là EMR_PATIENT_CERTIFICATE   │  Nếu data là FilterQuery
       │      └─────→ CreateBehaviorEv                 ├─────→ GetBhvrFilterQuery
       │              (Validate + INSERT)               │       (Lọc theo nhiều tiêu chí)
       │                                               │
       ├──→ CheckFactory                               │  Nếu data là long (ID)
       │      │                                        ├─────→ GetBhvrId
       │      │  Nếu data là CheckSDO                  │       (Lấy 1 bản ghi theo ID)
       │      └─────→ CheckBehaviorEv                  │
       │              (Gọi HSM kiểm tra chứng thư)     │  Nếu data là List<long>
       │                                               └─────→ GetBhvrListId
       ├──→ RegisterFactory                                    (Lấy nhiều bản ghi)
       │      │
       │      │  Nếu data là RegisterSDO
       │      └─────→ RegisterBehaviorEv
       │              (Gọi HSM đăng ký chứng thư mới)
       │
       ├──→ LockFactory
       │      ├─────→ LockBehaviorEv (Khóa theo entity)
       │      └─────→ LockBehaviorId (Khóa theo ID)
       │
       └──→ UnlockFactory
              ├─────→ UnlockBehaviorEv (Mở khóa theo entity)
              └─────→ UnlockBehaviorId (Mở khóa theo ID)
```

### 3.3. DAO - Tầng truy cập dữ liệu

```
┌──────────────────────────────────────────────────────────────────┐
│                EmrPatientCertificateDAO                            │
│               (Trung tâm điều phối DAO)                           │
├──────────────────────────────────────────────────────────────────┤
│                                                                   │
│  Khi cần TẠO     → gọi CreateWorker  (EmrPatientCertificateCreate)│
│  Khi cần SỬA     → gọi UpdateWorker  (EmrPatientCertificateUpdate)│
│  Khi cần XÓA CỨNG→ gọi DeleteWorker  (EmrPatientCertificateDelete)│
│  Khi cần XÓA MỀM → gọi TruncateWkr  (EmrPatientCertificateTrunc)│
│  Khi cần ĐỌC     → gọi GetWorker     (EmrPatientCertificateGet)  │
│  Khi cần KIỂM TRA→ gọi CheckWorker   (EmrPatientCertificateCheck)│
│                                                                   │
├──────────────────────────────────────────────────────────────────┤
│ Các method chính:                                                 │
│                                                                   │
│ + Create(data) → bool            Tạo 1 bản ghi                   │
│ + CreateList(listData) → bool    Tạo nhiều bản ghi               │
│ + Update(data) → bool            Cập nhật 1 bản ghi              │
│ + Delete(data) → bool            Xóa cứng (xóa thật)            │
│ + Truncate(data) → bool          Xóa mềm (đánh dấu xóa)        │
│ + Get(search, param) → List      Lấy danh sách theo filter       │
│ + GetById(id) → Entity           Lấy 1 bản ghi theo ID          │
│ + IsUnLock(id) → bool            Kiểm tra bản ghi mở khóa?      │
└──────────────────────────────────────────────────────────────────┘
```

---

## 4. Sơ đồ Entity Relationship (Quan hệ giữa các bảng)

Mỗi **bệnh nhân** (PATIENT) có thể có **1 chứng thư số** (PATIENT_CERTIFICATE). Chứng thư được định danh duy nhất qua số **CCCD** (Căn cước công dân).

```
┌──────────────────────┐       ┌───────────────────────────────────┐
│  PATIENT              │       │  EMR_PATIENT_CERTIFICATE          │
│  (Bệnh nhân)         │       │  (Chứng thư số bệnh nhân)        │
├──────────────────────┤       ├───────────────────────────────────┤
│ PK  PATIENT_CODE     │──┐    │ PK  ID                            │
│     PATIENT_NAME     │  │    │     PATIENT_CODE                  │ ← liên kết BN
│     ...              │  └──>│ UQ  CCCD_NUMBER                   │ ← UNIQUE KEY
│                      │ 1   1│     SERIAL_NUMBER                 │ ← từ HSM
│                      │       │     EXPIRED_DATE                  │ ← hạn chứng thư
│                      │       │     SIGN_IMAGE (binary)           │ ← ảnh chữ ký
│                      │       │     FULL_NAME                     │
│                      │       │     DOB                            │
│                      │       │     GENDER_NAME                   │
│                      │       │     NATIONALITY                   │
│                      │       │     PLACE_ORIGIN                  │
│                      │       │     PLACE_OF_RESIDENCE            │
│                      │       │     PLACE_OF_PROVIDE              │
│                      │       │     DATE_OF_PROVIDE               │
│                      │       │     DATE_OF_EXPIRY                │
│                      │       │     PERSON_CODE                   │
│                      │       │     IS_ACTIVE                     │
│                      │       │     IS_DELETE                     │
│                      │       │     ...audit fields               │
└──────────────────────┘       └───────────────────────────────────┘

Quan hệ:
  1 Bệnh nhân ──(có tối đa 1)──> Chứng thư số
  1 Số CCCD ──(có duy nhất 1)──> Chứng thư số (UNIQUE KEY)
```

---

## 5. Sơ đồ State Machine (Vòng đời trạng thái)

Chứng thư số có **3 trạng thái chính** + tương tác với HSM:

```
                         ┌──────────────────┐
                         │  ĐĂNG KÝ MỚI     │
                         │  (API Register    │
                         │   hoặc Create)    │
                         └────────┬─────────┘
                                  │
                                  ▼
                    ┌───────────────────────────┐
              ┌────>│   MỞ KHÓA (IS_ACTIVE=1)  │<────┐
              │     │                           │     │
              │     │  ✓ Được phép Update       │     │
              │     │  ✓ Được phép Delete       │     │
              │     │  ✓ Được phép Lock         │     │
              │     │  ✓ Được phép Check (HSM)  │     │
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
              │  │              │  │                │ │
              │  │ Phải Unlock  │  │                │ │
              │  │ trước mới    │  │                │ │
              │  │ làm gì được  │  │                │ │
              └──┤              │  └────────────────┘ │
                 └──────┬───────┘                     │
                        │ API Unlock                  │
                        └─────────────────────────────┘


  Tương tác với HSM (ở bất kỳ trạng thái nào):
  ┌──────────────────────────────────────────────────┐
  │  API Check:                                       │
  │    ├─ Nếu có SERIAL_NUMBER + hết hạn → gia hạn   │
  │    └─ Nếu chưa có → gọi HSM lấy chứng thư mới   │
  │                                                   │
  │  API Register:                                    │
  │    └─ Đăng ký chứng thư mới qua HSM              │
  │       (gửi ảnh mặt, chữ ký, CCCD data...)        │
  └──────────────────────────────────────────────────┘
```

---

## 6. Luồng xử lý chi tiết từng API

### 6.1. GET - Lấy danh sách chứng thư

**Mục đích**: Client muốn xem danh sách chứng thư số, có thể lọc theo mã bệnh nhân, số CCCD, trạng thái...

**Cách gọi**: `GET api/EmrPatientCertificate/Get?PATIENT_CODE=BN001&IS_ACTIVE=1`

**Luồng đi của dữ liệu**:
1. Client gửi request GET với các tham số filter trên query string
2. Controller dùng `[ApiParamFilter]` để tự động parse query string thành object `EmrPatientCertificateFilterQuery`
3. FilterQuery build các điều kiện lọc thành LINQ expressions
4. DAO nhận expressions, chạy query trên database với WHERE + ORDER BY + SKIP/TAKE
5. Trả về danh sách kết quả + tổng số bản ghi (Count)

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
  │                 │                   │                  │                  │─────────────────>│                  │                  │                  │                  │
  │                 │                   │                  │                  │  GetBhvrFQ       │                  │                  │                  │                  │
  │                 │                   │                  │                  │<─────────────────│                  │                  │                  │                  │
  │                 │                   │                  │                  │─────────────────────────────────────>│                  │                  │                  │
  │                 │                   │                  │                  │                  │                  │ Build LINQ expr  │                  │                  │
  │                 │                   │                  │                  │                  │                  │  → SO            │                  │                  │
  │                 │                   │                  │                  │                  │                  │ Get(SO, param)   │                  │                  │
  │                 │                   │                  │                  │                  │                  │─────────────────────────────────────>│                  │
  │                 │                   │                  │                  │                  │                  │                  │                  │  SELECT ...       │
  │                 │                   │                  │                  │                  │                  │                  │                  │─────────────────>│
  │                 │                   │                  │                  │                  │                  │                  │                  │  List<Entity>     │
  │                 │                   │                  │                  │                  │                  │                  │                  │<─────────────────│
  │                 │                   │                  │                  │                  │                  │  List<Entity>     │                  │                  │
  │  ApiResult {Data, Success, Count}   │                  │                  │                  │                  │                  │                  │                  │
  │<────────────────│                   │                  │                  │                  │                  │                  │                  │                  │
```

**Các tham số filter có thể dùng**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `ID` / `IDs` | Lọc theo ID | `?ID=5` hoặc `?IDs=1,2,3` |
| `PATIENT_CODE` | Lọc theo mã bệnh nhân | `?PATIENT_CODE=BN001` |
| `CCCD_NUMBER__EXACT` | Lọc chính xác theo số CCCD | `?CCCD_NUMBER__EXACT=001099012345` |
| `IS_ACTIVE` | Lọc theo trạng thái khóa | `?IS_ACTIVE=1` |
| `CREATOR` | Lọc theo người tạo | `?CREATOR=admin` |
| `CREATE_TIME_FROM` / `CREATE_TIME_TO` | Khoảng thời gian tạo | `?CREATE_TIME_FROM=1700000000` |
| `ORDER_FIELD` / `ORDER_DIRECTION` | Sắp xếp | `?ORDER_FIELD=CREATE_TIME&ORDER_DIRECTION=DESC` |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=20` |

---

### 6.2. CREATE - Tạo bản ghi chứng thư

**Mục đích**: Tạo 1 bản ghi chứng thư mới trực tiếp trong DB. Thường dùng khi hệ thống đã có đủ thông tin chứng thư (ví dụ: import từ hệ thống cũ hoặc sau khi Register thành công).

**Cách gọi**: `POST api/EmrPatientCertificate/Create` với body là entity `EMR_PATIENT_CERTIFICATE`

```
Client          Controller       ManagerCtn    Manager       PatientBizObj CreateFactory   BehaviorEv       Validation        DAO            Database
  │                 │                │             │              │              │              │                │              │                │
  │ POST /Create    │                │             │              │              │              │                │              │                │
  │ {Entity data}   │                │             │              │              │              │                │              │                │
  │────────────────>│                │             │              │              │              │                │              │                │
  │                 │───────────────>│             │              │              │              │                │              │                │
  │                 │                │────────────>│              │              │              │                │              │                │
  │                 │                │             │─────────────>│              │              │                │              │                │
  │                 │                │             │              │─────────────>│              │                │              │                │
  │                 │                │             │              │  BehaviorEv  │              │                │              │                │
  │                 │                │             │              │<─────────────│              │                │              │                │
  │                 │                │             │              │──────────────────────────>│                │              │                │
  │                 │                │             │              │              │              │ VALIDATE:      │              │                │
  │                 │                │             │              │              │              │───────────────>│              │                │
  │                 │                │             │              │              │              │  ✓ Entity != null              │                │
  │                 │                │             │              │              │              │  ✓ CCCD_NUMBER not empty       │                │
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │ INSERT:        │              │                │
  │                 │                │             │              │              │              │────────────────────────────>│                │
  │                 │                │             │              │              │              │                │              │ INSERT INTO... │
  │                 │                │             │              │              │              │                │              │───────────────>│
  │                 │                │             │              │              │              │                │              │  success       │
  │                 │                │             │              │              │              │                │              │<───────────────│
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │  Nếu thất bại → Truncate      │                │
  │                 │                │             │              │              │              │  (rollback xóa mềm)           │                │
  │                 │                │             │              │              │              │                │              │                │
  │  ApiResult {Data: Entity}       │             │              │              │              │                │              │                │
  │<────────────────│                │             │              │              │              │                │              │                │
```

---

### 6.3. CHECK - Kiểm tra chứng thư với HSM (API ĐẶC BIỆT)

**Mục đích**: Kiểm tra xem bệnh nhân đã có chứng thư số chưa, chứng thư còn hạn không. Nếu chưa có hoặc hết hạn → tự động xử lý qua HSM.

**Cách gọi**: `POST api/EmrPatientCertificate/Check` với body `EmrPatientCertificateCheckSDO`

> **Đây là API phức tạp nhất** trong controller này vì nó tích hợp với **HSM_CMC** (Hardware Security Module). HSM là thiết bị phần cứng bảo mật chuyên quản lý chứng thư số.

**Luồng đi của dữ liệu** (3 nhánh xử lý):

```
Client          Controller       Manager       CheckBehaviorEv                    DAO            HSM_CMC         Database
  │                 │                │              │                                │              │                │
  │ POST /Check     │                │              │                                │              │                │
  │ {CccdNumber}    │                │              │                                │              │                │
  │────────────────>│                │              │                                │              │                │
  │                 │───────────────>│              │                                │              │                │
  │                 │                │─────────────>│                                │              │                │
  │                 │                │              │                                │              │                │
  │                 │                │              │ BƯỚC 1: Tìm chứng thư theo CCCD                │                │
  │                 │                │              │───────────────────────────────>│              │                │
  │                 │                │              │                                │  SELECT WHERE │                │
  │                 │                │              │                                │  CCCD_NUMBER=?│                │
  │                 │                │              │                                │───────────────>│               │
  │                 │                │              │  Entity (hoặc null)            │              │                │
  │                 │                │              │<───────────────────────────────│              │                │
  │                 │                │              │                                │              │                │
  │                 │                │              │ NHÁNH A: Đã có chứng thư + có Serial + HẾT HẠN                │
  │                 │                │              │  → Gọi HSM gia hạn chứng thư  │              │                │
  │                 │                │              │──────────────────────────────────────────────>│                │
  │                 │                │              │  HSM trả về ngày hết hạn mới   │              │                │
  │                 │                │              │<──────────────────────────────────────────────│                │
  │                 │                │              │  → Update EXPIRED_DATE          │              │                │
  │                 │                │              │───────────────────────────────>│  UPDATE...   │                │
  │                 │                │              │                                │───────────────>│               │
  │                 │                │              │                                │              │                │
  │                 │                │              │ NHÁNH B: Chưa có chứng thư hoặc chưa có Serial                │
  │                 │                │              │  → Gọi HSM lấy chứng thư mới  │              │                │
  │                 │                │              │──────────────────────────────────────────────>│                │
  │                 │                │              │  HSM trả về chứng thư X.509    │              │                │
  │                 │                │              │<──────────────────────────────────────────────│                │
  │                 │                │              │                                │              │                │
  │                 │                │              │  Parse Distinguished Name (DN): │              │                │
  │                 │                │              │    CN = Họ tên                  │              │                │
  │                 │                │              │    L  = Quê quán                │              │                │
  │                 │                │              │    ST = Nơi cấp                 │              │                │
  │                 │                │              │                                │              │                │
  │                 │                │              │  Nếu entity.ID > 0:             │              │                │
  │                 │                │              │    → UPDATE bản ghi có sẵn      │              │                │
  │                 │                │              │  Nếu entity.ID <= 0:            │              │                │
  │                 │                │              │    → CREATE bản ghi mới         │              │                │
  │                 │                │              │───────────────────────────────>│              │                │
  │                 │                │              │                                │───────────────>│               │
  │                 │                │              │                                │              │                │
  │                 │                │              │ NHÁNH C: HSM thất bại           │              │                │
  │                 │                │              │  → Trả về entity hiện tại (có thể null)       │                │
  │                 │                │              │                                │              │                │
  │  ApiResult {Data: Entity}       │              │                                │              │                │
  │<────────────────│                │              │                                │              │                │
```

**Giải thích logic Check bằng ngôn ngữ tự nhiên:**

1. Hệ thống nhận số CCCD từ client
2. Tìm trong DB xem số CCCD này đã có chứng thư chưa
3. **Nếu đã có chứng thư + có Serial Number + đã hết hạn**: Gọi HSM để gia hạn → cập nhật ngày hết hạn mới
4. **Nếu chưa có chứng thư, hoặc chưa có Serial Number**: Gọi HSM để lấy chứng thư mới → parse thông tin từ chứng thư X.509 (họ tên, quê quán, nơi cấp) → tạo hoặc cập nhật bản ghi
5. **Nếu HSM thất bại**: Trả về entity hiện tại (có thể null nếu chưa có)

---

### 6.4. REGISTER - Đăng ký chứng thư mới qua HSM (API ĐẶC BIỆT)

**Mục đích**: Đăng ký chứng thư số hoàn toàn mới cho bệnh nhân. Client gửi đầy đủ thông tin cá nhân + dữ liệu sinh trắc học (ảnh mặt, chữ ký, dữ liệu CCCD chip).

**Cách gọi**: `POST api/EmrPatientCertificate/Register` với body `EmrPatientCertificateRegisterSDO`

> **Đây là API phức tạp thứ 2** - yêu cầu rất nhiều thông tin đầu vào (38 field), bao gồm cả dữ liệu đọc từ chip CCCD.

```
Client          Controller       Manager       RegisterBehaviorEv                 DAO            HSM_CMC         Database
  │                 │                │              │                                │              │                │
  │ POST /Register  │                │              │                                │              │                │
  │ {RegisterSDO    │                │              │                                │              │                │
  │  38 fields}     │                │              │                                │              │                │
  │────────────────>│                │              │                                │              │                │
  │                 │───────────────>│              │                                │              │                │
  │                 │                │─────────────>│                                │              │                │
  │                 │                │              │                                │              │                │
  │                 │                │              │ BƯỚC 1: VALIDATE (rất nhiều fields)            │                │
  │                 │                │              │  ✓ citizenIdentify (CCCD) not empty            │                │
  │                 │                │              │  ✓ fullName not empty                          │                │
  │                 │                │              │  ✓ dateOfBirth not empty                       │                │
  │                 │                │              │  ✓ dateOfExpired not empty                     │                │
  │                 │                │              │  ✓ gender not empty                            │                │
  │                 │                │              │  ✓ nationality not empty                       │                │
  │                 │                │              │  ✓ placeOfOrigin not empty                     │                │
  │                 │                │              │  ✓ placeOfResidence not empty                  │                │
  │                 │                │              │  ✓ placeOfProvide not empty                    │                │
  │                 │                │              │  ✓ dateOfProvide not empty                     │                │
  │                 │                │              │  ✓ faceImage (Base64) not empty                │                │
  │                 │                │              │  ✓ signatureImage (Base64) not empty           │                │
  │                 │                │              │  ✓ sodData not empty                           │                │
  │                 │                │              │  ✓ dg1DataB64, dg2DataB64 not empty            │                │
  │                 │                │              │  ✓ dg13DataB64, dg14DataB64 not empty          │                │
  │                 │                │              │                                │              │                │
  │                 │                │              │ BƯỚC 2: Gọi HSM đăng ký       │              │                │
  │                 │                │              │──────────────────────────────────────────────>│                │
  │                 │                │              │  HSM trả kết quả đăng ký       │              │                │
  │                 │                │              │<──────────────────────────────────────────────│                │
  │                 │                │              │                                │              │                │
  │                 │                │              │ BƯỚC 3: Tìm chứng thư cũ theo CCCD            │                │
  │                 │                │              │───────────────────────────────>│              │                │
  │                 │                │              │  Entity (hoặc null)            │              │                │
  │                 │                │              │<───────────────────────────────│              │                │
  │                 │                │              │                                │              │                │
  │                 │                │              │ BƯỚC 4: Chuyển đổi dữ liệu     │              │                │
  │                 │                │              │  • signatureImage (Base64) → SIGN_IMAGE (byte[])               │
  │                 │                │              │  • dd/MM/yyyy → yyyyMMddHHmmss (timestamp)                     │
  │                 │                │              │  • Map tất cả fields vào entity                │                │
  │                 │                │              │                                │              │                │
  │                 │                │              │ BƯỚC 5: Lưu vào DB             │              │                │
  │                 │                │              │  Nếu đã tồn tại → UPDATE       │              │                │
  │                 │                │              │  Nếu chưa có    → CREATE       │              │                │
  │                 │                │              │───────────────────────────────>│              │                │
  │                 │                │              │                                │───────────────>│               │
  │                 │                │              │                                │              │                │
  │  ApiResult {Data: Entity}       │              │                                │              │                │
  │<────────────────│                │              │                                │              │                │
```

---

### 6.5. UPDATE - Cập nhật thông tin chứng thư

**Mục đích**: Sửa metadata của chứng thư. **Không** gọi HSM - chỉ cập nhật DB.

**Cách gọi**: `POST api/EmrPatientCertificate/Update` với body là entity `EMR_PATIENT_CERTIFICATE` đầy đủ

**Lưu ý**: Bản ghi phải đang **mở khóa** mới sửa được.

```
Client          Controller       ManagerCtn    Manager       PatientBizObj Validation        DAO            Database
  │                 │                │             │              │              │              │                │
  │ POST /Update    │                │             │              │              │              │                │
  │ {Entity}        │                │             │              │              │              │                │
  │────────────────>│───────────────>│────────────>│─────────────>│              │              │                │
  │                 │                │             │              │ VALIDATE:    │              │                │
  │                 │                │             │              │───────────>│              │                │
  │                 │                │             │              │  ✓ Entity != null           │                │
  │                 │                │             │              │  ✓ ID > 0                   │                │
  │                 │                │             │              │  ✓ CCCD_NUMBER not empty    │                │
  │                 │                │             │              │  ✓ IS_ACTIVE == 1 (mở khóa) │                │
  │                 │                │             │              │              │              │                │
  │                 │                │             │              │  Update(entity)             │                │
  │                 │                │             │              │────────────────────────────>│  UPDATE SET... │
  │                 │                │             │              │              │              │───────────────>│
  │                 │                │             │              │              │              │  success/fail  │
  │                 │                │             │              │              │              │<───────────────│
  │                 │                │             │              │              │              │                │
  │                 │                │             │              │  Nếu thất bại → rollback    │                │
  │                 │                │             │              │  (update lại giá trị cũ)    │                │
  │                 │                │             │              │              │              │                │
  │  ApiResult {Data: Entity}       │             │              │              │              │                │
  │<────────────────│                │             │              │              │              │                │
```

---

### 6.6. LOCK - Khóa chứng thư

**Mục đích**: Khóa chứng thư để ngăn sửa/xóa. Thường dùng khi chứng thư đã xác minh xong.

**Điều kiện**: Bản ghi phải đang **mở khóa** (IS_ACTIVE = 1) mới khóa được.

```
  VALIDATE:
    ✓ Bản ghi tồn tại (CheckVerifyId)
    ✓ IS_ACTIVE == 1 (đang mở → mới khóa được)
       ▼
    ✅ Set IS_ACTIVE = 0 → UPDATE
```

---

### 6.7. UNLOCK - Mở khóa chứng thư

**Giống Lock**, chỉ khác:

| Khác biệt | Lock | Unlock |
|------------|------|--------|
| Validation | IS_ACTIVE phải == 1 (đang mở) | IS_ACTIVE phải == 0 (đang khóa) |
| Hành động | IS_ACTIVE = 0 (khóa) | IS_ACTIVE = 1 (mở) |

---

### 6.8. DELETE - Xóa mềm chứng thư

**Cách gọi**: `POST api/EmrPatientCertificate/Delete` với body `{ "ApiData": 123 }`

Controller tạo entity wrapper `{ ID = 123 }` → Manager gọi **Truncate** (xóa mềm).

```
  VALIDATE:
    ✓ ID > 0
    ✓ IS_ACTIVE == 1 (phải mở khóa)
    ✓ Constraint check: không có dữ liệu tham chiếu
       ▼
    ✅ TRUNCATE (đánh dấu IS_DELETE = 1)
```

---

## 7. Sơ đồ Validation - Mỗi API kiểm tra gì?

```
╔══════════════════════════════════════════════════════════════════════════╗
║  CREATE (Tạo mới)                                                        ║
║    ✓ Entity != null                   (không được null)                   ║
║    ✓ CCCD_NUMBER not empty            (CheckVerifyValidData)              ║
║        ▼                                                                 ║
║    ✅ OK → INSERT                                                         ║
║    ❌ Thất bại → Truncate rollback                                        ║
╠══════════════════════════════════════════════════════════════════════════╣
║  UPDATE (Cập nhật)                                                       ║
║    ✓ Entity != null                                                       ║
║    ✓ ID > 0                           (CheckVerifyId)                     ║
║    ✓ CCCD_NUMBER not empty            (CheckVerifyValidData)              ║
║    ✓ IS_ACTIVE == 1                   (CheckVerifyIsUnlock - phải mở khóa)║
║        ▼                                                                 ║
║    ✅ OK → UPDATE (DenyUpdate: CREATOR, APP_CREATOR, CREATE_TIME)         ║
║    ❌ Thất bại → rollback giá trị cũ                                      ║
╠══════════════════════════════════════════════════════════════════════════╣
║  CHECK (Kiểm tra HSM) - KHÔNG CÓ VALIDATION KHÓA                        ║
║    ✓ CccdNumber not empty                                                ║
║        ▼                                                                 ║
║    Tìm theo CCCD → Gọi HSM kiểm tra/lấy chứng thư → Tạo/Update         ║
╠══════════════════════════════════════════════════════════════════════════╣
║  REGISTER (Đăng ký HSM) - VALIDATE RẤT NHIỀU FIELDS                     ║
║    ✓ citizenIdentify not empty        (số CCCD)                          ║
║    ✓ fullName not empty               (họ tên)                           ║
║    ✓ dateOfBirth not empty            (ngày sinh - dd/MM/yyyy)           ║
║    ✓ dateOfExpired not empty          (ngày hết hạn)                     ║
║    ✓ gender not empty                 (giới tính)                        ║
║    ✓ nationality not empty            (quốc tịch)                        ║
║    ✓ placeOfOrigin not empty          (quê quán)                         ║
║    ✓ placeOfResidence not empty       (nơi cư trú)                       ║
║    ✓ placeOfProvide not empty         (nơi cấp CCCD)                     ║
║    ✓ dateOfProvide not empty          (ngày cấp)                         ║
║    ✓ faceImage not empty              (ảnh mặt Base64)                   ║
║    ✓ signatureImage not empty         (ảnh chữ ký Base64)               ║
║    ✓ sodData not empty                (dữ liệu bảo mật)                 ║
║    ✓ dg1DataB64, dg2DataB64 not empty (dữ liệu chip CCCD)              ║
║    ✓ dg13DataB64, dg14DataB64 not empty                                  ║
║        ▼                                                                 ║
║    ✅ OK → Gọi HSM đăng ký → Tạo/Update bản ghi                         ║
╠══════════════════════════════════════════════════════════════════════════╣
║  LOCK:   ✓ tồn tại + IS_ACTIVE == 1 → IS_ACTIVE = 0                     ║
║  UNLOCK: ✓ tồn tại + IS_ACTIVE == 0 → IS_ACTIVE = 1                     ║
╠══════════════════════════════════════════════════════════════════════════╣
║  DELETE (Xóa mềm / Truncate)                                            ║
║    ✓ ID > 0                                                              ║
║    ✓ IS_ACTIVE == 1           (phải mở khóa)                            ║
║    ✓ Constraint check         (không có dữ liệu tham chiếu)             ║
║        ▼                                                                 ║
║    ✅ OK → TRUNCATE (đánh dấu IS_DELETE = 1)                              ║
╚══════════════════════════════════════════════════════════════════════════╝
```

---

## 8. Sơ đồ luồng dữ liệu tổng quan (Data Flow)

```
┌─────────────────────────────────────────────────┐
│                 CLIENT                           │
│                                                  │
│  ┌──────────┐ ┌──────────┐ ┌─────────────────┐  │
│  │ JSON     │ │ JSON     │ │ JSON             │  │
│  │ Entity   │ │ CheckSDO │ │ RegisterSDO      │  │
│  │(CR/UP/   │ │(Check)   │ │(Register - 38    │  │
│  │ LK/UL/DL)│ │          │ │ fields)          │  │
│  └────┬─────┘ └────┬─────┘ └───────┬──────────┘  │
└───────┼────────────┼───────────────┼──────────────┘
        │            │               │
        ▼            ▼               ▼
┌─────────────────────────────────────────────────┐
│  CONTROLLER - Nhận & parse request               │
└───────────────────────┬─────────────────────────┘
                        │
                        ▼
┌─────────────────────────────────────────────────┐
│  MANAGER - Điều phối                             │
│       │                │              │          │
│  CRUD + Lock/Unlock   Check          Register   │
│       ▼                ▼              ▼          │
│  PatientBusinessObject                           │
└───────┬────────────────┬──────────────┬──────────┘
        │                │              │
        ▼                ▼              ▼
┌─────────────────────────────────────────────────┐
│  FACTORY + BEHAVIOR - Logic nghiệp vụ           │
│                                                  │
│  CRUD Behaviors:       HSM Behaviors:            │
│    Validate → DAO        Validate → HSM → DAO   │
│                          Parse X.509 cert        │
│                          Convert Base64→byte[]   │
│                          Convert date format     │
└───────┬──────────────────────────┬───────────────┘
        │                          │
        ├────────┐                 │
        │        │                 │
        ▼        ▼                 ▼
┌────────────┐ ┌──────────────────────────────┐
│  Database  │ │  HSM_CMC Server               │
│  (Oracle)  │ │  (Hardware Security Module)   │
│            │ │                               │
│ Lưu thông │ │ Đăng ký chứng thư số          │
│ tin chứng  │ │ Kiểm tra chứng thư           │
│ thư        │ │ Gia hạn chứng thư            │
│ + ảnh chữ  │ │ Parse chứng thư X.509        │
│   ký       │ │                               │
└────────────┘ └──────────────────────────────┘
```

---

## 9. Data Model (Mô hình dữ liệu)

### 9.1. EMR_PATIENT_CERTIFICATE - Bảng chính

Bảng này lưu **chứng thư số** của bệnh nhân. Mỗi bệnh nhân (theo số CCCD) chỉ có **tối đa 1 chứng thư**.

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng | Tự động |
| `PATIENT_CODE` | `string` | Mã bệnh nhân liên kết | Không |
| `PERSON_CODE` | `string` | Mã cá nhân | Không |
| `CCCD_NUMBER` | `string` | **Số CCCD** (UNIQUE KEY) | **Có** |
| `SERIAL_NUMBER` | `string` | Số serial chứng thư từ HSM | Không (HSM tự gán) |
| `EXPIRED_DATE` | `long?` | Ngày hết hạn chứng thư | Không (HSM tự gán) |
| `SIGN_IMAGE` | `byte[]` | **Ảnh chữ ký** (binary) | Không |
| `FULL_NAME` | `string` | Họ tên bệnh nhân | Không |
| `DOB` | `long?` | Ngày sinh | Không |
| `GENDER_NAME` | `string` | Giới tính | Không |
| `NATIONALITY` | `string` | Quốc tịch | Không |
| `PLACE_ORIGIN` | `string` | Quê quán | Không |
| `PLACE_OF_RESIDENCE` | `string` | Nơi cư trú | Không |
| `PLACE_OF_PROVIDE` | `string` | Nơi cấp CCCD | Không |
| `DATE_OF_PROVIDE` | `long?` | Ngày cấp CCCD | Không |
| `DATE_OF_EXPIRY` | `long?` | Ngày hết hạn CCCD | Không |
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = khóa | Mặc định 1 |
| `IS_DELETE` | `short?` | `1` = đã xóa mềm | Mặc định null |
| `GROUP_CODE` | `string` | Mã nhóm | Không |
| `CREATE_TIME` | `long?` | Thời gian tạo (**không sửa được**) | Hệ thống |
| `MODIFY_TIME` | `long?` | Thời gian sửa cuối | Hệ thống |
| `CREATOR` | `string` | Người tạo (**không sửa được**) | Hệ thống |
| `MODIFIER` | `string` | Người sửa cuối | Hệ thống |
| `APP_CREATOR` | `string` | Ứng dụng tạo (**không sửa được**) | Hệ thống |
| `APP_MODIFIER` | `string` | Ứng dụng sửa cuối | Hệ thống |

> **DenyUpdate**: `CREATOR`, `APP_CREATOR`, `CREATE_TIME` không thể sửa sau khi tạo.

### 9.2. EmrPatientCertificateCheckSDO - Dùng cho API Check

| Field | Type | Mô tả |
|---|---|---|
| `CccdNumber` | `string` | Số CCCD cần kiểm tra |

### 9.3. EmrPatientCertificateRegisterSDO - Dùng cho API Register

**38 fields** - chia thành 4 nhóm:

**Nhóm 1: Thông tin cá nhân (Required)**

| Field | Type | Mô tả |
|---|---|---|
| `citizenIdentify` | `string` | Số CCCD |
| `fullName` | `string` | Họ tên |
| `dateOfBirth` | `string` | Ngày sinh (dd/MM/yyyy) |
| `dateOfExpired` | `string` | Ngày hết hạn (dd/MM/yyyy) |
| `gender` | `string` | Giới tính |
| `nationality` | `string` | Quốc tịch |
| `placeOfOrigin` | `string` | Quê quán |
| `placeOfResidence` | `string` | Nơi cư trú |
| `placeOfProvide` | `string` | Nơi cấp |
| `dateOfProvide` | `string` | Ngày cấp (dd/MM/yyyy) |

**Nhóm 2: Dữ liệu sinh trắc học (Required)**

| Field | Type | Mô tả |
|---|---|---|
| `faceImage` | `string` | Ảnh khuôn mặt (Base64) |
| `signatureImage` | `string` | Ảnh chữ ký (Base64) |

**Nhóm 3: Dữ liệu chip CCCD (Required)**

| Field | Type | Mô tả |
|---|---|---|
| `sodData` | `string` | Dữ liệu SOD bảo mật |
| `dg1DataB64` | `string` | Data Group 1 (Base64) |
| `dg2DataB64` | `string` | Data Group 2 (Base64) |
| `dg13DataB64` | `string` | Data Group 13 (Base64) |
| `dg14DataB64` | `string` | Data Group 14 (Base64) |

**Nhóm 4: Thông tin bổ sung (Optional)**

| Field | Type | Mô tả |
|---|---|---|
| `oldCitizenIdentify` | `string` | Số CMT cũ |
| `ethnic` | `string` | Dân tộc |
| `religion` | `string` | Tôn giáo |
| `personalIdentification` | `string` | Đặc điểm nhận dạng |
| `fatherName` | `string` | Tên cha |
| `motherName` | `string` | Tên mẹ |
| `coupleName` | `string` | Thông tin vợ/chồng |
| `otherName` | `string` | Tên gọi khác |
| `email` | `string` | Email |
| `phone` | `string` | Số điện thoại |
| `PatientCode` | `string` | Mã bệnh nhân |

### 9.4. EmrPatientCertificateFilter - Dùng cho API Get

Kế thừa `FilterBase`, bổ sung:

| Field | Type | Mô tả |
|---|---|---|
| `PATIENT_CODE` | `string` | Lọc theo mã bệnh nhân |
| `CCCD_NUMBER__EXACT` | `string` | Lọc chính xác theo số CCCD |

---

## 10. Bảng tổng hợp API

| # | API | HTTP Method | URI | Gửi lên (Input) | Nhận về (Output) |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrPatientCertificate/Get` | Query string (filter) | `List<EMR_PATIENT_CERTIFICATE>` |
| 2 | Create | **POST** | `api/EmrPatientCertificate/Create` | JSON: `EMR_PATIENT_CERTIFICATE` | `EMR_PATIENT_CERTIFICATE` |
| 3 | Update | **POST** | `api/EmrPatientCertificate/Update` | JSON: `EMR_PATIENT_CERTIFICATE` | `EMR_PATIENT_CERTIFICATE` |
| 4 | Lock | **POST** | `api/EmrPatientCertificate/Lock` | JSON: `EMR_PATIENT_CERTIFICATE` (ID) | `EMR_PATIENT_CERTIFICATE` |
| 5 | Unlock | **POST** | `api/EmrPatientCertificate/Unlock` | JSON: `EMR_PATIENT_CERTIFICATE` (ID) | `EMR_PATIENT_CERTIFICATE` |
| 6 | Delete | **POST** | `api/EmrPatientCertificate/Delete` | JSON: `long` (ID) | `true` / `false` |
| 7 | Check | **POST** | `api/EmrPatientCertificate/Check` | JSON: `EmrPatientCertificateCheckSDO` | `EMR_PATIENT_CERTIFICATE` |
| 8 | Register | **POST** | `api/EmrPatientCertificate/Register` | JSON: `EmrPatientCertificateRegisterSDO` | `EMR_PATIENT_CERTIFICATE` |

---

## 11. Ví dụ Request / Response

### 11.1. GET

```
GET api/EmrPatientCertificate/Get?PATIENT_CODE=BN001&IS_ACTIVE=1
```

Response:
```json
{
  "Success": true,
  "Count": 1,
  "Data": [
    {
      "ID": 1,
      "PATIENT_CODE": "BN001",
      "CCCD_NUMBER": "001099012345",
      "SERIAL_NUMBER": "HSM-2024-00123",
      "EXPIRED_DATE": 20260101000000,
      "FULL_NAME": "Nguyen Van A",
      "DOB": 19900115000000,
      "GENDER_NAME": "Nam",
      "NATIONALITY": "Viet Nam",
      "PLACE_ORIGIN": "Ha Noi",
      "IS_ACTIVE": 1,
      "CREATE_TIME": 1700000000,
      "CREATOR": "admin"
    }
  ]
}
```

### 11.2. CREATE

```json
{
  "ApiData": {
    "PATIENT_CODE": "BN001",
    "CCCD_NUMBER": "001099012345",
    "FULL_NAME": "Nguyen Van A",
    "DOB": 19900115000000,
    "GENDER_NAME": "Nam"
  }
}
```

### 11.3. CHECK

```json
{
  "ApiData": {
    "CccdNumber": "001099012345"
  }
}
```

Response: Trả về entity chứng thư đã được kiểm tra/cập nhật từ HSM

### 11.4. REGISTER

```json
{
  "ApiData": {
    "citizenIdentify": "001099012345",
    "fullName": "Nguyen Van A",
    "dateOfBirth": "15/01/1990",
    "dateOfExpired": "15/01/2030",
    "gender": "Nam",
    "nationality": "Viet Nam",
    "placeOfOrigin": "Ha Noi",
    "placeOfResidence": "123 Tran Hung Dao, HN",
    "placeOfProvide": "Cuc CS QLHC",
    "dateOfProvide": "01/01/2020",
    "faceImage": "/9j/4AAQSkZJRgABAQ...",
    "signatureImage": "iVBORw0KGgo...",
    "sodData": "MIIG...",
    "dg1DataB64": "YQl...",
    "dg2DataB64": "YnY...",
    "dg13DataB64": "bg0...",
    "dg14DataB64": "bg4...",
    "PatientCode": "BN001"
  }
}
```

### 11.5. LOCK / UNLOCK / DELETE

```json
// Lock / Unlock
{ "ApiData": { "ID": 1 } }

// Delete
{ "ApiData": 1 }
```

---

## 12. Bảng Error Codes (Mã lỗi)

| Bug Code | Ý nghĩa | Khi nào xảy ra? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | CCCD_NUMBER rỗng, hoặc Register thiếu field required |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại trong DB |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Update/Delete bản ghi đã Lock |
| `Common__DuLieuDangMoKhoa` | Dữ liệu đang mở khóa | Cố Unlock bản ghi đã mở |
| `Common__FactoryKhoiTaoDoiTuongThatBai` | Factory tạo đối tượng thất bại | Truyền sai kiểu dữ liệu |
| `EmrSignerFlow__TonTaiDuLieu` | Còn dữ liệu tham chiếu | Cố xóa chứng thư đang có dữ liệu ký tham chiếu |

---

## 13. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: CCCD_NUMBER là UNIQUE KEY
Mỗi số CCCD chỉ có **duy nhất 1 chứng thư**. Hệ thống dùng CCCD_NUMBER để tìm kiếm chứng thư hiện có trước khi tạo mới.

### Quy tắc 2: Tích hợp HSM
API **Check** và **Register** gọi đến **HSM_CMC** (phần cứng bảo mật bên ngoài). Nếu HSM không khả dụng, các API này sẽ thất bại. Các API CRUD thông thường (Create/Update/Delete) **không gọi HSM**.

### Quy tắc 3: Check tự động tạo/cập nhật
API Check không chỉ "kiểm tra" - nó còn **tự động tạo hoặc cập nhật** bản ghi nếu cần. Đây là API "thông minh" nhất trong controller.

### Quy tắc 4: Register yêu cầu dữ liệu chip CCCD
API Register cần dữ liệu **đọc từ chip** CCCD (dg1, dg2, dg13, dg14, sodData). Dữ liệu này phải được đọc bằng thiết bị NFC từ thẻ CCCD gắn chip.

### Quy tắc 5: Ảnh chữ ký lưu binary
`SIGN_IMAGE` lưu dạng `byte[]` trong DB (không phải URL như EmrAttachment). Register nhận Base64 → convert sang byte[].

### Quy tắc 6: Chuyển đổi ngày tháng
Register nhận ngày dạng `dd/MM/yyyy` → convert sang `yyyyMMddHHmmss` (14 chữ số) trước khi lưu DB.

### Quy tắc 7: DenyUpdate
`CREATOR`, `APP_CREATOR`, `CREATE_TIME` không thể sửa sau khi tạo.

### Quy tắc 8: Phải mở khóa mới sửa/xóa
Bản ghi đã Lock (IS_ACTIVE=0) không thể Update hoặc Delete.

### Quy tắc 9: Thuộc PatientBO
Module này thuộc **PatientBO** (không phải DocumentBO). Nghĩa là nó đi qua `PatientBusinessObject` chứ không phải `DocumentBusinessObject` như các module tài liệu.

---

## 14. So sánh API Check vs Register

| Tiêu chí | Check | Register |
|-----------|-------|----------|
| **Mục đích** | Kiểm tra chứng thư đã có chưa | Đăng ký chứng thư mới |
| **Input** | Chỉ cần `CccdNumber` (1 field) | 38 fields (thông tin đầy đủ) |
| **Gọi HSM** | Có | Có |
| **Tạo bản ghi mới?** | Có (nếu chưa có) | Có (nếu chưa có) |
| **Cập nhật bản ghi?** | Có (nếu đã có) | Có (nếu đã có) |
| **Parse X.509** | Có (trích CN, L, ST) | Không |
| **Cần dữ liệu chip CCCD?** | Không | **Có** (dg1-dg14, sod) |
| **Cần ảnh mặt/chữ ký?** | Không | **Có** (faceImage, signatureImage) |
| **Use case** | Tra cứu nhanh + tự động xử lý | Đăng ký chính thức từ thiết bị NFC |

---

## 15. Lỗi thường gặp (FAQ)

### Lỗi 1: API Check/Register thất bại không có error code rõ ràng
**Nguyên nhân**: HSM_CMC server không khả dụng hoặc trả lỗi.
**Cách sửa**: Kiểm tra kết nối đến HSM server, kiểm tra log trong `Inventec.Common.Logging`.

### Lỗi 2: "Thiếu thông tin bắt buộc" khi Register
**Nguyên nhân**: Thiếu 1 trong 17 field required (xem mục 7 - Validation).
**Cách sửa**: Kiểm tra tất cả field required đã truyền đủ chưa.

### Lỗi 3: CCCD_NUMBER bị trùng khi Create
**Nguyên nhân**: CCCD_NUMBER là UNIQUE KEY, đã có bản ghi khác dùng số CCCD này.
**Cách sửa**: Dùng API Check/Register thay vì Create trực tiếp - chúng tự xử lý trùng lặp.

### Lỗi 4: "Dữ liệu đang bị khóa" khi Update
**Nguyên nhân**: Bản ghi có IS_ACTIVE = 0.
**Cách sửa**: Gọi API Unlock trước, rồi mới Update.

### Lỗi 5: Ảnh chữ ký không hiển thị
**Nguyên nhân**: SIGN_IMAGE lưu dạng binary trong DB, cần convert lại sang Base64 khi hiển thị trên giao diện.
**Cách sửa**: Frontend phải convert byte[] → Base64 → `data:image/png;base64,...`

### Lỗi 6: "EmrSignerFlow__TonTaiDuLieu" khi Delete
**Nguyên nhân**: Chứng thư đang được tham chiếu bởi dữ liệu ký số.
**Cách sửa**: Xóa dữ liệu ký số tham chiếu trước, rồi mới xóa chứng thư.

---

## 16. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrPatientCertificateController.cs        # Create, Update, Lock, Unlock, Delete, Check, Register
  └── EmrPatientCertificateControllerGet.cs     # Get

EMR.BusinessManager/
  ├── Manager/EmrPatientCertificateManager.cs   # Create, Update, Lock, Unlock, Delete, Check, Register
  └── PatientBO/EmrPatientCertificate/          # ← Chú ý: PatientBO, không phải DocumentBO
      ├── Create/
      │   ├── EmrPatientCertificateCreateFactory.cs
      │   └── EmrPatientCertificateCreateBehaviorEv.cs
      ├── Update/
      │   ├── EmrPatientCertificateUpdateFactory.cs
      │   └── EmrPatientCertificateUpdateBehaviorEv.cs
      ├── Check/                                 # ← API đặc biệt: gọi HSM
      │   ├── EmrPatientCertificateCheckFactory.cs
      │   └── EmrPatientCertificateCheckBehaviorEv.cs
      ├── Register/                              # ← API đặc biệt: gọi HSM
      │   ├── EmrPatientCertificateRegisterFactory.cs
      │   └── EmrPatientCertificateRegisterBehaviorEv.cs
      ├── Truncate/
      │   ├── EmrPatientCertificateTruncateFactory.cs
      │   ├── EmrPatientCertificateTruncateBehaviorEv.cs
      │   └── EmrPatientCertificateTruncateBehaviorId.cs
      └── ChangeLock/
          ├── Lock/    # LockFactory, LockBehaviorEv, LockBehaviorId
          └── Unlock/  # UnlockFactory, UnlockBehaviorEv, UnlockBehaviorId

EMR.GetManager/
  ├── Manager/EmrPatientCertificateGetManager.cs
  └── GetPatientBO/EmrPatientCertificate/Ev/     # ← GetPatientBO, không phải GetDocumentBO
      ├── EmrPatientCertificateFilterQuery.cs
      ├── EmrPatientCertificateGetBehaviorFactory.cs
      ├── EmrPatientCertificateGetBehaviorFilterQuery.cs
      ├── EmrPatientCertificateGetBehaviorId.cs
      └── EmrPatientCertificateGetBehaviorListId.cs

EMR.CheckBusiness/EmrPatientCertificate/
  ├── EmrPatientCertificateCheckVerifyValidData.cs   # CCCD_NUMBER required
  ├── EmrPatientCertificateCheckVerifyId.cs
  ├── EmrPatientCertificateCheckVerifyIsLock.cs
  ├── EmrPatientCertificateCheckVerifyIsUnlock.cs
  └── EmrPatientCertificateCheckVerifyConstraint.cs  # Kiểm tra tham chiếu trước khi xóa

EMR.DAO/EmrPatientCertificate/
  ├── EmrPatientCertificateDAO.cs
  ├── EmrPatientCertificateCreate.cs
  ├── EmrPatientCertificateUpdate.cs
  ├── EmrPatientCertificateGet.cs
  ├── EmrPatientCertificateTruncate.cs
  ├── EmrPatientCertificateDelete.cs
  └── EmrPatientCertificateCheck.cs

EMR.DAO/StagingObject/EmrPatientSignAuthSO.cs        # Chứa LINQ expressions cho query
EMR.EFMODEL/DataModels/EMR_PATIENT_CERTIFICATE.cs
EMR.SDO/EmrPatientCertificateCheckSDO.cs              # SDO cho API Check (1 field)
EMR.SDO/EmrPatientCertificateRegisterSDO.cs           # SDO cho API Register (38 fields)
EMR.Filter/EmrPatientCertificateFilter.cs
```