# Tài Liệu Nghiệp Vụ - EmrAttachmentController

## Quản lý file đính kèm trong hồ sơ bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

Khi bác sĩ hoặc nhân viên y tế cần **đính kèm file** (ảnh chụp, PDF xét nghiệm, tài liệu...) vào một bệnh án điện tử, hệ thống sẽ dùng **EmrAttachmentController** để xử lý.

Nói đơn giản: Đây là bộ API để **thêm, xem, sửa, xóa, khóa, mở khóa** các file đính kèm trong hồ sơ bệnh án.

### Controller này có bao nhiêu API?

Tổng cộng **7 API**, chia làm 4 nhóm:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách file đính kèm (có filter, phân trang) |
| **Tạo mới** | Create | Tạo file đính kèm bằng cách gửi dữ liệu Base64 |
| | CreateWithFile | Tạo file đính kèm bằng cách upload file trực tiếp (multipart) |
| **Cập nhật** | Update | Sửa thông tin file đính kèm (tên, metadata...) |
| **Khóa/Mở** | Lock | Khóa bản ghi → không ai sửa/xóa được nữa |
| | Unlock | Mở khóa bản ghi → cho phép sửa/xóa trở lại |
| **Xóa** | Delete | Xóa mềm (đánh dấu đã xóa, không xóa thật khỏi DB) |

### Luồng xử lý chung - dữ liệu đi qua những tầng nào?

Khi client gửi request lên, dữ liệu sẽ đi qua **7 tầng** theo thứ tự từ trên xuống dưới. Mỗi tầng có một nhiệm vụ riêng:

1. **Controller** - Nhận request từ client, parse dữ liệu đầu vào
2. **ManagerContainer** - Trung gian điều phối, dùng reflection để gọi đúng Manager
3. **Manager** - Quản lý, gọi tiếp xuống Business Object
4. **Business Object** - Điều phối logic nghiệp vụ, gọi Factory để chọn Behavior
5. **Factory** - Nhìn vào kiểu dữ liệu đầu vào, chọn đúng Behavior để xử lý
6. **Behavior** - Thực thi logic thật sự (validate, upload file, gọi DAO...)
7. **DAO** - Tương tác trực tiếp với Database (INSERT, UPDATE, SELECT...)

> **Ví dụ dễ hiểu**: Giống như bạn gửi đơn xin nghỉ phép. Đơn đi qua lễ tân (Controller) → trưởng phòng (Manager) → phòng nhân sự (Business Object) → nhân viên xử lý cụ thể (Behavior) → lưu vào hồ sơ (DAO → Database).

---

## 2. Sơ đồ kiến trúc tổng quan (Layer Architecture)

Sơ đồ dưới đây cho thấy **toàn bộ các class liên quan** và chúng nằm ở tầng nào. Khi đọc code, bạn sẽ biết mình đang ở tầng nào và class tiếp theo cần tìm ở đâu.

```
┌─────────────────────────────────────────────────────────────────────┐
│                          API LAYER                                  │
│  Nhiệm vụ: Nhận HTTP request, parse dữ liệu, trả HTTP response    │
│                                                                     │
│  ┌─────────────────────────────┐  ┌──────────────────────────────┐  │
│  │  EmrAttachmentController    │  │  EmrAttachmentControllerGet  │  │
│  │  Create, Update, Lock,      │  │  Get                         │  │
│  │  Unlock, Delete,            │  │                              │  │
│  │  CreateWithFile             │  │                              │  │
│  └──────────────┬──────────────┘  └──────────────┬───────────────┘  │
└─────────────────┼────────────────────────────────┼──────────────────┘
                  │ ManagerContainer               │ ManagerContainer
                  ▼                                ▼
┌─────────────────────────────────────────────────────────────────────┐
│                        MANAGER LAYER                                │
│  Nhiệm vụ: Nhận data từ Controller, gọi xuống Business Object      │
│                                                                     │
│  ┌─────────────────────────────┐  ┌──────────────────────────────┐  │
│  │  EmrAttachmentManager       │  │  EmrAttachmentGetManager     │  │
│  │  (extends ManagerBase)      │  │  (extends ManagerBase)       │  │
│  └──────────────┬──────────────┘  └──────────────┬───────────────┘  │
└─────────────────┼────────────────────────────────┼──────────────────┘
                  ▼                                ▼
┌─────────────────────────────────────────────────────────────────────┐
│                    BUSINESS LOGIC LAYER                              │
│  Nhiệm vụ: Điều phối logic, gọi Factory để chọn Behavior phù hợp  │
│                                                                     │
│  ┌─────────────────────────────┐  ┌──────────────────────────────┐  │
│  │  DocumentBusinessObject     │  │  GetDocumentBusiness         │  │
│  │  (Tạo/Sửa/Xóa/Khóa)       │  │  (Chỉ đọc dữ liệu)          │  │
│  └──────────────┬──────────────┘  └──────────────┬───────────────┘  │
└─────────────────┼────────────────────────────────┼──────────────────┘
                  ▼                                ▼
┌─────────────────────────────────────────────────────────────────────┐
│                       FACTORY LAYER                                  │
│  Nhiệm vụ: Nhìn kiểu data đầu vào, chọn đúng Behavior để xử lý   │
│                                                                     │
│  ┌───────────────┐ ┌──────────────┐ ┌──────────────┐ ┌───────────┐ │
│  │ CreateFactory  │ │ LockFactory  │ │UnlockFactory │ │GetBehavior│ │
│  │                │ │              │ │              │ │  Factory  │ │
│  └───────┬───────┘ └──────┬───────┘ └──────┬───────┘ └─────┬─────┘ │
└──────────┼────────────────┼────────────────┼────────────────┼───────┘
           ▼                ▼                ▼                ▼
┌─────────────────────────────────────────────────────────────────────┐
│                      BEHAVIOR LAYER                                  │
│  Nhiệm vụ: Thực thi logic thật sự (validate, upload, gọi DAO)     │
│                                                                     │
│  ┌──────────────┐ ┌──────────────┐ ┌──────────────┐ ┌────────────┐ │
│  │CreateBehavior│ │ LockBehavior │ │UnlockBehavior│ │GetBehavior │ │
│  │  SDO / Ev /  │ │  Ev / Id     │ │  Ev / Id     │ │FilterQuery │ │
│  │  ListEv      │ │              │ │              │ │ / Id /     │ │
│  │              │ │              │ │              │ │ ListId     │ │
│  └──────┬───────┘ └──────┬───────┘ └──────┬───────┘ └─────┬──────┘ │
└─────────┼────────────────┼────────────────┼────────────────┼────────┘
          │                │                │                │
          ▼                ▼                ▼                │
┌──────────────────────────────────────────────┐             │
│             VALIDATION LAYER                  │             │
│  Nhiệm vụ: Kiểm tra dữ liệu có hợp lệ không│             │
│                                               │             │
│  ┌──────────────────┐ ┌───────────────────┐  │             │
│  │CheckVerifyValid  │ │ CheckVerifyId     │  │             │
│  │Data              │ │                   │  │             │
│  ├──────────────────┤ ├───────────────────┤  │             │
│  │CheckVerifyIsLock │ │CheckVerifyIsUnlock│  │             │
│  └──────────────────┘ └───────────────────┘  │             │
└──────────────────────┬───────────────────────┘             │
                       │                                     │
                       ▼                                     ▼
┌─────────────────────────────────────────────────────────────────────┐
│                         DAO LAYER                                    │
│  Nhiệm vụ: Thao tác trực tiếp với Database (CRUD)                  │
│                                                                     │
│  ┌─────────────────────────────────────────────────────────────┐    │
│  │                    EmrAttachmentDAO                          │    │
│  └─────┬──────────┬──────────┬───────────┬───────────┬─────────┘    │
│        ▼          ▼          ▼           ▼           ▼              │
│  ┌─────────┐┌──────────┐┌─────────┐┌──────────┐┌──────────┐        │
│  │ Create  ││ Update   ││  Get    ││ Truncate ││  Check   │        │
│  │ Worker  ││ Worker   ││ Worker  ││ (Xóa mềm)││ Worker   │        │
│  └────┬────┘└────┬─────┘└────┬────┘└────┬─────┘└────┬─────┘        │
│       └──────────┴───────────┴──────────┴───────────┘               │
│                          │  BridgeDAO<EMR_ATTACHMENT>                │
└──────────────────────────┼──────────────────────────────────────────┘
                           ▼
┌─────────────────────────────────────────────────────────────────────┐
│                      HỆ THỐNG BÊN NGOÀI                             │
│  ┌──────────────────────────┐    ┌───────────────────────────────┐  │
│  │    Oracle Database       │    │     FSS (File Storage)        │  │
│  │    Lưu metadata          │    │     Lưu file thật (ảnh, pdf)  │  │
│  └──────────────────────────┘    └───────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────────┘
```

---

## 3. Sơ đồ Class Diagram

### 3.1. Controller & Manager

Phần này cho thấy **Controller kế thừa từ class nào** và **gọi đến Manager nào**. Khi bạn cần tìm code xử lý của một API, hãy bắt đầu từ Controller rồi trace xuống Manager.

```
┌───────────────────────────────────┐
│       BaseApiController           │
│  (Class cha chung cho mọi API)    │
├───────────────────────────────────┤
│ # commonParam: CommonParam        │
│ # PackResult<T>(data)             │  ← Đóng gói kết quả trả về client
│   → ApiResultObject<T>            │
└──────────┬────────────────────────┘
           │ extends (kế thừa)
     ┌─────┴──────────────────────────────────────┐
     │                                            │
     ▼                                            ▼
┌─────────────────────────────┐   ┌──────────────────────────────┐
│  EmrAttachmentController    │   │ EmrAttachmentControllerGet   │
│  (File: Controller.cs)      │   │ (File: ControllerGet.cs)     │
├─────────────────────────────┤   ├──────────────────────────────┤
│ + Create(ApiParam<SDO>)     │   │ + Get() → ApiResult          │
│ + Update(ApiParam<Entity>)  │   └──────────────┬───────────────┘
│ + Lock(ApiParam<Entity>)    │                  │ gọi đến
│ + Unlock(ApiParam<Entity>)  │                  ▼
│ + Delete(ApiParam<long>)    │   ┌──────────────────────────────┐
│ + CreateWithFile()          │   │  EmrAttachmentGetManager     │
│   → async Task<ApiResult>   │   │  (Chỉ xử lý đọc dữ liệu)   │
└──────────────┬──────────────┘   ├──────────────────────────────┤
               │ gọi đến         │ + Get<T>(data) → T           │
               ▼                  └──────────────────────────────┘
┌─────────────────────────────┐
│  EmrAttachmentManager       │
│  (Xử lý tạo/sửa/xóa/khóa) │
├─────────────────────────────┤
│ + Create(data) → object     │
│ + Update(data) → object     │
│ + Lock(data) → object       │
│ + Unlock(data) → object     │
│ + Delete(data) → bool       │
└─────────────────────────────┘
```

### 3.2. Factory & Behavior - Cách hệ thống chọn logic xử lý

Đây là phần quan trọng nhất cần hiểu. Hệ thống dùng **Factory Pattern** - nghĩa là tùy vào kiểu dữ liệu đầu vào mà Factory sẽ **tạo ra Behavior khác nhau** để xử lý.

> **Ví dụ dễ hiểu**: Giống như khi bạn đến quầy giao dịch ngân hàng. Tùy vào yêu cầu (rút tiền, gửi tiền, chuyển khoản) mà nhân viên lễ tân sẽ chỉ bạn đến **quầy khác nhau**. Factory chính là "nhân viên lễ tân", còn Behavior chính là "quầy xử lý cụ thể".

```
  DocumentBusinessObject               GetDocumentBusiness
  (Xử lý tạo/sửa/xóa/khóa)            (Xử lý đọc)
       │                                      │
       ├──→ CreateFactory                      └──→ GetBehaviorFactory
       │      │                                       │
       │      │  Nếu data là EmrAttachmentSDO         │  Nếu data là FilterQuery
       │      ├─────→ CreateBehaviorSDO               ├─────→ GetBhvrFilterQuery
       │      │       (Upload file lên FSS + tạo DB)  │       (Lọc theo nhiều tiêu chí)
       │      │                                       │
       │      │  Nếu data là EMR_ATTACHMENT            │  Nếu data là long (ID)
       │      ├─────→ CreateBehaviorEv                ├─────→ GetBhvrId
       │      │       (Tạo DB trực tiếp, ko upload)   │       (Lấy 1 bản ghi theo ID)
       │      │                                       │
       │      │  Nếu data là List<EMR_ATTACHMENT>      │  Nếu data là List<long>
       │      └─────→ CreateBhvrListEv                └─────→ GetBhvrListId
       │              (Tạo hàng loạt)                         (Lấy nhiều bản ghi theo IDs)
       │
       ├──→ LockFactory
       │      │
       │      │  Nếu data là EMR_ATTACHMENT
       │      ├─────→ LockBehaviorEv (Khóa theo entity)
       │      │
       │      │  Nếu data là long (ID)
       │      └─────→ LockBehaviorId (Khóa theo ID)
       │
       └──→ UnlockFactory
              │
              │  Nếu data là EMR_ATTACHMENT
              ├─────→ UnlockBehaviorEv (Mở khóa theo entity)
              │
              │  Nếu data là long (ID)
              └─────→ UnlockBehaviorId (Mở khóa theo ID)
```

### 3.3. DAO - Tầng truy cập dữ liệu

DAO (Data Access Object) là tầng **giao tiếp trực tiếp với database**. EmrAttachmentDAO không tự làm hết mà chia nhỏ công việc cho các **Worker** chuyên biệt. Mỗi worker chỉ làm đúng 1 việc.

```
┌──────────────────────────────────────────────────────────────┐
│                    EmrAttachmentDAO                            │
│                   (Trung tâm điều phối DAO)                   │
├──────────────────────────────────────────────────────────────┤
│                                                               │
│  Khi cần TẠO   → gọi CreateWorker   (EmrAttachmentCreate)    │
│  Khi cần SỬA   → gọi UpdateWorker   (EmrAttachmentUpdate)    │
│  Khi cần XÓA   → gọi DeleteWorker   (EmrAttachmentDelete)    │
│  Khi cần XÓA MỀM → gọi TruncateWorker (EmrAttachmentTruncate)│
│  Khi cần ĐỌC   → gọi GetWorker      (EmrAttachmentGet)      │
│  Khi cần KIỂM TRA → gọi CheckWorker (EmrAttachmentCheck)     │
│                                                               │
├──────────────────────────────────────────────────────────────┤
│ Các method chính:                                             │
│                                                               │
│ + Create(data) → bool            Tạo 1 bản ghi               │
│ + CreateList(listData) → bool    Tạo nhiều bản ghi           │
│ + Update(data) → bool            Cập nhật 1 bản ghi          │
│ + Delete(data) → bool            Xóa cứng (xóa thật)        │
│ + Truncate(data) → bool          Xóa mềm (đánh dấu xóa)    │
│ + Get(search, param) → List      Lấy danh sách theo filter   │
│ + GetById(id) → Entity           Lấy 1 bản ghi theo ID      │
│ + IsUnLock(id) → bool            Kiểm tra bản ghi mở khóa?  │
└──────────────────────────────────────────────────────────────┘
```

---

## 4. Sơ đồ Entity Relationship (Quan hệ giữa các bảng)

Mỗi **đợt điều trị** (EMR_TREATMENT) có thể có nhiều **tài liệu** (EMR_DOCUMENT), và mỗi tài liệu có thể có nhiều **file đính kèm** (EMR_ATTACHMENT). File đính kèm không tồn tại độc lập - nó luôn phải thuộc về 1 tài liệu.

```
┌──────────────────┐       ┌───────────────────┐       ┌──────────────────────┐
│  EMR_TREATMENT   │       │   EMR_DOCUMENT    │       │   EMR_ATTACHMENT     │
│  (Đợt điều trị)  │       │   (Tài liệu BA)   │       │   (File đính kèm)    │
├──────────────────┤       ├───────────────────┤       ├──────────────────────┤
│ PK  ID           │──┐    │ PK  ID            │──┐    │ PK  ID               │
│     TREATMENT_   │  │    │ FK  TREATMENT_ID  │  │    │ FK  DOCUMENT_ID      │
│     CODE         │  │    │     DOCUMENT_NAME │  │    │     ATTACHMENT_NAME  │
│                  │  │    │     IS_ACTIVE     │  │    │     URL              │
│                  │  │    │     IS_DELETE     │  │    │     EXTENSION        │
│                  │  └──>│                   │  └──>│     IS_ACTIVE        │
│                  │ 1   N│                   │ 1   N│     IS_DELETE        │
│                  │       │                   │       │     GROUP_CODE       │
│                  │       │                   │       │     CREATE_TIME      │
│                  │       │                   │       │     MODIFY_TIME      │
│                  │       │                   │       │     CREATOR          │
│                  │       │                   │       │     MODIFIER         │
│                  │       │                   │       │     APP_CREATOR      │
│                  │       │                   │       │     APP_MODIFIER     │
└──────────────────┘       └───────────────────┘       └──────────────────────┘

Quan hệ:
  1 Đợt điều trị ──(có nhiều)──> Tài liệu ──(có nhiều)──> File đính kèm
```

---

## 5. Sơ đồ State Machine (Vòng đời trạng thái của 1 bản ghi)

Mỗi file đính kèm sau khi tạo sẽ có **trạng thái**, và trạng thái này quyết định bản ghi **được phép làm gì**. Đây là quy tắc quan trọng nhất cần nhớ:

- **Mở khóa** (IS_ACTIVE = 1): Cho phép sửa, xóa, khóa
- **Đã khóa** (IS_ACTIVE = 0): Không cho sửa, không cho xóa. Muốn sửa/xóa phải mở khóa trước
- **Đã xóa mềm** (IS_DELETE = 1): Trạng thái cuối, bản ghi vẫn còn trong DB nhưng không hiển thị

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
              │  │ ✗ Ko Update  │  │  Bản ghi vẫn  │ │
              │  │ ✗ Ko Delete  │  │  còn trong DB  │ │
              │  │              │  │  nhưng không   │ │
              │  │ Phải Unlock  │  │  hiển thị      │ │
              │  │ trước mới    │  │                │ │
              │  │ làm gì được  │  │                │ │
              └──┤              │  └────────────────┘ │
                 └──────┬───────┘                     │
                        │ API Unlock                  │
                        └─────────────────────────────┘
```

---

## 6. Luồng xử lý chi tiết từng API

### 6.1. GET - Lấy danh sách file đính kèm

**Mục đích**: Client muốn xem danh sách file đính kèm, có thể lọc theo nhiều tiêu chí (theo document, theo thời gian tạo, theo người tạo...) và phân trang.

**Cách gọi**: `GET api/EmrAttachment/Get?DOCUMENT_ID=123&IS_ACTIVE=1&Start=0&Limit=20`

**Luồng đi của dữ liệu**:
1. Client gửi request GET với các tham số filter trên query string
2. Controller dùng `[ApiParamFilter]` để tự động parse query string thành object `EmrAttachmentFilterQuery`
3. FilterQuery build các điều kiện lọc thành LINQ expressions
4. DAO nhận expressions, chạy query trên database với WHERE + ORDER BY + SKIP/TAKE
5. Trả về danh sách kết quả + tổng số bản ghi (Count)

```
Client                Controller          ManagerCtn         GetManager        GetDocBiz          GetBhvrFactory     GetBhvrFQ          FilterQuery        DAO                Database
  │                       │                   │                  │                  │                  │                  │                  │                  │                  │
  │ GET /Get?params       │                   │                  │                  │                  │                  │                  │                  │                  │
  │──────────────────────>│                   │                  │                  │                  │                  │                  │                  │                  │
  │                       │                   │                  │                  │                  │                  │                  │                  │                  │
  │                       │ Parse query       │                  │                  │                  │                  │                  │                  │                  │
  │                       │ string → FilterQry│                  │                  │                  │                  │                  │                  │                  │
  │                       │                   │                  │                  │                  │                  │                  │                  │                  │
  │                       │──────────────────>│                  │                  │                  │                  │                  │                  │                  │
  │                       │                   │ Get<List>()      │                  │                  │                  │                  │                  │                  │
  │                       │                   │─────────────────>│                  │                  │                  │                  │                  │                  │
  │                       │                   │                  │ Get<List>()      │                  │                  │                  │                  │                  │
  │                       │                   │                  │─────────────────>│                  │                  │                  │                  │                  │
  │                       │                   │                  │                  │ MakeIGet()       │                  │                  │                  │                  │
  │                       │                   │                  │                  │─────────────────>│                  │                  │                  │                  │
  │                       │                   │                  │                  │                  │                  │                  │                  │                  │
  │                       │                   │                  │                  │  GetBhvrFQ       │                  │                  │                  │                  │
  │                       │                   │                  │                  │<─────────────────│                  │                  │                  │                  │
  │                       │                   │                  │                  │                  │                  │                  │                  │                  │
  │                       │                   │                  │                  │ Get()             │                  │                  │                  │                  │
  │                       │                   │                  │                  │─────────────────────────────────────>│                  │                  │                  │
  │                       │                   │                  │                  │                  │                  │ Query()           │                  │                  │
  │                       │                   │                  │                  │                  │                  │─────────────────>│                  │                  │
  │                       │                   │                  │                  │                  │                  │                  │ Build LINQ       │                  │
  │                       │                   │                  │                  │                  │                  │                  │ expressions      │                  │
  │                       │                   │                  │                  │                  │                  │  EmrAttachmentSO │                  │                  │
  │                       │                   │                  │                  │                  │                  │<─────────────────│                  │                  │
  │                       │                   │                  │                  │                  │                  │                  │                  │                  │
  │                       │                   │                  │                  │                  │                  │ Get(SO, param)    │                  │                  │
  │                       │                   │                  │                  │                  │                  │─────────────────────────────────────>│                  │
  │                       │                   │                  │                  │                  │                  │                  │                  │  SELECT ...       │
  │                       │                   │                  │                  │                  │                  │                  │                  │  WHERE + ORDER BY │
  │                       │                   │                  │                  │                  │                  │                  │                  │  + SKIP/TAKE      │
  │                       │                   │                  │                  │                  │                  │                  │                  │─────────────────>│
  │                       │                   │                  │                  │                  │                  │                  │                  │                  │
  │                       │                   │                  │                  │                  │                  │                  │                  │  List<Entity>     │
  │                       │                   │                  │                  │                  │                  │                  │                  │<─────────────────│
  │                       │                   │                  │                  │                  │                  │  List<Entity>     │                  │                  │
  │                       │                   │                  │                  │                  │                  │<─────────────────────────────────────│                  │
  │                       │                   │                  │                  │  List<Entity>     │                  │                  │                  │                  │
  │                       │                   │                  │                  │<─────────────────────────────────────│                  │                  │                  │
  │                       │                   │  List<Entity>    │                  │                  │                  │                  │                  │                  │
  │                       │                   │<─────────────────│                  │                  │                  │                  │                  │                  │
  │                       │  List<Entity>     │                  │                  │                  │                  │                  │                  │                  │
  │                       │<──────────────────│                  │                  │                  │                  │                  │                  │                  │
  │                       │ PackResult()      │                  │                  │                  │                  │                  │                  │                  │
  │  ApiResult            │                   │                  │                  │                  │                  │                  │                  │                  │
  │  {Data, Success,      │                   │                  │                  │                  │                  │                  │                  │                  │
  │   Count}              │                   │                  │                  │                  │                  │                  │                  │                  │
  │<──────────────────────│                   │                  │                  │                  │                  │                  │                  │                  │
```

**Các tham số filter có thể dùng**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `ID` | Lấy đúng 1 bản ghi theo ID | `?ID=5` |
| `IDs` | Lấy nhiều bản ghi theo danh sách ID | `?IDs=1,2,3` |
| `DOCUMENT_ID` | Lấy file đính kèm của 1 tài liệu | `?DOCUMENT_ID=100` |
| `DOCUMENT_IDs` | Lấy file đính kèm của nhiều tài liệu | `?DOCUMENT_IDs=100,200` |
| `IS_ACTIVE` | Lọc theo trạng thái khóa (1=mở, 0=khóa) | `?IS_ACTIVE=1` |
| `CREATOR` | Lọc theo người tạo | `?CREATOR=admin` |
| `CREATE_TIME_FROM` | Từ thời điểm tạo | `?CREATE_TIME_FROM=1700000000` |
| `CREATE_TIME_TO` | Đến thời điểm tạo | `?CREATE_TIME_TO=1700099999` |
| `ORDER_FIELD` | Sắp xếp theo field nào | `?ORDER_FIELD=CREATE_TIME` |
| `ORDER_DIRECTION` | Chiều sắp xếp | `?ORDER_DIRECTION=DESC` |
| `Start` | Bỏ qua bao nhiêu bản ghi (phân trang) | `?Start=0` |
| `Limit` | Lấy tối đa bao nhiêu bản ghi | `?Limit=20` |

---

### 6.2. CREATE - Tạo file đính kèm bằng Base64

**Mục đích**: Tạo 1 file đính kèm mới. Client gửi nội dung file dưới dạng **chuỗi Base64** (thường dùng khi client đã có sẵn file trong bộ nhớ).

**Cách gọi**: `POST api/EmrAttachment/Create` với body JSON

**Điều kiện tiên quyết**: Tài liệu cha (EMR_DOCUMENT) phải tồn tại, đang mở khóa, chưa bị xóa, và không ở trạng thái lỗi.

**Luồng đi của dữ liệu** (giải thích từng bước):
1. Client gửi JSON chứa `EmrAttachmentSDO` (DocumentId, Extension, AttachmentName, Base64Data)
2. Controller nhận, tạo ManagerContainer gọi xuống Manager
3. Manager gọi DocumentBusinessObject.Create()
4. Factory nhận thấy data là `EmrAttachmentSDO` → tạo `CreateBehaviorSDO`
5. **Bước validate**: Kiểm tra DocumentId > 0, Base64Data không rỗng, Extension không rỗng
6. **Bước kiểm tra Document cha**: Document phải tồn tại, mở khóa, chưa xóa, không lỗi
7. **Bước upload file**: Convert Base64 → byte[] → Stream → Upload lên FSS → Nhận lại URL
8. **Bước lưu DB**: Tạo entity EMR_ATTACHMENT, gán URL, INSERT vào database
9. Nếu bước 8 thất bại → **Rollback**: Truncate (xóa mềm) bản ghi vừa tạo
10. Trả kết quả về client

```
Client          Controller       ManagerCtn    Manager       DocBizObj     CreateFactory   BehaviorSDO      Validation       DAO           FSS          Database
  │                 │                │             │              │              │              │                │              │              │              │
  │ POST /Create    │                │             │              │              │              │                │              │              │              │
  │ {SDO data}      │                │             │              │              │              │                │              │              │              │
  │────────────────>│                │             │              │              │              │                │              │              │              │
  │                 │───────────────>│             │              │              │              │                │              │              │              │
  │                 │                │────────────>│              │              │              │                │              │              │              │
  │                 │                │             │─────────────>│              │              │                │              │              │              │
  │                 │                │             │              │─────────────>│              │                │              │              │              │
  │                 │                │             │              │  BehaviorSDO │              │                │              │              │              │
  │                 │                │             │              │<─────────────│              │                │              │              │              │
  │                 │                │             │              │──────────────────────────>│                │              │              │              │
  │                 │                │             │              │              │              │                │              │              │              │
  │                 │                │             │              │              │              │ BƯỚC 1: VALIDATE DATA         │              │              │
  │                 │                │             │              │              │              │───────────────>│              │              │              │
  │                 │                │             │              │              │              │                │              │              │              │
  │                 │                │             │              │              │              │  ✓ DocumentId > 0             │              │              │
  │                 │                │             │              │              │              │  ✓ Base64Data not empty       │              │              │
  │                 │                │             │              │              │              │  ✓ Extension not empty        │              │              │
  │                 │                │             │              │              │              │                │              │              │              │
  │                 │                │             │              │              │              │ BƯỚC 2: KIỂM TRA DOCUMENT CHA│              │              │
  │                 │                │             │              │              │              │───────────────>│              │              │              │
  │                 │                │             │              │              │              │  ✓ Document tồn tại           │              │              │
  │                 │                │             │              │              │              │  ✓ Document mở khóa           │              │              │
  │                 │                │             │              │              │              │  ✓ Document chưa xóa          │              │              │
  │                 │                │             │              │              │              │  ✓ Document không lỗi         │              │              │
  │                 │                │             │              │              │              │                │              │              │              │
  │                 │                │             │              │              │              │ BƯỚC 3: UPLOAD FILE LÊN FSS   │              │              │
  │                 │                │             │              │              │              │  Map SDO → Entity             │              │              │
  │                 │                │             │              │              │              │  Base64 → byte[] → Stream     │              │              │
  │                 │                │             │              │              │              │──────────────────────────────────────────────>│              │
  │                 │                │             │              │              │              │                │              │  Upload file │              │
  │                 │                │             │              │              │              │  URL (đường dẫn file trên FSS)│              │              │
  │                 │                │             │              │              │              │<──────────────────────────────────────────────│              │
  │                 │                │             │              │              │              │                │              │              │              │
  │                 │                │             │              │              │              │ BƯỚC 4: LƯU VÀO DATABASE      │              │              │
  │                 │                │             │              │              │              │  entity.URL = FSS URL         │              │              │
  │                 │                │             │              │              │              │────────────────────────────>│              │              │
  │                 │                │             │              │              │              │                │              │ INSERT INTO  │              │
  │                 │                │             │              │              │              │                │              │─────────────>│              │
  │                 │                │             │              │              │              │                │              │  success     │              │
  │                 │                │             │              │              │              │                │              │<─────────────│              │
  │                 │                │             │              │              │              │  true           │              │              │              │
  │                 │                │             │              │              │              │<────────────────────────────│              │              │
  │                 │                │             │              │              │              │                │              │              │              │
  │                 │                │             │              │              │              │  Nếu thất bại → ROLLBACK:    │              │              │
  │                 │                │             │              │              │              │  Truncate entity (xóa mềm)   │              │              │
  │                 │                │             │              │              │              │                │              │              │              │
  │                 │                │             │  EMR_ATTACHMENT (kết quả)   │              │                │              │              │              │
  │                 │                │             │<──────────────────────────────────────────│                │              │              │              │
  │                 │                │  Entity     │              │              │              │                │              │              │              │
  │                 │                │<────────────│              │              │              │                │              │              │              │
  │                 │  Entity        │             │              │              │              │                │              │              │              │
  │                 │<───────────────│             │              │              │              │                │              │              │              │
  │  ApiResult      │                │             │              │              │              │                │              │              │              │
  │  {Data, Success}│                │             │              │              │              │                │              │              │              │
  │<────────────────│                │             │              │              │              │                │              │              │              │
```

---

### 6.3. CREATE WITH FILE - Tạo file đính kèm bằng upload multipart

**Mục đích**: Giống Create, nhưng client gửi file **dạng binary** (giống attach file trong email) thay vì Base64. Thường dùng khi gọi từ form upload trên giao diện web.

**Cách gọi**: `POST api/EmrAttachment/CreateWithFile` với `Content-Type: multipart/form-data`

**Khác biệt so với Create**: Chỉ khác ở bước đầu tiên (Controller parse multipart). Sau khi parse xong, nó **convert file binary → Base64** rồi đi vào **cùng luồng xử lý với Create**.

```
Client                    Controller                                              Luồng Create (giống 6.2)
  │                            │                                                         │
  │ POST /CreateWithFile       │                                                         │
  │ Content-Type: multipart    │                                                         │
  │                            │                                                         │
  │ Part "File": file binary   │                                                         │
  │ Part "Data": JSON (encoded)│                                                         │
  │───────────────────────────>│                                                         │
  │                            │                                                         │
  │                            │ BƯỚC 1: Kiểm tra có phải multipart không                │
  │                            │   Nếu KHÔNG → trả lỗi 406 Not Acceptable               │
  │                            │                                                         │
  │                            │ BƯỚC 2: Đọc multipart stream                            │
  │                            │                                                         │
  │                            │ BƯỚC 3: Tách từng phần                                  │
  │                            │   Part "File":                                          │
  │                            │     Đọc byte[] → Convert.ToBase64String → base64Data    │
  │                            │   Part "Data":                                          │
  │                            │     Đọc string → Uri.UnescapeDataString → JSON          │
  │                            │                                                         │
  │                            │ BƯỚC 4: Parse JSON → ApiParam<EmrAttachmentSDO>         │
  │                            │                                                         │
  │                            │ BƯỚC 5: Gán base64Data vào SDO                          │
  │                            │   param.ApiData.Base64Data = base64Data                 │
  │                            │                                                         │
  │                            │ Từ đây đi vào luồng Create thông thường (giống 6.2)    │
  │                            │────────────────────────────────────────────────────────>│
  │                            │                                                         │
  │                            │  Validate → Upload FSS → Insert DB                      │
  │                            │                                                         │
  │                            │  EMR_ATTACHMENT                                         │
  │                            │<────────────────────────────────────────────────────────│
  │  ApiResult {Data, Success} │                                                         │
  │<───────────────────────────│                                                         │
```

---

### 6.4. UPDATE - Cập nhật thông tin file đính kèm

**Mục đích**: Sửa metadata của file đính kèm (tên file, extension...). API này **không upload lại file**, chỉ sửa thông tin.

**Cách gọi**: `POST api/EmrAttachment/Update` với body là entity `EMR_ATTACHMENT` đầy đủ

**Lưu ý quan trọng**: Bản ghi phải đang ở trạng thái **mở khóa** (IS_ACTIVE = 1) mới được sửa.

```
Client          Controller       ManagerCtn    Manager       DocBizObj     Validation        DAO            Database
  │                 │                │             │              │              │              │                │
  │ POST /Update    │                │             │              │              │              │                │
  │ {EMR_ATTACHMENT}│                │             │              │              │              │                │
  │────────────────>│                │             │              │              │              │                │
  │                 │───────────────>│             │              │              │              │                │
  │                 │                │────────────>│              │              │              │                │
  │                 │                │             │─────────────>│              │              │                │
  │                 │                │             │              │              │              │                │
  │                 │                │             │              │ VALIDATE:    │              │                │
  │                 │                │             │              │───────────>│              │                │
  │                 │                │             │              │  ✓ ID > 0    │              │                │
  │                 │                │             │              │  ✓ DOCUMENT_ID > 0          │                │
  │                 │                │             │              │  ✓ URL not empty            │                │
  │                 │                │             │              │  ✓ EXTENSION not empty      │                │
  │                 │                │             │              │  ✓ IS_ACTIVE == 1 (mở khóa) │                │
  │                 │                │             │              │              │              │                │
  │                 │                │             │              │  Update(entity)             │                │
  │                 │                │             │              │────────────────────────────>│                │
  │                 │                │             │              │              │              │  UPDATE SET... │
  │                 │                │             │              │              │              │───────────────>│
  │                 │                │             │              │              │              │  success/fail  │
  │                 │                │             │              │              │              │<───────────────│
  │                 │                │             │              │  Entity/null │              │                │
  │                 │                │             │              │<────────────────────────────│                │
  │                 │                │             │<─────────────│              │              │                │
  │                 │                │<────────────│              │              │              │                │
  │                 │<───────────────│             │              │              │              │                │
  │  ApiResult      │                │             │              │              │              │                │
  │<────────────────│                │             │              │              │              │                │
```

---

### 6.5. LOCK - Khóa bản ghi

**Mục đích**: Khóa file đính kèm để **ngăn không cho ai sửa hoặc xóa**. Thường dùng khi bệnh án đã hoàn tất và cần "đóng băng".

**Cách gọi**: `POST api/EmrAttachment/Lock` với body chứa entity (chỉ cần truyền ID)

**Điều kiện**: Bản ghi phải đang **mở khóa** (IS_ACTIVE = 1) mới khóa được.

**Nói đơn giản**: Gọi API này giống như bạn "bấm nút khóa" trên bản ghi. Sau khi khóa, không ai sửa/xóa được cho đến khi gọi Unlock.

```
Client          Controller       ManagerCtn    Manager       DocBizObj     LockFactory    LockBhvrEv       Validation        DAO            Database
  │                 │                │             │              │              │              │                │              │                │
  │ POST /Lock      │                │             │              │              │              │                │              │                │
  │ {Entity{ID}}    │                │             │              │              │              │                │              │                │
  │────────────────>│                │             │              │              │              │                │              │                │
  │                 │───────────────>│             │              │              │              │                │              │                │
  │                 │                │────────────>│              │              │              │                │              │                │
  │                 │                │             │─────────────>│              │              │                │              │                │
  │                 │                │             │              │─────────────>│              │                │              │                │
  │                 │                │             │              │  LockBhvrEv  │              │                │              │                │
  │                 │                │             │              │<─────────────│              │                │              │                │
  │                 │                │             │              │──────────────────────────>│                │              │                │
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │ VALIDATE:      │              │                │
  │                 │                │             │              │              │              │───────────────>│              │                │
  │                 │                │             │              │              │              │  CheckVerifyId │              │                │
  │                 │                │             │              │              │              │  → Truy vấn DB lấy bản ghi    │                │
  │                 │                │             │              │              │              │  → Nếu không tìm thấy → LỖI  │                │
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │  CheckVerifyIsUnlock           │                │
  │                 │                │             │              │              │              │  → IS_ACTIVE phải == 1         │                │
  │                 │                │             │              │              │              │  → Nếu đã khóa rồi → LỖI     │                │
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │ THỰC THI:      │              │                │
  │                 │                │             │              │              │              │  raw.IS_ACTIVE = 0 (KHÓA)     │                │
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │  Update(raw)   │              │                │
  │                 │                │             │              │              │              │────────────────────────────>│                │
  │                 │                │             │              │              │              │                │              │ UPDATE SET     │
  │                 │                │             │              │              │              │                │              │ IS_ACTIVE=0    │
  │                 │                │             │              │              │              │                │              │───────────────>│
  │                 │                │             │              │              │              │                │              │  success       │
  │                 │                │             │              │              │              │                │              │<───────────────│
  │                 │                │             │              │              │              │  true           │              │                │
  │                 │                │             │              │              │              │<────────────────────────────│                │
  │                 │                │             │              │  Entity(IS_ACTIVE=0)        │                │              │                │
  │                 │                │             │              │<────────────────────────────│                │              │                │
  │                 │                │             │<─────────────│              │              │                │              │                │
  │                 │                │<────────────│              │              │              │                │              │                │
  │                 │<───────────────│             │              │              │              │                │              │                │
  │  ApiResult      │                │             │              │              │              │                │              │                │
  │  Entity đã khóa │                │             │              │              │              │                │              │                │
  │<────────────────│                │             │              │              │              │                │              │                │
```

---

### 6.6. UNLOCK - Mở khóa bản ghi

**Mục đích**: Mở khóa file đính kèm để **cho phép sửa/xóa trở lại**.

**Luồng hoàn toàn giống Lock**, chỉ khác:

| Khác biệt | Lock | Unlock |
|------------|------|--------|
| Factory tạo | LockBehaviorEv | UnlockBehaviorEv |
| Validation | CheckVerifyIsUnlock (phải đang mở) | CheckVerifyIsLock (phải đang khóa) |
| Hành động | IS_ACTIVE = 0 (khóa) | IS_ACTIVE = 1 (mở khóa) |
| Kết quả | Entity với IS_ACTIVE = 0 | Entity với IS_ACTIVE = 1 |

---

### 6.7. DELETE - Xóa mềm bản ghi

**Mục đích**: Xóa file đính kèm. Nhưng **không xóa thật** khỏi database - chỉ đánh dấu `IS_DELETE = 1`. Dữ liệu vẫn còn trong DB, chỉ là không hiển thị nữa.

**Cách gọi**: `POST api/EmrAttachment/Delete` với body chứa ID (kiểu long)

**Điều kiện**: Bản ghi phải đang **mở khóa** mới xóa được.

**Lưu ý đặc biệt**: Ở Controller, client chỉ gửi `long` (ID). Controller sẽ **tự tạo 1 entity wrapper** `new EMR_ATTACHMENT { ID = param.ApiData }` rồi mới gọi xuống Manager.

```
Client          Controller                ManagerCtn    Manager       DocBizObj     Validation        DAO            Database
  │                 │                          │             │              │              │              │                │
  │ POST /Delete    │                          │             │              │              │              │                │
  │ {ApiData: 123}  │                          │             │              │              │              │                │
  │  (gửi ID)       │                          │             │              │              │              │                │
  │────────────────>│                          │             │              │              │              │                │
  │                 │                          │             │              │              │              │                │
  │                 │ Tạo entity wrapper:       │             │              │              │              │                │
  │                 │ new EMR_ATTACHMENT()      │             │              │              │              │                │
  │                 │   { ID = 123 }           │             │              │              │              │                │
  │                 │                          │             │              │              │              │                │
  │                 │─────────────────────────>│             │              │              │              │                │
  │                 │                          │────────────>│              │              │              │                │
  │                 │                          │             │ Truncate()   │              │              │                │
  │                 │                          │             │─────────────>│              │              │                │
  │                 │                          │             │              │              │              │                │
  │                 │                          │             │              │ VALIDATE:    │              │                │
  │                 │                          │             │              │───────────>│              │                │
  │                 │                          │             │              │  ✓ ID > 0    │              │                │
  │                 │                          │             │              │  ✓ IS_ACTIVE == 1 (mở khóa) │                │
  │                 │                          │             │              │              │              │                │
  │                 │                          │             │              │  Truncate(entity)           │                │
  │                 │                          │             │              │  XÓA MỀM - chỉ đánh dấu    │                │
  │                 │                          │             │              │────────────────────────────>│                │
  │                 │                          │             │              │              │              │ UPDATE SET     │
  │                 │                          │             │              │              │              │ IS_DELETE = 1  │
  │                 │                          │             │              │              │              │───────────────>│
  │                 │                          │             │              │              │              │  success/fail  │
  │                 │                          │             │              │              │              │<───────────────│
  │                 │                          │             │              │  true/false   │              │                │
  │                 │                          │             │              │<────────────────────────────│                │
  │                 │                          │             │<─────────────│              │              │                │
  │                 │                          │<────────────│              │              │              │                │
  │                 │<─────────────────────────│             │              │              │              │                │
  │  ApiResult      │                          │             │              │              │              │                │
  │  {Data: true}   │                          │             │              │              │              │                │
  │<────────────────│                          │             │              │              │              │                │
```

---

## 7. Sơ đồ Validation - Mỗi API kiểm tra gì?

Trước khi thực hiện bất kỳ thao tác nào, hệ thống đều **kiểm tra dữ liệu** (validation). Nếu không pass → trả lỗi ngay, không thực hiện tiếp. Dưới đây là chuỗi validation cho từng API:

```
╔══════════════════════════════════════════════════════════════════════════╗
║  CREATE (Tạo mới)                                                        ║
║                                                                          ║
║  Bước 1: Kiểm tra dữ liệu đầu vào (EmrAttachmentSDO)                   ║
║    ✓ DocumentId > 0          (phải có ID tài liệu cha)                   ║
║    ✓ Base64Data not empty    (phải có nội dung file)                     ║
║    ✓ Extension not empty     (phải có phần mở rộng file)                 ║
║          │                                                               ║
║          ▼                                                               ║
║  Bước 2: Kiểm tra tài liệu cha (EMR_DOCUMENT)                          ║
║    ✓ Document tồn tại       (có trong DB)                                ║
║    ✓ Document mở khóa       (IS_ACTIVE = 1)                             ║
║    ✓ Document chưa bị xóa   (IS_DELETE != 1)                            ║
║    ✓ Document không lỗi     (trạng thái bình thường)                    ║
║          │                                                               ║
║          ▼                                                               ║
║    ✅ OK → Tiến hành Upload file + Tạo bản ghi                           ║
╠══════════════════════════════════════════════════════════════════════════╣
║  UPDATE (Cập nhật)                                                       ║
║                                                                          ║
║  Bước 1: Kiểm tra dữ liệu đầu vào (EMR_ATTACHMENT)                     ║
║    ✓ ID > 0                  (phải có ID bản ghi)                        ║
║    ✓ DOCUMENT_ID > 0         (phải có ID tài liệu cha)                  ║
║    ✓ URL not empty           (phải có đường dẫn file)                    ║
║    ✓ EXTENSION not empty     (phải có phần mở rộng)                      ║
║          │                                                               ║
║          ▼                                                               ║
║  Bước 2: Kiểm tra trạng thái                                            ║
║    ✓ IS_ACTIVE == 1          (bản ghi phải đang mở khóa)                ║
║          │                                                               ║
║          ▼                                                               ║
║    ✅ OK → Tiến hành Update                                               ║
╠══════════════════════════════════════════════════════════════════════════╣
║  LOCK (Khóa)                                                            ║
║                                                                          ║
║    ✓ Bản ghi tồn tại trong DB    (CheckVerifyId)                        ║
║    ✓ IS_ACTIVE == 1               (đang mở → mới khóa được)             ║
║          │                                                               ║
║          ▼                                                               ║
║    ✅ OK → Set IS_ACTIVE = 0                                              ║
╠══════════════════════════════════════════════════════════════════════════╣
║  UNLOCK (Mở khóa)                                                       ║
║                                                                          ║
║    ✓ Bản ghi tồn tại trong DB    (CheckVerifyId)                        ║
║    ✓ IS_ACTIVE == 0               (đang khóa → mới mở được)             ║
║          │                                                               ║
║          ▼                                                               ║
║    ✅ OK → Set IS_ACTIVE = 1                                              ║
╠══════════════════════════════════════════════════════════════════════════╣
║  DELETE (Xóa mềm)                                                       ║
║                                                                          ║
║    ✓ ID > 0                       (phải có ID bản ghi)                   ║
║    ✓ IS_ACTIVE == 1               (phải đang mở khóa mới xóa được)      ║
║          │                                                               ║
║          ▼                                                               ║
║    ✅ OK → Set IS_DELETE = 1                                              ║
╚══════════════════════════════════════════════════════════════════════════╝
```

---

## 8. Sơ đồ luồng dữ liệu tổng quan (Data Flow)

Sơ đồ này cho thấy dữ liệu đi **từ client đến database** qua những tầng nào, và chiều ngược lại khi trả kết quả.

```
┌─────────────────────────────────────────────────┐
│                 CLIENT                           │
│  Gửi request (JSON hoặc Multipart)              │
│  ┌──────────────────┐  ┌─────────────────────┐  │
│  │  JSON Request     │  │ Multipart Request   │  │
│  │  ApiParam<T>      │  │ File + Data         │  │
│  └────────┬─────────┘  └──────────┬──────────┘  │
└───────────┼────────────────────────┼─────────────┘
            │                        │
            ▼                        ▼
┌─────────────────────────────────────────────────┐
│  CONTROLLER - Nhận & parse request               │
│  Parse JSON body hoặc Multipart stream           │
└───────────────────────┬─────────────────────────┘
                        │
                        ▼
┌─────────────────────────────────────────────────┐
│  MANAGER - Điều phối                             │
│  ManagerContainer dùng reflection gọi Manager    │
│       │                           │              │
│  Tạo/Sửa/Xóa/Khóa          Đọc dữ liệu        │
│       ▼                           ▼              │
│  DocumentBusinessObject    GetDocumentBusiness    │
└───────┬───────────────────────────┬──────────────┘
        │                           │
        ▼                           ▼
┌─────────────────────────────────────────────────┐
│  FACTORY + BEHAVIOR - Logic nghiệp vụ           │
│                                                  │
│  Factory chọn Behavior phù hợp                   │
│       │                                          │
│  Behavior thực thi:                              │
│    1. Validate dữ liệu                          │
│    2. Upload file (nếu Create)                   │
│    3. Gọi DAO thao tác DB                        │
└───────┬──────────────────────────────────────────┘
        │
        ├──────────────────────┐
        │                      │
        ▼                      ▼
┌────────────────┐   ┌─────────────────────────────┐
│   VALIDATION   │   │          DAO                 │
│                │   │                              │
│ Kiểm tra:      │   │ EmrAttachmentDAO             │
│ - Data hợp lệ? │   │       │                      │
│ - Tồn tại?     │   │       ▼                      │
│ - Đúng trạng   │   │ Workers (Create/Update/...)   │
│   thái?        │   │       │                      │
│                │   │       ▼                      │
│ Nếu PASS ──────┼──>│ BridgeDAO<EMR_ATTACHMENT>    │
│ Nếu FAIL → Lỗi│   │       │                      │
└────────────────┘   └───────┼──────────────────────┘
                             │
                    ┌────────┴────────┐
                    │                 │
                    ▼                 ▼
          ┌──────────────┐  ┌──────────────────┐
          │   Database   │  │  FSS             │
          │   (Oracle)   │  │  File Storage    │
          │              │  │                  │
          │ Lưu metadata │  │ Lưu file thật   │
          │ (tên, URL,   │  │ (ảnh, PDF,      │
          │  trạng thái) │  │  tài liệu...)   │
          └──────────────┘  └──────────────────┘
```

---

## 9. Data Model (Mô hình dữ liệu)

### 9.1. EMR_ATTACHMENT - Bảng chính trong database

Đây là bảng lưu thông tin **metadata** của file đính kèm. File thật sự được lưu trên FSS, bảng này chỉ lưu **đường dẫn** (URL) trỏ đến file.

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng, hệ thống tự sinh | Tự động |
| `DOCUMENT_ID` | `long` | Mã tài liệu cha (FK → EMR_DOCUMENT) | **Có** |
| `ATTACHMENT_NAME` | `string` | Tên hiển thị của file | Không |
| `URL` | `string` | Đường dẫn file trên FSS | **Có** |
| `EXTENSION` | `string` | Phần mở rộng (pdf, jpg, png...) | **Có** |
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = đã khóa | Mặc định 1 |
| `IS_DELETE` | `short?` | `1` = đã xóa mềm | Mặc định null |
| `GROUP_CODE` | `string` | Mã nhóm tổ chức | Không |
| `CREATE_TIME` | `long?` | Thời gian tạo (unix timestamp) | Hệ thống tự gán |
| `MODIFY_TIME` | `long?` | Thời gian sửa cuối | Hệ thống tự gán |
| `CREATOR` | `string` | Tên người tạo | Hệ thống tự gán |
| `MODIFIER` | `string` | Tên người sửa cuối | Hệ thống tự gán |
| `APP_CREATOR` | `string` | Ứng dụng tạo | Hệ thống tự gán |
| `APP_MODIFIER` | `string` | Ứng dụng sửa cuối | Hệ thống tự gán |

### 9.2. EmrAttachmentSDO - Object dùng khi Create

Khi tạo mới, client không gửi entity đầy đủ mà gửi **SDO** (Service Data Object) - chỉ chứa những thông tin cần thiết:

| Field | Type | Mô tả | Validate |
|---|---|---|---|
| `DocumentId` | `long` | Mã tài liệu cha | > 0 |
| `Extension` | `string` | Phần mở rộng file | Không rỗng |
| `AttachmentName` | `string` | Tên file đính kèm | Tùy chọn |
| `Base64Data` | `string` | Nội dung file mã hóa Base64 | Không rỗng |

### 9.3. EmrAttachmentFilter - Object dùng khi Get

Khi lấy danh sách, client truyền các tham số filter qua query string. Filter kế thừa từ `FilterBase` (có sẵn ID, IS_ACTIVE, phân trang...) và thêm 2 field riêng:

| Field | Type | Mô tả |
|---|---|---|
| `DOCUMENT_ID` | `long?` | Lọc theo 1 tài liệu |
| `DOCUMENT_IDs` | `List<long>` | Lọc theo nhiều tài liệu cùng lúc |

---

## 10. Bảng tổng hợp API

| # | API | HTTP Method | URI | Gửi lên (Input) | Nhận về (Output) |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrAttachment/Get` | Query string (filter params) | Danh sách `EMR_ATTACHMENT` |
| 2 | Create | **POST** | `api/EmrAttachment/Create` | JSON: `EmrAttachmentSDO` | 1 `EMR_ATTACHMENT` vừa tạo |
| 3 | CreateWithFile | **POST** | `api/EmrAttachment/CreateWithFile` | Multipart: File binary + JSON | 1 `EMR_ATTACHMENT` vừa tạo |
| 4 | Update | **POST** | `api/EmrAttachment/Update` | JSON: `EMR_ATTACHMENT` đầy đủ | `EMR_ATTACHMENT` sau khi sửa |
| 5 | Lock | **POST** | `api/EmrAttachment/Lock` | JSON: `EMR_ATTACHMENT` (cần ID) | `EMR_ATTACHMENT` đã khóa |
| 6 | Unlock | **POST** | `api/EmrAttachment/Unlock` | JSON: `EMR_ATTACHMENT` (cần ID) | `EMR_ATTACHMENT` đã mở khóa |
| 7 | Delete | **POST** | `api/EmrAttachment/Delete` | JSON: `long` (ID bản ghi) | `true` / `false` |

---

## 11. Ví dụ Request / Response cho từng API

### 11.1. GET

```
GET api/EmrAttachment/Get?DOCUMENT_ID=100&IS_ACTIVE=1&Start=0&Limit=10
```

Response:
```json
{
  "Success": true,
  "Count": 2,
  "Data": [
    {
      "ID": 1,
      "DOCUMENT_ID": 100,
      "ATTACHMENT_NAME": "xet_nghiem_mau.pdf",
      "URL": "/fss/emr/2024/01/abc123.pdf",
      "EXTENSION": "pdf",
      "IS_ACTIVE": 1,
      "IS_DELETE": null,
      "CREATE_TIME": 1700000000,
      "CREATOR": "bsNguyen"
    },
    {
      "ID": 2,
      "DOCUMENT_ID": 100,
      "ATTACHMENT_NAME": "anh_xquang.jpg",
      "URL": "/fss/emr/2024/01/def456.jpg",
      "EXTENSION": "jpg",
      "IS_ACTIVE": 1,
      "IS_DELETE": null,
      "CREATE_TIME": 1700001000,
      "CREATOR": "bsNguyen"
    }
  ]
}
```

### 11.2. CREATE

```
POST api/EmrAttachment/Create
Content-Type: application/json
```
```json
{
  "ApiData": {
    "DocumentId": 100,
    "Extension": "pdf",
    "AttachmentName": "xet_nghiem_mau.pdf",
    "Base64Data": "JVBERi0xLjQKMSAwIG9iago8P..."
  },
  "CommonParam": null
}
```

Response thành công:
```json
{
  "Success": true,
  "Data": {
    "ID": 3,
    "DOCUMENT_ID": 100,
    "ATTACHMENT_NAME": "xet_nghiem_mau.pdf",
    "URL": "/fss/emr/2024/01/ghi789.pdf",
    "EXTENSION": "pdf",
    "IS_ACTIVE": 1,
    "CREATE_TIME": 1700002000,
    "CREATOR": "bsNguyen"
  }
}
```

### 11.3. CREATE WITH FILE

```
POST api/EmrAttachment/CreateWithFile
Content-Type: multipart/form-data; boundary=----FormBoundary

------FormBoundary
Content-Disposition: form-data; name="File"; filename="xquang.jpg"
Content-Type: image/jpeg

[binary file data]
------FormBoundary
Content-Disposition: form-data; name="Data"

%7B%22ApiData%22%3A%7B%22DocumentId%22%3A100%2C%22Extension%22%3A%22jpg%22%2C%22AttachmentName%22%3A%22xquang.jpg%22%7D%7D
------FormBoundary--
```

> **Lưu ý**: Part "Data" phải được **URL encode**. Phần Base64Data **không cần truyền** vì hệ thống tự lấy từ Part "File".

### 11.4. UPDATE

```
POST api/EmrAttachment/Update
Content-Type: application/json
```
```json
{
  "ApiData": {
    "ID": 3,
    "DOCUMENT_ID": 100,
    "ATTACHMENT_NAME": "xet_nghiem_mau_v2.pdf",
    "URL": "/fss/emr/2024/01/ghi789.pdf",
    "EXTENSION": "pdf",
    "IS_ACTIVE": 1
  }
}
```

### 11.5. LOCK

```
POST api/EmrAttachment/Lock
Content-Type: application/json
```
```json
{
  "ApiData": {
    "ID": 3
  }
}
```

Response: Entity với `IS_ACTIVE = 0` (đã khóa)

### 11.6. UNLOCK

```
POST api/EmrAttachment/Unlock
Content-Type: application/json
```
```json
{
  "ApiData": {
    "ID": 3
  }
}
```

Response: Entity với `IS_ACTIVE = 1` (đã mở khóa)

### 11.7. DELETE

```
POST api/EmrAttachment/Delete
Content-Type: application/json
```
```json
{
  "ApiData": 3
}
```

Response:
```json
{
  "Success": true,
  "Data": true
}
```

---

## 12. Bảng Error Codes (Mã lỗi)

Khi validation không pass, hệ thống sẽ trả về mã lỗi trong `CommonParam.BugCodes`. Dưới đây là danh sách mã lỗi có thể gặp:

| Bug Code | Ý nghĩa bằng tiếng Việt | Khi nào xảy ra? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | Truyền thiếu DocumentId, Base64Data, Extension, URL... |
| `Common__KXDDDuLieuCanXuLy` | Không xác định được dữ liệu cần xử lý | Truyền ID không tồn tại trong database |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Update/Delete bản ghi đã Lock |
| `Common__DuLieuDangMoKhoa` | Dữ liệu đang mở khóa | Cố Lock bản ghi đã mở khóa rồi (logic ngược) |
| `Common__NghiepVuDaDuocXuLy` | Nghiệp vụ đã được xử lý | Request bị gọi trùng lặp |
| `Common__FactoryKhoiTaoDoiTuongThatBai` | Factory tạo đối tượng thất bại | Truyền sai kiểu dữ liệu đầu vào |
| `EmrAttachment__TaoThatBai` | Tạo attachment thất bại | Lỗi khi INSERT vào DB hoặc upload FSS |

---

## 13. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: Khóa / Mở khóa
Bản ghi đã khóa (`IS_ACTIVE = 0`) **không thể sửa hoặc xóa**. Muốn sửa/xóa phải gọi API Unlock trước.

### Quy tắc 2: Ràng buộc với Document cha
Khi tạo attachment mới, tài liệu cha (`EMR_DOCUMENT`) phải thỏa **cả 4 điều kiện**:
- Tồn tại trong database
- Đang mở khóa (IS_ACTIVE = 1)
- Chưa bị xóa (IS_DELETE != 1)
- Không ở trạng thái lỗi

### Quy tắc 3: Xóa mềm
API Delete **không xóa thật** khỏi database. Nó chỉ đánh dấu `IS_DELETE = 1`. Dữ liệu vẫn tồn tại trong DB.

### Quy tắc 4: File lưu trên FSS
File thật (ảnh, PDF...) được upload lên hệ thống **FSS** (File Storage Service). Database chỉ lưu **URL** (đường dẫn) trỏ đến file trên FSS.

### Quy tắc 5: Rollback khi tạo thất bại
Nếu tạo bản ghi trong DB thành công nhưng bước sau thất bại → hệ thống tự **Truncate** (xóa mềm) bản ghi vừa tạo để đảm bảo tính nhất quán.

### Quy tắc 6: CreateWithFile = Create
Hai API `Create` và `CreateWithFile` chạy **cùng 1 luồng xử lý**. Khác nhau chỉ ở cách nhận file:
- `Create`: Client gửi file dạng Base64 trong JSON
- `CreateWithFile`: Client upload file binary qua multipart → Controller tự convert sang Base64

---

## 14. Hướng dẫn tạo API mới tương tự (dành cho dev mới)

Nếu cần tạo 1 module mới (ví dụ: `EmrComment`) với các API tương tự, hãy làm theo các bước sau:

### Bước 1: Tạo Entity Model
- File: `EMR.EFMODEL/DataModels/EMR_COMMENT.cs`
- Copy từ `EMR_ATTACHMENT.cs`, đổi tên class và thêm/bớt field

### Bước 2: Tạo SDO (nếu cần Create với dữ liệu đặc biệt)
- File: `EMR.SDO/EmrCommentSDO.cs`
- Copy từ `EmrAttachmentSDO.cs`

### Bước 3: Tạo Filter
- File: `EMR.Filter/EmrCommentFilter.cs`
- Kế thừa từ `FilterBase`, thêm field filter riêng

### Bước 4: Tạo DAO + Workers
- Copy cả folder `EMR.DAO/EmrAttachment/` → `EMR.DAO/EmrComment/`
- Đổi tất cả tên `EmrAttachment` → `EmrComment` và `EMR_ATTACHMENT` → `EMR_COMMENT`

### Bước 5: Tạo CheckBusiness (Validation)
- Copy folder `EMR.CheckBusiness/EmrAttachment/` → `EmrComment/`
- Sửa logic validate cho phù hợp

### Bước 6: Tạo Business Object (Factory + Behavior)
- Copy folder `EMR.BusinessManager/DocumentBO/EmrAttachment/` → `EmrComment/`
- Đổi tên + sửa logic trong Behavior

### Bước 7: Tạo Manager
- Copy `EmrAttachmentManager.cs` → `EmrCommentManager.cs`

### Bước 8: Tạo GetManager (FilterQuery + GetBehavior)
- Copy folder `EMR.GetManager/GetDocumentBO/EmrAttachment/` → `EmrComment/`

### Bước 9: Tạo Controller
- Copy `EmrAttachmentController.cs` + `EmrAttachmentControllerGet.cs`
- Đổi tên class, đổi Manager reference

### Bước 10: Tạo URI constants
- File: `EMR.URI/EmrComment.cs`

> **Mẹo**: Luôn giữ nguyên cấu trúc layer. Không bỏ qua bất kỳ tầng nào (ví dụ: không gọi DAO trực tiếp từ Controller).

---

## 15. Lỗi thường gặp khi code (FAQ)

### Lỗi 1: "Factory khởi tạo đối tượng thất bại"
**Nguyên nhân**: Truyền sai kiểu dữ liệu vào Factory. Ví dụ: gọi Create nhưng truyền `long` thay vì `EmrAttachmentSDO`.
**Cách sửa**: Kiểm tra kiểu data truyền vào có match với case trong Factory không.

### Lỗi 2: "Dữ liệu đang bị khóa"
**Nguyên nhân**: Cố Update/Delete bản ghi có `IS_ACTIVE = 0`.
**Cách sửa**: Gọi API Unlock trước, rồi mới Update/Delete.

### Lỗi 3: "Thiếu thông tin bắt buộc"
**Nguyên nhân**: Truyền thiếu field required trong SDO hoặc Entity.
**Cách sửa**: Xem lại bảng Validation ở mục 7 để biết field nào bắt buộc.

### Lỗi 4: API CreateWithFile trả 406 Not Acceptable
**Nguyên nhân**: Request không có `Content-Type: multipart/form-data`.
**Cách sửa**: Đảm bảo gửi request dạng multipart, không phải JSON.

### Lỗi 5: Tạo mới thành công nhưng URL bị null
**Nguyên nhân**: Upload file lên FSS thất bại (FSS không khả dụng, file quá lớn...).
**Cách sửa**: Kiểm tra kết nối FSS, kiểm tra log lỗi trong `Inventec.Fss.Client`.

### Lỗi 6: Get trả về rỗng dù dữ liệu có trong DB
**Nguyên nhân**: Có thể bản ghi đã bị xóa mềm (`IS_DELETE = 1`) hoặc filter sai.
**Cách sửa**: Kiểm tra giá trị IS_DELETE trong DB, kiểm tra lại tham số filter.

---

## 16. Cấu trúc thư mục code liên quan

```
EMR.API/Controllers/
  ├── EmrAttachmentController.cs            # Create, Update, Lock, Unlock, Delete, CreateWithFile
  └── EmrAttachmentControllerGet.cs         # Get

EMR.BusinessManager/
  ├── Manager/EmrAttachmentManager.cs       # Manager điều phối Create/Update/Lock/Unlock/Delete
  └── DocumentBO/EmrAttachment/
      ├── Create/
      │   ├── EmrAttachmentCreateFactory.cs         # Chọn behavior tạo mới
      │   ├── EmrAttachmentCreateBehaviorSDO.cs     # Tạo từ SDO (có upload file)
      │   ├── EmrAttachmentCreateBehaviorEv.cs      # Tạo từ entity (không upload)
      │   └── EmrAttachmentCreateBehaviorListEv.cs  # Tạo hàng loạt
      └── ChangeLock/
          ├── Lock/    # LockFactory, LockBehaviorEv, LockBehaviorId
          └── Unlock/  # UnlockFactory, UnlockBehaviorEv, UnlockBehaviorId

EMR.GetManager/
  ├── Manager/EmrAttachmentGetManager.cs            # Manager điều phối Get
  └── GetDocumentBO/EmrAttachment/Ev/
      ├── EmrAttachmentFilterQuery.cs               # Build LINQ filter expressions
      ├── EmrAttachmentGetBehaviorFactory.cs         # Chọn behavior đọc
      ├── EmrAttachmentGetBehaviorFilterQuery.cs     # Đọc theo filter
      ├── EmrAttachmentGetBehaviorId.cs              # Đọc theo 1 ID
      └── EmrAttachmentGetBehaviorListId.cs          # Đọc theo list ID

EMR.CheckBusiness/EmrAttachment/
  ├── EmrAttachmentCheckVerifyValidData.cs  # Kiểm tra data đầu vào hợp lệ
  ├── EmrAttachmentCheckVerifyId.cs         # Kiểm tra bản ghi tồn tại
  ├── EmrAttachmentCheckVerifyIsLock.cs     # Kiểm tra bản ghi đang khóa
  └── EmrAttachmentCheckVerifyIsUnlock.cs   # Kiểm tra bản ghi đang mở khóa

EMR.DAO/EmrAttachment/
  ├── EmrAttachmentDAO.cs         # DAO chính, điều phối workers
  ├── EmrAttachmentCreate.cs      # Worker tạo bản ghi
  ├── EmrAttachmentUpdate.cs      # Worker cập nhật bản ghi
  ├── EmrAttachmentGet.cs         # Worker đọc bản ghi
  ├── EmrAttachmentTruncate.cs    # Worker xóa mềm
  ├── EmrAttachmentDelete.cs      # Worker xóa cứng
  └── EmrAttachmentCheck.cs       # Worker kiểm tra trạng thái

EMR.DAO/StagingObject/
  └── EmrAttachmentSO.cs          # Chứa LINQ expressions cho query

EMR.EFMODEL/DataModels/EMR_ATTACHMENT.cs   # Entity model (map với bảng DB)
EMR.SDO/EmrAttachmentSDO.cs                # Service Data Object (dùng cho Create)
EMR.Filter/EmrAttachmentFilter.cs          # Filter fields (dùng cho Get)
EMR.URI/EmrAttachment.cs                   # Hằng số URI cho từng API
```
