# Tài Liệu Nghiệp Vụ - EmrRecordController

## Quản lý hồ sơ bệnh án (Record) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_RECORD** là bảng lưu **hồ sơ bệnh án** - đại diện cho một "bệnh án" cụ thể của bệnh nhân trong một đợt điều trị. Mỗi record thuộc về một **loại bệnh án** (EMR_RECORD_TYPE) và chứa nhiều **dữ liệu chi tiết** (EMR_RECORD_DATA) dạng key-value.

> **Ví dụ dễ hiểu**: Giống như khi bạn đi khám bệnh, bác sĩ mở một "hồ sơ bệnh án" cho bạn. Hồ sơ này thuộc loại gì (nội khoa, ngoại khoa, sản khoa...), và bên trong có nhiều mục thông tin (triệu chứng, chẩn đoán, thuốc, xét nghiệm...). Module **EmrRecord** quản lý "hồ sơ bệnh án" đó, còn **EmrRecordData** quản lý "các mục thông tin bên trong".

### Controller này có bao nhiêu API?

Tổng cộng **6 API**, cấu trúc CRUD chuẩn:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách hồ sơ (filter, phân trang, tìm kiếm keyword) |
| **Tạo mới** | Create | Tạo hồ sơ bệnh án mới |
| **Cập nhật** | Update | Sửa thông tin hồ sơ |
| **Khóa/Mở** | Lock | Khóa hồ sơ → không ai sửa/xóa được |
| | Unlock | Mở khóa hồ sơ → cho phép sửa/xóa |
| **Xóa** | Delete | Xóa hồ sơ (Truncate - xóa cứng) |

### Điểm đặc biệt

1. **Thuộc RecordBO**: Không nằm trong DocumentBO hay PatientBO - có **Business Object riêng** (`RecordBO`)
2. **RECORD_CODE là UNIQUE KEY**: Mỗi hồ sơ có mã duy nhất
3. **Cấu trúc 3 tầng**: EMR_RECORD_TYPE → EMR_RECORD → EMR_RECORD_DATA
4. **Hỗ trợ tìm kiếm keyword**: API Get có thể tìm theo keyword trên nhiều field
5. **Hỗ trợ View**: DAO có method `GetView` để lấy dữ liệu từ database view (V_EMR_RECORD)
6. **Delete = Truncate**: API Delete thực hiện **xóa cứng** (khác với nhiều module khác dùng xóa mềm)

---

## 2. Sơ đồ kiến trúc tổng quan (Layer Architecture)

```
┌─────────────────────────────────────────────────────────────────────┐
│                          API LAYER                                  │
│  Nhiệm vụ: Nhận HTTP request, parse dữ liệu, trả HTTP response    │
│                                                                     │
│  ┌─────────────────────────────┐  ┌──────────────────────────────┐  │
│  │  EmrRecordController        │  │  EmrRecordControllerGet      │  │
│  │  Create, Update, Lock,      │  │  Get                         │  │
│  │  Unlock, Delete             │  │                              │  │
│  └──────────────┬──────────────┘  └──────────────┬───────────────┘  │
└─────────────────┼────────────────────────────────┼──────────────────┘
                  │ ManagerContainer               │ ManagerContainer
                  ▼                                ▼
┌─────────────────────────────────────────────────────────────────────┐
│                        MANAGER LAYER                                │
│                                                                     │
│  ┌─────────────────────────────┐  ┌──────────────────────────────┐  │
│  │  EmrRecordManager           │  │  EmrRecordGetManager         │  │
│  │  Create, Update, Lock,      │  │  Get                         │  │
│  │  Unlock, Delete             │  │                              │  │
│  └──────────────┬──────────────┘  └──────────────┬───────────────┘  │
└─────────────────┼────────────────────────────────┼──────────────────┘
                  ▼                                ▼
┌─────────────────────────────────────────────────────────────────────┐
│                    BUSINESS LOGIC LAYER                              │
│                                                                     │
│  ┌─────────────────────────────┐  ┌──────────────────────────────┐  │
│  │  RecordBusinessObject       │  │  GetRecordBusiness           │  │
│  │  (Tạo/Sửa/Xóa/Khóa)       │  │  (Chỉ đọc dữ liệu)          │  │
│  │  ← RecordBO riêng biệt     │  │  ← GetRecordBO riêng biệt   │  │
│  └──────────────┬──────────────┘  └──────────────┬───────────────┘  │
└─────────────────┼────────────────────────────────┼──────────────────┘
                  ▼                                ▼
┌─────────────────────────────────────────────────────────────────────┐
│                    FACTORY + BEHAVIOR LAYER                          │
│                                                                     │
│  ┌───────────┐ ┌───────────┐ ┌──────────────┐ ┌──────────────────┐ │
│  │CreateFctry│ │TruncateFct│ │Lock/Unlock F │ │GetBhvrFactory    │ │
│  └─────┬─────┘ └─────┬─────┘ └──────┬───────┘ └────────┬─────────┘ │
│        ▼              ▼              ▼                  ▼           │
│  ┌───────────┐ ┌───────────┐ ┌──────────────┐ ┌──────────────────┐ │
│  │CreateBhvr │ │TruncBhvr  │ │Lock/Unlock   │ │GetBhvr: FQ, Id, │ │
│  │Ev, ListEv │ │Ev,Id,List │ │BhvrEv, Id    │ │ListId, Code      │ │
│  └─────┬─────┘ └─────┬─────┘ └──────┬───────┘ └────────┬─────────┘ │
└────────┼──────────────┼──────────────┼──────────────────┼───────────┘
         ▼              ▼              ▼                  │
┌──────────────────────────────────────────────┐          │
│             VALIDATION LAYER                  │          │
│  ┌──────────────────┐ ┌───────────────────┐  │          │
│  │CheckVerifyValid  │ │ CheckVerifyId     │  │          │
│  │Data              │ │                   │  │          │
│  ├──────────────────┤ ├───────────────────┤  │          │
│  │CheckVerifyExists │ │CheckVerifyIs      │  │          │
│  │Code              │ │Creator            │  │          │
│  ├──────────────────┤ ├───────────────────┤  │          │
│  │CheckVerifyIsLock │ │CheckVerifyIsUnlock│  │          │
│  ├──────────────────┤ ├───────────────────┤  │          │
│  │CheckVerify       │ │                   │  │          │
│  │Constraint (TODO) │ │                   │  │          │
│  └──────────────────┘ └───────────────────┘  │          │
└──────────────────────┬───────────────────────┘          │
                       ▼                                  ▼
┌─────────────────────────────────────────────────────────────────────┐
│                         DAO LAYER                                    │
│  ┌─────────────────────────────────────────────────────────────┐    │
│  │                       EmrRecordDAO                            │    │
│  └─────┬──────────┬──────────┬───────────┬───────────┬─────────┘    │
│        ▼          ▼          ▼           ▼           ▼              │
│  ┌─────────┐┌──────────┐┌─────────┐┌──────────┐┌──────────┐        │
│  │ Create  ││ Update   ││Get/View ││ Truncate ││  Check   │        │
│  │ Worker  ││ Worker   ││ Worker  ││(Xóa cứng)││ Worker   │        │
│  └─────────┘└──────────┘└─────────┘└──────────┘└──────────┘        │
└─────────────────────────┬───────────────────────────────────────────┘
                          ▼
                ┌──────────────┐
                │   Database   │
                │   (Oracle)   │
                └──────────────┘
```

---

## 3. Sơ đồ Entity Relationship (Quan hệ giữa các bảng)

EMR_RECORD là **bảng trung tâm** trong cấu trúc 3 tầng:

```
┌──────────────────────┐       ┌──────────────────────────┐       ┌──────────────────────┐
│  EMR_RECORD_TYPE     │       │  EMR_RECORD              │       │  EMR_RECORD_DATA     │
│  (Loại bệnh án)      │       │  (Hồ sơ bệnh án)        │       │  (Dữ liệu chi tiết)  │
├──────────────────────┤       ├──────────────────────────┤       ├──────────────────────┤
│ PK  ID               │──┐    │ PK  ID                   │──┐    │ PK  ID               │
│     RECORD_TYPE_CODE │  │    │ FK  RECORD_TYPE_ID       │  │    │ FK  RECORD_ID        │
│     RECORD_TYPE_NAME │  │    │ UQ  RECORD_CODE          │  │    │     KEY              │
│     IS_ACTIVE        │  │    │     TREATMENT_CODE       │  │    │     VALUE            │
│     IS_DELETE        │  └──>│     IS_ACTIVE            │  └──>│     VIR_UNIQUE       │
│                      │ 1   N│     IS_DELETE            │ 1   N│     IS_ACTIVE        │
│                      │       │     GROUP_CODE           │       │     IS_DELETE        │
│                      │       │     ...audit fields      │       │     ...audit fields  │
└──────────────────────┘       └──────────────────────────┘       └──────────────────────┘

Cấu trúc 3 tầng:
  Loại bệnh án ──(có nhiều)──> Hồ sơ bệnh án ──(có nhiều)──> Dữ liệu chi tiết

Ví dụ:
  "Nội khoa" (Type)
    └── Hồ sơ "BA-NKH-001" (Record)
          ├── KEY="trieu_chung"   VALUE="Sốt cao, đau đầu"
          ├── KEY="chan_doan"     VALUE="Viêm phổi"
          ├── KEY="thuoc"        VALUE="Amoxicillin 500mg"
          └── KEY="ghi_chu"     VALUE="Tái khám sau 7 ngày"
```

> **EMR_RECORD_DATA dùng cấu trúc KEY-VALUE**: Thay vì có hàng chục cột cố định, mỗi thông tin được lưu thành 1 dòng (KEY=tên, VALUE=giá trị). Điều này cho phép **linh hoạt** - mỗi loại bệnh án có thể có các field khác nhau mà không cần sửa cấu trúc bảng.

---

## 4. Data Model (Mô hình dữ liệu)

### 4.1. EMR_RECORD - Bảng hồ sơ bệnh án

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng (Primary Key) | Tự động |
| `RECORD_CODE` | `string` | **Mã hồ sơ** (UNIQUE KEY) | **Có** |
| `TREATMENT_CODE` | `string` | Mã đợt điều trị | **Có** |
| `RECORD_TYPE_ID` | `long` | FK → EMR_RECORD_TYPE (loại bệnh án) | **Có** (> 0) |
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = khóa | Mặc định 1 |
| `IS_DELETE` | `short?` | `1` = đã xóa | Mặc định null |
| `GROUP_CODE` | `string` | Mã nhóm tổ chức | Không |
| `CREATE_TIME` | `long?` | Thời gian tạo | Hệ thống |
| `MODIFY_TIME` | `long?` | Thời gian sửa cuối | Hệ thống |
| `CREATOR` | `string` | Người tạo | Hệ thống |
| `MODIFIER` | `string` | Người sửa cuối | Hệ thống |
| `APP_CREATOR` | `string` | Ứng dụng tạo | Hệ thống |
| `APP_MODIFIER` | `string` | Ứng dụng sửa cuối | Hệ thống |

### 4.2. EMR_RECORD_DATA - Dữ liệu chi tiết (KEY-VALUE)

| Field | Type | Mô tả |
|---|---|---|
| `ID` | `long` | Mã tự tăng |
| `RECORD_ID` | `long` | FK → EMR_RECORD (thuộc hồ sơ nào) |
| `KEY` | `string` | Tên trường (ví dụ: "trieu_chung", "chan_doan") |
| `VALUE` | `string` | Giá trị (ví dụ: "Sốt cao", "Viêm phổi") |
| `VIR_UNIQUE` | `string` | Mã unique ảo (phân biệt dòng dữ liệu) |
| `IS_ACTIVE` | `short?` | Trạng thái |
| `IS_DELETE` | `short?` | Đánh dấu xóa |

### 4.3. EmrRecordFilter - Tham số filter cho API Get

Kế thừa từ `FilterBase`, **không có field riêng** nhưng FilterQuery hỗ trợ **tìm kiếm keyword**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `ID` / `IDs` | Lọc theo ID | `?ID=5` |
| `IS_ACTIVE` | Lọc trạng thái | `?IS_ACTIVE=1` |
| `CREATOR` / `MODIFIER` | Lọc theo người tạo/sửa | `?CREATOR=bsNguyen` |
| `GROUP_CODE` | Lọc theo nhóm | `?GROUP_CODE=EMR` |
| `CREATE_TIME_FROM` / `CREATE_TIME_TO` | Khoảng thời gian | `?CREATE_TIME_FROM=1700000000` |
| `KEY_WORD` | **Tìm kiếm keyword** trên nhiều field | `?KEY_WORD=BA-NKH` |
| `ORDER_FIELD` / `ORDER_DIRECTION` | Sắp xếp | `?ORDER_FIELD=CREATE_TIME` |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=20` |

> **KEY_WORD** tìm kiếm trên các field: `APP_CREATOR`, `APP_MODIFIER`, `CREATOR`, `MODIFIER`, `RECORD_CODE`, `TREATMENT_CODE`, `GROUP_CODE`. Đây là tính năng **search tổng hợp** hiếm module nào có.

---

## 5. Sơ đồ State Machine (Vòng đời trạng thái)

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
              │           │          │(Xóa cứng!)     │
              │           ▼          ▼                │
              │  ┌──────────────┐  ┌────────────────┐ │
              │  │  ĐÃ KHÓA    │  │  ĐÃ XÓA       │ │
              │  │ (IS_ACTIVE=0)│  │  (xóa cứng    │ │
              │  │              │  │   khỏi DB)     │ │
              │  │ ✗ Ko Update  │  │                │ │
              │  │ ✗ Ko Delete  │  │  KHÔNG THỂ     │ │
              │  │              │  │  KHÔI PHỤC!    │ │
              │  │ Phải Unlock  │  │                │ │
              │  │ trước        │  └────────────────┘ │
              └──┤              │                     │
                 └──────┬───────┘                     │
                        │ API Unlock                  │
                        └─────────────────────────────┘

  ╔═══════════════════════════════════════════════════════════╗
  ║  CẢNH BÁO: Delete = Truncate = XÓA CỨNG                 ║
  ║  Khác với module Attachment (xóa mềm), module này       ║
  ║  XÓA VĨNH VIỄN khỏi database. Cần cẩn thận!            ║
  ╚═══════════════════════════════════════════════════════════╝
```

---

## 6. Luồng xử lý chi tiết từng API

### 6.1. GET - Lấy danh sách hồ sơ

**Mục đích**: Lấy danh sách hồ sơ bệnh án, hỗ trợ lọc theo nhiều tiêu chí và **tìm kiếm keyword**.

**Cách gọi**: `GET api/EmrRecord/Get?KEY_WORD=BA-NKH&IS_ACTIVE=1&Start=0&Limit=20`

```
Client          Controller          ManagerCtn         GetManager        GetRecordBiz       GetBhvrFactory     GetBhvrFQ          FilterQuery        DAO                Database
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
  │                 │                   │                  │                  │                  │                  │ Query()           │                  │                  │
  │                 │                   │                  │                  │                  │                  │─────────────────>│                  │                  │
  │                 │                   │                  │                  │                  │                  │                  │ Build LINQ       │                  │
  │                 │                   │                  │                  │                  │                  │                  │ + KEY_WORD       │                  │
  │                 │                   │                  │                  │                  │                  │                  │   search         │                  │
  │                 │                   │                  │                  │                  │                  │  SO              │                  │                  │
  │                 │                   │                  │                  │                  │                  │<─────────────────│                  │                  │
  │                 │                   │                  │                  │                  │                  │ Get(SO, param)    │                  │                  │
  │                 │                   │                  │                  │                  │                  │─────────────────────────────────────>│                  │
  │                 │                   │                  │                  │                  │                  │                  │                  │  SELECT ...       │
  │                 │                   │                  │                  │                  │                  │                  │                  │─────────────────>│
  │                 │                   │                  │                  │                  │                  │                  │                  │  List<Entity>     │
  │                 │                   │                  │                  │                  │                  │                  │                  │<─────────────────│
  │  ApiResult {Data, Success, Count}   │                  │                  │                  │                  │                  │                  │                  │
  │<────────────────│                   │                  │                  │                  │                  │                  │                  │                  │
```

**KEY_WORD search**: Khi truyền `KEY_WORD`, hệ thống tìm kiếm trên **nhiều field cùng lúc**:
- `RECORD_CODE` chứa keyword?
- `TREATMENT_CODE` chứa keyword?
- `CREATOR` chứa keyword?
- `MODIFIER` chứa keyword?
- `APP_CREATOR` chứa keyword?
- `APP_MODIFIER` chứa keyword?
- `GROUP_CODE` chứa keyword?

Nếu **bất kỳ field nào** chứa keyword → bản ghi được trả về.

---

### 6.2. CREATE - Tạo hồ sơ bệnh án mới

**Cách gọi**: `POST api/EmrRecord/Create` với body entity `EMR_RECORD`

```
Client          Controller       ManagerCtn    Manager       RecordBizObj  CreateFactory   BehaviorEv       Validation        DAO            Database
  │                 │                │             │              │              │              │                │              │                │
  │ POST /Create    │                │             │              │              │              │                │              │                │
  │ {EMR_RECORD}    │                │             │              │              │              │                │              │                │
  │────────────────>│───────────────>│────────────>│─────────────>│─────────────>│              │                │              │                │
  │                 │                │             │              │  BehaviorEv  │              │                │              │                │
  │                 │                │             │              │<─────────────│              │                │              │                │
  │                 │                │             │              │──────────────────────────>│                │              │                │
  │                 │                │             │              │              │              │ VALIDATE:      │              │                │
  │                 │                │             │              │              │              │───────────────>│              │                │
  │                 │                │             │              │              │              │  ✓ Entity != null              │                │
  │                 │                │             │              │              │              │  ✓ RECORD_CODE not empty       │                │
  │                 │                │             │              │              │              │  ✓ TREATMENT_CODE not empty    │                │
  │                 │                │             │              │              │              │  ✓ RECORD_TYPE_ID > 0          │                │
  │                 │                │             │              │              │              │  ✓ RECORD_CODE chưa tồn tại    │                │
  │                 │                │             │              │              │              │    (ExistsCode)                │                │
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │ INSERT:        │              │                │
  │                 │                │             │              │              │              │────────────────────────────>│                │
  │                 │                │             │              │              │              │                │              │ INSERT INTO... │
  │                 │                │             │              │              │              │                │              │───────────────>│
  │                 │                │             │              │              │              │                │              │  success       │
  │                 │                │             │              │              │              │                │              │<───────────────│
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │  Nếu thất bại → Delete (rollback)              │
  │                 │                │             │              │              │              │                │              │                │
  │  ApiResult {Data: EMR_RECORD}   │             │              │              │              │                │              │                │
  │<────────────────│                │             │              │              │              │                │              │                │
```

---

### 6.3. UPDATE - Cập nhật hồ sơ

**Cách gọi**: `POST api/EmrRecord/Update` với body entity `EMR_RECORD` đầy đủ

```
  VALIDATE:
    ✓ Entity != null, ID > 0
    ✓ Bản ghi tồn tại (CheckVerifyId)
    ✓ RECORD_CODE, TREATMENT_CODE not empty
    ✓ RECORD_TYPE_ID > 0
    ✓ IS_ACTIVE == 1 (CheckVerifyIsUnlock)
    ✓ RECORD_CODE unique nếu đổi (ExistsCode, trừ ID hiện tại)
       ▼
    ✅ UPDATE → Nếu thất bại → rollback giá trị cũ
```

---

### 6.4. LOCK / UNLOCK

- **Lock**: IS_ACTIVE == 1 → IS_ACTIVE = 0 (bản ghi phải tồn tại + đang mở)
- **Unlock**: IS_ACTIVE == 0 → IS_ACTIVE = 1 (bản ghi phải tồn tại + đang khóa)

---

### 6.5. DELETE - Xóa cứng (Truncate)

**Cách gọi**: `POST api/EmrRecord/Delete` với body `{ "ApiData": 123 }`

> **QUAN TRỌNG**: Khác với nhiều module khác (xóa mềm), API Delete của EmrRecord gọi **Truncate** = **xóa cứng khỏi database**. Dữ liệu sẽ **KHÔNG THỂ KHÔI PHỤC**.

```
Client          Controller                ManagerCtn    Manager       RecordBizObj  Validation        DAO            Database
  │                 │                          │             │              │              │              │                │
  │ POST /Delete    │                          │             │              │              │              │                │
  │ {ApiData: 123}  │                          │             │              │              │              │                │
  │────────────────>│                          │             │              │              │              │                │
  │                 │  param.ApiData (long)     │             │              │              │              │                │
  │                 │  → KHÔNG tạo wrapper      │             │              │              │              │                │
  │                 │  → Truyền thẳng ID xuống │             │              │              │              │                │
  │                 │─────────────────────────>│             │              │              │              │                │
  │                 │                          │────────────>│              │              │              │                │
  │                 │                          │             │ Delete()     │              │              │                │
  │                 │                          │             │─────────────>│              │              │                │
  │                 │                          │             │              │              │              │                │
  │                 │                          │             │              │ VALIDATE:    │              │                │
  │                 │                          │             │              │───────────>│              │                │
  │                 │                          │             │              │  ✓ Bản ghi tồn tại         │                │
  │                 │                          │             │              │  ✓ IS_ACTIVE == 1 (mở khóa) │               │
  │                 │                          │             │              │  ✓ Constraint check (TODO)  │               │
  │                 │                          │             │              │              │              │                │
  │                 │                          │             │              │  Truncate(entity)           │                │
  │                 │                          │             │              │  XÓA CỨNG KHỎI DB          │                │
  │                 │                          │             │              │────────────────────────────>│  DELETE FROM   │
  │                 │                          │             │              │              │              │───────────────>│
  │                 │                          │             │              │              │              │  success       │
  │                 │                          │             │              │              │              │<───────────────│
  │                 │                          │             │              │  true/false   │              │                │
  │  ApiResult {Data: true}                   │             │              │              │              │                │
  │<────────────────│                          │             │              │              │              │                │
```

**Lưu ý quan trọng về Delete**: Controller **truyền thẳng `param.ApiData` (long)** xuống Manager, **không tạo entity wrapper** như các module khác. Manager nhận long ID và xử lý.

---

## 7. Sơ đồ Validation - Mỗi API kiểm tra gì?

```
╔══════════════════════════════════════════════════════════════════════════╗
║  CREATE (Tạo mới)                                                        ║
║    ✓ Entity != null                   (không được null)                   ║
║    ✓ RECORD_CODE not empty            (CheckVerifyValidData)              ║
║    ✓ TREATMENT_CODE not empty         (CheckVerifyValidData)              ║
║    ✓ RECORD_TYPE_ID > 0              (CheckVerifyValidData)              ║
║    ✓ RECORD_CODE chưa tồn tại        (CheckVerifyExistsCode)             ║
║        ▼                                                                 ║
║    ✅ OK → INSERT                                                         ║
║    ❌ Thất bại → Delete rollback                                          ║
╠══════════════════════════════════════════════════════════════════════════╣
║  UPDATE (Cập nhật)                                                       ║
║    ✓ Entity != null, ID > 0                                               ║
║    ✓ Bản ghi tồn tại                 (CheckVerifyId)                      ║
║    ✓ RECORD_CODE, TREATMENT_CODE not empty                                ║
║    ✓ RECORD_TYPE_ID > 0                                                   ║
║    ✓ IS_ACTIVE == 1                   (CheckVerifyIsUnlock)               ║
║    ✓ RECORD_CODE unique nếu đổi      (CheckVerifyExistsCode)             ║
║        ▼                                                                 ║
║    ✅ OK → UPDATE                                                         ║
║    ❌ Thất bại → rollback giá trị cũ                                      ║
╠══════════════════════════════════════════════════════════════════════════╣
║  LOCK:   ✓ tồn tại + IS_ACTIVE == 1 → IS_ACTIVE = 0                     ║
║  UNLOCK: ✓ tồn tại + IS_ACTIVE == 0 → IS_ACTIVE = 1                     ║
╠══════════════════════════════════════════════════════════════════════════╣
║  DELETE (Truncate - XÓA CỨNG)                                            ║
║    ✓ Bản ghi tồn tại                                                     ║
║    ✓ IS_ACTIVE == 1                   (phải mở khóa)                     ║
║    ✓ Constraint check                 (TODO - chưa implement)            ║
║        ▼                                                                 ║
║    ✅ OK → TRUNCATE (xóa vĩnh viễn khỏi DB)                              ║
╚══════════════════════════════════════════════════════════════════════════╝
```

### Validation đặc biệt: CheckVerifyIsCreator

Module này có thêm **CheckVerifyIsCreator** - kiểm tra xem **người đang thao tác có phải người tạo bản ghi không**. Nếu không phải → lỗi "Dữ liệu do người khác tạo". Tuy nhiên, check này **không được gọi** trong tất cả behavior mặc định - có thể được dùng ở business logic cấp cao hơn.

---

## 8. Sơ đồ Factory & Behavior

```
  RecordBusinessObject                  GetRecordBusiness
  (Xử lý tạo/sửa/xóa/khóa)             (Xử lý đọc)
       │                                      │
       ├──→ CreateFactory                      └──→ GetBehaviorFactory
       │      │                                       │
       │      │  Nếu data là EMR_RECORD               │  Nếu data là FilterQuery
       │      ├─────→ CreateBehaviorEv                ├─────→ GetBhvrFilterQuery
       │      │       (Tạo 1 bản ghi)                 │       (Lọc + keyword search)
       │      │                                       │
       │      │  Nếu data là List<EMR_RECORD>          │  Nếu data là long (ID)
       │      └─────→ CreateBhvrListEv                ├─────→ GetBhvrId
       │              (Tạo hàng loạt)                  │
       │                                              │  Nếu data là List<long>
       ├──→ UpdateFactory                              ├─────→ GetBhvrListId
       │      ├─────→ UpdateBehaviorEv                 │
       │      └─────→ UpdateBhvrListEv                 │  Nếu data là string (Code)
       │                                              └─────→ GetBhvrCode
       ├──→ DeleteFactory                                     (Lấy theo RECORD_CODE)
       │      ├─────→ DeleteBehaviorEv
       │      └─────→ DeleteBhvrListEv
       │
       ├──→ TruncateFactory
       │      ├─────→ TruncateBehaviorEv
       │      ├─────→ TruncateBehaviorId
       │      ├─────→ TruncateBhvrListEv
       │      └─────→ TruncateBhvrListId
       │
       ├──→ LockFactory
       │      ├─────→ LockBehaviorEv
       │      └─────→ LockBehaviorId
       │
       └──→ UnlockFactory
              ├─────→ UnlockBehaviorEv
              └─────→ UnlockBehaviorId
```

> **Đặc biệt**: GetBehaviorFactory hỗ trợ **4 kiểu input** (nhiều hơn các module khác): FilterQuery, ID, ListId, **Code** (tìm theo RECORD_CODE).

---

## 9. Bảng tổng hợp API

| # | API | HTTP Method | URI | Gửi lên (Input) | Nhận về (Output) |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrRecord/Get` | Query string (filter + keyword) | `List<EMR_RECORD>` |
| 2 | Create | **POST** | `api/EmrRecord/Create` | JSON: `EMR_RECORD` | `EMR_RECORD` |
| 3 | Update | **POST** | `api/EmrRecord/Update` | JSON: `EMR_RECORD` | `EMR_RECORD` |
| 4 | Lock | **POST** | `api/EmrRecord/Lock` | JSON: `EMR_RECORD` (ID) | `EMR_RECORD` |
| 5 | Unlock | **POST** | `api/EmrRecord/Unlock` | JSON: `EMR_RECORD` (ID) | `EMR_RECORD` |
| 6 | Delete | **POST** | `api/EmrRecord/Delete` | JSON: `long` (ID) | `true` / `false` |

---

## 10. Ví dụ Request / Response

### 10.1. GET - Tìm kiếm với keyword

```
GET api/EmrRecord/Get?KEY_WORD=BA-NKH&IS_ACTIVE=1&Start=0&Limit=10
```

Response:
```json
{
  "Success": true,
  "Count": 2,
  "Data": [
    {
      "ID": 1,
      "RECORD_CODE": "BA-NKH-001",
      "TREATMENT_CODE": "DT-2024-001",
      "RECORD_TYPE_ID": 1,
      "IS_ACTIVE": 1,
      "CREATE_TIME": 20240115143000,
      "CREATOR": "bsNguyen"
    },
    {
      "ID": 2,
      "RECORD_CODE": "BA-NKH-002",
      "TREATMENT_CODE": "DT-2024-005",
      "RECORD_TYPE_ID": 1,
      "IS_ACTIVE": 1,
      "CREATE_TIME": 20240116090000,
      "CREATOR": "bsTran"
    }
  ]
}
```

### 10.2. CREATE

```json
{
  "ApiData": {
    "RECORD_CODE": "BA-NKH-003",
    "TREATMENT_CODE": "DT-2024-010",
    "RECORD_TYPE_ID": 1
  }
}
```

### 10.3. UPDATE

```json
{
  "ApiData": {
    "ID": 1,
    "RECORD_CODE": "BA-NKH-001",
    "TREATMENT_CODE": "DT-2024-001-updated",
    "RECORD_TYPE_ID": 2,
    "IS_ACTIVE": 1
  }
}
```

### 10.4. LOCK / UNLOCK / DELETE

```json
// Lock / Unlock
{ "ApiData": { "ID": 1 } }

// Delete (truyền thẳng ID, không tạo wrapper)
{ "ApiData": 1 }
```

---

## 11. Error Codes (Mã lỗi)

| Bug Code | Ý nghĩa | Khi nào xảy ra? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | RECORD_CODE, TREATMENT_CODE rỗng, hoặc RECORD_TYPE_ID <= 0 |
| `Common__MaDaTonTaiTrenHeThong` | Mã đã tồn tại | RECORD_CODE trùng với bản ghi khác |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại, hoặc bản ghi đã bị xóa |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Update/Delete bản ghi đã Lock |
| `Common__DuLieuDangMoKhoa` | Dữ liệu đang mở khóa | Cố Unlock bản ghi đã mở |
| `Common__DuLieuDoNguoiKhacTao` | Dữ liệu do người khác tạo | Người thao tác không phải người tạo bản ghi |
| `Common__FactoryKhoiTaoDoiTuongThatBai` | Factory tạo đối tượng thất bại | Truyền sai kiểu dữ liệu |

---

## 12. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: RECORD_CODE + TREATMENT_CODE + RECORD_TYPE_ID bắt buộc
Cả 3 field đều **phải có giá trị**. RECORD_CODE phải **duy nhất** trong toàn hệ thống.

### Quy tắc 2: Delete = Truncate = XÓA CỨNG
API Delete gọi **Truncate** - xóa **vĩnh viễn** khỏi database. Không phải xóa mềm. Không thể khôi phục.

### Quy tắc 3: Thuộc RecordBO riêng biệt
Module này có **Business Object riêng** (`RecordBO`), không nằm trong DocumentBO hay PatientBO. GetManager cũng nằm trong `GetRecordBO`.

### Quy tắc 4: Cấu trúc KEY-VALUE qua EMR_RECORD_DATA
Dữ liệu chi tiết của hồ sơ lưu trong bảng EMR_RECORD_DATA theo cấu trúc KEY-VALUE. Controller EmrRecord chỉ quản lý bản ghi **"vỏ ngoài"**, dữ liệu bên trong quản lý bởi EmrRecordData.

### Quy tắc 5: Hỗ trợ keyword search
API Get có field `KEY_WORD` tìm kiếm trên **7 field cùng lúc** (RECORD_CODE, TREATMENT_CODE, CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, GROUP_CODE).

### Quy tắc 6: Hỗ trợ tra cứu theo Code
GetBehaviorFactory hỗ trợ **4 kiểu input**: FilterQuery, ID, ListId, **string (RECORD_CODE)**. Đây là tính năng ít module nào có.

### Quy tắc 7: Phải mở khóa mới sửa/xóa
Bản ghi đã Lock (IS_ACTIVE=0) không thể Update hoặc Delete.

### Quy tắc 8: Constraint check chưa implement
`CheckVerifyConstraint` hiện tại **rỗng** (TODO). Nghĩa là chưa kiểm tra EMR_RECORD_DATA tham chiếu trước khi xóa. Cần lưu ý khi phát triển thêm.

---

## 13. So sánh với các module khác

| Tiêu chí | EmrAttachment | EmrRecord | EmrMediaDocType |
|-----------|--------------|-----------|-----------------|
| **Business Object** | DocumentBO | **RecordBO** | DocumentBO |
| **Delete** | Xóa mềm (Truncate) | **Xóa cứng** (Truncate) | Xóa cứng (Truncate) |
| **Code unique** | Không | **Có** (RECORD_CODE) | Có (MEDIA_DOC_TYPE_CODE) |
| **Keyword search** | Không | **Có** (KEY_WORD) | Không |
| **Get by Code** | Không | **Có** | Có |
| **Data structure** | Flat | **Key-Value** (EMR_RECORD_DATA) | Flat |
| **FK cha** | DOCUMENT_ID | RECORD_TYPE_ID | Không |
| **FK con** | Không | **EMR_RECORD_DATA** | EMR_DOCUMENT_GROUP |

---

## 14. Lỗi thường gặp (FAQ)

### Lỗi 1: "Mã đã tồn tại trên hệ thống" khi Create
**Nguyên nhân**: RECORD_CODE trùng.
**Cách sửa**: Dùng mã RECORD_CODE khác. Mã phải duy nhất.

### Lỗi 2: Delete xong không tìm thấy dữ liệu
**Nguyên nhân**: Delete = xóa cứng. Dữ liệu đã bị xóa vĩnh viễn.
**Cách sửa**: Không thể khôi phục. Cần backup trước khi xóa.

### Lỗi 3: KEY_WORD trả về quá nhiều kết quả
**Nguyên nhân**: KEY_WORD tìm trên 7 field, dễ match nhiều.
**Cách sửa**: Kết hợp KEY_WORD với filter khác (IS_ACTIVE, CREATE_TIME range...) để thu hẹp kết quả.

### Lỗi 4: Update thất bại nhưng không có error code
**Nguyên nhân**: Có thể bản ghi đã bị xóa (IS_DELETE = 1). CheckVerifyId kiểm tra cả IS_DELETE.
**Cách sửa**: Kiểm tra bản ghi còn tồn tại trong DB không.

### Lỗi 5: Constraint check không hoạt động khi Delete
**Nguyên nhân**: CheckVerifyConstraint hiện tại **rỗng (TODO)**. Xóa Record sẽ không kiểm tra EMR_RECORD_DATA tham chiếu.
**Lưu ý**: EMR_RECORD_DATA con có thể trở thành "mồ côi" (orphan) sau khi xóa Record cha.

---

## 15. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrRecordController.cs              # Create, Update, Lock, Unlock, Delete
  └── EmrRecordControllerGet.cs           # Get

EMR.BusinessManager/
  ├── Manager/EmrRecordManager.cs         # Create, Update, Lock, Unlock, Delete
  └── RecordBO/EmrRecord/                 # ← RecordBO riêng biệt
      ├── Create/
      │   ├── EmrRecordCreateFactory.cs
      │   ├── EmrRecordCreateBehaviorEv.cs
      │   └── EmrRecordCreateBehaviorListEv.cs
      ├── Update/
      │   ├── EmrRecordUpdateFactory.cs
      │   ├── EmrRecordUpdateBehaviorEv.cs
      │   └── EmrRecordUpdateBehaviorListEv.cs
      ├── Delete/
      │   ├── EmrRecordDeleteFactory.cs
      │   ├── EmrRecordDeleteBehaviorEv.cs
      │   └── EmrRecordDeleteBehaviorListEv.cs
      ├── Truncate/
      │   ├── EmrRecordTruncateFactory.cs
      │   ├── EmrRecordTruncateBehaviorEv.cs
      │   ├── EmrRecordTruncateBehaviorId.cs
      │   ├── EmrRecordTruncateBehaviorListEv.cs
      │   └── EmrRecordTruncateBehaviorListId.cs
      └── ChangeLock/
          ├── Lock/    # LockFactory, LockBehaviorEv, LockBehaviorId
          └── Unlock/  # UnlockFactory, UnlockBehaviorEv, UnlockBehaviorId

EMR.GetManager/
  ├── Manager/EmrRecordGetManager.cs
  └── GetRecordBO/EmrRecord/Ev/           # ← GetRecordBO riêng biệt
      ├── EmrRecordFilterQuery.cs                # Build LINQ + keyword search
      ├── EmrRecordGetBehaviorFactory.cs          # 4 behaviors: FQ, Id, ListId, Code
      ├── EmrRecordGetBehaviorFilterQuery.cs
      ├── EmrRecordGetBehaviorId.cs
      ├── EmrRecordGetBehaviorListId.cs
      └── EmrRecordGetBehaviorCode.cs             # Tra cứu bằng RECORD_CODE

EMR.CheckBusiness/EmrRecord/
  ├── EmrRecordCheckVerifyValidData.cs    # CODE + TREATMENT_CODE + TYPE_ID required
  ├── EmrRecordCheckVerifyId.cs           # Bản ghi tồn tại + chưa xóa
  ├── EmrRecordCheckVerifyExistsCode.cs   # RECORD_CODE unique
  ├── EmrRecordCheckVerifyIsCreator.cs    # Kiểm tra người tạo (đặc biệt)
  ├── EmrRecordCheckVerifyIsLock.cs
  ├── EmrRecordCheckVerifyIsUnlock.cs
  └── EmrRecordCheckVerifyConstraint.cs   # TODO - chưa implement

EMR.DAO/EmrRecord/
  ├── EmrRecordDAO.cs
  ├── EmrRecordDAOPlus_Full.cs            # GetView, GetViewById, GetViewByCode
  ├── EmrRecordDAOPlus_Full_NoCode.cs
  ├── EmrRecordDAOPlus_Full_NoView.cs     # GetByCode, GetDicByCode, ExistsCode
  ├── EmrRecordCreate.cs
  ├── EmrRecordUpdate.cs
  ├── EmrRecordGet.cs
  ├── EmrRecordDelete.cs
  ├── EmrRecordTruncate.cs
  └── EmrRecordCheck.cs

EMR.DAO/StagingObject/EmrRecordSO.cs
EMR.EFMODEL/DataModels/EMR_RECORD.cs
EMR.EFMODEL/DataModels/EMR_RECORD_TYPE.cs       # Loại bệnh án
EMR.EFMODEL/DataModels/EMR_RECORD_DATA.cs       # Dữ liệu chi tiết (key-value)
EMR.Filter/EmrRecordFilter.cs
EMR.Filter/EmrRecordViewFilter.cs               # Filter cho view
EMR.URI/EmrRecord.cs                            # URI constants
```
