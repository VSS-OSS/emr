# Tài Liệu Kiến Trúc & Quy Tắc Code - Hệ Thống EMR

## Hướng dẫn tổng thể cho developer về cách tổ chức code, đặt file, và luồng xử lý

---

## MỤC LỤC

1. [Tổng quan hệ thống](#1-tổng-quan-hệ-thống)
2. [Kiến trúc phân lớp (Layered Architecture)](#2-kiến-trúc-phân-lớp)
3. [Sơ đồ luồng dữ liệu tổng thể](#3-sơ-đồ-luồng-dữ-liệu-tổng-thể)
4. [Chi tiết từng tầng (Layer)](#4-chi-tiết-từng-tầng)
5. [Quy tắc đặt tên file & class](#5-quy-tắc-đặt-tên-file--class)
6. [Design Patterns sử dụng](#6-design-patterns-sử-dụng)
7. [Luồng xử lý từng loại API](#7-luồng-xử-lý-từng-loại-api)
8. [Hướng dẫn tạo module mới (Step-by-step)](#8-hướng-dẫn-tạo-module-mới-step-by-step)
9. [Audit Fields & Decorator](#9-audit-fields--decorator)
10. [Error Handling & Bug Code](#10-error-handling--bug-code)
11. [Cấu trúc thư mục tổng thể](#11-cấu-trúc-thư-mục-tổng-thể)
12. [Checklist khi tạo module mới](#12-checklist-khi-tạo-module-mới)

---

## 1. Tổng quan hệ thống

### EMR là gì?

**EMR (Electronic Medical Record)** - Hệ thống bệnh án điện tử. Backend là ASP.NET Web API 2 + Entity Framework, sử dụng kiến trúc **phân lớp (Layered Architecture)** với **Factory + Strategy Pattern**.

### 20 Project trong Solution

| # | Project | Vai trò |
|---|---------|---------|
| 1 | **EMR.API** | Tầng Controller - nhận request, trả response |
| 2 | **EMR.BusinessManager** | Tầng Business Logic - xử lý nghiệp vụ (Create/Update/Delete) |
| 3 | **EMR.GetManager** | Tầng Business Logic - xử lý truy vấn (Get/GetView) |
| 4 | **EMR.DAO** | Tầng Data Access - tương tác Database |
| 5 | **EMR.EFMODEL** | Entity Framework Models + Decorators |
| 6 | **EMR.Filter** | Các class filter cho tìm kiếm |
| 7 | **EMR.SDO** | Service Data Objects (DTO giữa các service) |
| 8 | **EMR.TDO** | Transport Data Objects (DTO cho API) |
| 9 | **EMR.URI** | Hằng số URI endpoint |
| 10 | **EMR.CheckBusiness** | Validation rules cho từng entity |
| 11 | **EMR.UTILITY** | Hằng số, helper |
| 12 | **IMSys.DbConfig.EMR_RS** | Hằng số DB (ID cố định, trạng thái...) |
| 13 | **EMR.FileStorage** | Upload/download file lên FSS |
| 14 | **EMR.ConfigManager** | Quản lý cấu hình |
| 15 | **EMR.ApiConsumerManager** | Gọi API bên ngoài |
| 16 | **EMR.HSMServer** | Ký số bằng HSM |
| 17 | **EMR.Firebase** | Push notification |
| 18 | **EMR.QuartzScheduler** | Job chạy định kỳ |
| 19 | **EMR.LibraryBug** | Định nghĩa Bug Code |
| 20 | **EMR.LibraryMessage** | Định nghĩa Message |

---

## 2. Kiến trúc phân lớp

```
┌─────────────────────────────────────────────────────────────────┐
│                        CLIENT (Frontend)                        │
│         Gửi HTTP Request → Nhận ApiResult Response              │
└──────────────────────────────┬──────────────────────────────────┘
                               │
┌──────────────────────────────▼──────────────────────────────────┐
│  TẦNG 1: API LAYER  (EMR.API/Controllers/)                      │
│                                                                  │
│  EmrXxxController.cs        ← POST: Create, Update, Delete...   │
│  EmrXxxControllerGet.cs     ← GET:  Get, GetView, GetCount...   │
│                                                                  │
│  Nhiệm vụ: Parse request, gọi ManagerContainer, đóng gói kết quả│
└──────────────────────────────┬──────────────────────────────────┘
                               │ ManagerContainer
┌──────────────────────────────▼──────────────────────────────────┐
│  TẦNG 2: MANAGER LAYER                                          │
│                                                                  │
│  EMR.BusinessManager/Manager/EmrXxxManager.cs  ← Write ops      │
│  EMR.GetManager/Manager/EmrXxxGetManager.cs    ← Read ops       │
│                                                                  │
│  Nhiệm vụ: Nhận data từ Controller, chuyển cho BusinessObject   │
└──────────────────────────────┬──────────────────────────────────┘
                               │
┌──────────────────────────────▼──────────────────────────────────┐
│  TẦNG 3: BUSINESS OBJECT LAYER                                  │
│                                                                  │
│  DocumentBusinessObject / TreatmentBusinessObject                │
│  GetDocumentBusiness / GetTreatmentBusiness                      │
│                                                                  │
│  Nhiệm vụ: Dispatch đến đúng Factory theo TypeCollection        │
└──────────────────────────────┬──────────────────────────────────┘
                               │ TypeCollection lookup
┌──────────────────────────────▼──────────────────────────────────┐
│  TẦNG 4: FACTORY + BEHAVIOR LAYER                               │
│                                                                  │
│  EmrXxxCreateFactory → EmrXxxCreateBehaviorEv / SDO / ListEv    │
│  EmrXxxLockFactory   → EmrXxxLockBehaviorEv / Id                │
│  EmrXxxGetBehaviorFactory → BehaviorFilterQuery / Id / ListId   │
│                                                                  │
│  Nhiệm vụ: Factory chọn Behavior → Behavior validate + execute  │
└──────────────────────────────┬──────────────────────────────────┘
                               │
┌──────────────────────────────▼──────────────────────────────────┐
│  TẦNG 5: VALIDATION LAYER  (EMR.CheckBusiness/)                 │
│                                                                  │
│  EmrXxxCheckVerifyValidData   ← Kiểm tra field bắt buộc         │
│  EmrXxxCheckVerifyId          ← Kiểm tra tồn tại                │
│  EmrXxxCheckVerifyExistsCode  ← Kiểm tra mã trùng               │
│  EmrXxxCheckVerifyIsUnlock    ← Kiểm tra khóa/mở                │
│  EmrXxxCheckVerifyConstraint  ← Kiểm tra ràng buộc              │
│                                                                  │
│  Nhiệm vụ: Validate dữ liệu trước khi thao tác DB              │
└──────────────────────────────┬──────────────────────────────────┘
                               │
┌──────────────────────────────▼──────────────────────────────────┐
│  TẦNG 6: DATA ACCESS LAYER  (EMR.DAO/)                          │
│                                                                  │
│  EmrXxxDAO.cs     ← Coordinator, delegate cho workers            │
│  EmrXxxCreate.cs  ← Worker tạo mới                               │
│  EmrXxxUpdate.cs  ← Worker cập nhật                              │
│  EmrXxxGet.cs     ← Worker truy vấn (filter + phân trang)       │
│  EmrXxxDelete.cs  ← Worker xóa mềm                              │
│  EmrXxxTruncate.cs← Worker xóa cứng                             │
│  EmrXxxCheck.cs   ← Worker kiểm tra (IsUnLock, ExistsCode)      │
│                                                                  │
│  Nhiệm vụ: CRUD trực tiếp với Database qua Entity Framework     │
└──────────────────────────────┬──────────────────────────────────┘
                               │ Entity Framework
┌──────────────────────────────▼──────────────────────────────────┐
│  TẦNG 7: DATABASE (Oracle)                                      │
│                                                                  │
│  Tables:  EMR_DOCUMENT, EMR_ATTACHMENT, EMR_SIGN, ...            │
│  Views:   V_EMR_DOCUMENT, V_EMR_SIGN, V_EMR_FLOW, ...           │
└─────────────────────────────────────────────────────────────────┘
```

---

## 3. Sơ đồ luồng dữ liệu tổng thể

### 3.1. Luồng WRITE (Create/Update/Delete/Lock/Unlock)

```
Client
  │
  │  POST api/EmrXxx/Create
  │  Body: { "ApiData": {...}, "CommonParam": {...} }
  │
  ▼
EmrXxxController.Create(ApiParam<T> param)
  │
  │  new ManagerContainer(typeof(EmrXxxManager), "Create",
  │      new object[]{ param.CommonParam },
  │      new object[]{ param.ApiData })
  │
  ▼
EmrXxxManager.Create(object data)
  │
  │  DocumentBusinessObject bo = new DocumentBusinessObject(param);
  │  bo.Create<EMR_XXX>(data);
  │
  ▼
DocumentBusinessObject.Create<T>(object data)
  │
  │  new Create(param, data).Execute<T>()
  │  → TypeCollection kiểm tra typeof(T) thuộc nhóm nào
  │  → Gọi EmrXxxCreateFactory.MakeIExecute(param, data)
  │
  ▼
EmrXxxCreateFactory.MakeIExecute(param, data)
  │
  │  if (data.GetType() == typeof(EMR_XXX))
  │      → return new EmrXxxCreateBehaviorEv(param, data)
  │  if (data.GetType() == typeof(EmrXxxSDO))
  │      → return new EmrXxxCreateBehaviorSDO(param, data)
  │  if (data.GetType() == typeof(List<EMR_XXX>))
  │      → return new EmrXxxCreateBehaviorListEv(param, data)
  │
  ▼
EmrXxxCreateBehaviorEv.Run()
  │
  │  1. IsNotNull(entity)                           ← null check
  │  2. EmrXxxCheckVerifyValidData.Verify(...)       ← validate fields
  │  3. EmrXxxCheckVerifyExistsCode.Verify(...)      ← check code unique
  │  4. DAOWorker.EmrXxxDAO.Create(entity)           ← insert DB
  │  5. Nếu thất bại → Rollback()                   ← cleanup
  │
  ▼
EmrXxxDAO.Create(EMR_XXX data)
  │
  │  CreateWorker → BridgeDAO<EMR_XXX>.Create(data)
  │    → Apply Decorators (Creator, AppCreator, GroupCode, IsActive, IsDelete)
  │    → DbSet.Add(data) → SaveChanges()
  │
  ▼
Database: INSERT INTO EMR_XXX (...)
```

### 3.2. Luồng READ (Get/GetView)

```
Client
  │
  │  GET api/EmrXxx/Get?IS_ACTIVE=1&ORDER_FIELD=ID
  │  (Query string được encode Base64)
  │
  ▼
[ApiParamFilter] Attribute
  │
  │  Decode Base64 → JSON → ApiParam<EmrXxxFilterQuery>
  │
  ▼
EmrXxxControllerGet.Get(ApiParam<EmrXxxFilterQuery> param)
  │
  │  new ManagerContainer(typeof(EmrXxxGetManager), "Get", ...)
  │
  ▼
EmrXxxGetManager.Get(object data)
  │
  │  GetDocumentBusiness gdb = new GetDocumentBusiness(param);
  │  gdb.Get<List<EMR_XXX>>(data);
  │
  ▼
GetDocumentBusiness → Get.cs → TypeCollection
  │
  │  EmrXxxGetBehaviorFactory.MakeIGet(param, data)
  │
  ▼
EmrXxxGetBehaviorFactory
  │
  │  if (data is EmrXxxFilterQuery)
  │      → return new EmrXxxGetBehaviorFilterQuery(param, data)
  │  if (data is long)
  │      → return new EmrXxxGetBehaviorId(param, data)
  │  if (data is List<long>)
  │      → return new EmrXxxGetBehaviorListId(param, data)
  │
  ▼
EmrXxxGetBehaviorFilterQuery.Get()
  │
  │  EmrXxxSO search = filterQuery.Query()
  │    → Duyệt từng field filter (ID, IS_ACTIVE, CREATE_TIME_FROM...)
  │    → Tạo List<Expression<Func<EMR_XXX, bool>>>
  │    → Gán vào search.listEmrXxxExpression
  │
  ▼
EmrXxxDAO.Get(EmrXxxSO search, CommonParam param)
  │
  │  GetWorker:
  │    1. AppContext context = new AppContext()
  │    2. query = context.EMR_XXX.AsQueryable()
  │    3. Duyệt search.listEmrXxxExpression → query = query.Where(expr)
  │    4. param.Count = query.Count()
  │    5. query = query.OrderByProperty(search.OrderField, search.OrderDirection)
  │    6. query = query.Skip(param.Start).Take(param.Limit)
  │    7. return query.ToList()
  │
  ▼
Database: SELECT * FROM EMR_XXX WHERE ... ORDER BY ... OFFSET ... FETCH ...
```

---

## 4. Chi tiết từng tầng

### 4.1. TẦNG API (EMR.API)

**Vị trí**: `EMR.API/Controllers/`

**Quy tắc**: Mỗi entity có **2 file partial class**:

| File | Chứa gì | HTTP Method |
|------|---------|-------------|
| `EmrXxxController.cs` | Create, Update, Lock, Unlock, Delete | POST |
| `EmrXxxControllerGet.cs` | Get, GetView, GetCount, GetSdo, GetTdo | GET |

**Cấu trúc 1 action tiêu chuẩn**:

```csharp
[HttpPost]
[ActionName("Create")]
public ApiResult Create(ApiParam<EMR_XXX> param)
{
    try
    {
        ApiResultObject<EMR_XXX> result = new ApiResultObject<EMR_XXX>(null, false);
        if (param != null)
        {
            if (param.CommonParam == null) param.CommonParam = new CommonParam();
            this.commonParam = param.CommonParam;
            ManagerContainer managerContainer = new ManagerContainer(
                typeof(EmrXxxManager),        // Manager class
                "Create",                      // Method name
                new object[] { param.CommonParam },  // Constructor args
                new object[] { param.ApiData }       // Method args
            );
            EMR_XXX resultData = managerContainer.Run<EMR_XXX>();
            result = PackResult<EMR_XXX>(resultData);
        }
        return new ApiResult(result, this.ActionContext);
    }
    catch (Exception ex)
    {
        Inventec.Common.Logging.LogSystem.Error(ex);
        return null;
    }
}
```

> **Mọi action đều giống nhau** - chỉ khác `typeof(Manager)`, tên method, và kiểu dữ liệu.

**Routing**: `api/{controller}/{action}/{id}` (định nghĩa trong `WebApiConfig.cs`)

---

### 4.2. TẦNG MANAGER (EMR.BusinessManager + EMR.GetManager)

**Vị trí**: `EMR.BusinessManager/Manager/EmrXxxManager.cs`

**Quy tắc**: Mỗi entity có **2 manager**:

| File | Vai trò |
|------|---------|
| `EmrXxxManager.cs` | Write: Create, Update, Lock, Unlock, Delete |
| `EmrXxxGetManager.cs` | Read: Get, GetView, GetSdo, GetTdo |

Nếu entity có thêm nghiệp vụ đặc biệt (Approve, Reject...) → tạo thêm `EmrXxxManagerPlus.cs`

**Cấu trúc Manager tiêu chuẩn**:

```csharp
class EmrXxxManager : ManagerBase
{
    // Gọi DocumentBusinessObject cho entity thuộc "Document" family
    // Gọi TreatmentBusinessObject cho entity thuộc "Treatment" family

    public object Create(object data)
    {
        object result = null;
        DocumentBusinessObject bo = new DocumentBusinessObject(param);
        bo.Create<EMR_XXX>(data, ref result);
        return result;
    }
}
```

**Phân biệt DocumentBO vs TreatmentBO**:

| | DocumentBO | TreatmentBO |
|---|---|---|
| **Quản lý** | Entity liên quan đến tài liệu | Entity liên quan đến đợt điều trị |
| **Entity** | EMR_DOCUMENT, EMR_ATTACHMENT, EMR_SIGN, EMR_VERSION, EMR_DOCUMENT_TYPE, EMR_DOCUMENT_GROUP, EMR_MEDIA_DOC_TYPE, EMR_DOCUMENT_CONTENT, EMR_DOCUMENT_SCANED, EMR_RELATION, EMR_SIGN_ORDER, EMR_SIGN_TEMP, EMR_SIGNER, EMR_SIGNER_FLOW, EMR_SIGNER_AUTH_TOKEN, EMR_SIGN_FLOW_USER | EMR_TREATMENT, EMR_RECORD, EMR_RECORD_TYPE, EMR_RECORD_DATA, EMR_VIEWER, EMR_PATIENT_CERTIFICATE, EMR_PATIENT_SIGN_AUTH |
| **Business Object** | DocumentBusinessObject.cs | TreatmentBusinessObject.cs |
| **Get Business** | GetDocumentBusiness.cs | GetTreatmentBusiness.cs |
| **Folder** | DocumentBO/EmrXxx/ | TreatmentBO/EmrXxx/ |
| **Get Folder** | GetDocumentBO/EmrXxx/ | GetTreatmentBO/EmrXxx/ |

---

### 4.3. TẦNG FACTORY + BEHAVIOR

**Đây là tầng quan trọng nhất** - nơi logic nghiệp vụ thực sự xảy ra.

#### Factory là gì?

Factory **nhìn vào kiểu dữ liệu** đầu vào và **chọn Behavior phù hợp**:

```
data.GetType() == typeof(EMR_XXX)          → BehaviorEv       (1 entity)
data.GetType() == typeof(List<EMR_XXX>)    → BehaviorListEv   (nhiều entity)
data.GetType() == typeof(EmrXxxSDO)        → BehaviorSDO      (DTO phức tạp)
data.GetType() == typeof(long)             → BehaviorId        (1 ID)
data.GetType() == typeof(List<long>)       → BehaviorListId    (nhiều ID)
data.GetType() == typeof(EmrXxxFilterQuery)→ BehaviorFilterQuery (truy vấn)
```

#### Các loại Behavior

| Loại | Input | Khi nào dùng | Interface |
|------|-------|-------------|-----------|
| **Ev** | `EMR_XXX` | Client gửi entity đầy đủ | `IExecute` |
| **ListEv** | `List<EMR_XXX>` | Tạo/sửa batch nhiều bản ghi | `IExecute` |
| **SDO** | `EmrXxxSDO` | Logic phức tạp (upload file, cross-entity...) | `IExecute` |
| **Id** | `long` | Lock/Unlock/Truncate bằng ID | `IExecute` |
| **ListId** | `List<long>` | Truncate batch bằng danh sách ID | `IExecute` |
| **FilterQuery** | `EmrXxxFilterQuery` | Tìm kiếm với filter + phân trang | `IGet` |

#### 2 Interface core

```csharp
// Cho Write operations
public interface IExecute
{
    bool Run();                       // Chạy không trả dữ liệu
    bool Run(ref object resultData);  // Chạy và trả dữ liệu qua ref
    void Rollback();                  // Hoàn tác nếu thất bại
}

// Cho Read operations
public interface IGet
{
    object Get();                     // Trả về dữ liệu
}
```

#### Cấu trúc 1 Behavior tiêu chuẩn

```csharp
class EmrXxxCreateBehaviorEv : BusinessBase, IExecute
{
    private EMR_XXX entity;
    private List<EMR_XXX> recentCreated = new List<EMR_XXX>();

    internal EmrXxxCreateBehaviorEv(CommonParam param, EMR_XXX data) : base(param)
    {
        this.entity = data;
    }

    bool IExecute.Run(ref object resultData)
    {
        if (this.Run())
        {
            resultData = this.entity;
            return true;
        }
        return false;
    }

    private bool Run()
    {
        bool valid = true;
        // BƯỚC 1: Validate
        valid = valid && IsNotNull(this.entity);
        valid = valid && EmrXxxCheckVerifyValidData.Verify(param, this.entity);
        valid = valid && EmrXxxCheckVerifyExistsCode.Verify(param, this.entity);

        // BƯỚC 2: Execute
        if (valid)
        {
            if (!DAOWorker.EmrXxxDAO.Create(this.entity))
                throw new Exception("Tao EMR_XXX that bai");
            this.recentCreated.Add(this.entity);
        }
        return valid;
    }

    // BƯỚC 3: Rollback nếu thất bại
    void IExecute.Rollback()
    {
        if (IsNotNullOrEmpty(this.recentCreated))
            DAOWorker.EmrXxxDAO.TruncateList(this.recentCreated);
    }
}
```

---

### 4.4. TẦNG VALIDATION (EMR.CheckBusiness)

**Vị trí**: `EMR.CheckBusiness/EmrXxx/`

Mỗi entity có **nhiều class Check**, mỗi class kiểm tra **1 rule**:

| Class | Kiểm tra gì | Dùng ở đâu |
|-------|-------------|-------------|
| `EmrXxxCheckVerifyValidData` | Field bắt buộc (CODE, NAME, ID...) | Create, Update |
| `EmrXxxCheckVerifyId` | Bản ghi tồn tại trong DB | Update, Lock, Unlock, Delete |
| `EmrXxxCheckVerifyExistsCode` | Mã CODE chưa trùng | Create, Update |
| `EmrXxxCheckVerifyIsUnlock` | Bản ghi đang mở khóa (IS_ACTIVE=1) | Update, Delete |
| `EmrXxxCheckVerifyIsLock` | Bản ghi đang bị khóa (IS_ACTIVE=0) | Lock (để verify chưa khóa) |
| `EmrXxxCheckVerifyConstraint` | Không có bảng con tham chiếu | Delete/Truncate |

**Cấu trúc Check class**:

```csharp
class EmrXxxCheckVerifyValidData
{
    internal static bool Verify(CommonParam param, EMR_XXX data)
    {
        bool valid = true;

        if (string.IsNullOrWhiteSpace(data.XXX_CODE))
        {
            valid = false;
            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
        }

        return valid;
    }
}
```

> **Tất cả Check class đều là static method** - gọi `Verify()` trả về `true/false`.

---

### 4.5. TẦNG DAO (EMR.DAO)

**Vị trí**: `EMR.DAO/EmrXxx/`

Mỗi entity có **1 DAO chính + nhiều Worker**:

| File | Vai trò |
|------|---------|
| `EmrXxxDAO.cs` | **Coordinator** - delegate cho workers qua lazy properties |
| `EmrXxxCreate.cs` | Worker INSERT (Create, CreateList) |
| `EmrXxxUpdate.cs` | Worker UPDATE (Update, UpdateList) |
| `EmrXxxGet.cs` | Worker SELECT (Get với filter + phân trang) |
| `EmrXxxDelete.cs` | Worker SOFT DELETE (đánh dấu IS_DELETE=1) |
| `EmrXxxTruncate.cs` | Worker HARD DELETE (xóa khỏi DB) |
| `EmrXxxCheck.cs` | Worker CHECK (IsUnLock, ExistsCode) |
| `EmrXxxGetByCode.cs` | Worker tra cứu bằng CODE |
| `EmrXxxGetView.cs` | Worker truy vấn View (V_EMR_XXX) |

**DAO sử dụng BridgeDAO<T>**:

```
BridgeDAO<EMR_XXX> thực hiện:
  - Create  → Apply Decorators → DbSet.Add → SaveChanges
  - Update  → Mark Modified → Respect DenyUpdate → SaveChanges
  - Delete  → Set IS_DELETE=1 → SaveChanges (soft delete)
  - Truncate→ DbSet.Remove → SaveChanges (hard delete)
```

**Get Worker áp dụng filter**:

```
1. Tạo AppContext (DbContext)
2. query = context.EMR_XXX.AsQueryable()
3. Duyệt list expressions → query = query.Where(expr)
4. param.Count = query.Count()               ← tổng số bản ghi
5. query = query.OrderBy(search.OrderField)   ← sắp xếp
6. query = query.Skip(param.Start).Take(param.Limit)  ← phân trang
7. return query.ToList()
```

---

### 4.6. STAGING OBJECT & FILTER

**StagingObject (SO)** - Đối tượng trung gian mang filter expressions từ GetManager xuống DAO:

```
EmrXxxFilter (EMR.Filter)           ← Khai báo các field filter
    ↓ kế thừa
EmrXxxFilterQuery (EMR.GetManager)  ← Có method Query() build expressions
    ↓ Query() trả về
EmrXxxSO (EMR.DAO/StagingObject)    ← Mang expressions xuống DAO
    ↓ DAO sử dụng
EmrXxxGet.Get(EmrXxxSO, CommonParam) ← Áp dụng Where + Order + Pagination
```

**FilterBase** cung cấp sẵn các field filter chung:

| Field | Ý nghĩa |
|-------|---------|
| `ID` / `IDs` | Lọc theo ID |
| `IS_ACTIVE` | Lọc trạng thái khóa |
| `CREATE_TIME_FROM` / `CREATE_TIME_TO` | Khoảng thời gian tạo |
| `MODIFY_TIME_FROM` / `MODIFY_TIME_TO` | Khoảng thời gian sửa |
| `CREATOR` / `MODIFIER` | Người tạo / sửa |
| `GROUP_CODE` | Mã nhóm |
| `KEY_WORD` | Từ khóa tìm kiếm |
| `ORDER_FIELD` / `ORDER_DIRECTION` | Sắp xếp |
| `Start` / `Limit` | Phân trang |

---

## 5. Quy tắc đặt tên file & class

### 5.1. Entity & Database

| Đối tượng | Quy tắc | Ví dụ |
|-----------|---------|-------|
| Table name | `EMR_` + UPPER_SNAKE_CASE | `EMR_DOCUMENT`, `EMR_ATTACHMENT` |
| View name | `V_EMR_` + UPPER_SNAKE_CASE | `V_EMR_DOCUMENT`, `V_EMR_SIGN` |
| Entity class | Trùng tên table | `EMR_DOCUMENT.cs` |
| View class | Trùng tên view | `V_EMR_DOCUMENT.cs` |
| Column name | UPPER_SNAKE_CASE | `DOCUMENT_CODE`, `IS_ACTIVE` |

### 5.2. C# Class naming

| Đối tượng | Pattern | Ví dụ |
|-----------|---------|-------|
| Controller POST | `Emr{Entity}Controller` | `EmrDocumentController` |
| Controller GET | `Emr{Entity}ControllerGet` | `EmrDocumentControllerGet` |
| Write Manager | `Emr{Entity}Manager` | `EmrDocumentManager` |
| Read Manager | `Emr{Entity}GetManager` | `EmrDocumentGetManager` |
| Create Factory | `Emr{Entity}CreateFactory` | `EmrDocumentCreateFactory` |
| Create Behavior (entity) | `Emr{Entity}CreateBehaviorEv` | `EmrDocumentCreateBehaviorEv` |
| Create Behavior (list) | `Emr{Entity}CreateBehaviorListEv` | `EmrDocumentCreateBehaviorListEv` |
| Create Behavior (SDO) | `Emr{Entity}CreateBehaviorSDO` | `EmrAttachmentCreateBehaviorSDO` |
| Update Factory | `Emr{Entity}UpdateFactory` | `EmrDocumentUpdateFactory` |
| Update Behavior | `Emr{Entity}UpdateBehaviorEv` | `EmrDocumentUpdateBehaviorEv` |
| Lock Factory | `Emr{Entity}LockFactory` | `EmrDocumentLockFactory` |
| Lock Behavior (entity) | `Emr{Entity}LockBehaviorEv` | `EmrDocumentLockBehaviorEv` |
| Lock Behavior (ID) | `Emr{Entity}LockBehaviorId` | `EmrDocumentLockBehaviorId` |
| Unlock Factory | `Emr{Entity}UnlockFactory` | `EmrDocumentUnlockFactory` |
| Delete Factory | `Emr{Entity}DeleteFactory` | `EmrDocumentDeleteFactory` |
| Truncate Factory | `Emr{Entity}TruncateFactory` | `EmrDocumentTruncateFactory` |
| Get Behavior Factory | `Emr{Entity}GetBehaviorFactory` | `EmrDocumentGetBehaviorFactory` |
| Get by FilterQuery | `Emr{Entity}GetBehaviorFilterQuery` | `EmrDocumentGetBehaviorFilterQuery` |
| Get by ID | `Emr{Entity}GetBehaviorId` | `EmrDocumentGetBehaviorId` |
| Get by Code | `Emr{Entity}GetBehaviorCode` | `EmrDocumentGetBehaviorCode` |
| FilterQuery | `Emr{Entity}FilterQuery` | `EmrDocumentFilterQuery` |
| Filter | `Emr{Entity}Filter` | `EmrDocumentFilter` |
| View Filter | `Emr{Entity}ViewFilter` | `EmrDocumentViewFilter` |
| DAO | `Emr{Entity}DAO` | `EmrDocumentDAO` |
| Staging Object | `Emr{Entity}SO` | `EmrDocumentSO` |
| Check class | `Emr{Entity}CheckVerify{Rule}` | `EmrDocumentCheckVerifyValidData` |
| SDO | `Emr{Entity}SDO` | `EmrAttachmentSDO` |
| TDO | `{Entity}TDO` | `DocumentTDO` |
| URI | `Emr{Entity}` | `EmrDocument` (class trong EMR.URI) |
| DB Constants | `EMR_{ENTITY}` | `EMR_DOCUMENT_TYPE` (class trong IMSys.DbConfig) |

### 5.3. Folder naming

```
EMR.BusinessManager/
  DocumentBO/
    EmrXxx/                  ← Tên entity PascalCase
      Create/                ← Tên operation
        EmrXxxCreateFactory.cs
        EmrXxxCreateBehaviorEv.cs
        EmrXxxCreateBehaviorListEv.cs
        EmrXxxCreateBehaviorSDO.cs     (nếu có SDO)
      Update/
      Delete/
      Truncate/
      ChangeLock/
        Lock/
          EmrXxxLockFactory.cs
          EmrXxxLockBehaviorEv.cs
          EmrXxxLockBehaviorId.cs
        Unlock/
          EmrXxxUnlockFactory.cs
          EmrXxxUnlockBehaviorEv.cs
          EmrXxxUnlockBehaviorId.cs

EMR.GetManager/
  GetDocumentBO/
    EmrXxx/
      Ev/                    ← Entity behaviors
        EmrXxxFilterQuery.cs
        EmrXxxGetBehaviorFactory.cs
        EmrXxxGetBehaviorFilterQuery.cs
        EmrXxxGetBehaviorId.cs
        EmrXxxGetBehaviorCode.cs       (nếu tra theo code)
        EmrXxxGetBehaviorListId.cs
      V/                     ← View behaviors (nếu có V_EMR_XXX)
        EmrXxxViewFilterQuery.cs
        EmrXxxViewGetBehaviorFactory.cs
        EmrXxxViewGetBehaviorFilterQuery.cs
      Sdo/                   ← SDO behaviors (nếu có)
      Tdo/                   ← TDO behaviors (nếu có)

EMR.DAO/
  EmrXxx/
    EmrXxxDAO.cs
    EmrXxxCreate.cs
    EmrXxxUpdate.cs
    EmrXxxGet.cs
    EmrXxxGetView.cs         (nếu có View)
    EmrXxxDelete.cs
    EmrXxxTruncate.cs
    EmrXxxCheck.cs
    EmrXxxGetByCode.cs       (nếu tra theo code)
```

---

## 6. Design Patterns sử dụng

### 6.1. Factory Pattern

```
Factory nhận input → kiểm tra type → tạo Behavior phù hợp → trả IExecute/IGet

EmrXxxCreateFactory.MakeIExecute(param, data)
  │
  ├── typeof(EMR_XXX)         → new EmrXxxCreateBehaviorEv(...)
  ├── typeof(List<EMR_XXX>)   → new EmrXxxCreateBehaviorListEv(...)
  └── typeof(EmrXxxSDO)       → new EmrXxxCreateBehaviorSDO(...)
```

### 6.2. Strategy Pattern

```
Mỗi Behavior là 1 strategy cụ thể, implement cùng interface IExecute/IGet.
Factory chọn strategy nào dựa trên kiểu dữ liệu đầu vào.
```

### 6.3. Worker Pattern (DAO)

```
EmrXxxDAO (Coordinator)
  │
  ├── CreateWorker  → EmrXxxCreate
  ├── UpdateWorker  → EmrXxxUpdate
  ├── GetWorker     → EmrXxxGet
  ├── DeleteWorker  → EmrXxxDelete
  ├── TruncateWorker→ EmrXxxTruncate
  └── CheckWorker   → EmrXxxCheck
```

### 6.4. Decorator Pattern (Entity)

```
BridgeDAO.Create() áp dụng decorator khi tạo mới:
  → AppCreatorDecorator: gán APP_CREATOR từ config
  → CreatorDecorator: gán CREATOR từ token
  → GroupCodeDecorator: gán GROUP_CODE từ token
  → IsActiveDecorator: gán IS_ACTIVE = 1
  → IsDeleteDecorator: gán IS_DELETE = null

BridgeDAO.Update() áp dụng:
  → AppModifierDecorator: gán APP_MODIFIER
  → ModifierDecorator: gán MODIFIER
  → DenyUpdateDecorator: chặn sửa CREATOR, APP_CREATOR, CREATE_TIME
```

### 6.5. Partial Class Pattern (Controller)

```
EmrXxxController          ← File 1: POST methods
EmrXxxControllerGet       ← File 2: GET methods
→ Cùng 1 class, chia 2 file cho dễ quản lý
```

### 6.6. Expression Builder Pattern (Filter)

```
EmrXxxFilterQuery.Query()
  → Duyệt từng property có giá trị
  → Build LINQ Expression<Func<EMR_XXX, bool>>
  → Gom vào List<Expression>
  → Gán vào StagingObject
  → DAO áp dụng từng Expression bằng .Where()
```

---

## 7. Luồng xử lý từng loại API

### 7.1. CREATE

```
Nhận: ApiParam<EMR_XXX> hoặc ApiParam<EmrXxxSDO>
  → Manager.Create()
    → Factory chọn BehaviorEv hoặc BehaviorSDO
      → Validate: ValidData, ExistsCode (nếu có)
      → DAO.Create(entity)
      → Nếu thất bại: Rollback (Truncate bản ghi vừa tạo)
Trả: EMR_XXX (entity đã tạo với ID)
```

### 7.2. UPDATE

```
Nhận: ApiParam<EMR_XXX>
  → Manager.Update()
    → Factory chọn BehaviorEv
      → Validate: Id exists, ValidData, IsUnlock, ExistsCode (nếu đổi code)
      → Lưu before-image để rollback
      → DAO.Update(entity) (DenyUpdate: CREATOR, APP_CREATOR, CREATE_TIME)
      → Nếu thất bại: Rollback (update lại before-image)
Trả: EMR_XXX
```

### 7.3. LOCK

```
Nhận: ApiParam<EMR_XXX> (chỉ cần ID)
  → Manager.Lock()
    → Factory chọn BehaviorEv hoặc BehaviorId
      → Validate: Id exists, đang mở khóa (IS_ACTIVE=1)
      → Set IS_ACTIVE = 0
      → DAO.Update(entity)
Trả: EMR_XXX
```

### 7.4. UNLOCK

```
Nhận: ApiParam<EMR_XXX> (chỉ cần ID)
  → Manager.Unlock()
    → Factory chọn BehaviorEv hoặc BehaviorId
      → Validate: Id exists, đang bị khóa (IS_ACTIVE=0)
      → Set IS_ACTIVE = 1
      → DAO.Update(entity)
Trả: EMR_XXX
```

### 7.5. DELETE

```
Nhận: ApiParam<long> (ID)
  → Controller tạo EMR_XXX { ID = param.ApiData }
  → Manager.Delete()
    → Gọi Truncate (KHÔNG phải Delete)
    → Factory chọn BehaviorEv hoặc BehaviorId
      → Validate: Id exists, IsUnlock, Constraint (nếu có bảng con)
      → DAO.Truncate(entity) hoặc DAO.Delete(entity) tùy module
Trả: bool
```

> **Lưu ý**: Một số module Delete = Truncate (xóa cứng), một số = Delete (xóa mềm IS_DELETE=1). Kiểm tra code cụ thể.

### 7.6. GET

```
Nhận: Query string → [ApiParamFilter] decode → ApiParam<EmrXxxFilterQuery>
  → GetManager.Get()
    → GetBehaviorFactory chọn BehaviorFilterQuery
      → FilterQuery.Query() build expressions → StagingObject
      → DAO.Get(StagingObject, CommonParam)
        → Where + OrderBy + Skip/Take
Trả: List<EMR_XXX> + param.Count (tổng số)
```

### 7.7. GET VIEW (nếu có V_EMR_XXX)

```
Nhận: Query string → ApiParam<EmrXxxViewFilterQuery>
  → GetManager.GetView()
    → ViewGetBehaviorFactory chọn ViewBehaviorFilterQuery
      → ViewFilterQuery.Query() → StagingObject (có listVEmrXxxExpression)
      → DAO.GetView(StagingObject, CommonParam)
Trả: List<V_EMR_XXX>
```

---

## 8. Hướng dẫn tạo module mới (Step-by-step)

> Giả sử tạo entity mới tên **EMR_SAMPLE** với các field: ID, SAMPLE_CODE, SAMPLE_NAME, TREATMENT_ID, IS_ACTIVE, IS_DELETE, + audit fields.

### BƯỚC 1: Tạo Entity Model (EMR.EFMODEL)

**File**: `EMR.EFMODEL/DataModels/EMR_SAMPLE.cs`

```csharp
public partial class EMR_SAMPLE
{
    public long ID { get; set; }
    public Nullable<long> CREATE_TIME { get; set; }
    public Nullable<long> MODIFY_TIME { get; set; }
    public string CREATOR { get; set; }
    public string MODIFIER { get; set; }
    public string APP_CREATOR { get; set; }
    public string APP_MODIFIER { get; set; }
    public Nullable<short> IS_ACTIVE { get; set; }
    public Nullable<short> IS_DELETE { get; set; }
    public string GROUP_CODE { get; set; }
    public string SAMPLE_CODE { get; set; }
    public string SAMPLE_NAME { get; set; }
    public long TREATMENT_ID { get; set; }
}
```

Thêm DbSet vào DbContext và tạo DenyUpdateDecorator load.

### BƯỚC 2: Tạo Filter (EMR.Filter)

**File**: `EMR.Filter/EmrSampleFilter.cs`

```csharp
public class EmrSampleFilter : FilterBase
{
    public long? TREATMENT_ID { get; set; }
    public List<long> TREATMENT_IDs { get; set; }
}
```

### BƯỚC 3: Tạo URI Constants (EMR.URI)

**File**: `EMR.URI/EmrSample.cs`

```csharp
public class EmrSample
{
    public const string GET = "api/EmrSample/Get";
    public const string CREATE = "api/EmrSample/Create";
    public const string UPDATE = "api/EmrSample/Update";
    public const string LOCK = "api/EmrSample/Lock";
    public const string UNLOCK = "api/EmrSample/Unlock";
    public const string DELETE = "api/EmrSample/Delete";
}
```

### BƯỚC 4: Tạo Staging Object (EMR.DAO)

**File**: `EMR.DAO/StagingObject/EmrSampleSO.cs`

```csharp
public class EmrSampleSO : StagingObjectBase
{
    public List<Expression<Func<EMR_SAMPLE, bool>>> listEmrSampleExpression =
        new List<Expression<Func<EMR_SAMPLE, bool>>>();
}
```

### BƯỚC 5: Tạo DAO + Workers (EMR.DAO)

Tạo folder `EMR.DAO/EmrSample/`:

| File | Copy từ | Thay đổi |
|------|---------|----------|
| `EmrSampleDAO.cs` | EmrAttachmentDAO.cs | Đổi tên class + entity |
| `EmrSampleCreate.cs` | EmrAttachmentCreate.cs | Đổi type EMR_ATTACHMENT → EMR_SAMPLE |
| `EmrSampleUpdate.cs` | EmrAttachmentUpdate.cs | Tương tự |
| `EmrSampleGet.cs` | EmrAttachmentGet.cs | Đổi expression list name |
| `EmrSampleDelete.cs` | EmrAttachmentDelete.cs | Tương tự |
| `EmrSampleTruncate.cs` | EmrAttachmentTruncate.cs | Tương tự |
| `EmrSampleCheck.cs` | EmrAttachmentCheck.cs | Tương tự |

Thêm `EmrSampleDAO` vào `DAOWorker.cs`.

### BƯỚC 6: Tạo CheckBusiness (EMR.CheckBusiness)

Tạo folder `EMR.CheckBusiness/EmrSample/`:

| File | Kiểm tra gì |
|------|-------------|
| `EmrSampleCheckVerifyValidData.cs` | SAMPLE_CODE + SAMPLE_NAME not empty |
| `EmrSampleCheckVerifyId.cs` | ID tồn tại trong DB |
| `EmrSampleCheckVerifyExistsCode.cs` | SAMPLE_CODE unique (nếu cần) |
| `EmrSampleCheckVerifyIsLock.cs` | IS_ACTIVE = 0 (đã khóa) |
| `EmrSampleCheckVerifyIsUnlock.cs` | IS_ACTIVE = 1 (đang mở) |

### BƯỚC 7: Tạo Business Behaviors (EMR.BusinessManager)

Tạo folder `EMR.BusinessManager/DocumentBO/EmrSample/` (hoặc TreatmentBO nếu liên quan Treatment):

```
EmrSample/
  Create/
    EmrSampleCreateFactory.cs
    EmrSampleCreateBehaviorEv.cs
    EmrSampleCreateBehaviorListEv.cs
  Update/
    EmrSampleUpdateFactory.cs
    EmrSampleUpdateBehaviorEv.cs
  Delete/
    EmrSampleDeleteFactory.cs
    EmrSampleDeleteBehaviorEv.cs
  Truncate/
    EmrSampleTruncateFactory.cs
    EmrSampleTruncateBehaviorEv.cs
    EmrSampleTruncateBehaviorId.cs
  ChangeLock/
    Lock/
      EmrSampleLockFactory.cs
      EmrSampleLockBehaviorEv.cs
      EmrSampleLockBehaviorId.cs
    Unlock/
      EmrSampleUnlockFactory.cs
      EmrSampleUnlockBehaviorEv.cs
      EmrSampleUnlockBehaviorId.cs
```

### BƯỚC 8: Đăng ký TypeCollection

**File**: `EMR.BusinessManager/DocumentBO/TypeCollection.cs`

Thêm:
```csharp
internal static readonly List<Type> EmrSample =
    new List<Type>() { typeof(EMR_SAMPLE), typeof(List<EMR_SAMPLE>) };
```

Thêm dispatch trong `Create.cs`, `Update.cs`, `Delete.cs`, `Truncate.cs`, `Lock.cs`, `Unlock.cs`.

### BƯỚC 9: Tạo Manager (EMR.BusinessManager)

**File**: `EMR.BusinessManager/Manager/EmrSampleManager.cs`

Copy từ EmrAttachmentManager → đổi EMR_ATTACHMENT → EMR_SAMPLE.

### BƯỚC 10: Tạo Get Behaviors (EMR.GetManager)

Tạo folder `EMR.GetManager/GetDocumentBO/EmrSample/Ev/`:

| File | Vai trò |
|------|---------|
| `EmrSampleFilterQuery.cs` | Kế thừa EmrSampleFilter, có Query() method |
| `EmrSampleGetBehaviorFactory.cs` | Chọn behavior theo type |
| `EmrSampleGetBehaviorFilterQuery.cs` | Get bằng filter |
| `EmrSampleGetBehaviorId.cs` | Get bằng ID |
| `EmrSampleGetBehaviorListId.cs` | Get bằng list ID |

Đăng ký TypeCollection trong `EMR.GetManager/GetDocumentBO/TypeCollection.cs` và `Get.cs`.

### BƯỚC 11: Tạo GetManager (EMR.GetManager)

**File**: `EMR.GetManager/Manager/EmrSampleGetManager.cs`

### BƯỚC 12: Tạo Controller (EMR.API)

**File 1**: `EMR.API/Controllers/EmrSampleController.cs`
```csharp
public partial class EmrSampleController : BaseApiController
{
    // Create, Update, Lock, Unlock, Delete
}
```

**File 2**: `EMR.API/Controllers/EmrSampleControllerGet.cs`
```csharp
public partial class EmrSampleController : BaseApiController
{
    // Get (với [ApiParamFilter])
}
```

---

## 9. Audit Fields & Decorator

### 9.1. Các field audit tự động

| Field | Khi nào gán | Ai gán | Sửa được không? |
|-------|------------|--------|-----------------|
| `CREATOR` | Create | BridgeDAO (từ token) | **KHÔNG** (DenyUpdate) |
| `APP_CREATOR` | Create | BridgeDAO (từ config) | **KHÔNG** (DenyUpdate) |
| `CREATE_TIME` | Create | BridgeDAO (timestamp) | **KHÔNG** (DenyUpdate) |
| `MODIFIER` | Update | BridgeDAO (từ token) | Tự động gán mỗi lần update |
| `APP_MODIFIER` | Update | BridgeDAO (từ config) | Tự động gán |
| `MODIFY_TIME` | Update | BridgeDAO (timestamp) | Tự động gán |
| `IS_ACTIVE` | Create | BridgeDAO (mặc định 1) | Qua Lock/Unlock |
| `IS_DELETE` | Create | BridgeDAO (mặc định null) | Qua Delete |
| `GROUP_CODE` | Create | BridgeDAO (từ token) | Tùy module |

### 9.2. DenyUpdate Decorator

```
Khi Update, BridgeDAO kiểm tra DenyUpdateDecorator:
  → CREATOR, APP_CREATOR, CREATE_TIME → entry.Property(field).IsModified = false
  → Dù client gửi lên giá trị mới, DB vẫn giữ nguyên giá trị cũ
```

### 9.3. AppContext Configuration

```csharp
// Tắt tất cả EF magic để tăng performance:
ProxyCreationEnabled = false;
AutoDetectChangesEnabled = false;
ValidateOnSaveEnabled = false;
LazyLoadingEnabled = false;
```

---

## 10. Error Handling & Bug Code

### 10.1. Bug Code phổ biến

| Bug Code | Ý nghĩa | Khi nào |
|----------|---------|---------|
| `Common__ThieuThongTinBatBuoc` | Thiếu field bắt buộc | Validate required fields |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại |
| `Common__MaDaTonTaiTrenHeThong` | Mã đã trùng | CODE unique check |
| `Common__DuLieuDangBiKhoa` | Bản ghi đã khóa | Cố Update/Delete bản ghi Lock |
| `Common__DuLieuDangMoKhoa` | Bản ghi đang mở | Cố Lock bản ghi đã mở |
| `Common__NghiepVuDaDuocXuLy` | Đã xử lý rồi | Approve/Reject lần 2 |
| `EmrXxx__TonTaiDuLieu` | Có ràng buộc tham chiếu | Xóa bản ghi có bảng con |

### 10.2. Cách set Bug Code

```csharp
// Trong CheckBusiness:
BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);

// Trong Behavior nếu cần thêm message:
MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.xxx, "context");
```

### 10.3. Error Flow

```
Behavior.Run()
  → Check class trả false
  → BugUtil.SetBugCode(param, ...)
  → Behavior return false
  → Manager return null/false
  → Controller PackResult → ApiResultObject { Success=false, BugCodes=[...] }
  → Client nhận lỗi
```

---

## 11. Cấu trúc thư mục tổng thể

```
D:\svn\IMSys\BackEnd\EMR\
│
├── EMR.API/
│   ├── App_Start/
│   │   └── WebApiConfig.cs              # Route: api/{controller}/{action}/{id}
│   ├── Base/
│   │   ├── BaseApiController.cs         # [EnableCors] [LicenseFilter]
│   │   ├── ApiParam.cs                  # Generic request wrapper
│   │   ├── ApiParamFilter.cs            # Base64 → JSON decode filter
│   │   └── ApiResult.cs                 # IHttpActionResult wrapper
│   └── Controllers/
│       ├── EmrXxxController.cs          # POST (Create, Update, Lock, Unlock, Delete)
│       └── EmrXxxControllerGet.cs       # GET  (Get, GetView, GetCount, GetSdo, GetTdo)
│
├── EMR.BusinessManager/
│   ├── Manager/
│   │   ├── EmrXxxManager.cs             # Write manager: Create, Update, Lock, Unlock, Delete
│   │   └── EmrXxxManagerPlus.cs         # Extra: Approve, Reject, Cancel... (nếu có)
│   ├── DocumentBO/                      # Business Objects cho Document family
│   │   ├── DocumentBusinessObject.cs    # Core: Create<T>, Update<T>, Lock<T>...
│   │   ├── DocumentBusinessObjectPlus.cs
│   │   ├── Create.cs                    # Wrapper → TypeCollection → Factory
│   │   ├── Update.cs
│   │   ├── Delete.cs / Truncate.cs
│   │   ├── Lock.cs / Unlock.cs
│   │   ├── TypeCollection.cs            # Map typeof(T) → Entity group
│   │   └── EmrXxx/                      # Folder per entity
│   │       ├── Create/
│   │       │   ├── EmrXxxCreateFactory.cs
│   │       │   ├── EmrXxxCreateBehaviorEv.cs
│   │       │   ├── EmrXxxCreateBehaviorListEv.cs
│   │       │   └── EmrXxxCreateBehaviorSDO.cs    (optional)
│   │       ├── Update/
│   │       ├── Delete/
│   │       ├── Truncate/
│   │       └── ChangeLock/
│   │           ├── Lock/
│   │           └── Unlock/
│   └── TreatmentBO/                     # Business Objects cho Treatment family
│       ├── TreatmentBusinessObject.cs
│       └── EmrXxx/                      # Cấu trúc tương tự DocumentBO
│
├── EMR.GetManager/
│   ├── Manager/
│   │   └── EmrXxxGetManager.cs
│   ├── GetDocumentBO/
│   │   ├── GetDocumentBusiness.cs
│   │   ├── Get.cs / GetView.cs / GetSdo.cs / GetTdo.cs
│   │   ├── TypeCollection.cs
│   │   └── EmrXxx/
│   │       ├── Ev/                      # Entity behaviors
│   │       │   ├── EmrXxxFilterQuery.cs
│   │       │   ├── EmrXxxGetBehaviorFactory.cs
│   │       │   ├── EmrXxxGetBehaviorFilterQuery.cs
│   │       │   ├── EmrXxxGetBehaviorId.cs
│   │       │   └── EmrXxxGetBehaviorListId.cs
│   │       └── V/                       # View behaviors (optional)
│   │           ├── EmrXxxViewFilterQuery.cs
│   │           └── EmrXxxViewGetBehaviorFactory.cs
│   └── GetTreatmentBO/                  # Cấu trúc tương tự GetDocumentBO
│
├── EMR.DAO/
│   ├── Base/
│   │   ├── AppContext.cs                # EF DbContext (no lazy loading)
│   │   ├── BridgeDAO.cs                 # Generic CRUD + Decorators
│   │   ├── DAOWorker.cs                 # Static facade to all DAOs
│   │   ├── StagingObjectBase.cs         # Base SO: OrderField, IsIncludeDeleted
│   │   └── ReflectionQueryable.cs       # OrderByProperty extension
│   ├── StagingObject/
│   │   └── EmrXxxSO.cs                 # listEmrXxxExpression
│   └── EmrXxx/
│       ├── EmrXxxDAO.cs                 # Coordinator → workers
│       ├── EmrXxxCreate.cs              # INSERT worker
│       ├── EmrXxxUpdate.cs              # UPDATE worker
│       ├── EmrXxxGet.cs                 # SELECT worker (filter + pagination)
│       ├── EmrXxxDelete.cs              # SOFT DELETE worker
│       ├── EmrXxxTruncate.cs            # HARD DELETE worker
│       └── EmrXxxCheck.cs              # IsUnLock, ExistsCode
│
├── EMR.EFMODEL/
│   ├── DataModels/
│   │   ├── EMR_XXX.cs                   # Entity classes
│   │   ├── V_EMR_XXX.cs                 # View classes
│   │   └── DataModel.Context.cs         # DbContext auto-generated
│   └── Decorator/
│       ├── DenyUpdateDecorator.cs        # Fields that can't be updated
│       ├── DenyUpdateDecoratorLoad/      # Per-entity deny rules
│       ├── IsActiveDecorator.cs
│       ├── IsDeleteDecorator.cs
│       ├── CreatorDecorator.cs
│       └── ModifierDecorator.cs
│
├── EMR.Filter/
│   ├── FilterBase.cs                    # ID, IS_ACTIVE, CREATE_TIME, ORDER_FIELD...
│   ├── EmrXxxFilter.cs                  # Entity-specific filter fields
│   └── EmrXxxViewFilter.cs              # View-specific filter fields
│
├── EMR.CheckBusiness/
│   └── EmrXxx/
│       ├── EmrXxxCheckVerifyValidData.cs
│       ├── EmrXxxCheckVerifyId.cs
│       ├── EmrXxxCheckVerifyExistsCode.cs
│       ├── EmrXxxCheckVerifyIsLock.cs
│       ├── EmrXxxCheckVerifyIsUnlock.cs
│       └── EmrXxxCheckVerifyConstraint.cs
│
├── EMR.SDO/                             # Service Data Objects
├── EMR.TDO/                             # Transport Data Objects
├── EMR.URI/                             # API endpoint constants
├── EMR.UTILITY/                         # Constants, helpers
├── IMSys.DbConfig.EMR_RS/              # DB constants (IS_ACTIVE__TRUE=1...)
├── EMR.LibraryBug/                      # Bug code definitions
├── EMR.LibraryMessage/                  # Message definitions
└── Document/                            # Tài liệu (thư mục này)
```

---

## 12. Checklist khi tạo module mới

Khi tạo 1 entity mới **EMR_SAMPLE**, cần tạo file ở **12 project**. Dưới đây là checklist đầy đủ:

```
╔════════════════════════════════════════════════════════════════════════╗
║  CHECKLIST TẠO MODULE MỚI: EMR_SAMPLE                                ║
╠════════════════════════════════════════════════════════════════════════╣
║                                                                        ║
║  [ ] 1. EMR.EFMODEL                                                   ║
║      [ ] DataModels/EMR_SAMPLE.cs                                      ║
║      [ ] Thêm DbSet vào DataModel.Context.cs                          ║
║      [ ] Decorator/DenyUpdateDecoratorLoad/LoadEmrSample.cs            ║
║      [ ] (optional) DataModels/V_EMR_SAMPLE.cs nếu có View            ║
║                                                                        ║
║  [ ] 2. EMR.Filter                                                     ║
║      [ ] EmrSampleFilter.cs (kế thừa FilterBase)                      ║
║      [ ] (optional) EmrSampleViewFilter.cs                             ║
║                                                                        ║
║  [ ] 3. EMR.URI                                                        ║
║      [ ] EmrSample.cs (GET, CREATE, UPDATE, LOCK, UNLOCK, DELETE)      ║
║                                                                        ║
║  [ ] 4. EMR.DAO                                                        ║
║      [ ] StagingObject/EmrSampleSO.cs                                  ║
║      [ ] EmrSample/EmrSampleDAO.cs                                     ║
║      [ ] EmrSample/EmrSampleCreate.cs                                  ║
║      [ ] EmrSample/EmrSampleUpdate.cs                                  ║
║      [ ] EmrSample/EmrSampleGet.cs                                     ║
║      [ ] EmrSample/EmrSampleDelete.cs                                  ║
║      [ ] EmrSample/EmrSampleTruncate.cs                                ║
║      [ ] EmrSample/EmrSampleCheck.cs                                   ║
║      [ ] Thêm EmrSampleDAO vào DAOWorker.cs                           ║
║                                                                        ║
║  [ ] 5. EMR.CheckBusiness                                              ║
║      [ ] EmrSample/EmrSampleCheckVerifyValidData.cs                    ║
║      [ ] EmrSample/EmrSampleCheckVerifyId.cs                           ║
║      [ ] EmrSample/EmrSampleCheckVerifyIsLock.cs                       ║
║      [ ] EmrSample/EmrSampleCheckVerifyIsUnlock.cs                     ║
║      [ ] (optional) EmrSampleCheckVerifyExistsCode.cs                  ║
║      [ ] (optional) EmrSampleCheckVerifyConstraint.cs                  ║
║                                                                        ║
║  [ ] 6. EMR.BusinessManager - Behaviors                                ║
║      [ ] DocumentBO/EmrSample/Create/EmrSampleCreateFactory.cs         ║
║      [ ] DocumentBO/EmrSample/Create/EmrSampleCreateBehaviorEv.cs      ║
║      [ ] DocumentBO/EmrSample/Create/EmrSampleCreateBehaviorListEv.cs  ║
║      [ ] DocumentBO/EmrSample/Update/EmrSampleUpdateFactory.cs         ║
║      [ ] DocumentBO/EmrSample/Update/EmrSampleUpdateBehaviorEv.cs      ║
║      [ ] DocumentBO/EmrSample/Delete/EmrSampleDeleteFactory.cs         ║
║      [ ] DocumentBO/EmrSample/Delete/EmrSampleDeleteBehaviorEv.cs      ║
║      [ ] DocumentBO/EmrSample/Truncate/EmrSampleTruncateFactory.cs     ║
║      [ ] DocumentBO/EmrSample/Truncate/EmrSampleTruncateBehaviorEv.cs  ║
║      [ ] DocumentBO/EmrSample/Truncate/EmrSampleTruncateBehaviorId.cs  ║
║      [ ] DocumentBO/EmrSample/ChangeLock/Lock/EmrSampleLockFactory.cs  ║
║      [ ] DocumentBO/EmrSample/ChangeLock/Lock/EmrSampleLockBehaviorEv.cs║
║      [ ] DocumentBO/EmrSample/ChangeLock/Lock/EmrSampleLockBehaviorId.cs║
║      [ ] DocumentBO/EmrSample/ChangeLock/Unlock/EmrSampleUnlockFactory.cs║
║      [ ] DocumentBO/EmrSample/ChangeLock/Unlock/EmrSampleUnlockBehaviorEv.cs║
║      [ ] DocumentBO/EmrSample/ChangeLock/Unlock/EmrSampleUnlockBehaviorId.cs║
║                                                                        ║
║  [ ] 7. EMR.BusinessManager - TypeCollection + Wrapper                 ║
║      [ ] Thêm EmrSample vào DocumentBO/TypeCollection.cs               ║
║      [ ] Thêm dispatch trong Create.cs                                 ║
║      [ ] Thêm dispatch trong Update.cs                                 ║
║      [ ] Thêm dispatch trong Delete.cs                                 ║
║      [ ] Thêm dispatch trong Truncate.cs                               ║
║      [ ] Thêm dispatch trong Lock.cs                                   ║
║      [ ] Thêm dispatch trong Unlock.cs                                 ║
║                                                                        ║
║  [ ] 8. EMR.BusinessManager - Manager                                  ║
║      [ ] Manager/EmrSampleManager.cs                                   ║
║                                                                        ║
║  [ ] 9. EMR.GetManager - Behaviors                                     ║
║      [ ] GetDocumentBO/EmrSample/Ev/EmrSampleFilterQuery.cs            ║
║      [ ] GetDocumentBO/EmrSample/Ev/EmrSampleGetBehaviorFactory.cs     ║
║      [ ] GetDocumentBO/EmrSample/Ev/EmrSampleGetBehaviorFilterQuery.cs ║
║      [ ] GetDocumentBO/EmrSample/Ev/EmrSampleGetBehaviorId.cs          ║
║      [ ] GetDocumentBO/EmrSample/Ev/EmrSampleGetBehaviorListId.cs      ║
║                                                                        ║
║  [ ] 10. EMR.GetManager - TypeCollection + Wrapper                     ║
║      [ ] Thêm EmrSample vào GetDocumentBO/TypeCollection.cs            ║
║      [ ] Thêm dispatch trong Get.cs                                    ║
║                                                                        ║
║  [ ] 11. EMR.GetManager - Manager                                      ║
║      [ ] Manager/EmrSampleGetManager.cs                                ║
║                                                                        ║
║  [ ] 12. EMR.API - Controllers                                         ║
║      [ ] Controllers/EmrSampleController.cs (POST: Create, Update...)  ║
║      [ ] Controllers/EmrSampleControllerGet.cs (GET: Get)              ║
║                                                                        ║
║  TỔNG: ~35-40 file mới + ~8 file cần sửa (TypeCollection, DAOWorker)  ║
╚════════════════════════════════════════════════════════════════════════╝
```

> **Mẹo**: Copy từ module đơn giản nhất (**EmrMediaDocType**) rồi find-replace tên. EmrMediaDocType chỉ có CODE + NAME, không có logic phức tạp, rất phù hợp làm template.

---

## Tóm tắt 1 câu

> **Mỗi API request đi qua 7 tầng: Controller → Manager → BusinessObject → Factory → Behavior (validate + execute) → DAO (Worker) → Database. Tạo module mới cần ~35-40 file mới ở 12 project, copy từ EmrMediaDocType rồi find-replace tên là nhanh nhất.**
