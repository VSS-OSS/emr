# Tài Liệu Nghiệp Vụ - EmrDocumentContentController

## Quản lý nội dung trang tài liệu (Document Content) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_DOCUMENT_CONTENT** lưu trữ **nội dung từng trang** của 1 tài liệu bệnh án. Khi 1 file PDF được upload, hệ thống **tách thành từng trang** (split pages), mỗi trang trở thành 1 bản ghi EMR_DOCUMENT_CONTENT chứa ảnh (JPG) của trang đó.

> **Ví dụ dễ hiểu**: 1 tài liệu PDF 5 trang → tạo 5 bản ghi EMR_DOCUMENT_CONTENT, mỗi bản ghi chứa ảnh 1 trang (trang 1, trang 2...). Ảnh được lưu trên FSS hoặc MongoDB, bản ghi chỉ lưu URL trỏ đến ảnh.

### Controller này có bao nhiêu API?

Tổng cộng **6 API**:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách content (các trang) của tài liệu |
| **Tạo mới** | Create | Tạo 1 trang nội dung mới |
| **Cập nhật** | Update | Sửa thông tin trang (kích thước, thứ tự, URL...) |
| **Khóa/Mở** | Lock | Khóa nội dung → không ai sửa/xóa được |
| | Unlock | Mở khóa nội dung → cho phép sửa/xóa |
| **Xóa** | Delete | Xóa mềm 1 trang nội dung |

### Điểm đặc biệt so với các module khác

1. **Lock/Unlock nhận EMR_DOCUMENT_GROUP**: Đây là điểm bất thường - API Lock/Unlock nhận input là `EMR_DOCUMENT_GROUP` (không phải `EMR_DOCUMENT_CONTENT`). Xem giải thích chi tiết ở mục 5.4.
2. **Lưu trữ kép**: Hỗ trợ cả **FSS** (File Storage Service) và **MongoDB** để lưu ảnh trang
3. **PDF split**: Tài liệu PDF được tách thành nhiều trang, mỗi trang là 1 bản ghi
4. **Delete vs Truncate**: Delete = xóa mềm (giữ file), Truncate = xóa cứng (xóa cả file trên storage)
5. **Quan hệ với EMR_DOCUMENT**: Mỗi content phải thuộc về 1 tài liệu (FK: DOCUMENT_ID)

---

## 2. Sơ đồ Entity Relationship

Mỗi **đợt điều trị** có nhiều **tài liệu**, mỗi tài liệu thuộc 1 **nhóm tài liệu**, và mỗi tài liệu có nhiều **trang nội dung**:

```
┌──────────────────┐       ┌───────────────────┐       ┌──────────────────────┐
│ EMR_DOCUMENT_    │       │   EMR_DOCUMENT    │       │ EMR_DOCUMENT_CONTENT │
│ GROUP            │       │   (Tài liệu BA)   │       │ (Trang nội dung)     │
│ (Nhóm tài liệu) │       │                   │       │                      │
├──────────────────┤       ├───────────────────┤       ├──────────────────────┤
│ PK  ID           │──┐    │ PK  ID            │──┐    │ PK  ID               │
│ DOCUMENT_GROUP_  │  │    │ FK  DOCUMENT_     │  │    │ FK  DOCUMENT_ID      │
│   CODE           │  │    │     GROUP_ID      │  │    │     URL              │
│ DOCUMENT_GROUP_  │  │    │     DOCUMENT_NAME │  │    │     IMAGE_CONTENT    │
│   NAME           │  │    │     IS_ACTIVE     │  │    │     WIDTH / HEIGHT   │
│ NUM_ORDER        │  │    │     IS_DELETE     │  │    │     IMAGE_WIDTH /    │
│ PARENT_ID        │  └──>│                   │  └──>│       IMAGE_HEIGHT   │
│ PARENT_PATH      │ 1   N│                   │ 1   N│     NUM_ORDER        │
│ IS_LEAF          │       │                   │       │     IS_ACTIVE        │
│ IS_ACTIVE        │       │                   │       │     IS_DELETE        │
└──────────────────┘       └───────────────────┘       └──────────────────────┘

    1 Nhóm TL ──(có nhiều)──> Tài liệu ──(có nhiều)──> Trang nội dung
                                                             │
                                                             ├── URL → file ảnh trên FSS
                                                             └── IMAGE_CONTENT → binary trên MongoDB
```

---

## 3. Sơ đồ kiến trúc tổng quan

```
┌──────────────────────────────────────────────────────────────────────┐
│                          API LAYER                                    │
│                                                                       │
│  ┌──────────────────────────────────┐  ┌──────────────────────────┐  │
│  │ EmrDocumentContentController     │  │ ...ControllerGet         │  │
│  │ Create, Update, Delete           │  │ Get                      │  │
│  │ Lock(EMR_DOCUMENT_GROUP!)        │  │                          │  │
│  │ Unlock(EMR_DOCUMENT_GROUP!)      │  │                          │  │
│  └──────────────┬───────────────────┘  └──────────┬───────────────┘  │
└─────────────────┼──────────────────────────────────┼─────────────────┘
                  │                                  │
                  ▼                                  ▼
┌──────────────────────────────────────────────────────────────────────┐
│  MANAGER LAYER                                                        │
│  ┌──────────────────────────────┐  ┌──────────────────────────────┐  │
│  │ EmrDocumentContentManager    │  │ EmrDocumentContentGetManager │  │
│  │ Create/Update/Delete/        │  │ Get                          │  │
│  │ Lock/Unlock                  │  │                              │  │
│  └──────────────┬───────────────┘  └──────────────┬───────────────┘  │
└─────────────────┼──────────────────────────────────┼─────────────────┘
                  ▼                                  ▼
┌──────────────────────────────────────────────────────────────────────┐
│  BUSINESS + FACTORY + BEHAVIOR LAYER                                  │
│                                                                       │
│  DocumentBusinessObject → Factory → Behavior                          │
│                                                                       │
│  ┌────────────┐┌────────────┐┌────────────┐┌────────┐┌───────────┐  │
│  │CreateBhvr  ││UpdateBhvr  ││DeleteBhvr  ││Lock/   ││GetBhvr    │  │
│  │ Ev /       ││ Ev /       ││ Ev /       ││Unlock  ││FilterQuery│  │
│  │ ListEv     ││ ListEv     ││ ListEv     ││Bhvr    ││ / Id /    │  │
│  │            ││            ││            ││Ev / Id ││ ListId    │  │
│  └──────┬─────┘└──────┬─────┘└──────┬─────┘└───┬────┘└─────┬─────┘  │
└─────────┼─────────────┼─────────────┼──────────┼───────────┼────────┘
          ▼             ▼             ▼          ▼           │
┌────────────────────────────────────────────────────┐      │
│  VALIDATION LAYER                                   │      │
│  ┌──────────────┐ ┌───────────────────────────┐    │      │
│  │VerifyValid   │ │ VerifyId                  │    │      │
│  │Data (not null│ │                           │    │      │
│  ├──────────────┤ ├───────────────────────────┤    │      │
│  │VerifyIsLock  │ │ VerifyIsUnlock            │    │      │
│  ├──────────────┤ ├───────────────────────────┤    │      │
│  │VerifyConstr. │ │ (Truncate only, hiện TODO)│    │      │
│  └──────────────┘ └───────────────────────────┘    │      │
└────────────────────────┬───────────────────────────┘      │
                         ▼                                   ▼
┌──────────────────────────────────────────────────────────────────────┐
│  DAO LAYER                                                            │
│  EmrDocumentContentDAO → Workers (Create/Update/Get/Delete/Truncate)  │
└──────────────────────────┬───────────────────────────────────────────┘
                           ▼
┌──────────────────────────────────────────────────────────────────────┐
│  HỆ THỐNG LƯU TRỮ                                                    │
│  ┌──────────────────┐  ┌────────────────────┐  ┌─────────────────┐  │
│  │  Oracle Database  │  │  FSS (File Storage) │  │    MongoDB      │  │
│  │  metadata +       │  │  Lưu ảnh JPG       │  │  Lưu binary     │  │
│  │  URL reference    │  │  từng trang        │  │  ảnh (tùy chọn) │  │
│  └──────────────────┘  └────────────────────┘  └─────────────────┘  │
│                                                                       │
│  Cấu hình: WebConfig.STORAGE_OPTION quyết định dùng FSS hay MongoDB  │
└──────────────────────────────────────────────────────────────────────┘
```

---

## 4. Data Model

### 4.1. EMR_DOCUMENT_CONTENT - Bảng nội dung trang

Mỗi bản ghi đại diện cho **1 trang** (page) của tài liệu. Ảnh trang được lưu trên FSS/MongoDB.

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng | Tự động |
| `DOCUMENT_ID` | `long` | FK → EMR_DOCUMENT (tài liệu cha) | **Có** |
| `URL` | `string` | Đường dẫn ảnh trang trên FSS | Có (nếu dùng FSS) |
| `IMAGE_CONTENT` | `byte[]` | Nội dung ảnh binary (dùng cho MongoDB) | Có (nếu dùng MongoDB) |
| `NUM_ORDER` | `long?` | Thứ tự trang (1, 2, 3...) | Không |
| `WIDTH` | `decimal?` | Chiều rộng trang tài liệu | Không |
| `HEIGHT` | `decimal?` | Chiều cao trang tài liệu | Không |
| `IMAGE_WIDTH` | `decimal?` | Chiều rộng ảnh | Không |
| `IMAGE_HEIGHT` | `decimal?` | Chiều cao ảnh | Không |
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = đã khóa | Mặc định 1 |
| `IS_DELETE` | `short?` | `1` = đã xóa mềm | Mặc định null |
| `GROUP_CODE` | `string` | Mã nhóm | Không |
| `CREATE_TIME` | `long?` | Thời gian tạo | Hệ thống tự gán |
| `MODIFY_TIME` | `long?` | Thời gian sửa cuối | Hệ thống tự gán |
| `CREATOR` | `string` | Người tạo | Hệ thống tự gán |
| `MODIFIER` | `string` | Người sửa cuối | Hệ thống tự gán |
| `APP_CREATOR` | `string` | Ứng dụng tạo | Hệ thống tự gán |
| `APP_MODIFIER` | `string` | Ứng dụng sửa cuối | Hệ thống tự gán |

> **Về lưu trữ ảnh**: Hệ thống hỗ trợ 2 chế độ qua `WebConfig.STORAGE_OPTION`:
> - **FSS**: Ảnh upload lên FSS, lưu URL vào field `URL`. Đường dẫn: `{TREATMENT_CODE}/MergeDocument/{PAGE_NUMBER}.jpg`
> - **MongoDB**: Ảnh lưu binary vào MongoDB, field `IMAGE_CONTENT` chứa byte[]

### 4.2. EmrDocumentContentFilter - Filter dùng cho Get

| Field | Type | Mô tả |
|---|---|---|
| `DOCUMENT_ID` | `long?` | Lọc theo 1 tài liệu (lấy tất cả trang của 1 tài liệu) |
| `DOCUMENT_IDs` | `List<long>` | Lọc theo nhiều tài liệu |

Kế thừa thêm từ FilterBase: ID, IDs, IS_ACTIVE, CREATE_TIME range, MODIFY_TIME range, ORDER_FIELD, ORDER_DIRECTION, Start, Limit...

---

## 5. Luồng xử lý chi tiết từng API

### 5.1. GET - Lấy danh sách trang nội dung

**Mục đích**: Lấy tất cả các trang (content) của 1 hoặc nhiều tài liệu. Thường dùng khi hiển thị nội dung tài liệu trên giao diện.

**Cách gọi**: `GET api/EmrDocumentContent/Get?DOCUMENT_ID=100&ORDER_FIELD=NUM_ORDER&ORDER_DIRECTION=ASC`

**Tham số filter**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `DOCUMENT_ID` | Lấy tất cả trang của 1 tài liệu | `?DOCUMENT_ID=100` |
| `DOCUMENT_IDs` | Lấy trang của nhiều tài liệu | `?DOCUMENT_IDs=100,200` |
| `ID` | Lấy 1 trang theo ID | `?ID=5` |
| `IS_ACTIVE` | Lọc trạng thái | `?IS_ACTIVE=1` |
| `ORDER_FIELD` | Sắp xếp (thường theo NUM_ORDER) | `?ORDER_FIELD=NUM_ORDER` |
| `ORDER_DIRECTION` | Chiều sắp xếp | `?ORDER_DIRECTION=ASC` |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=50` |

```
Client               Controller          ManagerCtn        GetManager       GetDocBiz         GetBhvrFactory    GetBhvrFQ         DAO               Database
  │                       │                   │                 │                │                 │                 │                 │                 │
  │ GET /Get?             │                   │                 │                │                 │                 │                 │                 │
  │ DOCUMENT_ID=100       │                   │                 │                │                 │                 │                 │                 │
  │──────────────────────>│                   │                 │                │                 │                 │                 │                 │
  │                       │ Parse → FilterQuery│                │                │                 │                 │                 │                 │
  │                       │──────────────────>│────────────────>│───────────────>│────────────────>│                 │                 │                 │
  │                       │                   │                 │                │  GetBhvrFQ      │                 │                 │                 │
  │                       │                   │                 │                │<────────────────│                 │                 │                 │
  │                       │                   │                 │                │ Get()            │                 │                 │                 │
  │                       │                   │                 │                │────────────────────────────────>│                 │                 │
  │                       │                   │                 │                │                 │                 │ Query()→ SO     │                 │
  │                       │                   │                 │                │                 │                 │ Get(SO, param)  │                 │
  │                       │                   │                 │                │                 │                 │────────────────>│                 │
  │                       │                   │                 │                │                 │                 │                 │ SELECT WHERE   │
  │                       │                   │                 │                │                 │                 │                 │ DOCUMENT_ID=100│
  │                       │                   │                 │                │                 │                 │                 │ ORDER BY       │
  │                       │                   │                 │                │                 │                 │                 │ NUM_ORDER ASC  │
  │                       │                   │                 │                │                 │                 │                 │───────────────>│
  │                       │                   │                 │                │                 │                 │  List<Content>  │                 │
  │                       │                   │                 │                │                 │                 │<────────────────│                 │
  │  ApiResult            │                   │                 │                │                 │                 │                 │                 │
  │  {Data: [trang1,      │                   │                 │                │                 │                 │                 │                 │
  │   trang2, trang3...], │                   │                 │                │                 │                 │                 │                 │
  │   Count: N}           │                   │                 │                │                 │                 │                 │                 │
  │<──────────────────────│                   │                 │                │                 │                 │                 │                 │
```

---

### 5.2. CREATE - Tạo trang nội dung mới

**Mục đích**: Thêm 1 trang mới vào tài liệu.

**Cách gọi**: `POST api/EmrDocumentContent/Create` với body JSON chứa `EMR_DOCUMENT_CONTENT`

> **Lưu ý**: Trong thực tế, việc tạo content thường được gọi **nội bộ** bởi `EmrDocumentContentUtil.ProcessContentCreate()` khi upload PDF - hệ thống tự split PDF thành các trang và tạo hàng loạt content. Tuy nhiên API Create vẫn có thể gọi trực tiếp để tạo từng trang.

```
Client          Controller       ManagerCtn    Manager       DocBizObj     CreateFactory   BehaviorEv       Validation       DAO            FSS/MongoDB    Database
  │                 │                │             │              │              │              │                │              │              │              │
  │ POST /Create    │                │             │              │              │              │                │              │              │              │
  │ {Content entity}│                │             │              │              │              │                │              │              │              │
  │────────────────>│───────────────>│────────────>│─────────────>│─────────────>│              │                │              │              │              │
  │                 │                │             │              │  BehaviorEv  │              │                │              │              │              │
  │                 │                │             │              │<─────────────│              │                │              │              │              │
  │                 │                │             │              │──────────────────────────>│                │              │              │              │
  │                 │                │             │              │              │              │                │              │              │              │
  │                 │                │             │              │              │              │ VALIDATE:      │              │              │              │
  │                 │                │             │              │              │              │───────────────>│              │              │              │
  │                 │                │             │              │              │              │  ✓ Data not null              │              │              │
  │                 │                │             │              │              │              │                │              │              │              │
  │                 │                │             │              │              │              │ CREATE IN DB    │              │              │              │
  │                 │                │             │              │              │              │────────────────────────────>│              │              │
  │                 │                │             │              │              │              │                │              │ INSERT INTO  │              │
  │                 │                │             │              │              │              │                │              │─────────────────────────>│
  │                 │                │             │              │              │              │                │              │  success     │              │
  │                 │                │             │              │              │              │                │              │<─────────────────────────│
  │                 │                │             │              │              │              │                │              │              │              │
  │                 │                │             │              │              │              │  Nếu thất bại → ROLLBACK:    │              │              │
  │                 │                │             │              │              │              │  - Xóa file trên FSS/MongoDB │              │              │
  │                 │                │             │              │              │              │  - Truncate bản ghi DB       │              │              │
  │                 │                │             │              │              │              │                │              │              │              │
  │  ApiResult      │                │             │              │              │              │                │              │              │              │
  │  {Content}      │                │             │              │              │              │                │              │              │              │
  │<────────────────│                │             │              │              │              │                │              │              │              │
```

---

### 5.3. UPDATE - Cập nhật thông tin trang

**Mục đích**: Sửa metadata của trang (kích thước, thứ tự, URL...). Không upload lại file.

**Điều kiện**: Bản ghi phải đang **mở khóa** (IS_ACTIVE = 1).

```
Client          Controller       ManagerCtn    Manager       DocBizObj     Validation        DAO            Database
  │                 │                │             │              │              │              │                │
  │ POST /Update    │                │             │              │              │              │                │
  │ {Content entity}│                │             │              │              │              │                │
  │────────────────>│───────────────>│────────────>│─────────────>│              │              │                │
  │                 │                │             │              │              │              │                │
  │                 │                │             │              │ VALIDATE:    │              │                │
  │                 │                │             │              │───────────>│              │                │
  │                 │                │             │              │  ✓ Bản ghi tồn tại (ID)   │                │
  │                 │                │             │              │  ✓ Data not null           │                │
  │                 │                │             │              │  ✓ IS_ACTIVE == 1 (mở khóa)│                │
  │                 │                │             │              │              │              │                │
  │                 │                │             │              │ Update(entity)              │                │
  │                 │                │             │              │────────────────────────────>│                │
  │                 │                │             │              │              │              │ UPDATE SET...  │
  │                 │                │             │              │              │              │───────────────>│
  │                 │                │             │              │              │              │  success/fail  │
  │                 │                │             │              │              │              │<───────────────│
  │                 │                │             │              │              │              │                │
  │                 │                │             │              │  Nếu thất bại → khôi phục giá trị cũ        │
  │                 │                │             │              │              │              │                │
  │  ApiResult      │                │             │              │              │              │                │
  │<────────────────│                │             │              │              │              │                │
```

---

### 5.4. LOCK / UNLOCK - Khóa / Mở khóa (CÓ ĐIỂM BẤT THƯỜNG)

**Điểm bất thường quan trọng**: API Lock và Unlock nhận input là `EMR_DOCUMENT_GROUP` (không phải `EMR_DOCUMENT_CONTENT`).

```csharp
// Controller code - chú ý input type!
public ApiResult Lock(ApiParam<EMR_DOCUMENT_GROUP> param)    // ← EMR_DOCUMENT_GROUP
{
    ManagerContainer managerContainer = new ManagerContainer(
        typeof(EmrDocumentContentManager),  // ← nhưng Manager là EmrDocumentContent
        "Lock", ...
    );
    EMR_DOCUMENT_GROUP resultData = ...;    // ← trả về EMR_DOCUMENT_GROUP
}
```

**Phân tích**: Đây có thể là thiết kế có chủ đích (khóa theo nhóm tài liệu) hoặc do copy code từ EmrDocumentGroupController mà quên đổi type. **Behavior Lock/Unlock bên trong vẫn xử lý `EMR_DOCUMENT_CONTENT`** (kiểm tra IS_ACTIVE, set IS_ACTIVE).

**Luồng xử lý Lock bình thường** (khi Factory match đúng type):

```
  LOCK:
    1. Kiểm tra bản ghi tồn tại (CheckVerifyId)
    2. Kiểm tra đang mở khóa (IS_ACTIVE == 1)
    3. Set IS_ACTIVE = 0 (khóa)
    4. Update database

  UNLOCK:
    1. Kiểm tra bản ghi tồn tại
    2. Kiểm tra đang khóa (IS_ACTIVE == 0)
    3. Set IS_ACTIVE = 1 (mở khóa)
    4. Update database
```

---

### 5.5. DELETE - Xóa mềm trang nội dung

**Cách gọi**: `POST api/EmrDocumentContent/Delete` với body `{ "ApiData": 123 }`

**Lưu ý**: Controller tạo entity wrapper `new EMR_DOCUMENT_CONTENT { ID = param.ApiData }` rồi gọi Manager.

**Điều kiện**: Bản ghi phải đang **mở khóa**.

**Delete vs Truncate**:

| | Delete (API) | Truncate (nội bộ) |
|---|---|---|
| **Kiểu xóa** | Xóa mềm (IS_DELETE = 1) | Xóa cứng (xóa khỏi DB) |
| **File trên storage** | **Giữ nguyên** | **Xóa luôn** file trên FSS/MongoDB |
| **Rollback** | Khôi phục IS_DELETE | Không rollback |
| **Dùng khi** | Xóa tạm, có thể khôi phục | Xóa vĩnh viễn |

```
Client          Controller                ManagerCtn    Manager       DocBizObj     Validation        DAO            Database
  │                 │                          │             │              │              │              │                │
  │ POST /Delete    │                          │             │              │              │              │                │
  │ {ApiData: 123}  │                          │             │              │              │              │                │
  │────────────────>│                          │             │              │              │              │                │
  │                 │ Tạo entity wrapper:       │             │              │              │              │                │
  │                 │ { ID = 123 }             │             │              │              │              │                │
  │                 │─────────────────────────>│────────────>│─────────────>│              │              │                │
  │                 │                          │             │              │              │              │                │
  │                 │                          │             │              │ VALIDATE:    │              │                │
  │                 │                          │             │              │───────────>│              │                │
  │                 │                          │             │              │  ✓ Bản ghi tồn tại        │                │
  │                 │                          │             │              │  ✓ IS_ACTIVE == 1 (mở khóa)│                │
  │                 │                          │             │              │              │              │                │
  │                 │                          │             │              │  Delete(entity)             │                │
  │                 │                          │             │              │  XÓA MỀM (IS_DELETE = 1)   │                │
  │                 │                          │             │              │  File trên FSS KHÔNG bị xóa│                │
  │                 │                          │             │              │────────────────────────────>│                │
  │                 │                          │             │              │              │              │───────────────>│
  │                 │                          │             │              │              │              │<───────────────│
  │  ApiResult      │                          │             │              │              │              │                │
  │  {Data: true}   │                          │             │              │              │              │                │
  │<────────────────│                          │             │              │              │              │                │
```

---

## 6. PDF Split - Cách tài liệu PDF được tách thành các trang

Đây là luồng xử lý **nội bộ** (không gọi trực tiếp từ API EmrDocumentContent), nhưng quan trọng để hiểu dữ liệu trong bảng:

```
  Upload PDF (5 trang)
       │
       ▼
  EmrDocumentContentUtil.ProcessContentCreate()
       │
       │  1. Nhận: EMR_TREATMENT, EMR_DOCUMENT, MemoryStream (PDF)
       │
       │  2. ProcessFile.SplitPdfFileWithKey()
       │     → Tách PDF thành List<ImageOfPageADO>
       │     → Mỗi ImageOfPageADO = 1 trang (ảnh JPG + metadata)
       │
       │  3. Tùy STORAGE_OPTION:
       │     ├── FSS: Upload từng ảnh → lấy URL
       │     │        Path: {TREATMENT_CODE}/MergeDocument/{PAGE}.jpg
       │     └── MongoDB: Lưu binary vào MongoDB
       │
       │  4. Tạo List<EMR_DOCUMENT_CONTENT>
       │     Mỗi item:
       │       - DOCUMENT_ID = ID tài liệu
       │       - NUM_ORDER = số thứ tự trang
       │       - WIDTH, HEIGHT = kích thước trang
       │       - IMAGE_WIDTH, IMAGE_HEIGHT = kích thước ảnh
       │       - URL = đường dẫn trên FSS (hoặc null nếu MongoDB)
       │
       ▼
  Kết quả: 5 bản ghi EMR_DOCUMENT_CONTENT
  (1 PDF → 5 trang → 5 records)
```

---

## 7. Sơ đồ State Machine

```
                         ┌──────────────────┐
                         │   TẠO MỚI        │
                         │   (Create / PDF   │
                         │    Split)         │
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
              │           │          │(Soft)          │
              │           ▼          ▼                │
              │  ┌──────────────┐  ┌────────────────┐ │
              │  │  ĐÃ KHÓA    │  │  ĐÃ XÓA MỀM   │ │
              │  │ (IS_ACTIVE=0)│  │ (IS_DELETE=1)  │ │
              │  │              │  │                │ │
              │  │ ✗ Ko Update  │  │ File trên FSS  │ │
              │  │ ✗ Ko Delete  │  │ vẫn còn        │ │
              │  │ Phải Unlock  │  │                │ │
              │  │ trước        │  │                │ │
              └──┤              │  └────────────────┘ │
                 └──────┬───────┘                     │
                        └─────────────────────────────┘
```

---

## 8. Sơ đồ Validation

```
╔══════════════════════════════════════════════════════════════════════╗
║  CREATE                                                              ║
║    ✓ Data not null           (CheckVerifyValidData)                  ║
║        ▼                                                             ║
║    ✅ OK → INSERT + Upload file (nếu có)                              ║
╠══════════════════════════════════════════════════════════════════════╣
║  UPDATE                                                              ║
║    ✓ Bản ghi tồn tại (ID)   (CheckVerifyId)                         ║
║    ✓ Data not null           (CheckVerifyValidData)                  ║
║    ✓ IS_ACTIVE == 1          (CheckVerifyIsUnlock)                   ║
║        ▼                                                             ║
║    ✅ OK → UPDATE                                                     ║
╠══════════════════════════════════════════════════════════════════════╣
║  DELETE (Soft)                                                       ║
║    ✓ Bản ghi tồn tại (ID)                                           ║
║    ✓ IS_ACTIVE == 1                                                  ║
║        ▼                                                             ║
║    ✅ OK → SET IS_DELETE = 1 (file giữ nguyên)                        ║
╠══════════════════════════════════════════════════════════════════════╣
║  TRUNCATE (Hard - nội bộ)                                            ║
║    ✓ Bản ghi tồn tại                                                ║
║    ✓ IS_ACTIVE == 1                                                  ║
║    ✓ Constraint check (hiện TODO)                                    ║
║        ▼                                                             ║
║    ✅ OK → XÓA file trên storage + XÓA bản ghi DB                    ║
╠══════════════════════════════════════════════════════════════════════╣
║  LOCK                                                                ║
║    ✓ Bản ghi tồn tại                                                ║
║    ✓ IS_ACTIVE == 1 (đang mở)                                       ║
║        ▼                                                             ║
║    ✅ OK → IS_ACTIVE = 0                                              ║
╠══════════════════════════════════════════════════════════════════════╣
║  UNLOCK                                                              ║
║    ✓ Bản ghi tồn tại                                                ║
║    ✓ IS_ACTIVE == 0 (đang khóa)                                     ║
║        ▼                                                             ║
║    ✅ OK → IS_ACTIVE = 1                                              ║
╚══════════════════════════════════════════════════════════════════════╝
```

---

## 9. Bảng tổng hợp API

| # | API | HTTP Method | URI | Gửi lên (Input) | Nhận về (Output) |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrDocumentContent/Get` | Query string (filter) | `List<EMR_DOCUMENT_CONTENT>` |
| 2 | Create | **POST** | `api/EmrDocumentContent/Create` | JSON: `EMR_DOCUMENT_CONTENT` | `EMR_DOCUMENT_CONTENT` |
| 3 | Update | **POST** | `api/EmrDocumentContent/Update` | JSON: `EMR_DOCUMENT_CONTENT` | `EMR_DOCUMENT_CONTENT` |
| 4 | Lock | **POST** | `api/EmrDocumentContent/Lock` | JSON: `EMR_DOCUMENT_GROUP` (!) | `EMR_DOCUMENT_GROUP` (!) |
| 5 | Unlock | **POST** | `api/EmrDocumentContent/Unlock` | JSON: `EMR_DOCUMENT_GROUP` (!) | `EMR_DOCUMENT_GROUP` (!) |
| 6 | Delete | **POST** | `api/EmrDocumentContent/Delete` | JSON: `long` (ID) | `true` / `false` |

> **(!)** Lock/Unlock nhận `EMR_DOCUMENT_GROUP` thay vì `EMR_DOCUMENT_CONTENT` - xem giải thích ở mục 5.4.

---

## 10. Ví dụ Request / Response

### 10.1. GET - Lấy tất cả trang của 1 tài liệu

```
GET api/EmrDocumentContent/Get?DOCUMENT_ID=100&ORDER_FIELD=NUM_ORDER&ORDER_DIRECTION=ASC
```

Response:
```json
{
  "Success": true,
  "Count": 3,
  "Data": [
    {
      "ID": 501,
      "DOCUMENT_ID": 100,
      "NUM_ORDER": 1,
      "URL": "/fss/TRT001/MergeDocument/1.jpg",
      "WIDTH": 595.0,
      "HEIGHT": 842.0,
      "IMAGE_WIDTH": 1190,
      "IMAGE_HEIGHT": 1684,
      "IS_ACTIVE": 1
    },
    {
      "ID": 502,
      "DOCUMENT_ID": 100,
      "NUM_ORDER": 2,
      "URL": "/fss/TRT001/MergeDocument/2.jpg",
      "WIDTH": 595.0,
      "HEIGHT": 842.0,
      "IMAGE_WIDTH": 1190,
      "IMAGE_HEIGHT": 1684,
      "IS_ACTIVE": 1
    },
    {
      "ID": 503,
      "DOCUMENT_ID": 100,
      "NUM_ORDER": 3,
      "URL": "/fss/TRT001/MergeDocument/3.jpg",
      "WIDTH": 595.0,
      "HEIGHT": 842.0,
      "IMAGE_WIDTH": 1190,
      "IMAGE_HEIGHT": 1684,
      "IS_ACTIVE": 1
    }
  ]
}
```

### 10.2. CREATE

```
POST api/EmrDocumentContent/Create
Content-Type: application/json
```
```json
{
  "ApiData": {
    "DOCUMENT_ID": 100,
    "NUM_ORDER": 4,
    "URL": "/fss/TRT001/MergeDocument/4.jpg",
    "WIDTH": 595.0,
    "HEIGHT": 842.0,
    "IMAGE_WIDTH": 1190,
    "IMAGE_HEIGHT": 1684
  }
}
```

### 10.3. UPDATE

```json
{
  "ApiData": {
    "ID": 501,
    "DOCUMENT_ID": 100,
    "NUM_ORDER": 1,
    "URL": "/fss/TRT001/MergeDocument/1_edited.jpg",
    "WIDTH": 595.0,
    "HEIGHT": 842.0,
    "IS_ACTIVE": 1
  }
}
```

### 10.4. LOCK (nhận EMR_DOCUMENT_GROUP)

```json
{
  "ApiData": {
    "ID": 10
  }
}
```

### 10.5. DELETE

```json
{
  "ApiData": 501
}
```

---

## 11. Error Codes

| Bug Code | Ý nghĩa | Khi nào xảy ra? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | Data null |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Update/Delete bản ghi đã Lock |
| `Common__DuLieuDangMoKhoa` | Dữ liệu đang mở khóa | Cố Unlock bản ghi đã mở |

---

## 12. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: 1 tài liệu PDF = nhiều bản ghi content
Khi upload PDF, hệ thống tách thành từng trang. 1 PDF 10 trang → 10 bản ghi EMR_DOCUMENT_CONTENT.

### Quy tắc 2: Delete giữ file, Truncate xóa file
- API **Delete** = xóa mềm (IS_DELETE=1), **file ảnh trên FSS/MongoDB vẫn còn**
- **Truncate** (nội bộ) = xóa cứng khỏi DB + **xóa cả file trên storage**

### Quy tắc 3: Phải mở khóa mới sửa/xóa được
Bản ghi đã khóa (IS_ACTIVE=0) không thể Update hoặc Delete.

### Quy tắc 4: Lock/Unlock dùng sai input type
API Lock/Unlock nhận `EMR_DOCUMENT_GROUP` thay vì `EMR_DOCUMENT_CONTENT`. Khi gọi API này, cần lưu ý truyền đúng format.

### Quy tắc 5: Lưu trữ kép (FSS hoặc MongoDB)
Tùy `WebConfig.STORAGE_OPTION`:
- **FSS**: Ảnh upload lên File Storage, URL lưu vào field `URL`
- **MongoDB**: Ảnh lưu binary, field `IMAGE_CONTENT` chứa byte[]

### Quy tắc 6: Rollback khi Create thất bại
Nếu tạo bản ghi thành công nhưng bước sau thất bại → xóa file trên storage + truncate bản ghi DB.

---

## 13. So sánh với các module khác

| Tiêu chí | EmrAttachment | EmrDocumentContent |
|-----------|---------------|--------------------|
| **Lưu gì** | File đính kèm (PDF, JPG...) | Ảnh từng **trang** của tài liệu |
| **Quan hệ** | N:1 với EMR_DOCUMENT | N:1 với EMR_DOCUMENT |
| **Upload** | Client upload trực tiếp | Hệ thống tự split PDF |
| **Storage** | FSS only | **FSS hoặc MongoDB** |
| **Delete** | Xóa mềm (giữ file) | Xóa mềm (giữ file) |
| **Truncate** | Không xóa file | **Xóa cả file** |
| **Lock/Unlock input** | EMR_ATTACHMENT | **EMR_DOCUMENT_GROUP** (!) |
| **Trang/Thứ tự** | Không | NUM_ORDER, WIDTH, HEIGHT |

---

## 14. Lỗi thường gặp (FAQ)

### Lỗi 1: Get trả về rỗng dù tài liệu có data
**Nguyên nhân**: Có thể content đã bị xóa mềm (IS_DELETE=1) hoặc DOCUMENT_ID sai.
**Cách sửa**: Kiểm tra DOCUMENT_ID đúng chưa, thử bỏ filter IS_ACTIVE.

### Lỗi 2: Lock/Unlock trả về EMR_DOCUMENT_GROUP thay vì Content
**Nguyên nhân**: Đây là **by design** (hoặc lỗi copy code) - API Lock/Unlock nhận và trả EMR_DOCUMENT_GROUP.
**Cách sửa**: Client cần xử lý response type là EMR_DOCUMENT_GROUP.

### Lỗi 3: Xóa content nhưng ảnh vẫn còn trên FSS
**Nguyên nhân**: API Delete chỉ xóa mềm, **không xóa file**. Chỉ Truncate mới xóa file.
**Cách sửa**: Nếu muốn xóa hoàn toàn (cả file), cần gọi Truncate (nội bộ, không có API public).

### Lỗi 4: Tạo content thiếu URL
**Nguyên nhân**: Khi dùng FSS, upload thất bại hoặc chưa upload.
**Cách sửa**: Đảm bảo upload file lên FSS trước, lấy URL rồi mới gọi Create.

---

## 15. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrDocumentContentController.cs           # Create, Update, Lock, Unlock, Delete
  └── EmrDocumentContentControllerGet.cs        # Get

EMR.BusinessManager/
  ├── Manager/EmrDocumentContentManager.cs
  └── DocumentBO/EmrDocumentContent/
      ├── EmrDocumentContentUtil.cs             # PDF split + upload (ProcessContentCreate/Edit)
      ├── Create/
      │   ├── EmrDocumentContentCreateFactory.cs
      │   ├── EmrDocumentContentCreateBehaviorEv.cs      # Tạo 1 trang
      │   └── EmrDocumentContentCreateBehaviorListEv.cs  # Tạo nhiều trang (PDF split)
      ├── Update/
      │   ├── EmrDocumentContentUpdateFactory.cs
      │   ├── EmrDocumentContentUpdateBehaviorEv.cs
      │   └── EmrDocumentContentUpdateBehaviorListEv.cs
      ├── Delete/
      │   ├── EmrDocumentContentDeleteFactory.cs
      │   ├── EmrDocumentContentDeleteBehaviorEv.cs      # Xóa mềm (giữ file)
      │   └── EmrDocumentContentDeleteBehaviorListEv.cs
      ├── Truncate/
      │   ├── EmrDocumentContentTruncateFactory.cs
      │   ├── EmrDocumentContentTruncateBehaviorEv.cs    # Xóa cứng + xóa file
      │   ├── EmrDocumentContentTruncateBehaviorId.cs
      │   ├── EmrDocumentContentTruncateBehaviorListEv.cs
      │   └── EmrDocumentContentTruncateBehaviorListId.cs
      └── ChangeLock/
          ├── Lock/    # LockFactory, LockBehaviorEv, LockBehaviorId
          └── Unlock/  # UnlockFactory, UnlockBehaviorEv, UnlockBehaviorId

EMR.GetManager/
  ├── Manager/EmrDocumentContentGetManager.cs
  └── GetDocumentBO/EmrDocumentContent/Ev/
      ├── EmrDocumentContentFilterQuery.cs
      ├── EmrDocumentContentGetBehaviorFactory.cs
      ├── EmrDocumentContentGetBehaviorFilterQuery.cs
      ├── EmrDocumentContentGetBehaviorId.cs
      └── EmrDocumentContentGetBehaviorListId.cs

EMR.CheckBusiness/EmrDocumentContent/
  ├── EmrDocumentContentCheckVerifyValidData.cs     # Kiểm tra not null
  ├── EmrDocumentContentCheckVerifyId.cs            # Kiểm tra tồn tại
  ├── EmrDocumentContentCheckVerifyIsLock.cs        # Kiểm tra đang khóa
  ├── EmrDocumentContentCheckVerifyIsUnlock.cs      # Kiểm tra đang mở khóa
  └── EmrDocumentContentCheckVerifyConstraint.cs    # Constraint (TODO)

EMR.DAO/EmrDocumentContent/
  ├── EmrDocumentContentDAO.cs
  ├── EmrDocumentContentCreate.cs
  ├── EmrDocumentContentUpdate.cs
  ├── EmrDocumentContentGet.cs
  ├── EmrDocumentContentDelete.cs       # Soft delete
  ├── EmrDocumentContentTruncate.cs     # Hard delete
  └── EmrDocumentContentCheck.cs

EMR.DAO/StagingObject/
  ├── EmrDocumentContentSO.cs
  └── EmrDocumentContentSO_Full.cs      # Bao gồm cả V_EMR_DOCUMENT_CONTENT

EMR.EFMODEL/DataModels/
  ├── EMR_DOCUMENT_CONTENT.cs
  ├── EMR_DOCUMENT.cs
  └── EMR_DOCUMENT_GROUP.cs

EMR.Filter/EmrDocumentContentFilter.cs
EMR.URI/EmrDocument.cs                  # URI constants (chung cho Document module)
```
