# Tài Liệu Nghiệp Vụ - EmrVersionController

## Quản lý phiên bản tài liệu (Version) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_VERSION** là bảng lưu **phiên bản** (version/snapshot) của tài liệu bệnh án. Mỗi khi tài liệu (EMR_DOCUMENT) được **ký số**, hệ thống tạo 1 bản ghi EMR_VERSION chứa **URL file đã ký** (PDF, JSON, XML). Nhờ vậy, hệ thống giữ lại **lịch sử các phiên bản** của tài liệu qua từng lần ký.

> **Ví dụ dễ hiểu**: Giống như Google Docs có "Lịch sử phiên bản" - mỗi lần ai đó chỉnh sửa và lưu, hệ thống giữ lại 1 bản snapshot. Trong EMR, mỗi lần bác sĩ **ký số** tài liệu, hệ thống tạo 1 version mới chứa file PDF đã ký. Nếu cần xem lại "phiên bản trước khi trưởng khoa ký", chỉ cần tìm version tương ứng.

### Controller này có bao nhiêu API?

Tổng cộng **5 API** (Delete bị comment out):

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách phiên bản |
| **Tạo mới** | Create | Tạo phiên bản mới (thường do hệ thống tự tạo khi ký) |
| **Cập nhật** | Update | Sửa thông tin phiên bản |
| **Khóa/Mở** | Lock | Khóa phiên bản |
| | Unlock | Mở khóa phiên bản |
| ~~**Xóa**~~ | ~~Delete~~ | ~~Đã bị comment out~~ - Không cho phép xóa version |

### Điểm đặc biệt

1. **API Delete bị COMMENT OUT**: Không cho phép xóa version qua API → đảm bảo **tính toàn vẹn lịch sử ký**
2. **Tạo tự động khi ký**: Version thường được tạo **bởi hệ thống** (EmrSign.SignPdf, EmrTreatment.ApproveSign), không phải client gọi trực tiếp
3. **Entity đơn giản**: Chỉ có DOCUMENT_ID + URL + JSON_URL + XML_URL
4. **Liên kết với EMR_SIGN**: EMR_SIGN.VERSION_ID trỏ đến version → biết "chữ ký này đánh dấu phiên bản nào"
5. **3 format file**: PDF (URL), JSON (JSON_URL), XML (XML_URL)
6. **Thuộc DocumentBO**: Nằm trong DocumentBusinessObject

---

## 2. Sơ đồ Entity Relationship

```
┌──────────────────┐       ┌──────────────────────┐       ┌──────────────────┐
│  EMR_DOCUMENT    │       │  EMR_VERSION          │       │  EMR_SIGN        │
│  (Tài liệu BA)   │       │  (Phiên bản tài liệu)│       │  (Chữ ký số)     │
├──────────────────┤       ├──────────────────────┤       ├──────────────────┤
│ PK  ID           │──┐    │ PK  ID               │──┐    │ PK  ID           │
│     DOCUMENT_NAME│  │    │ FK  DOCUMENT_ID       │  │    │ FK  DOCUMENT_ID  │
│     ...          │  └──>│     URL (PDF)         │  └──>│ FK  VERSION_ID   │
│                  │ 1   N│     JSON_URL          │ 1   N│     SIGN_TIME    │
│                  │       │     XML_URL           │       │     LOGINNAME    │
│                  │       │     IS_ACTIVE         │       │     ...          │
│                  │       │     ...audit fields   │       └──────────────────┘
└──────────────────┘       └──────────────────────┘

Luồng tạo version:
  1. BS ký tài liệu (EmrSign.SignPdf)
  2. Hệ thống tạo EMR_VERSION (chứa URL file đã ký)
  3. Gán VERSION_ID vào EMR_SIGN (chữ ký trỏ đến phiên bản)

Ví dụ:
  EMR_DOCUMENT: "Bệnh án nội khoa" (ID=100)
    ├── VERSION 1: URL="/fss/v1.pdf"  (Phiên bản sau khi BS điều trị ký)
    │     └── EMR_SIGN: bsNguyen ký, VERSION_ID=1
    ├── VERSION 2: URL="/fss/v2.pdf"  (Phiên bản sau khi Trưởng khoa ký)
    │     └── EMR_SIGN: tkTran ký, VERSION_ID=2
    └── VERSION 3: URL="/fss/v3.pdf"  (Phiên bản sau khi BN ký - final)
          └── EMR_SIGN: patient ký, VERSION_ID=3
```

---

## 3. Data Model

### 3.1. EMR_VERSION - Bảng phiên bản

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng (PK) | Tự động |
| `DOCUMENT_ID` | `long` | **FK → EMR_DOCUMENT** (thuộc tài liệu nào) | **Có** (> 0) |
| `URL` | `string` | **Đường dẫn file PDF** trên FSS | **Có** (not empty) |
| `JSON_URL` | `string` | Đường dẫn file JSON | Không |
| `XML_URL` | `string` | Đường dẫn file XML | Không |
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = khóa | Mặc định 1 |
| `IS_DELETE` | `short?` | `1` = đã xóa | Mặc định null |
| `GROUP_CODE` | `string` | Mã nhóm | Không |
| `CREATE_TIME` | `long?` | Thời gian tạo (**không sửa được**) | Hệ thống |
| `MODIFY_TIME` | `long?` | Thời gian sửa cuối | Hệ thống |
| `CREATOR` | `string` | Người tạo (**không sửa được**) | Hệ thống |
| `MODIFIER` | `string` | Người sửa cuối | Hệ thống |
| `APP_CREATOR` | `string` | Ứng dụng tạo (**không sửa được**) | Hệ thống |
| `APP_MODIFIER` | `string` | Ứng dụng sửa cuối | Hệ thống |

> **DenyUpdate**: `CREATOR`, `APP_CREATOR`, `CREATE_TIME` không thể sửa.

---

## 4. Sơ đồ State Machine

```
                  ┌──────────────────────────────────────┐
                  │  TẠO MỚI (thường tự động khi ký số)   │
                  │  API Create (hoặc hệ thống tự tạo)    │
                  └────────────────┬─────────────────────┘
                                   │
                                   ▼
                     ┌───────────────────────────┐
               ┌────>│   MỞ KHÓA (IS_ACTIVE=1)  │<────┐
               │     │                           │     │
               │     │  ✓ Được phép Update       │     │
               │     │  ✓ Được phép Lock         │     │
               │     │  ✗ KHÔNG CÓ API Delete    │     │
               │     └──────────┬────────────────┘     │
               │                │                      │
               │        API Lock│                      │ API Unlock
               │                │                      │
               │                ▼                      │
               │     ┌──────────────┐                  │
               │     │  ĐÃ KHÓA    │                  │
               │     │ (IS_ACTIVE=0)│                  │
               │     │              │                  │
               │     │ ✗ Ko Update  │                  │
               │     │ Phải Unlock  │                  │
               │     │ trước        │                  │
               └─────┤              │                  │
                     └──────┬───────┘                  │
                            └──────────────────────────┘

  ╔═══════════════════════════════════════════════════════════╗
  ║  KHÔNG CÓ API DELETE!                                     ║
  ║  Phiên bản đã tạo → KHÔNG THỂ XÓA qua API               ║
  ║  → Đảm bảo tính toàn vẹn lịch sử ký số                  ║
  ╚═══════════════════════════════════════════════════════════╝
```

---

## 5. Luồng xử lý chi tiết

### 5.1. GET - Lấy danh sách phiên bản

**Cách gọi**: `GET api/EmrVersion/Get?DOCUMENT_ID=100&IS_ACTIVE=1`

**Tham số filter**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `ID` / `IDs` | Lọc theo ID | `?ID=5` |
| `DOCUMENT_ID` | **Lọc theo tài liệu** | `?DOCUMENT_ID=100` |
| `DOCUMENT_IDs` | Lọc theo nhiều tài liệu | `?DOCUMENT_IDs=100,200,300` |
| `IS_ACTIVE` | Lọc trạng thái | `?IS_ACTIVE=1` |
| `CREATOR` / `MODIFIER` | Lọc theo người tạo/sửa | `?CREATOR=system` |
| `CREATE_TIME_FROM` / `CREATE_TIME_TO` | Khoảng thời gian | |
| `ORDER_FIELD` / `ORDER_DIRECTION` | Sắp xếp | `?ORDER_FIELD=CREATE_TIME&ORDER_DIRECTION=DESC` |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=20` |

### 5.2. CREATE - Tạo phiên bản mới

**Cách gọi**: `POST api/EmrVersion/Create`

```
  VALIDATE:
    ✓ Entity != null
    ✓ DOCUMENT_ID > 0                   (phải thuộc 1 tài liệu)
    ✓ URL not empty                     (phải có đường dẫn file)
       ▼
    ✅ INSERT → Nếu thất bại → Truncate rollback
```

> **Thực tế**: API Create thường được gọi **bởi hệ thống nội bộ** (EmrSign.SignPdf, EmrTreatment.ApproveSign), không phải client trực tiếp. Khi ký số, hệ thống upload file đã ký lên FSS → lấy URL → tạo EMR_VERSION.

### 5.3. UPDATE - Sửa phiên bản

```
  VALIDATE:
    ✓ Bản ghi tồn tại                  (CheckVerifyId)
    ✓ DOCUMENT_ID > 0, URL not empty   (CheckVerifyValidData)
    ✓ IS_ACTIVE == 1                    (CheckVerifyIsUnlock)
       ▼
    ✅ UPDATE → Nếu thất bại → rollback giá trị cũ
```

### 5.4. LOCK / UNLOCK

- **Lock**: tồn tại + IS_ACTIVE == 1 → IS_ACTIVE = 0
- **Unlock**: tồn tại + IS_ACTIVE == 0 → IS_ACTIVE = 1

### 5.5. DELETE - BỊ COMMENT OUT

API Delete **đã bị vô hiệu hóa** (code bị comment trong Controller). Lý do: phiên bản tài liệu liên kết chặt với chữ ký số (EMR_SIGN.VERSION_ID) → xóa version sẽ phá vỡ tính toàn vẹn lịch sử ký.

---

## 6. Sơ đồ Validation

```
╔══════════════════════════════════════════════════════════════════════════╗
║  CREATE                                                                  ║
║    ✓ Entity != null                                                       ║
║    ✓ DOCUMENT_ID > 0                   (phải thuộc tài liệu)              ║
║    ✓ URL not empty                     (phải có đường dẫn file)            ║
║        ▼                                                                 ║
║    ✅ OK → INSERT                                                         ║
╠══════════════════════════════════════════════════════════════════════════╣
║  UPDATE                                                                  ║
║    ✓ Bản ghi tồn tại                  (CheckVerifyId)                     ║
║    ✓ DOCUMENT_ID > 0, URL not empty    (CheckVerifyValidData)              ║
║    ✓ IS_ACTIVE == 1                    (CheckVerifyIsUnlock)               ║
║        ▼                                                                 ║
║    ✅ OK → UPDATE (DenyUpdate: CREATOR, APP_CREATOR, CREATE_TIME)          ║
╠══════════════════════════════════════════════════════════════════════════╣
║  LOCK:    ✓ tồn tại + IS_ACTIVE == 1 → IS_ACTIVE = 0                     ║
║  UNLOCK:  ✓ tồn tại + IS_ACTIVE == 0 → IS_ACTIVE = 1                     ║
╠══════════════════════════════════════════════════════════════════════════╣
║  DELETE:  ❌ BỊ COMMENT OUT - KHÔNG CÓ API XÓA                            ║
╚══════════════════════════════════════════════════════════════════════════╝
```

---

## 7. Bảng tổng hợp API

| # | API | HTTP | URI | Input | Output | Trạng thái |
|---|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrVersion/Get` | Filter query | `List<EMR_VERSION>` | **Hoạt động** |
| 2 | Create | **POST** | `api/EmrVersion/Create` | `EMR_VERSION` | `EMR_VERSION` | **Hoạt động** |
| 3 | Update | **POST** | `api/EmrVersion/Update` | `EMR_VERSION` | `EMR_VERSION` | **Hoạt động** |
| 4 | Lock | **POST** | `api/EmrVersion/Lock` | `EMR_VERSION` (ID) | `EMR_VERSION` | **Hoạt động** |
| 5 | Unlock | **POST** | `api/EmrVersion/Unlock` | `EMR_VERSION` (ID) | `EMR_VERSION` | **Hoạt động** |
| 6 | ~~Delete~~ | ~~POST~~ | ~~`api/EmrVersion/Delete`~~ | ~~`long`~~ | ~~`bool`~~ | **Comment out** |

---

## 8. Ví dụ Request / Response

### 8.1. GET - Lấy tất cả phiên bản của 1 tài liệu

```
GET api/EmrVersion/Get?DOCUMENT_ID=100&ORDER_FIELD=CREATE_TIME&ORDER_DIRECTION=ASC
```

Response:
```json
{
  "Success": true,
  "Count": 3,
  "Data": [
    {
      "ID": 1,
      "DOCUMENT_ID": 100,
      "URL": "/fss/emr/2024/01/ba_noi_v1_signed.pdf",
      "JSON_URL": "/fss/emr/2024/01/ba_noi_v1.json",
      "XML_URL": null,
      "IS_ACTIVE": 1,
      "CREATE_TIME": 20240115143000,
      "CREATOR": "system"
    },
    {
      "ID": 2,
      "DOCUMENT_ID": 100,
      "URL": "/fss/emr/2024/01/ba_noi_v2_signed.pdf",
      "JSON_URL": "/fss/emr/2024/01/ba_noi_v2.json",
      "XML_URL": null,
      "IS_ACTIVE": 1,
      "CREATE_TIME": 20240115150000,
      "CREATOR": "system"
    },
    {
      "ID": 3,
      "DOCUMENT_ID": 100,
      "URL": "/fss/emr/2024/01/ba_noi_v3_final.pdf",
      "JSON_URL": "/fss/emr/2024/01/ba_noi_v3.json",
      "XML_URL": "/fss/emr/2024/01/ba_noi_v3.xml",
      "IS_ACTIVE": 1,
      "CREATE_TIME": 20240115160000,
      "CREATOR": "system"
    }
  ]
}
```

**Đọc kết quả**: Tài liệu ID=100 có 3 phiên bản:
1. v1: Sau khi BS điều trị ký (14:30)
2. v2: Sau khi Trưởng khoa ký (15:00)
3. v3: Sau khi BN ký - **phiên bản cuối** (16:00), có cả XML

### 8.2. CREATE

```json
{
  "ApiData": {
    "DOCUMENT_ID": 100,
    "URL": "/fss/emr/2024/01/ba_noi_v4.pdf",
    "JSON_URL": "/fss/emr/2024/01/ba_noi_v4.json"
  }
}
```

---

## 9. Error Codes

| Bug Code | Ý nghĩa | Khi nào? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | DOCUMENT_ID <= 0 hoặc URL rỗng |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Update bản ghi đã Lock |
| `Common__DuLieuDangMoKhoa` | Dữ liệu đang mở khóa | Cố Unlock bản ghi đã mở |

---

## 10. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: DOCUMENT_ID + URL bắt buộc
Mỗi version phải thuộc **1 tài liệu** (DOCUMENT_ID > 0) và phải có **đường dẫn file** (URL not empty).

### Quy tắc 2: Không có API Delete
API Delete **bị comment out** - không cho phép xóa version qua API. Đảm bảo tính toàn vẹn lịch sử ký số.

### Quy tắc 3: Tạo tự động khi ký số
Version thường được tạo **bởi hệ thống nội bộ**:
- `EmrSign.SignPdf` → tạo version khi ký từng tài liệu
- `EmrTreatment.ApproveSign` → tạo version khi ký duyệt hồ sơ

### Quy tắc 4: 3 format file
- `URL` - File PDF đã ký (bắt buộc)
- `JSON_URL` - File JSON (tùy chọn)
- `XML_URL` - File XML (tùy chọn, dùng cho BHYT)

### Quy tắc 5: Liên kết với EMR_SIGN
Khi ký số, hệ thống: tạo VERSION → gán `VERSION_ID` vào EMR_SIGN. Nhờ vậy biết "chữ ký này đánh dấu phiên bản nào".

### Quy tắc 6: DenyUpdate fields
`CREATOR`, `APP_CREATOR`, `CREATE_TIME` không thể sửa.

### Quy tắc 7: Thuộc DocumentBO
Module nằm trong **DocumentBusinessObject** - cùng nhóm với EmrAttachment, EmrSign...

---

## 11. Mối quan hệ trong hệ thống

```
  EMR_TREATMENT (Đợt điều trị)
       │
       │ 1:N
       ▼
  EMR_DOCUMENT (Tài liệu)
       │
       ├─── 1:N ───→ EMR_VERSION (Phiên bản)  ← MODULE NÀY
       │                   │
       │                   │ 1:N
       │                   ▼
       └─── 1:N ───→ EMR_SIGN (Chữ ký)
                      VERSION_ID → trỏ đến version cụ thể

  Luồng ký số:
  1. Tài liệu chưa ký (chưa có version)
  2. BS ký → tạo Version 1 → EMR_SIGN.VERSION_ID = 1
  3. TK ký → tạo Version 2 → EMR_SIGN.VERSION_ID = 2
  4. BN ký → tạo Version 3 (final) → EMR_SIGN.VERSION_ID = 3
```

---

## 12. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrVersionController.cs              # Create, Update, Lock, Unlock (Delete comment out)
  └── EmrVersionControllerGet.cs           # Get

EMR.BusinessManager/
  ├── Manager/EmrVersionManager.cs
  └── DocumentBO/EmrVersion/               # ← DocumentBO
      ├── Create/
      │   ├── EmrVersionCreateFactory.cs
      │   ├── EmrVersionCreateBehaviorEv.cs
      │   └── EmrVersionCreateBehaviorListEv.cs
      ├── Update/
      │   ├── EmrVersionUpdateFactory.cs
      │   ├── EmrVersionUpdateBehaviorEv.cs
      │   └── EmrVersionUpdateBehaviorListEv.cs
      ├── Delete/
      │   ├── EmrVersionDeleteFactory.cs
      │   ├── EmrVersionDeleteBehaviorEv.cs
      │   └── EmrVersionDeleteBehaviorListEv.cs
      ├── Truncate/
      │   ├── EmrVersionTruncateFactory.cs
      │   ├── EmrVersionTruncateBehaviorEv.cs
      │   ├── EmrVersionTruncateBehaviorId.cs
      │   ├── EmrVersionTruncateBehaviorListEv.cs
      │   └── EmrVersionTruncateBehaviorListId.cs
      └── ChangeLock/
          ├── Lock/    # LockFactory, BehaviorEv, BehaviorId
          └── Unlock/  # UnlockFactory, BehaviorEv, BehaviorId

EMR.GetManager/
  ├── Manager/EmrVersionGetManager.cs
  └── GetDocumentBO/EmrVersion/Ev/
      ├── EmrVersionFilterQuery.cs              # DOCUMENT_ID, DOCUMENT_IDs
      ├── EmrVersionGetBehaviorFactory.cs
      ├── EmrVersionGetBehaviorFilterQuery.cs
      ├── EmrVersionGetBehaviorId.cs
      └── EmrVersionGetBehaviorListId.cs

EMR.CheckBusiness/EmrVersion/
  ├── EmrVersionCheckVerifyValidData.cs    # DOCUMENT_ID > 0, URL not empty
  ├── EmrVersionCheckVerifyId.cs
  ├── EmrVersionCheckVerifyIsLock.cs
  ├── EmrVersionCheckVerifyIsUnlock.cs
  └── EmrVersionCheckVerifyConstraint.cs   # TODO

EMR.DAO/EmrVersion/
  ├── EmrVersionDAO.cs + DAOPlus*.cs
  ├── EmrVersionCreate.cs, Update.cs, Delete.cs, Truncate.cs
  ├── EmrVersionGet.cs, GetView.cs, GetByCode.cs, GetViewById.cs
  ├── EmrVersionCheck.cs, CheckExistsCode.cs
  └── EmrVersionGetDicByCode.cs

EMR.DAO/StagingObject/EmrVersionSO.cs, EmrVersionSO_Full.cs
EMR.EFMODEL/DataModels/EMR_VERSION.cs
EMR.Filter/EmrVersionFilter.cs             # DOCUMENT_ID, DOCUMENT_IDs
EMR.Filter/EmrVersionViewFilter.cs
EMR.URI/EmrVersion.cs
```
