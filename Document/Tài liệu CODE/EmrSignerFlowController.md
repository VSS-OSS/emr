# Tài Liệu Nghiệp Vụ - EmrSignerFlowController

## Quản lý luồng ký - gán người ký vào luồng (Signer Flow) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_SIGNER_FLOW** là bảng **liên kết** giữa **người ký** (EMR_SIGNER) và **luồng ký** (EMR_FLOW). Nói đơn giản: bảng này trả lời câu hỏi **"Luồng ký này có những ai tham gia ký?"**.

> **Ví dụ dễ hiểu**: Giống như "danh sách thành viên trong nhóm". Một luồng ký "Bệnh án nội khoa" cần 3 người: BS điều trị → Trưởng khoa → Bệnh nhân. Mỗi dòng trong EMR_SIGNER_FLOW là **1 mối liên kết** "người ký X thuộc luồng Y".

```
  Luồng "BA Nội khoa" (EMR_FLOW, ID=1)
    ├── SignerFlow: SIGNER_ID=1 (bsNguyen) + FLOW_ID=1
    ├── SignerFlow: SIGNER_ID=2 (tkTran)   + FLOW_ID=1
    └── SignerFlow: SIGNER_ID=3 (bnPatient) + FLOW_ID=1

  Luồng "BA Ngoại khoa" (EMR_FLOW, ID=2)
    ├── SignerFlow: SIGNER_ID=1 (bsNguyen) + FLOW_ID=2
    └── SignerFlow: SIGNER_ID=4 (tkLe)     + FLOW_ID=2
```

### Controller này có bao nhiêu API?

Tổng cộng **10 API** (nhiều vì hỗ trợ batch operations):

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách liên kết (EMR_SIGNER_FLOW) |
| | GetView | Lấy danh sách kèm thông tin chi tiết (V_EMR_SIGNER_FLOW) |
| **Tạo mới** | Create | Gán 1 người ký vào 1 luồng |
| | CreateList | Gán nhiều người ký vào luồng cùng lúc |
| **Cập nhật** | Update | Sửa 1 liên kết |
| | UpdateList | Sửa nhiều liên kết |
| **Khóa/Mở** | Lock | Khóa liên kết |
| | Unlock | Mở khóa liên kết |
| **Xóa** | Delete | Xóa 1 liên kết |
| | DeleteList | Xóa nhiều liên kết |

### Điểm đặc biệt

1. **Bảng liên kết (junction table)**: Chỉ có 2 FK nghiệp vụ: `SIGNER_ID` + `FLOW_ID`
2. **Thuộc BusinessBO riêng** (GetBusinessBO): Không phải DocumentBO, RecordBO, PatientBO, hay SignerBO
3. **View phong phú**: V_EMR_SIGNER_FLOW join thêm LOGINNAME, USERNAME, FLOW_CODE, FLOW_NAME, ROOM_CODE, BUSINESS_CODE...
4. **GetView filter rất mạnh**: Lọc theo FLOW_CODE, LOGINNAME, ROOM_CODE, BUSINESS_CODE, ROOM_TYPE_CODE
5. **Batch operations**: Create/Update/Delete đều có version List
6. **EmrSignerFlowGetUtil**: Logic phức tạp tìm luồng ký theo loginname (dùng song song - Task.WaitAll)

---

## 2. Sơ đồ Entity Relationship

```
┌──────────────────────┐       ┌────────────────────────────┐       ┌──────────────────────┐
│  EMR_SIGNER          │       │  EMR_SIGNER_FLOW            │       │  EMR_FLOW            │
│  (Người ký)          │       │  (Liên kết Người-Luồng)     │       │  (Luồng ký)          │
├──────────────────────┤       ├────────────────────────────┤       ├──────────────────────┤
│ PK  ID               │──┐    │ PK  ID                     │    ┌──│ PK  ID               │
│ UQ  LOGINNAME        │  │    │ FK  SIGNER_ID              │    │  │     FLOW_CODE        │
│     USERNAME         │  └──>│ FK  FLOW_ID                │────┘  │     FLOW_NAME        │
│     TITLE            │ 1   N│     IS_ACTIVE              │ N   1│     ...              │
│     DEPARTMENT_CODE  │       │     IS_DELETE              │       └──────────────────────┘
│     SIGN_IMAGE       │       │     GROUP_CODE             │
│     HSM_USER_CODE    │       │     ...audit fields        │
│     ...              │       └────────────────────────────┘
└──────────────────────┘

V_EMR_SIGNER_FLOW (Database View - join 2 bảng):
  = EMR_SIGNER_FLOW + LOGINNAME, USERNAME (từ SIGNER) + FLOW_CODE, FLOW_NAME (từ FLOW)
  + NUM_ORDER, ROOM_CODE, ROOM_NAME, ROOM_TYPE_CODE, BUSINESS_CODE, BUSINESS_NAME

Ví dụ:
  ID=1: SIGNER_ID=1 (bsNguyen) + FLOW_ID=1 ("BA Nội khoa")
  ID=2: SIGNER_ID=2 (tkTran)   + FLOW_ID=1 ("BA Nội khoa")
  ID=3: SIGNER_ID=1 (bsNguyen) + FLOW_ID=2 ("BA Ngoại khoa")
```

---

## 3. Data Model

### 3.1. EMR_SIGNER_FLOW - Bảng liên kết

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng (PK) | Tự động |
| `SIGNER_ID` | `long` | **FK → EMR_SIGNER** (người ký nào) | **Có** (> 0) |
| `FLOW_ID` | `long` | **FK → EMR_FLOW** (luồng ký nào) | **Có** (> 0) |
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = khóa | Mặc định 1 |
| `IS_DELETE` | `short?` | `1` = đã xóa | Mặc định null |
| `GROUP_CODE` | `string` | Mã nhóm | Không |
| `CREATE_TIME` / `MODIFY_TIME` | `long?` | Thời gian | Hệ thống |
| `CREATOR` / `MODIFIER` | `string` | Người tạo/sửa | Hệ thống |
| `APP_CREATOR` / `APP_MODIFIER` | `string` | Ứng dụng | Hệ thống |

> **Chỉ có 2 field nghiệp vụ**: `SIGNER_ID` và `FLOW_ID`. Cả hai đều **bắt buộc > 0**.

### 3.2. V_EMR_SIGNER_FLOW - View (join thêm thông tin)

Tất cả field của EMR_SIGNER_FLOW + thêm:

| Field | Type | Nguồn | Mô tả |
|---|---|---|---|
| `LOGINNAME` | `string` | EMR_SIGNER | Tên đăng nhập người ký |
| `USERNAME` | `string` | EMR_SIGNER | Họ tên |
| `FLOW_CODE` | `string` | EMR_FLOW | Mã luồng ký |
| `FLOW_NAME` | `string` | EMR_FLOW | Tên luồng ký |
| `NUM_ORDER` | `long` | | Thứ tự |
| `ROOM_CODE` | `string` | | Mã phòng |
| `ROOM_NAME` | `string` | | Tên phòng |
| `ROOM_TYPE_CODE` | `string` | | Mã loại phòng |
| `BUSINESS_CODE` | `string` | | Mã nghiệp vụ |
| `BUSINESS_NAME` | `string` | | Tên nghiệp vụ |

---

## 4. Sơ đồ kiến trúc

```
┌─────────────────────────────────────────────────────────────────────┐
│  API LAYER (10 APIs)                                                │
│  ┌──────────────────────────────────────────────────────────────┐   │
│  │  EmrSignerFlowController                                     │   │
│  │  Create, CreateList, Update, UpdateList                      │   │
│  │  Lock, Unlock, Delete, DeleteList                            │   │
│  └──────────────────────────┬───────────────────────────────────┘   │
│  ┌──────────────────────────┴───────────────────────────────────┐   │
│  │  EmrSignerFlowControllerGet: Get, GetView                    │   │
│  └──────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────┘
                  │
                  ▼
┌─────────────────────────────────────────────────────────────────────┐
│  MANAGER → BusinessObject → Factory → Behavior → Validation        │
│                                                                     │
│  GetManager: Get (EMR_SIGNER_FLOW), GetView (V_EMR_SIGNER_FLOW)   │
│  GetBhvrFactory (Ev) + GetViewBhvrFactory (V)                      │
│                                                                     │
│  ┌──────────────────────────────────────────────────────────────┐   │
│  │  EmrSignerFlowGetUtil (Logic nội bộ phức tạp)                │   │
│  │  GetFlowIdByLoginname() - Tìm luồng theo người đăng nhập    │   │
│  │  GetLongDocumentIdNotInFlowByLoginname() - Tìm tài liệu     │   │
│  │  → Dùng Task.WaitAll (chạy song song)                        │   │
│  └──────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────┘
                  │
                  ▼
┌─────────────────────────────────────────────────────────────────────┐
│  DAO: EmrSignerFlowDAO + GetView, GetByCode, ExistsCode            │
└─────────────────────────────────────────────────────────────────────┘
```

---

## 5. Luồng xử lý chi tiết

### 5.1. GET - Lấy danh sách liên kết

**Cách gọi**: `GET api/EmrSignerFlow/Get?FLOW_ID=1&IS_ACTIVE=1`

**Tham số filter (Entity)**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `ID` / `IDs` | Lọc theo ID | `?ID=5` |
| `SIGNER_ID` / `SIGNER_IDs` | Lọc theo người ký | `?SIGNER_ID=1` hoặc `?SIGNER_IDs=1,2,3` |
| `FLOW_ID` / `FLOW_IDs` | Lọc theo luồng | `?FLOW_ID=1` hoặc `?FLOW_IDs=1,2` |
| `IS_ACTIVE` | Lọc trạng thái | `?IS_ACTIVE=1` |
| `KEY_WORD` | Tìm keyword trên CREATOR, MODIFIER | `?KEY_WORD=admin` |
| `ORDER_FIELD` / `ORDER_DIRECTION` | Sắp xếp | |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=50` |

### 5.2. GetView - Lấy danh sách kèm thông tin chi tiết

**Cách gọi**: `GET api/EmrSignerFlow/GetView?FLOW_CODE__EXACT=LUONG_NOI&LOGINNAME__EXACT=bsNguyen`

**Tham số filter bổ sung (View)**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `FLOW_CODE__EXACT` | Lọc chính xác theo mã luồng | `?FLOW_CODE__EXACT=LUONG_NOI` |
| `LOGINNAME__EXACT` | Lọc chính xác theo người ký | `?LOGINNAME__EXACT=bsNguyen` |
| `ROOM_CODE__EXACT` | Lọc theo phòng | `?ROOM_CODE__EXACT=P101` |
| `ROOM_TYPE_CODE__EXACT` | Lọc theo loại phòng | `?ROOM_TYPE_CODE__EXACT=KHAM` |
| `BUSINESS_CODE__EXACT` | Lọc theo nghiệp vụ | `?BUSINESS_CODE__EXACT=NV01` |
| `KEY_WORD` | Tìm trên nhiều field: FLOW_CODE, FLOW_NAME, LOGINNAME, USERNAME, ROOM_CODE, ROOM_NAME, BUSINESS_CODE, BUSINESS_NAME... | |

### 5.3. CREATE / CreateList

```
  VALIDATE:
    ✓ Entity != null
    ✓ SIGNER_ID > 0                    (phải có người ký)
    ✓ FLOW_ID > 0                      (phải có luồng)
       ▼
    ✅ INSERT → Nếu thất bại → Truncate rollback
```

### 5.4. UPDATE / UpdateList

```
  VALIDATE:
    ✓ Bản ghi tồn tại                  (CheckVerifyId)
    ✓ SIGNER_ID > 0, FLOW_ID > 0      (CheckVerifyValidData)
    ✓ IS_ACTIVE == 1                    (CheckVerifyIsUnlock)
       ▼
    ✅ UPDATE → Nếu thất bại → rollback giá trị cũ
```

### 5.5. DELETE / DeleteList

**Delete**: `POST api/EmrSignerFlow/Delete` với `{ "ApiData": 123 }`

**DeleteList**: `POST api/EmrSignerFlow/DeleteList` với `{ "ApiData": [1, 2, 3] }`

> **Lưu ý**: Delete truyền thẳng `param.ApiData` (long/List<long>) xuống Manager, **không tạo entity wrapper**.

---

## 6. Sơ đồ Validation

```
╔══════════════════════════════════════════════════════════════════════════╗
║  CREATE                                                                  ║
║    ✓ Entity != null                                                       ║
║    ✓ SIGNER_ID > 0                    (phải có người ký)                  ║
║    ✓ FLOW_ID > 0                      (phải có luồng ký)                  ║
║        ▼                                                                 ║
║    ✅ OK → INSERT                                                         ║
╠══════════════════════════════════════════════════════════════════════════╣
║  UPDATE                                                                  ║
║    ✓ Bản ghi tồn tại + chưa xóa      (CheckVerifyId)                     ║
║    ✓ SIGNER_ID > 0, FLOW_ID > 0      (CheckVerifyValidData)              ║
║    ✓ IS_ACTIVE == 1                    (CheckVerifyIsUnlock)               ║
║        ▼                                                                 ║
║    ✅ OK → UPDATE                                                         ║
╠══════════════════════════════════════════════════════════════════════════╣
║  LOCK:   ✓ tồn tại + IS_ACTIVE == 1 → IS_ACTIVE = 0                     ║
║  UNLOCK: ✓ tồn tại + IS_ACTIVE == 0 → IS_ACTIVE = 1                     ║
╠══════════════════════════════════════════════════════════════════════════╣
║  DELETE (Truncate)                                                       ║
║    ✓ Bản ghi tồn tại + mở khóa                                           ║
║    ✓ Constraint check                  (TODO - chưa implement)           ║
║        ▼                                                                 ║
║    ✅ OK → TRUNCATE                                                       ║
╚══════════════════════════════════════════════════════════════════════════╝
```

---

## 7. Bảng tổng hợp API

| # | API | HTTP | URI | Input | Output |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrSignerFlow/Get` | Filter query | `List<EMR_SIGNER_FLOW>` |
| 2 | GetView | **GET** | `api/EmrSignerFlow/GetView` | View filter query | `List<V_EMR_SIGNER_FLOW>` |
| 3 | Create | **POST** | `api/EmrSignerFlow/Create` | `EMR_SIGNER_FLOW` | `EMR_SIGNER_FLOW` |
| 4 | CreateList | **POST** | `api/EmrSignerFlow/CreateList` | `List<EMR_SIGNER_FLOW>` | `List<EMR_SIGNER_FLOW>` |
| 5 | Update | **POST** | `api/EmrSignerFlow/Update` | `EMR_SIGNER_FLOW` | `EMR_SIGNER_FLOW` |
| 6 | UpdateList | **POST** | `api/EmrSignerFlow/UpdateList` | `List<EMR_SIGNER_FLOW>` | `List<EMR_SIGNER_FLOW>` |
| 7 | Lock | **POST** | `api/EmrSignerFlow/Lock` | `EMR_SIGNER_FLOW` (ID) | `EMR_SIGNER_FLOW` |
| 8 | Unlock | **POST** | `api/EmrSignerFlow/Unlock` | `EMR_SIGNER_FLOW` (ID) | `EMR_SIGNER_FLOW` |
| 9 | Delete | **POST** | `api/EmrSignerFlow/Delete` | `long` (ID) | `bool` |
| 10 | DeleteList | **POST** | `api/EmrSignerFlow/DeleteList` | `List<long>` | `bool` |

---

## 8. Ví dụ Request / Response

### 8.1. GetView - Xem ai ký trong luồng "Nội khoa"

```
GET api/EmrSignerFlow/GetView?FLOW_CODE__EXACT=LUONG_NOI&IS_ACTIVE=1
```

Response:
```json
{
  "Success": true,
  "Count": 3,
  "Data": [
    {
      "ID": 1,
      "SIGNER_ID": 1,
      "FLOW_ID": 1,
      "LOGINNAME": "bsNguyen",
      "USERNAME": "Nguyễn Văn A",
      "FLOW_CODE": "LUONG_NOI",
      "FLOW_NAME": "Luồng ký BA Nội khoa",
      "NUM_ORDER": 1,
      "ROOM_CODE": "P101",
      "ROOM_NAME": "Phòng khám 101",
      "IS_ACTIVE": 1
    },
    {
      "ID": 2,
      "SIGNER_ID": 2,
      "FLOW_ID": 1,
      "LOGINNAME": "tkTran",
      "USERNAME": "Trần Văn B",
      "FLOW_CODE": "LUONG_NOI",
      "FLOW_NAME": "Luồng ký BA Nội khoa",
      "NUM_ORDER": 2,
      "IS_ACTIVE": 1
    }
  ]
}
```

### 8.2. CREATE - Gán người ký vào luồng

```json
{
  "ApiData": {
    "SIGNER_ID": 3,
    "FLOW_ID": 1
  }
}
```

### 8.3. CreateList - Gán nhiều người ký

```json
{
  "ApiData": [
    { "SIGNER_ID": 1, "FLOW_ID": 2 },
    { "SIGNER_ID": 4, "FLOW_ID": 2 },
    { "SIGNER_ID": 5, "FLOW_ID": 2 }
  ]
}
```

### 8.4. DeleteList - Xóa nhiều liên kết

```json
{ "ApiData": [1, 2, 3] }
```

---

## 9. EmrSignerFlowGetUtil - Logic nội bộ phức tạp

Ngoài API, module này có **EmrSignerFlowGetUtil** - lớp utility chạy **nội bộ** để tìm luồng ký liên quan đến người dùng:

### GetFlowIdByLoginname(loginname)
Tìm tất cả **FLOW_ID** mà người ký `loginname` thuộc về.

### GetLongFlowIdByLoginname(loginname)
Tìm FLOW_ID từ **2 nguồn song song** (Task.WaitAll):
1. **New flows**: Từ EMR_SIGN có `UN_SIGNERS` chứa loginname
2. **Old flows**: Từ V_EMR_SIGNER_FLOW join EMR_SIGN

### GetLongDocumentIdNotInFlowByLoginname(loginname, flowIds)
Tìm **DOCUMENT_ID** mà người ký **KHÔNG** thuộc luồng - **3 query song song**.

> **Đây là logic phức tạp nhất** trong module - dùng **parallel execution** (Task.WaitAll) để tối ưu hiệu năng.

---

## 10. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: SIGNER_ID + FLOW_ID bắt buộc > 0
Cả 2 FK đều **phải có giá trị > 0**. Thiếu 1 → lỗi "Thiếu thông tin bắt buộc".

### Quy tắc 2: Bảng liên kết many-to-many
1 người ký có thể thuộc **nhiều luồng**. 1 luồng có thể có **nhiều người ký**. EmrSignerFlow là bảng trung gian.

### Quy tắc 3: Xóa EmrSigner bị chặn bởi SignerFlow
Nếu người ký đang có SignerFlow tham chiếu → không xóa được EmrSigner (constraint check ở EmrSigner).

### Quy tắc 4: GetView cung cấp thông tin đầy đủ
Dùng `GetView` thay vì `Get` khi cần thông tin chi tiết (LOGINNAME, USERNAME, FLOW_CODE, FLOW_NAME, ROOM...).

### Quy tắc 5: Batch operations
Create/Update/Delete đều hỗ trợ **List** - phù hợp khi cấu hình luồng ký (thêm/xóa nhiều người cùng lúc).

### Quy tắc 6: Constraint check chưa implement
`CheckVerifyConstraint` hiện **rỗng (TODO)**. Truncate không kiểm tra tham chiếu.

### Quy tắc 7: Phải mở khóa mới sửa/xóa
IS_ACTIVE=0 → không Update/Delete được. Phải Unlock trước.

---

## 11. So sánh các module trong hệ thống ký số

| Tiêu chí | EmrSigner | EmrSignerFlow | EmrSign | EmrFlow |
|-----------|----------|--------------|---------|---------|
| **Vai trò** | Danh mục người ký | **Gán người vào luồng** | Chữ ký trên BA | Luồng ký |
| **Kiểu** | Master data | **Junction table** | Transaction | Master data |
| **FK chính** | LOGINNAME (unique) | **SIGNER_ID + FLOW_ID** | DOCUMENT_ID | Không |
| **Batch API** | CreateList | **Create/Update/DeleteList** | Create/Update/DeleteList | Không |
| **View** | Không | **Có** (V_EMR_SIGNER_FLOW) | Có (V_EMR_SIGN) | Không |
| **GetUtil** | Không | **Có** (parallel queries) | Có (EmrSignUtil) | Không |
| **Business Object** | SignerBO | **GetBusinessBO** | DocumentBO | DocumentBO |

---

## 12. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrSignerFlowController.cs              # Create, CreateList, Update, UpdateList, Lock, Unlock, Delete, DeleteList
  └── EmrSignerFlowControllerGet.cs           # Get, GetView

EMR.BusinessManager/
  ├── Manager/EmrSignerFlowManager.cs
  └── DocumentBO/EmrSignerFlow/               # ← DocumentBO
      ├── Create/
      │   ├── EmrSignerFlowCreateFactory.cs
      │   ├── EmrSignerFlowCreateBehaviorEv.cs
      │   └── EmrSignerFlowCreateBehaviorListEv.cs
      ├── Update/
      │   ├── EmrSignerFlowUpdateFactory.cs
      │   ├── EmrSignerFlowUpdateBehaviorEv.cs
      │   └── EmrSignerFlowUpdateBehaviorListEv.cs
      ├── Delete/
      │   ├── EmrSignerFlowDeleteFactory.cs
      │   ├── EmrSignerFlowDeleteBehaviorEv.cs
      │   └── EmrSignerFlowDeleteBehaviorListEv.cs
      ├── Truncate/
      │   ├── EmrSignerFlowTruncateFactory.cs
      │   ├── EmrSignerFlowTruncateBehaviorEv.cs
      │   ├── EmrSignerFlowTruncateBehaviorId.cs
      │   ├── EmrSignerFlowTruncateBehaviorListEv.cs
      │   └── EmrSignerFlowTruncateBehaviorListId.cs
      └── ChangeLock/
          ├── Lock/    # LockFactory, BehaviorEv, BehaviorId
          └── Unlock/  # UnlockFactory, BehaviorEv, BehaviorId

EMR.GetManager/
  ├── Manager/EmrSignerFlowGetManager.cs       # Get + GetView
  ├── GetBusinessBO/EmrSignerFlow/
  │   ├── Ev/                                   # Entity behaviors
  │   │   ├── EmrSignerFlowFilterQuery.cs
  │   │   ├── EmrSignerFlowGetBehaviorFactory.cs
  │   │   ├── EmrSignerFlowGetBehaviorFilterQuery.cs
  │   │   ├── EmrSignerFlowGetBehaviorId.cs
  │   │   └── EmrSignerFlowGetBehaviorListId.cs
  │   └── V/                                    # View behaviors
  │       ├── EmrSignerFlowViewFilterQuery.cs    # Filter phong phú: FLOW_CODE, LOGINNAME, ROOM_CODE...
  │       ├── EmrSignerFlowGetViewBehaviorFactory.cs
  │       ├── EmrSignerFlowGetViewBehaviorFilterQuery.cs
  │       ├── EmrSignerFlowGetViewBehaviorId.cs
  │       └── EmrSignerFlowGetViewBehaviorListId.cs
  └── SqlBO/
      └── EmrSignerFlowGetUtil.cs              # ← Logic phức tạp: parallel queries

EMR.CheckBusiness/EmrSignerFlow/
  ├── EmrSignerFlowCheckVerifyValidData.cs     # SIGNER_ID > 0, FLOW_ID > 0
  ├── EmrSignerFlowCheckVerifyId.cs
  ├── EmrSignerFlowCheckVerifyIsCreator.cs
  ├── EmrSignerFlowCheckVerifyIsLock.cs
  ├── EmrSignerFlowCheckVerifyIsUnlock.cs
  └── EmrSignerFlowCheckVerifyConstraint.cs    # TODO - chưa implement

EMR.DAO/EmrSignerFlow/
  ├── EmrSignerFlowDAO.cs + DAOPlus*.cs
  ├── EmrSignerFlowCreate.cs, Update.cs, Delete.cs, Truncate.cs
  ├── EmrSignerFlowGet.cs, GetView.cs, GetByCode.cs, GetViewById.cs, GetViewByCode.cs
  ├── EmrSignerFlowCheck.cs, CheckExistsCode.cs
  └── EmrSignerFlowGetDicByCode.cs

EMR.DAO/StagingObject/EmrSignerFlowSO.cs
EMR.EFMODEL/DataModels/EMR_SIGNER_FLOW.cs
EMR.EFMODEL/DataModels/V_EMR_SIGNER_FLOW.cs    # View entity
EMR.Filter/EmrSignerFlowFilter.cs               # SIGNER_ID, FLOW_ID, SIGNER_IDs, FLOW_IDs
EMR.Filter/EmrSignerFlowViewFilter.cs           # + FLOW_CODE, LOGINNAME, ROOM_CODE, BUSINESS_CODE, ROOM_TYPE_CODE
EMR.URI/EmrSignerFlow.cs
```
