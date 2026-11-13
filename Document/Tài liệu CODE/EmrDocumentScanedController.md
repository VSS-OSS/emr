# Tài Liệu Nghiệp Vụ - EmrDocumentScanedController

## Quản lý tài liệu scan (Document Scaned) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_DOCUMENT_SCANED** quản lý các **tài liệu đã được scan** (quét) gắn với đợt điều trị. Khi bệnh viện scan các giấy tờ giấy (xét nghiệm, phiếu khám, biên bản...) thành file PDF và upload lên hệ thống lưu trữ (FSS), module này theo dõi và quản lý danh sách file đó.

> **Ví dụ dễ hiểu**: Bệnh nhân nhập viện mang theo kết quả xét nghiệm giấy. Nhân viên scan thành PDF rồi upload lên FSS. Hệ thống tự động phát hiện file mới trên FSS và tạo bản ghi EMR_DOCUMENT_SCANED để theo dõi.

### Controller này có bao nhiêu API?

Tổng cộng **7 API**:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách tài liệu scan (filter, keyword, phân trang) |
| **Quét** | ScanByTreatment | **Quét FSS** tìm file PDF mới của 1 đợt điều trị, tự tạo bản ghi |
| **Tạo mới** | Create | Tạo thủ công 1 bản ghi tài liệu scan |
| **Cập nhật** | Update | Sửa thông tin (tên file, ghi chú...) |
| **Khóa/Mở** | Lock | Khóa tài liệu scan |
| | Unlock | Mở khóa tài liệu scan |
| **Xóa** | Delete | Xóa tài liệu scan |

### Điểm đặc biệt so với các module khác

1. **ScanByTreatment** - API quét tự động: Kết nối FSS, tìm file PDF mới chưa được theo dõi, tự tạo bản ghi
2. **Quartz Scheduler**: Có scheduled job chạy ngầm, tự động scan cho các đợt điều trị chưa được quét
3. **Tích hợp FSS**: Tương tác trực tiếp với File Storage Service để quét danh sách file
4. **Liên kết đợt điều trị**: Mỗi tài liệu scan gắn với 1 `EMR_TREATMENT` (qua TREATMENT_ID + TREATMENT_CODE)
5. **DenyUpdate**: CREATOR, APP_CREATOR, CREATE_TIME không sửa được sau khi tạo

---

## 2. Sơ đồ Entity Relationship

```
┌──────────────────┐        ┌───────────────────────┐
│  EMR_TREATMENT   │        │  EMR_DOCUMENT_SCANED  │
│  (Đợt điều trị)  │        │  (Tài liệu scan)      │
├──────────────────┤        ├───────────────────────┤
│ PK  ID           │──┐     │ PK  ID                │
│     TREATMENT_   │  │     │ FK  TREATMENT_ID      │
│     CODE         │  │     │     TREATMENT_CODE    │
│     IS_SCANED    │  └───>│     FILE_NAME          │
│     (đã scan?)   │  1   N│     URL                │
│                  │        │     NOTE               │
│                  │        │     IS_ACTIVE          │
│                  │        │     IS_DELETE           │
└──────────────────┘        └───────────────────────┘
                                       │
                                       │ URL trỏ đến
                                       ▼
                            ┌───────────────────────┐
                            │  FSS (File Storage)    │
                            │  Lưu file PDF scan     │
                            │  Path: {TREATMENT_CODE}/│
                            │        *.pdf            │
                            └───────────────────────┘

Quan hệ:
  1 Đợt điều trị ──(có nhiều)──> Tài liệu scan ──(URL)──> File PDF trên FSS
```

---

## 3. Sơ đồ kiến trúc tổng quan

```
┌──────────────────────────────────────────────────────────────────────┐
│  API LAYER                                                            │
│  ┌──────────────────────────────────┐  ┌──────────────────────────┐  │
│  │ EmrDocumentScanedController      │  │ ...ControllerGet         │  │
│  │ Create, Update, Lock, Unlock,    │  │ Get                      │  │
│  │ Delete, ScanByTreatment          │  │                          │  │
│  └──────────────┬───────────────────┘  └──────────┬───────────────┘  │
└─────────────────┼──────────────────────────────────┼─────────────────┘
                  ▼                                  ▼
┌──────────────────────────────────────────────────────────────────────┐
│  MANAGER LAYER                                                        │
│  ┌──────────────────────────────────────────────────────────────┐    │
│  │ EmrDocumentScanedManager                                      │    │
│  │ Create, Update, Lock, Unlock, Delete, Scan                    │    │
│  └──────────────┬───────────────────────────────────────────────┘    │
└─────────────────┼────────────────────────────────────────────────────┘
                  ▼
┌──────────────────────────────────────────────────────────────────────┐
│  BUSINESS + FACTORY + BEHAVIOR LAYER                                  │
│                                                                       │
│  ┌────────────┐┌────────────┐┌────────────┐┌────────┐┌───────────┐  │
│  │CreateBhvr  ││UpdateBhvr  ││TruncBhvr   ││Lock/   ││  SCAN     │  │
│  │ Ev/ListEv  ││ Ev/ListEv  ││ Ev/Id/     ││Unlock  ││ BhvrEv    │  │
│  │            ││            ││ ListEv/    ││Ev / Id ││ (đặc biệt)│  │
│  │            ││            ││ ListId     ││        ││           │  │
│  └──────┬─────┘└──────┬─────┘└──────┬─────┘└───┬────┘└─────┬─────┘  │
└─────────┼─────────────┼─────────────┼──────────┼───────────┼────────┘
          ▼             ▼             ▼          ▼           │
┌────────────────────────────────────────────────────┐      │
│  VALIDATION LAYER                                   │      │
│  VerifyValidData (not null), VerifyId,              │      │
│  VerifyIsLock, VerifyIsUnlock, VerifyConstraint     │      │
└────────────────────────┬───────────────────────────┘      │
                         ▼                                   ▼
┌──────────────────────────────────────────────────────────────────────┐
│  DAO LAYER + FSS                                                      │
│  ┌────────────────────────┐    ┌──────────────────────────────────┐  │
│  │ EmrDocumentScanedDAO   │    │ Inventec.Fss.Client.FileScan    │  │
│  │ CRUD + Get + Check     │    │ .GetFile(appCode, treatmentCode) │  │
│  └───────────┬────────────┘    │ → List<FileUploadInfo>          │  │
│              │                  └──────────────────────────────────┘  │
└──────────────┼───────────────────────────────────────────────────────┘
               ▼
┌──────────────────────────────────────────────────────────────────────┐
│  ┌────────────────────┐  ┌────────────────────┐  ┌───────────────┐  │
│  │  Oracle Database    │  │  FSS Storage       │  │Quartz Scheduler│  │
│  │  EMR_DOCUMENT_      │  │  PDF files         │  │ScanDocumentJob │  │
│  │  SCANED table       │  │                    │  │(chạy tự động)  │  │
│  └────────────────────┘  └────────────────────┘  └───────────────┘  │
└──────────────────────────────────────────────────────────────────────┘
```

---

## 4. Data Model

### 4.1. EMR_DOCUMENT_SCANED - Bảng tài liệu scan

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng | Tự động |
| `TREATMENT_ID` | `long?` | FK → EMR_TREATMENT | Không (nullable) |
| `TREATMENT_CODE` | `string` | Mã đợt điều trị | Không |
| `FILE_NAME` | `string` | Tên file scan (vd: "xet_nghiem.pdf") | Không |
| `URL` | `string` | Đường dẫn file trên FSS | Không |
| `NOTE` | `string` | Ghi chú | Không |
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = đã khóa | Mặc định 1 |
| `IS_DELETE` | `short?` | `1` = đã xóa | Mặc định null |
| `GROUP_CODE` | `string` | Mã nhóm | Không |
| `CREATE_TIME` | `long?` | Thời gian tạo (**không sửa được**) | Hệ thống tự gán |
| `MODIFY_TIME` | `long?` | Thời gian sửa cuối | Hệ thống tự gán |
| `CREATOR` | `string` | Người tạo (**không sửa được**) | Hệ thống tự gán |
| `MODIFIER` | `string` | Người sửa cuối | Hệ thống tự gán |
| `APP_CREATOR` | `string` | Ứng dụng tạo (**không sửa được**) | Hệ thống tự gán |
| `APP_MODIFIER` | `string` | Ứng dụng sửa cuối | Hệ thống tự gán |

> **DenyUpdate**: `CREATOR`, `APP_CREATOR`, `CREATE_TIME` không thể sửa sau khi tạo.

### 4.2. EmrDocumentScanedFilter - Filter dùng cho Get

| Field | Type | Mô tả |
|---|---|---|
| `TREATMENT_CODE__EXACT` | `string` | Lọc chính xác theo mã đợt điều trị |
| `TREATMENT_ID` | `long?` | Lọc theo ID đợt điều trị |
| `KEY_WORD` | `string` | Tìm kiếm toàn văn (TREATMENT_CODE, FILE_NAME, CREATOR, MODIFIER) |

---

## 5. Sơ đồ State Machine

```
                       ┌────────────────────────┐
                       │   TẠO MỚI              │
                       │   (API Create hoặc     │
                       │    ScanByTreatment      │
                       │    tự tạo)              │
                       └───────────┬────────────┘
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
               │           │          │                │
               │           ▼          ▼                │
               │  ┌──────────────┐  ┌────────────────┐ │
               │  │  ĐÃ KHÓA    │  │  ĐÃ XÓA       │ │
               │  │ (IS_ACTIVE=0)│  │                │ │
               │  │              │  │                │ │
               │  │ ✗ Ko Update  │  │                │ │
               │  │ ✗ Ko Delete  │  │                │ │
               └──┤              │  └────────────────┘ │
                  └──────┬───────┘                     │
                         └─────────────────────────────┘
```

---

## 6. Luồng xử lý chi tiết từng API

### 6.1. GET - Lấy danh sách tài liệu scan

**Cách gọi**: `GET api/EmrDocumentScaned/Get?TREATMENT_CODE__EXACT=TRT001&IS_ACTIVE=1`

**Tham số filter**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `TREATMENT_CODE__EXACT` | Lọc theo mã đợt điều trị | `?TREATMENT_CODE__EXACT=TRT001` |
| `TREATMENT_ID` | Lọc theo ID đợt điều trị | `?TREATMENT_ID=100` |
| `KEY_WORD` | Tìm toàn văn (4 fields) | `?KEY_WORD=xet_nghiem` |
| `IS_ACTIVE` | Lọc trạng thái | `?IS_ACTIVE=1` |
| `ID` / `IDs` | Lọc theo ID | `?ID=5` |
| `ORDER_FIELD` / `ORDER_DIRECTION` | Sắp xếp | `?ORDER_FIELD=CREATE_TIME&ORDER_DIRECTION=DESC` |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=20` |

---

### 6.2. SCAN BY TREATMENT - Quét file từ FSS (API ĐẶC BIỆT)

**Mục đích**: Kết nối đến FSS, tìm tất cả file PDF của 1 đợt điều trị, và tự tạo bản ghi cho những file **chưa được theo dõi**.

**Cách gọi**: `POST api/EmrDocumentScaned/ScanByTreatment` với body `{ "ApiData": "TRT001" }`

**Nói đơn giản**: Giống như bạn bấm nút "Quét thư mục" - hệ thống sẽ vào thư mục của đợt điều trị trên FSS, tìm tất cả file PDF, và tạo bản ghi cho những file mới chưa có trong database.

**Đặc điểm**:
- **Idempotent**: File đã được theo dõi sẽ bị bỏ qua (không tạo trùng)
- **Chỉ lấy PDF**: Bỏ qua các file không phải .pdf
- **Kiểm tra cả EMR_DOCUMENT**: Nếu file đã có trong bảng EMR_DOCUMENT → cũng bỏ qua

```
Client          Controller       ManagerCtn    Manager       ScanFactory    ScanBhvrEv          Validation       DAO            FSS            Database
  │                 │                │             │              │              │                    │              │              │              │
  │ POST            │                │             │              │              │                    │              │              │              │
  │ /ScanByTreatment│                │             │              │              │                    │              │              │              │
  │ {"TRT001"}      │                │             │              │              │                    │              │              │              │
  │────────────────>│───────────────>│────────────>│─────────────>│              │                    │              │              │              │
  │                 │                │             │  Scan()      │              │                    │              │              │              │
  │                 │                │             │─────────────>│              │                    │              │              │              │
  │                 │                │             │              │  ScanBhvrEv  │                    │              │              │              │
  │                 │                │             │              │<─────────────│                    │              │              │              │
  │                 │                │             │              │──────────────────────────────────>│              │              │              │
  │                 │                │             │              │              │                    │              │              │              │
  │                 │                │             │              │              │ BƯỚC 1: KIỂM TRA TREATMENT        │              │              │
  │                 │                │             │              │              │ ───────────────────>│              │              │              │
  │                 │                │             │              │              │   ✓ Treatment tồn tại              │              │              │
  │                 │                │             │              │              │                    │              │              │              │
  │                 │                │             │              │              │ BƯỚC 2: LẤY BẢN GHI SCAN ĐÃ CÓ   │              │              │
  │                 │                │             │              │              │ ──────────────────────────────────>│              │              │
  │                 │                │             │              │              │                    │              │ SELECT WHERE │              │
  │                 │                │             │              │              │                    │              │ TREATMENT_   │              │
  │                 │                │             │              │              │                    │              │ CODE=TRT001  │              │
  │                 │                │             │              │              │                    │              │─────────────>│              │
  │                 │                │             │              │              │   existingScans    │              │              │              │
  │                 │                │             │              │              │ <──────────────────────────────────│              │              │
  │                 │                │             │              │              │                    │              │              │              │
  │                 │                │             │              │              │ BƯỚC 3: LẤY DOCUMENT ĐÃ CÓ        │              │              │
  │                 │                │             │              │              │ (để tránh trùng với EMR_DOCUMENT)  │              │              │
  │                 │                │             │              │              │                    │              │              │              │
  │                 │                │             │              │              │ BƯỚC 4: QUÉT FSS   │              │              │              │
  │                 │                │             │              │              │ ────────────────────────────────────────────────>│              │
  │                 │                │             │              │              │                    │              │ FileScan     │              │
  │                 │                │             │              │              │                    │              │ .GetFile(    │              │
  │                 │                │             │              │              │                    │              │  appCode,    │              │
  │                 │                │             │              │              │                    │              │  "TRT001")   │              │
  │                 │                │             │              │              │                    │              │              │              │
  │                 │                │             │              │              │   List<FileUploadInfo>             │              │              │
  │                 │                │             │              │              │   (Url, OriginalName)              │              │              │
  │                 │                │             │              │              │ <────────────────────────────────────────────────│              │
  │                 │                │             │              │              │                    │              │              │              │
  │                 │                │             │              │              │ BƯỚC 5: LỌC & TẠO BẢN GHI MỚI    │              │              │
  │                 │                │             │              │              │                    │              │              │              │
  │                 │                │             │              │              │   Với mỗi file từ FSS:            │              │              │
  │                 │                │             │              │              │   ├── Chỉ lấy file .pdf            │              │              │
  │                 │                │             │              │              │   ├── Bỏ qua nếu đã có trong      │              │              │
  │                 │                │             │              │              │   │   existingScans                │              │              │
  │                 │                │             │              │              │   ├── Bỏ qua nếu đã có trong      │              │              │
  │                 │                │             │              │              │   │   EMR_DOCUMENT                 │              │              │
  │                 │                │             │              │              │   └── Tạo EMR_DOCUMENT_SCANED     │              │              │
  │                 │                │             │              │              │       {FILE_NAME, URL,             │              │              │
  │                 │                │             │              │              │        TREATMENT_ID/CODE}          │              │              │
  │                 │                │             │              │              │                    │              │              │              │
  │                 │                │             │              │              │ BƯỚC 6: LƯU VÀO DB (nếu có file mới)           │              │
  │                 │                │             │              │              │ ──────────────────────────────────>│              │              │
  │                 │                │             │              │              │                    │              │ INSERT INTO  │              │
  │                 │                │             │              │              │                    │              │─────────────>│              │
  │                 │                │             │              │              │                    │              │  success     │              │
  │                 │                │             │              │              │                    │              │<─────────────│              │
  │                 │                │             │              │              │                    │              │              │              │
  │                 │                │             │              │              │ BƯỚC 7: TRẢ VỀ TẤT CẢ             │              │              │
  │                 │                │             │              │              │ (existing + newly created)         │              │              │
  │                 │                │             │              │              │                    │              │              │              │
  │  ApiResult      │                │             │              │              │                    │              │              │              │
  │  {Data: List<   │                │             │              │              │                    │              │              │              │
  │   SCANED>}      │                │             │              │              │                    │              │              │              │
  │<────────────────│                │             │              │              │                    │              │              │              │
```

---

### 6.3. CREATE - Tạo bản ghi thủ công

**Mục đích**: Tạo thủ công 1 bản ghi tài liệu scan (khi không muốn dùng ScanByTreatment).

**Validation**: Chỉ kiểm tra data not null.

---

### 6.4. UPDATE - Cập nhật thông tin

**Điều kiện**: Bản ghi phải mở khóa (IS_ACTIVE = 1).

**DenyUpdate**: CREATOR, APP_CREATOR, CREATE_TIME không thể sửa.

---

### 6.5. LOCK / UNLOCK

Giống các module khác:
- **Lock**: IS_ACTIVE == 1 → set IS_ACTIVE = 0
- **Unlock**: IS_ACTIVE != 1 → set IS_ACTIVE = 1

---

### 6.6. DELETE - Xóa tài liệu scan

**Cách gọi**: `POST api/EmrDocumentScaned/Delete` với body `{ "ApiData": 123 }`

Controller tạo entity wrapper `{ ID = 123 }` → Manager gọi Truncate.

**Điều kiện**: Bản ghi phải mở khóa.

---

### 6.7. Quartz Scheduler - Quét tự động (chạy ngầm)

**Mục đích**: Tự động quét FSS cho các đợt điều trị chưa được scan.

```
  Quartz Scheduler (chạy định kỳ theo cấu hình EMR.API.Scheduler.ScanDocument)
       │
       ▼
  ScanDocumentJob.Execute()
       │
       │  1. Lấy tối đa 100 EMR_TREATMENT có IS_SCANED != 1
       │  2. Với mỗi treatment:
       │     a. Gọi ScanBehavior (giống ScanByTreatment API)
       │     b. Quét FSS → Tạo bản ghi cho file PDF mới
       │     c. Đánh dấu treatment.IS_SCANED = 1
       │  3. Lặp lại theo lịch
       │
       ▼
  Done (chạy lại sau khoảng thời gian cấu hình)
```

> **Lưu ý**: Mỗi lần chạy xử lý tối đa **100 treatment**. Nếu có hơn 100 chưa scan → lần chạy sau sẽ xử lý tiếp.

---

## 7. Sơ đồ Validation

```
╔══════════════════════════════════════════════════════════════════════╗
║  SCAN BY TREATMENT                                                   ║
║    ✓ Treatment code tồn tại (EmrTreatmentCheckVerifyCode)            ║
║        ▼                                                             ║
║    ✅ OK → Quét FSS → Tạo bản ghi cho file .pdf mới                  ║
╠══════════════════════════════════════════════════════════════════════╣
║  CREATE                                                              ║
║    ✓ Data not null           (CheckVerifyValidData)                  ║
║        ▼                                                             ║
║    ✅ OK → INSERT                                                     ║
╠══════════════════════════════════════════════════════════════════════╣
║  UPDATE                                                              ║
║    ✓ Bản ghi tồn tại        (CheckVerifyId)                         ║
║    ✓ Data not null           (CheckVerifyValidData)                  ║
║    ✓ IS_ACTIVE == 1          (CheckVerifyIsUnlock)                   ║
║        ▼                                                             ║
║    ✅ OK → UPDATE (DenyUpdate: CREATOR, APP_CREATOR, CREATE_TIME)     ║
╠══════════════════════════════════════════════════════════════════════╣
║  LOCK: ✓ tồn tại + IS_ACTIVE == 1 → IS_ACTIVE = 0                  ║
║  UNLOCK: ✓ tồn tại + IS_ACTIVE != 1 → IS_ACTIVE = 1                ║
╠══════════════════════════════════════════════════════════════════════╣
║  DELETE (Truncate)                                                   ║
║    ✓ Bản ghi tồn tại                                                ║
║    ✓ IS_ACTIVE == 1                                                  ║
║    ✓ Constraint check (hiện TODO)                                    ║
║        ▼                                                             ║
║    ✅ OK → TRUNCATE                                                   ║
╚══════════════════════════════════════════════════════════════════════╝
```

---

## 8. Bảng tổng hợp API

| # | API | HTTP Method | URI | Gửi lên (Input) | Nhận về (Output) |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrDocumentScaned/Get` | Query string (filter) | `List<EMR_DOCUMENT_SCANED>` |
| 2 | ScanByTreatment | **POST** | `api/EmrDocumentScaned/ScanByTreatment` | JSON: `string` (treatment code) | `List<EMR_DOCUMENT_SCANED>` |
| 3 | Create | **POST** | `api/EmrDocumentScaned/Create` | JSON: `EMR_DOCUMENT_SCANED` | `EMR_DOCUMENT_SCANED` |
| 4 | Update | **POST** | `api/EmrDocumentScaned/Update` | JSON: `EMR_DOCUMENT_SCANED` | `EMR_DOCUMENT_SCANED` |
| 5 | Lock | **POST** | `api/EmrDocumentScaned/Lock` | JSON: `EMR_DOCUMENT_SCANED` (ID) | `EMR_DOCUMENT_SCANED` |
| 6 | Unlock | **POST** | `api/EmrDocumentScaned/Unlock` | JSON: `EMR_DOCUMENT_SCANED` (ID) | `EMR_DOCUMENT_SCANED` |
| 7 | Delete | **POST** | `api/EmrDocumentScaned/Delete` | JSON: `long` (ID) | `true` / `false` |

---

## 9. Ví dụ Request / Response

### 9.1. GET

```
GET api/EmrDocumentScaned/Get?TREATMENT_CODE__EXACT=TRT001&IS_ACTIVE=1
```

Response:
```json
{
  "Success": true,
  "Count": 3,
  "Data": [
    {
      "ID": 1,
      "TREATMENT_ID": 100,
      "TREATMENT_CODE": "TRT001",
      "FILE_NAME": "xet_nghiem_mau.pdf",
      "URL": "/fss/TRT001/xet_nghiem_mau.pdf",
      "NOTE": null,
      "IS_ACTIVE": 1,
      "CREATE_TIME": 1700000000,
      "CREATOR": "system"
    },
    {
      "ID": 2,
      "TREATMENT_ID": 100,
      "TREATMENT_CODE": "TRT001",
      "FILE_NAME": "phieu_kham.pdf",
      "URL": "/fss/TRT001/phieu_kham.pdf",
      "NOTE": "Phiếu khám ban đầu",
      "IS_ACTIVE": 1,
      "CREATE_TIME": 1700001000,
      "CREATOR": "system"
    }
  ]
}
```

### 9.2. SCAN BY TREATMENT

```
POST api/EmrDocumentScaned/ScanByTreatment
Content-Type: application/json
```
```json
{
  "ApiData": "TRT001"
}
```

Response (trả tất cả - cả cũ lẫn mới tạo):
```json
{
  "Success": true,
  "Data": [
    {
      "ID": 1,
      "FILE_NAME": "xet_nghiem_mau.pdf",
      "URL": "/fss/TRT001/xet_nghiem_mau.pdf",
      "TREATMENT_CODE": "TRT001"
    },
    {
      "ID": 2,
      "FILE_NAME": "phieu_kham.pdf",
      "URL": "/fss/TRT001/phieu_kham.pdf",
      "TREATMENT_CODE": "TRT001"
    },
    {
      "ID": 100,
      "FILE_NAME": "ket_qua_xquang.pdf",
      "URL": "/fss/TRT001/ket_qua_xquang.pdf",
      "TREATMENT_CODE": "TRT001"
    }
  ]
}
```

> **Giải thích**: ID 1, 2 đã có sẵn. ID 100 là file mới phát hiện trên FSS → tự tạo bản ghi.

### 9.3. CREATE

```json
{
  "ApiData": {
    "TREATMENT_ID": 100,
    "TREATMENT_CODE": "TRT001",
    "FILE_NAME": "giay_chuyen_vien.pdf",
    "URL": "/fss/TRT001/giay_chuyen_vien.pdf",
    "NOTE": "Giấy chuyển viện từ BV Quận 1"
  }
}
```

### 9.4. UPDATE

```json
{
  "ApiData": {
    "ID": 1,
    "TREATMENT_ID": 100,
    "TREATMENT_CODE": "TRT001",
    "FILE_NAME": "xet_nghiem_mau_v2.pdf",
    "URL": "/fss/TRT001/xet_nghiem_mau.pdf",
    "NOTE": "Đã cập nhật tên file",
    "IS_ACTIVE": 1
  }
}
```

### 9.5. LOCK / UNLOCK / DELETE

```json
// Lock/Unlock
{ "ApiData": { "ID": 1 } }

// Delete
{ "ApiData": 1 }
```

---

## 10. Error Codes

| Bug Code | Ý nghĩa | Khi nào xảy ra? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | Data null |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại hoặc treatment code sai |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Update/Delete bản ghi đã Lock |
| `Common__DuLieuDangMoKhoa` | Dữ liệu đang mở khóa | Cố Unlock bản ghi đã mở |

---

## 11. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: ScanByTreatment là idempotent
Gọi nhiều lần cho cùng 1 treatment code không tạo bản ghi trùng. File đã theo dõi sẽ bị bỏ qua.

### Quy tắc 2: Chỉ quét file PDF
ScanByTreatment chỉ nhận file có extension `.pdf` từ FSS. Các file khác (jpg, docx...) bị bỏ qua.

### Quy tắc 3: Kiểm tra cả EMR_DOCUMENT
Khi scan, ngoài kiểm tra EMR_DOCUMENT_SCANED, hệ thống còn kiểm tra **EMR_DOCUMENT** để tránh theo dõi trùng file đã được xử lý chính thức.

### Quy tắc 4: Auto-scan qua Quartz Scheduler
Ngoài API, hệ thống có job chạy ngầm quét tự động cho treatment chưa scan (IS_SCANED != 1). Mỗi lần xử lý tối đa 100 treatment.

### Quy tắc 5: DenyUpdate fields
CREATOR, APP_CREATOR, CREATE_TIME không thể sửa sau khi tạo.

### Quy tắc 6: Phải mở khóa mới sửa/xóa
Bản ghi đã Lock không thể Update hoặc Delete.

---

## 12. So sánh với các module khác

| Tiêu chí | EmrAttachment | EmrDocumentContent | EmrDocumentScaned |
|-----------|---------------|-------------------|-------------------|
| **Lưu gì** | File đính kèm | Ảnh từng trang tài liệu | **File PDF scan** |
| **Nguồn gốc file** | User upload | PDF split tự động | **Scan giấy tờ** |
| **Tạo bản ghi** | API Create | Nội bộ (PDF split) | **ScanByTreatment** (quét FSS) |
| **Auto-detect** | Không | Không | **Có** (Quartz job) |
| **Liên kết** | EMR_DOCUMENT | EMR_DOCUMENT | **EMR_TREATMENT** |
| **Storage** | FSS | FSS + MongoDB | **FSS** |
| **Chỉ nhận** | Mọi file | Ảnh JPG | **Chỉ PDF** |

---

## 13. Lỗi thường gặp (FAQ)

### Lỗi 1: ScanByTreatment trả rỗng dù FSS có file
**Nguyên nhân**: Treatment code sai, hoặc tất cả file đã được theo dõi (đã có trong DB).
**Cách sửa**: Kiểm tra treatment code đúng chưa, kiểm tra API Get xem có bản ghi nào chưa.

### Lỗi 2: ScanByTreatment không tìm thấy file .docx hoặc .jpg
**Nguyên nhân**: Đây là **by design** - chỉ quét file `.pdf`.
**Cách sửa**: Convert file sang PDF trước khi upload lên FSS.

### Lỗi 3: Quartz job không chạy
**Nguyên nhân**: Cấu hình `EMR.API.Scheduler.ScanDocument` bị tắt hoặc sai.
**Cách sửa**: Kiểm tra AppSettings, đảm bảo cấu hình scheduler đúng.

### Lỗi 4: Treatment đã scan nhưng có file mới trên FSS
**Nguyên nhân**: Sau khi auto-scan đánh dấu `IS_SCANED = 1`, file mới upload lên FSS sẽ không được auto-scan nữa.
**Cách sửa**: Gọi API `ScanByTreatment` thủ công để quét lại.

### Lỗi 5: File trùng giữa EMR_DOCUMENT và EMR_DOCUMENT_SCANED
**Nguyên nhân**: Không xảy ra - ScanByTreatment đã kiểm tra cả 2 bảng trước khi tạo.
**Cách sửa**: Không cần sửa, đây là cơ chế tự động.

---

## 14. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrDocumentScanedController.cs            # Create, Update, Lock, Unlock, Delete, ScanByTreatment
  └── EmrDocumentScanedControllerGet.cs         # Get

EMR.BusinessManager/
  ├── Manager/EmrDocumentScanedManager.cs       # Create, Update, Lock, Unlock, Delete, Scan
  └── EmrDocumentScanedBO/EmrDocumentScaned/    # Khác path: EmrDocumentScanedBO (không phải DocumentBO)
      ├── Scan/
      │   ├── EmrDocumentScanedScanFactory.cs
      │   └── EmrDocumentScanedBehaviorEv.cs    # Logic quét FSS + tạo bản ghi
      ├── Create/
      │   ├── EmrDocumentScanedCreateFactory.cs
      │   ├── EmrDocumentScanedCreateBehaviorEv.cs
      │   └── EmrDocumentScanedCreateBehaviorListEv.cs
      ├── Update/
      │   ├── EmrDocumentScanedUpdateFactory.cs
      │   ├── EmrDocumentScanedUpdateBehaviorEv.cs
      │   └── EmrDocumentScanedUpdateBehaviorListEv.cs
      ├── Delete/
      │   ├── EmrDocumentScanedDeleteFactory.cs
      │   ├── EmrDocumentScanedDeleteBehaviorEv.cs
      │   └── EmrDocumentScanedDeleteBehaviorListEv.cs
      ├── Truncate/
      │   ├── EmrDocumentScanedTruncateFactory.cs
      │   ├── EmrDocumentScanedTruncateBehaviorEv.cs
      │   ├── EmrDocumentScanedTruncateBehaviorId.cs
      │   ├── EmrDocumentScanedTruncateBehaviorListEv.cs
      │   └── EmrDocumentScanedTruncateBehaviorListId.cs
      └── ChangeLock/
          ├── Lock/    # LockFactory, LockBehaviorEv, LockBehaviorId
          └── Unlock/  # UnlockFactory, UnlockBehaviorEv, UnlockBehaviorId

EMR.GetManager/
  ├── Manager/EmrDocumentScanedGetManager.cs
  └── GetEmrDocumentScanedBO/EmrDocumentScaned/Ev/
      ├── EmrDocumentScanedFilterQuery.cs
      ├── EmrDocumentScanedGetBehaviorFactory.cs
      ├── EmrDocumentScanedGetBehaviorFilterQuery.cs
      ├── EmrDocumentScanedGetBehaviorId.cs
      └── EmrDocumentScanedGetBehaviorListId.cs

EMR.CheckBusiness/EmrDocumentScaned/
  ├── EmrDocumentScanedCheckVerifyValidData.cs  # Not null check
  ├── EmrDocumentScanedCheckVerifyId.cs
  ├── EmrDocumentScanedCheckVerifyCode.cs       # Lookup by treatment code (cho Scan)
  ├── EmrDocumentScanedCheckVerifyIsLock.cs
  ├── EmrDocumentScanedCheckVerifyIsUnlock.cs
  └── EmrDocumentScanedCheckVerifyConstraint.cs # (TODO)

EMR.DAO/EmrDocumentScaned/
  ├── EmrDocumentScanedDAO.cs
  ├── EmrDocumentScanedCreate.cs
  ├── EmrDocumentScanedUpdate.cs
  ├── EmrDocumentScanedGet.cs
  ├── EmrDocumentScanedDelete.cs
  ├── EmrDocumentScanedTruncate.cs
  └── EmrDocumentScanedCheck.cs

EMR.QuartzScheduler/EmrDocumentScaned/
  ├── ScanDocumentJob.cs                        # Job quét tự động
  └── ScanDocumentTrigger.cs                    # Lịch chạy job

EMR.DAO/StagingObject/EmrDocumentScanedSO_Full.cs
EMR.EFMODEL/DataModels/EMR_DOCUMENT_SCANED.cs
EMR.Filter/EmrDocumentScanedFilter.cs
EMR.URI/EmrDocumentScaned.cs
```
