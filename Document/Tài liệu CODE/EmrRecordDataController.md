# Tài Liệu Nghiệp Vụ - EmrRecordDataController

## Quản lý dữ liệu chi tiết hồ sơ bệnh án (Record Data) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_RECORD_DATA** là bảng lưu **dữ liệu chi tiết** bên trong mỗi hồ sơ bệnh án (EMR_RECORD). Mỗi dòng dữ liệu là một cặp **KEY-VALUE** - giống như từ điển: KEY là "tên mục", VALUE là "nội dung".

> **Ví dụ dễ hiểu**: Nếu EMR_RECORD là "cuốn sổ bệnh án", thì EMR_RECORD_DATA là "từng dòng ghi chép bên trong cuốn sổ đó". Ví dụ:
> - KEY = "trieu_chung" → VALUE = "Sốt cao 39°C, đau đầu, mệt mỏi"
> - KEY = "chan_doan" → VALUE = "Viêm phổi cấp"
> - KEY = "phuong_phap_dieu_tri" → VALUE = "Kháng sinh + hạ sốt"
> - KEY = "ghi_chu" → VALUE = "Tái khám sau 7 ngày"

**Tại sao dùng KEY-VALUE?** Vì mỗi loại bệnh án (nội khoa, ngoại khoa, sản khoa...) có các mục thông tin **khác nhau**. Thay vì tạo hàng chục cột cố định, hệ thống dùng KEY-VALUE để **linh hoạt** - muốn thêm mục nào thì thêm 1 dòng dữ liệu, không cần sửa cấu trúc bảng.

### Controller này có bao nhiêu API?

Tổng cộng **6 API**, cấu trúc CRUD chuẩn:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách dữ liệu chi tiết (filter, keyword search, phân trang) |
| **Tạo mới** | Create | Thêm 1 dòng dữ liệu (KEY-VALUE) vào hồ sơ |
| **Cập nhật** | Update | Sửa nội dung dòng dữ liệu |
| **Khóa/Mở** | Lock | Khóa dòng dữ liệu → không ai sửa/xóa được |
| | Unlock | Mở khóa → cho phép sửa/xóa trở lại |
| **Xóa** | Delete | Xóa dòng dữ liệu (Truncate - xóa cứng) |

### Điểm đặc biệt

1. **Cấu trúc KEY-VALUE**: Dữ liệu linh hoạt, không cố định cột
2. **Thuộc RecordBO**: Cùng Business Object với EmrRecord (RecordBO)
3. **Bảng con của EMR_RECORD**: Luôn phải thuộc về 1 hồ sơ (RECORD_ID bắt buộc)
4. **VIR_UNIQUE**: Field "mã ảo duy nhất" để phân biệt các dòng dữ liệu
5. **Keyword search**: API Get hỗ trợ tìm kiếm trên VALUE, CREATOR, GROUP_CODE...
6. **Delete = Truncate = XÓA CỨNG**: Giống EmrRecord, xóa vĩnh viễn khỏi DB
7. **CheckVerifyIsCreator**: Kiểm tra người thao tác có phải người tạo bản ghi

### Mối quan hệ với EmrRecord

EmrRecordData là **bảng con** của EmrRecord. Không có EmrRecord → không thể tạo EmrRecordData.

```
  EmrRecord (Hồ sơ bệnh án)
       │
       │ 1 hồ sơ có nhiều dòng dữ liệu
       │
       ├──→ EmrRecordData: KEY="trieu_chung"  VALUE="Sốt cao 39°C"
       ├──→ EmrRecordData: KEY="chan_doan"     VALUE="Viêm phổi"
       ├──→ EmrRecordData: KEY="thuoc"         VALUE="Amoxicillin 500mg"
       └──→ EmrRecordData: KEY="ghi_chu"       VALUE="Tái khám 7 ngày"
```

---

## 2. Sơ đồ kiến trúc tổng quan (Layer Architecture)

```
┌─────────────────────────────────────────────────────────────────────┐
│                          API LAYER                                  │
│                                                                     │
│  ┌─────────────────────────────┐  ┌──────────────────────────────┐  │
│  │  EmrRecordDataController    │  │  EmrRecordDataControllerGet  │  │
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
│  │  EmrRecordDataManager       │  │  EmrRecordDataGetManager     │  │
│  └──────────────┬──────────────┘  └──────────────┬───────────────┘  │
└─────────────────┼────────────────────────────────┼──────────────────┘
                  ▼                                ▼
┌─────────────────────────────────────────────────────────────────────┐
│                    BUSINESS LOGIC LAYER                              │
│                                                                     │
│  ┌─────────────────────────────┐  ┌──────────────────────────────┐  │
│  │  RecordBusinessObject       │  │  GetRecordBusiness           │  │
│  │  (Cùng BO với EmrRecord)    │  │  (Cùng BO với EmrRecord)     │  │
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
│  │BhvrEv     │ │BhvrEv, Id │ │BhvrEv, Id    │ │FQ, Id, ListId   │ │
│  │BhvrListEv │ │BhvrListEv │ │              │ │                  │ │
│  │           │ │BhvrListId │ │              │ │                  │ │
│  └─────┬─────┘ └─────┬─────┘ └──────┬───────┘ └────────┬─────────┘ │
└────────┼──────────────┼──────────────┼──────────────────┼───────────┘
         ▼              ▼              ▼                  │
┌──────────────────────────────────────────────┐          │
│             VALIDATION LAYER                  │          │
│  ┌──────────────────┐ ┌───────────────────┐  │          │
│  │CheckVerifyValid  │ │ CheckVerifyId     │  │          │
│  │Data (KEY, VALUE, │ │                   │  │          │
│  │ RECORD_ID)       │ │                   │  │          │
│  ├──────────────────┤ ├───────────────────┤  │          │
│  │CheckVerifyIs     │ │CheckVerifyIsLock  │  │          │
│  │Creator           │ │                   │  │          │
│  ├──────────────────┤ ├───────────────────┤  │          │
│  │CheckVerifyIs     │ │CheckVerify        │  │          │
│  │Unlock            │ │Constraint (TODO)  │  │          │
│  └──────────────────┘ └───────────────────┘  │          │
└──────────────────────┬───────────────────────┘          │
                       ▼                                  ▼
┌─────────────────────────────────────────────────────────────────────┐
│                         DAO LAYER                                    │
│  ┌─────────────────────────────────────────────────────────────┐    │
│  │                    EmrRecordDataDAO                            │    │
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

## 3. Sơ đồ Entity Relationship

```
┌──────────────────────┐       ┌──────────────────────────┐
│  EMR_RECORD_TYPE     │       │  EMR_RECORD              │
│  (Loại bệnh án)      │       │  (Hồ sơ bệnh án)        │
├──────────────────────┤       ├──────────────────────────┤
│ PK  ID               │──┐    │ PK  ID                   │──┐
│     RECORD_TYPE_CODE │  │    │ FK  RECORD_TYPE_ID       │  │
│     RECORD_TYPE_NAME │  │    │ UQ  RECORD_CODE          │  │
│                      │  └──>│     TREATMENT_CODE       │  │
│                      │ 1   N│     IS_ACTIVE            │  │
└──────────────────────┘       └──────────────────────────┘  │
                                                              │
                               ┌──────────────────────────┐  │
                               │  EMR_RECORD_DATA         │  │
                               │  (Dữ liệu chi tiết)      │  │
                               ├──────────────────────────┤  │
                               │ PK  ID                   │  │
                               │ FK  RECORD_ID            │──┘
                               │     KEY                  │  N dòng dữ liệu
                               │     VALUE                │  cho 1 hồ sơ
                               │     VIR_UNIQUE           │
                               │     IS_ACTIVE            │
                               │     IS_DELETE            │
                               │     ...audit fields      │
                               └──────────────────────────┘

Ví dụ thực tế:
  EMR_RECORD_TYPE: "Nội khoa" (ID=1)
    └── EMR_RECORD: "BA-NKH-001" (RECORD_TYPE_ID=1)
          ├── RECORD_DATA: KEY="trieu_chung"   VALUE="Sốt 39°C, đau đầu"
          ├── RECORD_DATA: KEY="chan_doan"      VALUE="Viêm phổi cấp"
          ├── RECORD_DATA: KEY="huyet_ap"      VALUE="120/80 mmHg"
          ├── RECORD_DATA: KEY="nhiet_do"      VALUE="39.2°C"
          └── RECORD_DATA: KEY="thuoc"         VALUE="Amoxicillin 500mg x3/ngày"
```

---

## 4. Data Model (Mô hình dữ liệu)

### 4.1. EMR_RECORD_DATA - Bảng chính (KEY-VALUE)

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng (Primary Key) | Tự động |
| `RECORD_ID` | `long` | **FK → EMR_RECORD** (thuộc hồ sơ nào) | **Có** |
| `KEY` | `string` | **Tên mục** (ví dụ: "trieu_chung", "chan_doan") | **Có** |
| `VALUE` | `string` | **Giá trị** (ví dụ: "Sốt cao 39°C") | **Có** |
| `VIR_UNIQUE` | `string` | Mã ảo duy nhất (phân biệt dòng dữ liệu) | Không |
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = khóa | Mặc định 1 |
| `IS_DELETE` | `short?` | `1` = đã xóa | Mặc định null |
| `GROUP_CODE` | `string` | Mã nhóm tổ chức | Không |
| `CREATE_TIME` | `long?` | Thời gian tạo | Hệ thống |
| `MODIFY_TIME` | `long?` | Thời gian sửa cuối | Hệ thống |
| `CREATOR` | `string` | Người tạo | Hệ thống |
| `MODIFIER` | `string` | Người sửa cuối | Hệ thống |
| `APP_CREATOR` | `string` | Ứng dụng tạo | Hệ thống |
| `APP_MODIFIER` | `string` | Ứng dụng sửa cuối | Hệ thống |

> **3 field bắt buộc**: `RECORD_ID` (thuộc hồ sơ nào), `KEY` (tên mục), `VALUE` (giá trị). Thiếu bất kỳ field nào → lỗi "Thiếu thông tin bắt buộc".

---

## 5. Sơ đồ State Machine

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
```

---

## 6. Luồng xử lý chi tiết từng API

### 6.1. GET - Lấy danh sách dữ liệu

**Mục đích**: Lấy danh sách dòng dữ liệu chi tiết. Thường dùng để hiển thị nội dung bên trong 1 hồ sơ bệnh án.

**Cách gọi**: `GET api/EmrRecordData/Get?IS_ACTIVE=1&KEY_WORD=chan_doan&Start=0&Limit=50`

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

**Các tham số filter**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `ID` / `IDs` | Lọc theo ID | `?ID=5` |
| `IS_ACTIVE` | Lọc trạng thái | `?IS_ACTIVE=1` |
| `KEY_WORD` | **Tìm keyword** trên VALUE, CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, GROUP_CODE | `?KEY_WORD=chan_doan` |
| `CREATOR` / `MODIFIER` | Lọc theo người tạo/sửa | `?CREATOR=bsNguyen` |
| `GROUP_CODE` | Lọc theo nhóm | `?GROUP_CODE=EMR` |
| `CREATE_TIME_FROM` / `CREATE_TIME_TO` | Khoảng thời gian | `?CREATE_TIME_FROM=1700000000` |
| `ORDER_FIELD` / `ORDER_DIRECTION` | Sắp xếp | `?ORDER_FIELD=KEY` |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=50` |

---

### 6.2. CREATE - Thêm dòng dữ liệu

**Cách gọi**: `POST api/EmrRecordData/Create` với body entity

```
Client          Controller       ManagerCtn    Manager       RecordBizObj  CreateFactory   BehaviorEv       Validation        DAO            Database
  │                 │                │             │              │              │              │                │              │                │
  │ POST /Create    │                │             │              │              │              │                │              │                │
  │ {RECORD_DATA}   │                │             │              │              │              │                │              │                │
  │────────────────>│───────────────>│────────────>│─────────────>│─────────────>│              │                │              │                │
  │                 │                │             │              │  BehaviorEv  │              │                │              │                │
  │                 │                │             │              │<─────────────│              │                │              │                │
  │                 │                │             │              │──────────────────────────>│                │              │                │
  │                 │                │             │              │              │              │ VALIDATE:      │              │                │
  │                 │                │             │              │              │              │───────────────>│              │                │
  │                 │                │             │              │              │              │  ✓ Entity != null              │                │
  │                 │                │             │              │              │              │  ✓ KEY not empty               │                │
  │                 │                │             │              │              │              │  ✓ VALUE not empty             │                │
  │                 │                │             │              │              │              │  ✓ RECORD_ID > 0              │                │
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │ INSERT:        │              │                │
  │                 │                │             │              │              │              │────────────────────────────>│                │
  │                 │                │             │              │              │              │                │              │ INSERT INTO... │
  │                 │                │             │              │              │              │                │              │───────────────>│
  │                 │                │             │              │              │              │                │              │  success       │
  │                 │                │             │              │              │              │                │              │<───────────────│
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │  Nếu thất bại → Truncate      │                │
  │                 │                │             │              │              │              │  (rollback xóa bản ghi)        │                │
  │                 │                │             │              │              │              │                │              │                │
  │  ApiResult {Data: RECORD_DATA}  │             │              │              │              │                │              │                │
  │<────────────────│                │             │              │              │              │                │              │                │
```

---

### 6.3. UPDATE - Sửa dòng dữ liệu

**Cách gọi**: `POST api/EmrRecordData/Update` với body entity đầy đủ

```
  VALIDATE:
    ✓ Entity != null, ID > 0
    ✓ Bản ghi tồn tại                  (CheckVerifyId + IS_DELETE check)
    ✓ KEY, VALUE not empty              (CheckVerifyValidData)
    ✓ RECORD_ID > 0                    (CheckVerifyValidData)
    ✓ IS_ACTIVE == 1                   (CheckVerifyIsUnlock)
       ▼
    ✅ UPDATE → Nếu thất bại → rollback giá trị cũ
```

---

### 6.4. LOCK / UNLOCK

- **Lock**: IS_ACTIVE == 1 → IS_ACTIVE = 0
- **Unlock**: IS_ACTIVE == 0 → IS_ACTIVE = 1
- Cả hai đều cần: bản ghi tồn tại + đúng trạng thái hiện tại

---

### 6.5. DELETE - Xóa cứng (Truncate)

**Cách gọi**: `POST api/EmrRecordData/Delete` với body `{ "ApiData": 123 }`

> **CẢNH BÁO**: Delete = Truncate = **XÓA CỨNG** khỏi database. Không thể khôi phục!

```
  VALIDATE:
    ✓ Bản ghi tồn tại
    ✓ IS_ACTIVE == 1 (phải mở khóa)
    ✓ Constraint check (TODO - chưa implement)
       ▼
    ✅ TRUNCATE (xóa vĩnh viễn)
```

---

## 7. Sơ đồ Validation

```
╔══════════════════════════════════════════════════════════════════════════╗
║  CREATE (Tạo mới)                                                        ║
║    ✓ Entity != null                                                       ║
║    ✓ KEY not empty              (tên mục phải có)                         ║
║    ✓ VALUE not empty            (giá trị phải có)                         ║
║    ✓ RECORD_ID > 0             (phải thuộc 1 hồ sơ)                     ║
║        ▼                                                                 ║
║    ✅ OK → INSERT                                                         ║
║    ❌ Thất bại → Truncate rollback                                        ║
╠══════════════════════════════════════════════════════════════════════════╣
║  UPDATE (Cập nhật)                                                       ║
║    ✓ Entity != null, ID > 0                                               ║
║    ✓ Bản ghi tồn tại + chưa xóa  (CheckVerifyId)                         ║
║    ✓ KEY, VALUE not empty          (CheckVerifyValidData)                  ║
║    ✓ RECORD_ID > 0                                                        ║
║    ✓ IS_ACTIVE == 1                (CheckVerifyIsUnlock)                  ║
║        ▼                                                                 ║
║    ✅ OK → UPDATE                                                         ║
║    ❌ Thất bại → rollback giá trị cũ                                      ║
╠══════════════════════════════════════════════════════════════════════════╣
║  LOCK:   ✓ tồn tại + IS_ACTIVE == 1 → IS_ACTIVE = 0                     ║
║  UNLOCK: ✓ tồn tại + IS_ACTIVE == 0 → IS_ACTIVE = 1                     ║
╠══════════════════════════════════════════════════════════════════════════╣
║  DELETE (Truncate - XÓA CỨNG)                                            ║
║    ✓ Bản ghi tồn tại                                                     ║
║    ✓ IS_ACTIVE == 1                (phải mở khóa)                        ║
║    ✓ Constraint check              (TODO - chưa implement)               ║
║        ▼                                                                 ║
║    ✅ OK → TRUNCATE (xóa vĩnh viễn)                                      ║
╚══════════════════════════════════════════════════════════════════════════╝
```

---

## 8. Sơ đồ Factory & Behavior

```
  RecordBusinessObject                  GetRecordBusiness
  (Xử lý tạo/sửa/xóa/khóa)             (Xử lý đọc)
       │                                      │
       ├──→ CreateFactory                      └──→ GetBehaviorFactory
       │      │                                       │
       │      │  Nếu data là EMR_RECORD_DATA           │  Nếu data là FilterQuery
       │      ├─────→ CreateBehaviorEv                ├─────→ GetBhvrFilterQuery
       │      │       (Tạo 1 dòng)                     │       (Lọc + keyword search)
       │      │                                       │
       │      │  Nếu data là List<EMR_RECORD_DATA>     │  Nếu data là long (ID)
       │      └─────→ CreateBhvrListEv                ├─────→ GetBhvrId
       │              (Tạo hàng loạt)                  │
       │                                              │  Nếu data là List<long>
       ├──→ UpdateFactory                              └─────→ GetBhvrListId
       │      ├─────→ UpdateBehaviorEv
       │      └─────→ UpdateBhvrListEv
       │
       ├──→ DeleteFactory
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

---

## 9. Bảng tổng hợp API

| # | API | HTTP Method | URI | Gửi lên (Input) | Nhận về (Output) |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrRecordData/Get` | Query string (filter + keyword) | `List<EMR_RECORD_DATA>` |
| 2 | Create | **POST** | `api/EmrRecordData/Create` | JSON: `EMR_RECORD_DATA` | `EMR_RECORD_DATA` |
| 3 | Update | **POST** | `api/EmrRecordData/Update` | JSON: `EMR_RECORD_DATA` | `EMR_RECORD_DATA` |
| 4 | Lock | **POST** | `api/EmrRecordData/Lock` | JSON: `EMR_RECORD_DATA` (ID) | `EMR_RECORD_DATA` |
| 5 | Unlock | **POST** | `api/EmrRecordData/Unlock` | JSON: `EMR_RECORD_DATA` (ID) | `EMR_RECORD_DATA` |
| 6 | Delete | **POST** | `api/EmrRecordData/Delete` | JSON: `long` (ID) | `true` / `false` |

---

## 10. Ví dụ Request / Response

### 10.1. GET - Lấy dữ liệu của 1 hồ sơ

```
GET api/EmrRecordData/Get?IS_ACTIVE=1&Start=0&Limit=50
```

Response:
```json
{
  "Success": true,
  "Count": 4,
  "Data": [
    {
      "ID": 101,
      "RECORD_ID": 1,
      "KEY": "trieu_chung",
      "VALUE": "Sốt cao 39°C, đau đầu, mệt mỏi",
      "VIR_UNIQUE": "TC-001",
      "IS_ACTIVE": 1,
      "CREATOR": "bsNguyen"
    },
    {
      "ID": 102,
      "RECORD_ID": 1,
      "KEY": "chan_doan",
      "VALUE": "Viêm phổi cấp",
      "VIR_UNIQUE": "CD-001",
      "IS_ACTIVE": 1,
      "CREATOR": "bsNguyen"
    },
    {
      "ID": 103,
      "RECORD_ID": 1,
      "KEY": "huyet_ap",
      "VALUE": "120/80 mmHg",
      "VIR_UNIQUE": "HA-001",
      "IS_ACTIVE": 1,
      "CREATOR": "bsNguyen"
    },
    {
      "ID": 104,
      "RECORD_ID": 1,
      "KEY": "thuoc",
      "VALUE": "Amoxicillin 500mg x 3 lần/ngày",
      "VIR_UNIQUE": "TH-001",
      "IS_ACTIVE": 1,
      "CREATOR": "bsNguyen"
    }
  ]
}
```

### 10.2. CREATE

```json
{
  "ApiData": {
    "RECORD_ID": 1,
    "KEY": "ghi_chu",
    "VALUE": "Tái khám sau 7 ngày. Uống đủ nước.",
    "VIR_UNIQUE": "GC-001"
  }
}
```

### 10.3. UPDATE

```json
{
  "ApiData": {
    "ID": 104,
    "RECORD_ID": 1,
    "KEY": "thuoc",
    "VALUE": "Amoxicillin 500mg x 3 lần/ngày + Paracetamol 500mg khi sốt",
    "VIR_UNIQUE": "TH-001",
    "IS_ACTIVE": 1
  }
}
```

### 10.4. LOCK / UNLOCK / DELETE

```json
// Lock / Unlock
{ "ApiData": { "ID": 104 } }

// Delete
{ "ApiData": 104 }
```

---

## 11. Error Codes (Mã lỗi)

| Bug Code | Ý nghĩa | Khi nào xảy ra? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | KEY, VALUE rỗng, hoặc RECORD_ID <= 0 |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại, hoặc bản ghi đã xóa |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Update/Delete bản ghi đã Lock |
| `Common__DuLieuDangMoKhoa` | Dữ liệu đang mở khóa | Cố Unlock bản ghi đã mở |
| `Common__DuLieuDoNguoiKhacTao` | Dữ liệu do người khác tạo | Người thao tác không phải người tạo |
| `Common__FactoryKhoiTaoDoiTuongThatBai` | Factory tạo đối tượng thất bại | Truyền sai kiểu dữ liệu |

---

## 12. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: KEY + VALUE + RECORD_ID bắt buộc
3 field này **phải có giá trị**. Thiếu 1 → lỗi "Thiếu thông tin bắt buộc".

### Quy tắc 2: Phải thuộc 1 hồ sơ (RECORD_ID)
Mỗi dòng dữ liệu **phải thuộc về 1 hồ sơ** (EMR_RECORD). Không thể tạo dữ liệu "mồ côi" không thuộc hồ sơ nào.

### Quy tắc 3: Delete = Truncate = XÓA CỨNG
API Delete xóa **vĩnh viễn** khỏi database. Không thể khôi phục. Giống EmrRecord.

### Quy tắc 4: Cùng RecordBO với EmrRecord
Module này chia sẻ **RecordBusinessObject** với EmrRecord. Cùng 1 Business Object xử lý cả Record và RecordData.

### Quy tắc 5: KEY-VALUE linh hoạt
Không có ràng buộc KEY phải thuộc danh sách cố định. Bất kỳ KEY nào cũng được. Tuy nhiên, team nên thống nhất convention đặt tên KEY.

### Quy tắc 6: VIR_UNIQUE dùng phân biệt
`VIR_UNIQUE` là mã ảo để phân biệt dòng dữ liệu khi 1 hồ sơ có nhiều dòng cùng KEY (ví dụ: nhiều loại thuốc). Không bắt buộc nhưng nên dùng.

### Quy tắc 7: Keyword search trên VALUE
API Get hỗ trợ `KEY_WORD` tìm kiếm trên nhiều field, **bao gồm VALUE**. Giúp tìm kiếm nội dung bệnh án.

### Quy tắc 8: Phải mở khóa mới sửa/xóa
Bản ghi đã Lock (IS_ACTIVE=0) không thể Update hoặc Delete.

### Quy tắc 9: Hỗ trợ batch operations
Tất cả CRUD đều hỗ trợ **xử lý hàng loạt** (List<EMR_RECORD_DATA>) qua Factory pattern. API chỉ expose single, nhưng Manager/BO hỗ trợ batch.

---

## 13. So sánh EmrRecord vs EmrRecordData

| Tiêu chí | EmrRecord | EmrRecordData |
|-----------|-----------|--------------|
| **Vai trò** | "Cuốn sổ" bệnh án | "Từng dòng" trong sổ |
| **Required** | RECORD_CODE, TREATMENT_CODE, RECORD_TYPE_ID | **KEY, VALUE, RECORD_ID** |
| **Unique key** | RECORD_CODE | Không (KEY có thể trùng) |
| **FK cha** | RECORD_TYPE_ID → RECORD_TYPE | **RECORD_ID → RECORD** |
| **FK con** | Có (RECORD_DATA) | Không |
| **Business Object** | RecordBO | **RecordBO** (cùng) |
| **Delete** | Xóa cứng | **Xóa cứng** |
| **Keyword search** | Trên CODE, CREATOR... | Trên **VALUE**, CREATOR... |
| **Get by Code** | Có | Không |
| **View support** | Có (V_EMR_RECORD) | Có (V_EMR_RECORD_DATA) |
| **VIR_UNIQUE** | Không | **Có** |

---

## 14. Lỗi thường gặp (FAQ)

### Lỗi 1: "Thiếu thông tin bắt buộc" khi Create
**Nguyên nhân**: Thiếu KEY, VALUE, hoặc RECORD_ID.
**Cách sửa**: Đảm bảo cả 3 field đều có giá trị. RECORD_ID phải > 0.

### Lỗi 2: Create thành công nhưng dữ liệu không hiển thị
**Nguyên nhân**: Có thể RECORD_ID trỏ đến hồ sơ đã bị xóa hoặc khóa.
**Cách sửa**: Kiểm tra EMR_RECORD cha còn tồn tại không.

### Lỗi 3: Nhiều dòng dữ liệu cùng KEY
**Giải thích**: Đây là **hành vi bình thường**. 1 hồ sơ có thể có nhiều dòng cùng KEY (ví dụ: nhiều loại thuốc đều có KEY="thuoc"). Dùng `VIR_UNIQUE` để phân biệt.

### Lỗi 4: Delete không khôi phục được
**Giải thích**: Delete = Truncate = xóa cứng. Không có undo. Backup trước khi xóa.

### Lỗi 5: Xóa Record cha nhưng RecordData con vẫn còn
**Nguyên nhân**: Constraint check của EmrRecord **chưa implement** (TODO). RecordData có thể thành "mồ côi".
**Cách sửa**: Xóa RecordData trước, rồi mới xóa Record.

---

## 15. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrRecordDataController.cs              # Create, Update, Lock, Unlock, Delete
  └── EmrRecordDataControllerGet.cs           # Get

EMR.BusinessManager/
  ├── Manager/EmrRecordDataManager.cs
  └── RecordBO/EmrRecordData/                 # ← Cùng RecordBO với EmrRecord
      ├── Create/
      │   ├── EmrRecordDataCreateFactory.cs
      │   ├── EmrRecordDataCreateBehaviorEv.cs
      │   └── EmrRecordDataCreateBehaviorListEv.cs
      ├── Update/
      │   ├── EmrRecordDataUpdateFactory.cs
      │   ├── EmrRecordDataUpdateBehaviorEv.cs
      │   └── EmrRecordDataUpdateBehaviorListEv.cs
      ├── Delete/
      │   ├── EmrRecordDataDeleteFactory.cs
      │   ├── EmrRecordDataDeleteBehaviorEv.cs
      │   └── EmrRecordDataDeleteBehaviorListEv.cs
      ├── Truncate/
      │   ├── EmrRecordDataTruncateFactory.cs
      │   ├── EmrRecordDataTruncateBehaviorEv.cs
      │   ├── EmrRecordDataTruncateBehaviorId.cs
      │   ├── EmrRecordDataTruncateBehaviorListEv.cs
      │   └── EmrRecordDataTruncateBehaviorListId.cs
      └── ChangeLock/
          ├── Lock/    # LockFactory, LockBehaviorEv, LockBehaviorId
          └── Unlock/  # UnlockFactory, UnlockBehaviorEv, UnlockBehaviorId

EMR.GetManager/
  ├── Manager/EmrRecordDataGetManager.cs
  └── GetRecordBO/EmrRecordData/Ev/
      ├── EmrRecordDataFilterQuery.cs              # Build LINQ + keyword search
      ├── EmrRecordDataGetBehaviorFactory.cs
      ├── EmrRecordDataGetBehaviorFilterQuery.cs
      ├── EmrRecordDataGetBehaviorId.cs
      └── EmrRecordDataGetBehaviorListId.cs

EMR.CheckBusiness/EmrRecordData/
  ├── EmrRecordDataCheckVerifyValidData.cs    # KEY + VALUE + RECORD_ID required
  ├── EmrRecordDataCheckVerifyId.cs           # Bản ghi tồn tại + chưa xóa
  ├── EmrRecordDataCheckVerifyIsCreator.cs    # Kiểm tra người tạo
  ├── EmrRecordDataCheckVerifyIsLock.cs
  ├── EmrRecordDataCheckVerifyIsUnlock.cs
  └── EmrRecordDataCheckVerifyConstraint.cs   # TODO - chưa implement

EMR.DAO/EmrRecordData/
  ├── EmrRecordDataDAO.cs
  ├── EmrRecordDataDAOPlus_Full.cs            # GetView, GetViewById, GetViewByCode
  ├── EmrRecordDataDAOPlus_Full_NoCode.cs
  ├── EmrRecordDataDAOPlus_Full_NoView.cs
  ├── EmrRecordDataCreate.cs
  ├── EmrRecordDataUpdate.cs
  ├── EmrRecordDataGet.cs
  ├── EmrRecordDataDelete.cs
  ├── EmrRecordDataTruncate.cs
  └── EmrRecordDataCheck.cs

EMR.DAO/StagingObject/EmrRecordDataSO.cs
EMR.EFMODEL/DataModels/EMR_RECORD_DATA.cs
EMR.Filter/EmrRecordDataFilter.cs
EMR.URI/EmrRecordData.cs
```
