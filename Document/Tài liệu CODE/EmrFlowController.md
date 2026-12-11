# Tài Liệu Nghiệp Vụ - EmrFlowController

## Quản lý luồng xử lý (Flow) trong hệ thống bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_FLOW** quản lý **các bước (luồng xử lý)** trong 1 nghiệp vụ (EMR_BUSINESS). Mỗi Flow đại diện cho 1 bước trong quy trình, có thứ tự (NUM_ORDER), phòng thực hiện, và danh sách người ký.

> **Ví dụ dễ hiểu**: Nghiệp vụ "Khám nội trú" có 3 bước:
> - Bước 1 (NUM_ORDER=1): "Tiếp nhận" - Phòng 101 - Người ký: Nhân viên A
> - Bước 2 (NUM_ORDER=2): "Khám bệnh" - Phòng 201 - Người ký: Bs. Nguyễn
> - Bước 3 (NUM_ORDER=3): "Ký duyệt" - Không chỉ định phòng - Người ký: Bs. Trần, Bs. Lê
>
> Mỗi bước ở trên là 1 bản ghi EMR_FLOW.

### Controller này có bao nhiêu API?

Tổng cộng **12 API**, nhiều nhất trong các controller:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách flow (filter, keyword, phân trang) |
| | GetView | Lấy danh sách flow từ View (có thêm thông tin Business) |
| **Tạo** | Create | Tạo 1 flow |
| | CreateTemp | Tạo flow + **tự copy người ký** từ flow tạm |
| | CreateList | Tạo **nhiều** flow cùng lúc (batch) |
| **Sửa** | Update | Sửa 1 flow |
| | UpdateTemp | Sửa flow + **thêm người ký** từ flow tạm |
| | UpdateList | Sửa **nhiều** flow cùng lúc (batch) |
| **Khóa** | Lock | Khóa flow |
| | Unlock | Mở khóa flow |
| **Xóa** | Delete | Xóa 1 flow |
| | DeleteList | Xóa **nhiều** flow cùng lúc (batch) |

### Điểm đặc biệt

1. **12 API** - controller có nhiều API nhất, hỗ trợ đầy đủ single + batch + temp
2. **CreateTemp / UpdateTemp**: Tạo/sửa flow kèm tự động copy người ký từ flow tạm (`EmrFlowTempSDO`)
3. **Batch operations**: CreateList, UpdateList, DeleteList cho xử lý hàng loạt
4. **GetView**: Đọc từ V_EMR_FLOW (view có thêm BUSINESS_CODE, BUSINESS_NAME)
5. **NUM_ORDER unique per BUSINESS**: Thứ tự bước phải duy nhất trong cùng 1 nghiệp vụ
6. **Constraint check**: Không cho xóa cứng flow đang có EMR_SIGNER_FLOW hoặc EMR_SIGN — từ việc 34483, API Delete chuyển sang **xóa mềm** (IS_DELETE = 1, IS_ACTIVE = 0) cho flow này thay vì báo lỗi (mục 5.8)
7. **Signing permission validation**: Kiểm tra quyền ký phức tạp (phòng, loại phòng, ký song song)

---

## 2. Sơ đồ Entity Relationship

```
┌──────────────────┐       ┌──────────────────────┐       ┌─────────────────────┐
│  EMR_BUSINESS    │       │   EMR_FLOW           │       │  EMR_SIGNER_FLOW    │
│  (Nghiệp vụ)    │       │   (Bước xử lý)       │       │  (Người ký - Flow)  │
├──────────────────┤       ├──────────────────────┤       ├─────────────────────┤
│ PK  ID           │──┐    │ PK  ID               │──┐    │ PK  ID              │
│     BUSINESS_CODE│  │    │ FK  BUSINESS_ID      │  │    │ FK  FLOW_ID         │
│     BUSINESS_NAME│  │    │     FLOW_CODE        │  │    │ FK  SIGNER_ID       │
│                  │  └──>│     FLOW_NAME         │  └──>│     IS_ACTIVE       │
│                  │ 1   N│     NUM_ORDER         │ 1   N│                     │
│                  │       │     ROOM_CODE        │       │                     │
│                  │       │     ROOM_NAME        │       └─────────────────────┘
│                  │       │     ROOM_TYPE_CODE   │
│                  │       │     IS_TEMP          │       ┌─────────────────────┐
│                  │       │     IS_ACTIVE        │       │  EMR_SIGN           │
│                  │       │                      │──┐    │  (Lượt ký)          │
│                  │       │                      │  └──>├─────────────────────┤
│                  │       │                      │ 1   N│ FK  FLOW_ID         │
│                  │       │                      │       │     ...             │
└──────────────────┘       └──────────────────────┘       └─────────────────────┘

Quan hệ:
  1 Nghiệp vụ ──(có nhiều)──> Flow (bước) ──(có nhiều)──> Người ký
                                            ──(có nhiều)──> Lượt ký (EMR_SIGN)

V_EMR_FLOW (Database View) = EMR_FLOW + BUSINESS_CODE + BUSINESS_NAME (join từ EMR_BUSINESS)
```

---

## 3. Data Model

### 3.1. EMR_FLOW - Bảng luồng xử lý

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng | Tự động |
| `FLOW_CODE` | `string` | Mã luồng | **Có** |
| `FLOW_NAME` | `string` | Tên luồng | **Có** |
| `BUSINESS_ID` | `long` | FK → EMR_BUSINESS (nghiệp vụ cha) | **Có** |
| `NUM_ORDER` | `long` | Thứ tự bước (**unique per BUSINESS_ID**) | **Có** |
| `ROOM_CODE` | `string` | Mã phòng thực hiện | Không |
| `ROOM_NAME` | `string` | Tên phòng | Không |
| `ROOM_TYPE_CODE` | `string` | Mã loại phòng | Không |
| `IS_TEMP` | `short?` | Flow tạm thời? | Không |
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = khóa | Mặc định 1 |
| `IS_DELETE` | `short?` | `1` = đã xóa | Mặc định null |
| `GROUP_CODE` | `string` | Mã nhóm | Không |
| `CREATE_TIME` | `long?` | Thời gian tạo | Hệ thống tự gán |
| `MODIFY_TIME` | `long?` | Thời gian sửa cuối | Hệ thống tự gán |
| `CREATOR` | `string` | Người tạo | Hệ thống tự gán |
| `MODIFIER` | `string` | Người sửa cuối | Hệ thống tự gán |
| `APP_CREATOR` | `string` | Ứng dụng tạo | Hệ thống tự gán |
| `APP_MODIFIER` | `string` | Ứng dụng sửa cuối | Hệ thống tự gán |

### 3.2. V_EMR_FLOW - View (bổ sung thêm thông tin nghiệp vụ)

Gồm tất cả field của EMR_FLOW + 2 field join từ EMR_BUSINESS:

| Field | Type | Mô tả |
|---|---|---|
| `BUSINESS_CODE` | `string` | Mã nghiệp vụ (từ EMR_BUSINESS) |
| `BUSINESS_NAME` | `string` | Tên nghiệp vụ (từ EMR_BUSINESS) |

### 3.3. EmrFlowTempSDO - SDO dùng cho CreateTemp / UpdateTemp

| Field | Type | Mô tả |
|---|---|---|
| `EmrFlow` | `EMR_FLOW` | Entity flow cần tạo/sửa |
| `flowIdTemp` | `long?` | ID flow tạm → copy người ký từ flow này |

> **Giải thích**: Khi `flowIdTemp` có giá trị, hệ thống sẽ lấy tất cả EMR_SIGNER_FLOW của flow tạm đó và tạo mới cho flow đang xử lý. Giúp **copy danh sách người ký** từ template.

### 3.4. EmrFlowFilter - Filter dùng cho Get

| Field | Type | Mô tả |
|---|---|---|
| `FLOW_CODE__EXACT` | `string` | Lọc chính xác theo mã flow |
| `BUSINESS_ID` | `long?` | Lọc theo 1 nghiệp vụ |
| `BUSINESS_IDs` | `List<long>` | Lọc theo nhiều nghiệp vụ |
| `ROOM_CODE__EXACT` | `string` | Lọc theo phòng |
| `ROOM_TYPE_CODE__EXACT` | `string` | Lọc theo loại phòng |
| `NUM_ORDER__EQUAL` | `long?` | Lọc theo thứ tự bước |
| `ID__NOT_EQUAL` | `long?` | Loại trừ 1 ID (dùng cho check trùng) |
| `KEY_WORD` | `string` | Tìm kiếm toàn văn (10 fields) |

**EmrFlowViewFilter** bổ sung thêm:

| Field | Type | Mô tả |
|---|---|---|
| `BUSINESS_CODE__EXACT` | `string` | Lọc theo mã nghiệp vụ |
| `IS_TEMP` | `bool?` | Lọc flow tạm thời |

---

## 4. Sơ đồ State Machine

```
                         ┌──────────────────┐
                         │   TẠO MỚI        │
                         │   (Create /       │
                         │    CreateTemp /   │
                         │    CreateList)    │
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
              │           │          │                │
              │           ▼          ▼                │
              │  ┌──────────────┐  ┌────────────────┐ │
              │  │  ĐÃ KHÓA    │  │  ĐÃ XÓA       │ │
              │  │ (IS_ACTIVE=0)│  │                │ │
              │  │              │  │  Điều kiện:    │ │
              │  │ ✗ Ko Update  │  │  Không có      │ │
              │  │ ✗ Ko Delete  │  │  SIGNER_FLOW   │ │
              │  │              │  │  hoặc SIGN     │ │
              │  │ Phải Unlock  │  │  tham chiếu    │ │
              │  │ trước        │  │  (cho Truncate)│ │
              └──┤              │  └────────────────┘ │
                 └──────┬───────┘                     │
                        └─────────────────────────────┘
```

---

## 5. Luồng xử lý chi tiết từng API

### 5.1. GET - Lấy danh sách flow

**Cách gọi**: `GET api/EmrFlow/Get?BUSINESS_ID=10&ORDER_FIELD=NUM_ORDER&ORDER_DIRECTION=ASC`

### 5.2. GET VIEW - Lấy danh sách flow kèm thông tin nghiệp vụ

**Cách gọi**: `GET api/EmrFlow/GetView?BUSINESS_CODE__EXACT=NOI_TRU&IS_TEMP=false`

> **Khác Get**: GetView trả về `V_EMR_FLOW` (có thêm BUSINESS_CODE, BUSINESS_NAME).

### 5.3. CREATE - Tạo 1 flow

```
  VALIDATE:
    ✓ FLOW_CODE not empty
    ✓ FLOW_NAME not empty
    ✓ NUM_ORDER unique trong cùng BUSINESS_ID
       ▼
    ✅ INSERT → Nếu thất bại → Truncate
```

### 5.4. CREATE TEMP - Tạo flow + copy người ký từ flow tạm (ĐẶC BIỆT)

**Mục đích**: Tạo flow mới và tự động **copy danh sách người ký** từ 1 flow tạm (template).

**Cách gọi**: `POST api/EmrFlow/CreateTemp`

**Nói đơn giản**: Thay vì tạo flow rồi phải gán từng người ký, dùng API này để tạo flow + copy người ký từ flow mẫu trong 1 bước.

```
Client          Controller       Manager       CreateFactory   CreateBhvrSDO    DAO (Flow)     DAO (SignerFlow)   Database
  │                 │                │              │              │                │              │                │
  │ POST            │                │              │              │                │              │                │
  │ /CreateTemp     │                │              │              │                │              │                │
  │ {EmrFlowTempSDO │                │              │              │                │              │                │
  │  EmrFlow: {...} │                │              │              │                │              │                │
  │  flowIdTemp: 99}│                │              │              │                │              │                │
  │────────────────>│───────────────>│─────────────>│              │                │              │                │
  │                 │                │  BhvrSDO     │              │                │              │                │
  │                 │                │<─────────────│              │                │              │                │
  │                 │                │──────────────────────────>│                │              │                │
  │                 │                │              │              │                │              │                │
  │                 │                │              │              │ BƯỚC 1: VALIDATE              │                │
  │                 │                │              │              │  ✓ SDO + EmrFlow not null     │                │
  │                 │                │              │              │  ✓ FLOW_CODE, FLOW_NAME      │                │
  │                 │                │              │              │  ✓ NUM_ORDER unique           │                │
  │                 │                │              │              │                │              │                │
  │                 │                │              │              │ BƯỚC 2: TẠO FLOW              │                │
  │                 │                │              │              │──────────────>│              │                │
  │                 │                │              │              │                │ INSERT FLOW  │                │
  │                 │                │              │              │                │─────────────>│                │
  │                 │                │              │              │  newFlowId     │              │                │
  │                 │                │              │              │<──────────────│              │                │
  │                 │                │              │              │                │              │                │
  │                 │                │              │              │ BƯỚC 3: COPY NGƯỜI KÝ         │                │
  │                 │                │              │              │ (nếu flowIdTemp có giá trị)   │                │
  │                 │                │              │              │                │              │                │
  │                 │                │              │              │ Lấy SignerFlow của flow 99     │                │
  │                 │                │              │              │──────────────────────────────>│                │
  │                 │                │              │              │  List<SIGNER_FLOW> (từ 99)    │                │
  │                 │                │              │              │<──────────────────────────────│                │
  │                 │                │              │              │                │              │                │
  │                 │                │              │              │ Tạo SignerFlow mới cho newFlow │                │
  │                 │                │              │              │ (gán FLOW_ID = newFlowId)      │                │
  │                 │                │              │              │──────────────────────────────>│                │
  │                 │                │              │              │                │              │ INSERT         │
  │                 │                │              │              │                │              │ SIGNER_FLOW(N) │
  │                 │                │              │              │                │              │───────────────>│
  │                 │                │              │              │                │              │  success       │
  │                 │                │              │              │                │              │<───────────────│
  │                 │                │              │              │                │              │                │
  │  ApiResult      │                │              │              │                │              │                │
  │  {EmrFlowTemp   │                │              │              │                │              │                │
  │   SDO}          │                │              │              │                │              │                │
  │<────────────────│                │              │              │                │              │                │
```

### 5.5. CREATE LIST - Tạo nhiều flow (batch)

**Cách gọi**: `POST api/EmrFlow/CreateList` với body `List<EMR_FLOW>`

Validate từng item, tạo hàng loạt. Nếu 1 item fail → **rollback toàn bộ**.

### 5.6. UPDATE / UPDATE TEMP / UPDATE LIST

Giống Create nhưng:
- Kiểm tra bản ghi tồn tại + mở khóa
- **UpdateTemp**: Sửa flow + thêm người ký MỚI từ flow tạm (không xóa người ký cũ, chỉ thêm mới)
- **UpdateList**: Batch update, rollback toàn bộ nếu fail

### 5.7. LOCK / UNLOCK

- **Lock**: IS_ACTIVE == 1 → IS_ACTIVE = 0
- **Unlock**: IS_ACTIVE == 0 → IS_ACTIVE = 1

### 5.8. DELETE - Xóa 1 flow

**Cách gọi**: `POST api/EmrFlow/Delete` với body `{ "ApiData": 123 }`

Delete truyền `long` trực tiếp xuống Manager → Manager gọi Truncate (`EmrFlowTruncateBehaviorId`).

**Từ việc 34483 (11/12/2026)** — `EmrFlowTruncateBehaviorId`:

| Flow | Kết quả |
|---|---|
| Không tồn tại / đang khóa (IS_ACTIVE = 0) | Báo lỗi như cũ (`Common__KXDDDuLieuCanXuLy` / `Common__DuLieuDangBiKhoa`) |
| Không có EMR_SIGNER_FLOW, không có EMR_SIGN tham chiếu | **TRUNCATE** (xóa cứng) như cũ |
| Có EMR_SIGNER_FLOW hoặc EMR_SIGN tham chiếu (`EmrFlowCheckVerifyConstraint` = false) | **Xóa mềm**: `IS_DELETE = 1`, `IS_ACTIVE = 0` (`EmrFlowDAO.Update`), trả `true`. Giữ EMR_SIGNER_FLOW và EMR_SIGN: văn bản đang chờ ký theo flow này vẫn ký tiếp được (`EmrFlowCheckVerifyIsAllowSign` đọc V_EMR_SIGNER_FLOW theo FLOW_ID) |

Flow đã xóa mềm bị ẩn khỏi `Get` / `GetView`: `EmrFlowFilterQuery` và `EmrFlowViewFilterQuery` mặc định thêm điều kiện `IS_DELETE` null hoặc ≠ 1 khi filter **không** có `ID` / `IDs`. Nhờ đó flow đã xóa không hiện ở màn Thứ tự ký, thư viện ký, không được dùng khi tạo văn bản theo BUSINESS_CODE (`GetFlowByBusiness`), và không tính khi kiểm tra trùng NUM_ORDER (`EmrFlowCheckVerifyExistsNumOrder`). Lọc theo `ID` / `IDs` vẫn trả bản ghi đã xóa.

### 5.9. DELETE LIST - Xóa nhiều flow (batch)

**Cách gọi**: `POST api/EmrFlow/DeleteList` với body `{ "ApiData": [1, 2, 3] }`

DeleteList (`EmrFlowTruncateBehaviorListId`) **không đổi** ở việc 34483: vẫn chỉ xóa cứng, flow có tham chiếu thì báo lỗi ràng buộc.

---

## 6. Sơ đồ Validation

```
╔══════════════════════════════════════════════════════════════════════════════╗
║  CREATE / CREATE LIST                                                        ║
║    ✓ FLOW_CODE not empty              (CheckVerifyValidData)                 ║
║    ✓ FLOW_NAME not empty              (CheckVerifyValidData)                 ║
║    ✓ NUM_ORDER unique per BUSINESS_ID (CheckVerifyExistsNumOrder)            ║
║        ▼                                                                     ║
║    ✅ OK → INSERT                                                             ║
╠══════════════════════════════════════════════════════════════════════════════╣
║  CREATE TEMP                                                                 ║
║    ✓ SDO + EmrFlow not null                                                  ║
║    ✓ FLOW_CODE, FLOW_NAME not empty                                          ║
║    ✓ NUM_ORDER unique per BUSINESS_ID                                        ║
║        ▼                                                                     ║
║    ✅ INSERT Flow → Copy SIGNER_FLOW từ flowIdTemp (nếu có)                   ║
╠══════════════════════════════════════════════════════════════════════════════╣
║  UPDATE / UPDATE LIST                                                        ║
║    ✓ Bản ghi tồn tại                 (CheckVerifyId)                         ║
║    ✓ IS_ACTIVE == 1 (mở khóa)        (CheckVerifyIsUnlock)                  ║
║    ✓ NUM_ORDER unique per BUSINESS_ID (CheckVerifyExistsNumOrder)            ║
║        ▼                                                                     ║
║    ✅ OK → UPDATE                                                             ║
╠══════════════════════════════════════════════════════════════════════════════╣
║  UPDATE TEMP                                                                 ║
║    (giống Update) + Thêm SIGNER_FLOW mới từ flowIdTemp                      ║
║    (chỉ thêm người ký CHƯA CÓ, không xóa người ký cũ)                      ║
╠══════════════════════════════════════════════════════════════════════════════╣
║  DELETE / DELETE LIST (Truncate)                                             ║
║    ✓ Bản ghi tồn tại                                                        ║
║    ✓ IS_ACTIVE == 1                                                          ║
║    ✓ Không có EMR_SIGNER_FLOW tham chiếu (CheckVerifyConstraint)            ║
║    ✓ Không có EMR_SIGN tham chiếu        (CheckVerifyConstraint)            ║
║        ▼                                                                     ║
║    ✅ OK → TRUNCATE (xóa cứng)                                               ║
║    (34483) DELETE 1 flow có tham chiếu → XÓA MỀM IS_DELETE=1, IS_ACTIVE=0    ║
╠══════════════════════════════════════════════════════════════════════════════╣
║  LOCK: ✓ tồn tại + IS_ACTIVE == 1 → IS_ACTIVE = 0                          ║
║  UNLOCK: ✓ tồn tại + IS_ACTIVE == 0 → IS_ACTIVE = 1                        ║
╚══════════════════════════════════════════════════════════════════════════════╝
```

---

## 7. Factory Pattern

```
╔══════════════════════════════════════════════════════════════════╗
║  CREATE FACTORY                                                  ║
║  Input ──> Kiểu dữ liệu?                                        ║
║              ├── EMR_FLOW         ──> CreateBehaviorEv            ║
║              ├── List<EMR_FLOW>   ──> CreateBehaviorListEv        ║
║              └── EmrFlowTempSDO   ──> CreateBehaviorSDO           ║
║                                      (tạo + copy người ký)       ║
╠══════════════════════════════════════════════════════════════════╣
║  UPDATE FACTORY                                                  ║
║              ├── EMR_FLOW         ──> UpdateBehaviorEv            ║
║              ├── List<EMR_FLOW>   ──> UpdateBehaviorListEv        ║
║              └── EmrFlowTempSDO   ──> UpdateBehaviorSDO           ║
║                                      (sửa + thêm người ký mới)  ║
╠══════════════════════════════════════════════════════════════════╣
║  DELETE FACTORY                                                  ║
║              ├── EMR_FLOW         ──> DeleteBehaviorEv            ║
║              └── List<EMR_FLOW>   ──> DeleteBehaviorListEv        ║
╠══════════════════════════════════════════════════════════════════╣
║  TRUNCATE FACTORY                                                ║
║              ├── EMR_FLOW         ──> TruncateBehaviorEv          ║
║              ├── long             ──> TruncateBehaviorId          ║
║              ├── List<EMR_FLOW>   ──> TruncateBehaviorListEv      ║
║              └── List<long>       ──> TruncateBehaviorListId      ║
╠══════════════════════════════════════════════════════════════════╣
║  LOCK / UNLOCK FACTORY                                           ║
║              ├── EMR_FLOW ──> Lock/UnlockBehaviorEv               ║
║              └── long     ──> Lock/UnlockBehaviorId               ║
╠══════════════════════════════════════════════════════════════════╣
║  GET BEHAVIOR FACTORY (Ev)                                       ║
║              ├── EmrFlowFilterQuery ──> GetBhvrFilterQuery        ║
║              ├── long               ──> GetBehaviorId             ║
║              ├── string             ──> GetBehaviorCode           ║
║              └── List<long>         ──> GetBehaviorListId         ║
║                                                                  ║
║  GET VIEW BEHAVIOR FACTORY (V)                                   ║
║              ├── EmrFlowViewFilterQuery ──> GetViewBhvrFQ         ║
║              ├── long                  ──> GetViewBhvrId          ║
║              ├── string                ──> GetViewBhvrCode        ║
║              └── List<long>            ──> GetViewBhvrListId      ║
╚══════════════════════════════════════════════════════════════════╝
```

---

## 8. Bảng tổng hợp API

| # | API | HTTP Method | URI | Gửi lên (Input) | Nhận về (Output) |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrFlow/Get` | Query string (filter) | `List<EMR_FLOW>` |
| 2 | GetView | **GET** | `api/EmrFlow/GetView` | Query string (view filter) | `List<V_EMR_FLOW>` |
| 3 | Create | **POST** | `api/EmrFlow/Create` | JSON: `EMR_FLOW` | `EMR_FLOW` |
| 4 | CreateTemp | **POST** | `api/EmrFlow/CreateTemp` | JSON: `EmrFlowTempSDO` | `EmrFlowTempSDO` |
| 5 | CreateList | **POST** | `api/EmrFlow/CreateList` | JSON: `List<EMR_FLOW>` | `List<EMR_FLOW>` |
| 6 | Update | **POST** | `api/EmrFlow/Update` | JSON: `EMR_FLOW` | `EMR_FLOW` |
| 7 | UpdateTemp | **POST** | `api/EmrFlow/UpdateTemp` | JSON: `EmrFlowTempSDO` | `EmrFlowTempSDO` |
| 8 | UpdateList | **POST** | `api/EmrFlow/UpdateList` | JSON: `List<EMR_FLOW>` | `List<EMR_FLOW>` |
| 9 | Lock | **POST** | `api/EmrFlow/Lock` | JSON: `EMR_FLOW` (ID) | `EMR_FLOW` |
| 10 | Unlock | **POST** | `api/EmrFlow/Unlock` | JSON: `EMR_FLOW` (ID) | `EMR_FLOW` |
| 11 | Delete | **POST** | `api/EmrFlow/Delete` | JSON: `long` (ID) | `true` / `false` |
| 12 | DeleteList | **POST** | `api/EmrFlow/DeleteList` | JSON: `List<long>` (IDs) | `true` / `false` |

---

## 9. Ví dụ Request / Response

### 9.1. GET - Lấy tất cả flow của 1 nghiệp vụ

```
GET api/EmrFlow/Get?BUSINESS_ID=10&ORDER_FIELD=NUM_ORDER&ORDER_DIRECTION=ASC
```

Response:
```json
{
  "Success": true,
  "Count": 3,
  "Data": [
    {
      "ID": 101,
      "FLOW_CODE": "TIEP_NHAN",
      "FLOW_NAME": "Tiếp nhận bệnh nhân",
      "BUSINESS_ID": 10,
      "NUM_ORDER": 1,
      "ROOM_CODE": "P101",
      "ROOM_NAME": "Phòng tiếp nhận",
      "ROOM_TYPE_CODE": "TIEP_NHAN",
      "IS_TEMP": null,
      "IS_ACTIVE": 1
    },
    {
      "ID": 102,
      "FLOW_CODE": "KHAM",
      "FLOW_NAME": "Khám bệnh",
      "BUSINESS_ID": 10,
      "NUM_ORDER": 2,
      "ROOM_CODE": "P201",
      "ROOM_NAME": "Phòng khám",
      "IS_ACTIVE": 1
    },
    {
      "ID": 103,
      "FLOW_CODE": "KY_DUYET",
      "FLOW_NAME": "Ký duyệt",
      "BUSINESS_ID": 10,
      "NUM_ORDER": 3,
      "IS_ACTIVE": 1
    }
  ]
}
```

### 9.2. GET VIEW - Có thêm thông tin nghiệp vụ

```
GET api/EmrFlow/GetView?BUSINESS_CODE__EXACT=NOI_TRU
```

Response chứa thêm `BUSINESS_CODE`, `BUSINESS_NAME` cho mỗi flow.

### 9.3. CREATE

```json
{
  "ApiData": {
    "FLOW_CODE": "XET_NGHIEM",
    "FLOW_NAME": "Lấy mẫu xét nghiệm",
    "BUSINESS_ID": 10,
    "NUM_ORDER": 4,
    "ROOM_CODE": "P301",
    "ROOM_NAME": "Phòng xét nghiệm",
    "ROOM_TYPE_CODE": "XET_NGHIEM"
  }
}
```

### 9.4. CREATE TEMP (tạo + copy người ký)

```json
{
  "ApiData": {
    "EmrFlow": {
      "FLOW_CODE": "KHAM_V2",
      "FLOW_NAME": "Khám bệnh (phiên bản 2)",
      "BUSINESS_ID": 10,
      "NUM_ORDER": 5,
      "ROOM_CODE": "P201"
    },
    "flowIdTemp": 102
  }
}
```

> **Giải thích**: Tạo flow mới "KHAM_V2" và copy tất cả người ký từ flow ID=102 ("Khám bệnh" cũ) sang flow mới.

### 9.5. CREATE LIST (batch)

```json
{
  "ApiData": [
    { "FLOW_CODE": "B1", "FLOW_NAME": "Bước 1", "BUSINESS_ID": 20, "NUM_ORDER": 1 },
    { "FLOW_CODE": "B2", "FLOW_NAME": "Bước 2", "BUSINESS_ID": 20, "NUM_ORDER": 2 },
    { "FLOW_CODE": "B3", "FLOW_NAME": "Bước 3", "BUSINESS_ID": 20, "NUM_ORDER": 3 }
  ]
}
```

### 9.6. UPDATE TEMP (sửa + thêm người ký mới)

```json
{
  "ApiData": {
    "EmrFlow": {
      "ID": 101,
      "FLOW_CODE": "TIEP_NHAN",
      "FLOW_NAME": "Tiếp nhận BN (cập nhật)",
      "BUSINESS_ID": 10,
      "NUM_ORDER": 1,
      "IS_ACTIVE": 1
    },
    "flowIdTemp": 200
  }
}
```

> **Lưu ý**: UpdateTemp chỉ **thêm** người ký mới từ flow tạm. Người ký cũ đã gán cho flow **không bị xóa**.

### 9.7. DELETE / DELETE LIST

```json
// Delete 1
{ "ApiData": 101 }

// DeleteList
{ "ApiData": [101, 102, 103] }
```

---

## 10. Error Codes

| Bug Code | Ý nghĩa | Khi nào xảy ra? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | FLOW_CODE hoặc FLOW_NAME rỗng |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Update/Delete bản ghi đã Lock |
| `Common__DuLieuDangMoKhoa` | Dữ liệu đang mở khóa | Cố Unlock bản ghi đã mở |
| `Common__MaDaTonTaiTrenHeThong` | NUM_ORDER đã tồn tại | NUM_ORDER trùng trong cùng BUSINESS_ID |
| `EmrFlow__TaoThatBai` | Tạo flow thất bại | Lỗi INSERT |
| `EmrFlow__SuaThatBai` | Sửa flow thất bại | Lỗi UPDATE |

---

## 11. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: FLOW_CODE + FLOW_NAME bắt buộc
Cả 2 field đều **phải có giá trị**.

### Quy tắc 2: NUM_ORDER unique per BUSINESS_ID
Trong cùng 1 nghiệp vụ (BUSINESS_ID), **không được có 2 flow cùng NUM_ORDER**. Ví dụ: Nghiệp vụ 10 không thể có 2 flow cùng NUM_ORDER = 1.

### Quy tắc 3: Constraint check trước khi xóa cứng
Không cho Truncate flow nếu đang có **EMR_SIGNER_FLOW** hoặc **EMR_SIGN** tham chiếu. Từ việc 34483, API **Delete** (1 flow) với flow như vậy sẽ xóa mềm (IS_DELETE = 1, IS_ACTIVE = 0) thay vì báo lỗi; **DeleteList** vẫn báo lỗi như cũ.

### Quy tắc 4: CreateTemp / UpdateTemp copy người ký
- **CreateTemp**: Tạo flow + copy **toàn bộ** người ký từ flow tạm
- **UpdateTemp**: Sửa flow + thêm **chỉ người ký mới** (không xóa người ký cũ, bỏ qua trùng)

### Quy tắc 5: Phải mở khóa mới sửa/xóa
Bản ghi đã Lock (IS_ACTIVE=0) không thể Update hoặc Delete.

### Quy tắc 6: Batch rollback toàn bộ
CreateList, UpdateList, DeleteList: nếu 1 item fail → **rollback tất cả** (all-or-nothing).

---

## 12. Lỗi thường gặp (FAQ)

### Lỗi 1: "Mã đã tồn tại trên hệ thống" khi Create
**Nguyên nhân**: NUM_ORDER bị trùng trong cùng BUSINESS_ID.
**Cách sửa**: Đổi NUM_ORDER hoặc kiểm tra bằng `GET ?BUSINESS_ID=X&NUM_ORDER__EQUAL=Y`.

### Lỗi 2: CreateTemp thành công nhưng không có người ký
**Nguyên nhân**: `flowIdTemp` null hoặc flow tạm không có EMR_SIGNER_FLOW.
**Cách sửa**: Kiểm tra flow tạm có signer không trước khi gọi CreateTemp.

### Lỗi 3: Delete bị từ chối dù bản ghi mở khóa
**Nguyên nhân**: Flow đang có EMR_SIGNER_FLOW hoặc EMR_SIGN tham chiếu (constraint).
**Cách sửa**: Xóa người ký (SIGNER_FLOW) và lượt ký (SIGN) của flow trước, rồi mới xóa flow.
**Từ việc 34483**: API Delete không còn báo lỗi này — flow có tham chiếu được xóa mềm. Lỗi chỉ còn ở DeleteList.

### Lỗi 4: UpdateTemp thêm người ký trùng
**Nguyên nhân**: Không xảy ra - UpdateTemp chỉ thêm người ký **chưa có**. Nếu signer đã gán cho flow → bỏ qua.

### Lỗi 5: CreateList 1 item fail → mất hết
**Nguyên nhân**: Batch operation là all-or-nothing. 1 item không pass validate → rollback toàn bộ.
**Cách sửa**: Kiểm tra tất cả item hợp lệ trước khi gọi CreateList.

---

## 13. So sánh với module cha (EmrBusiness)

| Tiêu chí | EmrBusiness | EmrFlow |
|-----------|-------------|---------|
| **Là gì** | Nghiệp vụ (parent) | Bước xử lý (child) |
| **Quan hệ** | 1 Business có N Flow | N Flow thuộc 1 Business |
| **Tạo cùng lúc** | CreateBySdo tạo 3 bảng | CreateTemp tạo Flow + copy Signer |
| **Batch API** | Không | **CreateList, UpdateList, DeleteList** |
| **View** | Không | **GetView** (V_EMR_FLOW) |
| **Unique check** | BUSINESS_CODE | **NUM_ORDER per BUSINESS_ID** |
| **Constraint** | Kiểm tra EMR_FLOW | Kiểm tra **SIGNER_FLOW + SIGN** |

---

## 14. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrFlowController.cs                      # Create, CreateTemp, CreateList, Update,
  │                                               UpdateTemp, UpdateList, Lock, Unlock, Delete, DeleteList
  └── EmrFlowControllerGet.cs                   # Get, GetView

EMR.BusinessManager/
  ├── Manager/EmrFlowManager.cs                 # Create, Update, Lock, Unlock, Delete
  └── BusinessBO/EmrFlow/                       # Khác: BusinessBO (không phải DocumentBO)
      ├── Create/
      │   ├── EmrFlowCreateFactory.cs
      │   ├── EmrFlowCreateBehaviorEv.cs        # Tạo 1 flow
      │   ├── EmrFlowCreateBehaviorListEv.cs    # Tạo batch
      │   └── EmrFlowCreateBehaviorSDO.cs       # Tạo + copy signer từ temp
      ├── Update/
      │   ├── EmrFlowUpdateFactory.cs
      │   ├── EmrFlowUpdateBehaviorEv.cs
      │   ├── EmrFlowUpdateBehaviorListEv.cs
      │   └── EmrFlowUpdateBehaviorSDO.cs       # Sửa + thêm signer mới từ temp
      ├── Delete/
      │   ├── EmrFlowDeleteFactory.cs
      │   ├── EmrFlowDeleteBehaviorEv.cs
      │   └── EmrFlowDeleteBehaviorListEv.cs
      ├── Truncate/
      │   ├── EmrFlowTruncateFactory.cs
      │   ├── EmrFlowTruncateBehaviorEv.cs
      │   ├── EmrFlowTruncateBehaviorId.cs
      │   ├── EmrFlowTruncateBehaviorListEv.cs
      │   └── EmrFlowTruncateBehaviorListId.cs
      └── ChangeLock/
          ├── Lock/    # LockFactory, LockBehaviorEv, LockBehaviorId
          └── Unlock/  # UnlockFactory, UnlockBehaviorEv, UnlockBehaviorId

EMR.GetManager/
  ├── Manager/EmrFlowGetManager.cs              # Get, GetView
  └── GetBusinessBO/EmrFlow/                    # Khác: GetBusinessBO
      ├── Ev/                                   # Get EMR_FLOW
      │   ├── EmrFlowFilterQuery.cs
      │   ├── EmrFlowGetBehaviorFactory.cs
      │   ├── EmrFlowGetBehaviorFilterQuery.cs
      │   ├── EmrFlowGetBehaviorId.cs
      │   ├── EmrFlowGetBehaviorCode.cs
      │   └── EmrFlowGetBehaviorListId.cs
      └── V/                                    # Get V_EMR_FLOW (View)
          ├── EmrFlowViewFilterQuery.cs
          ├── EmrFlowGetViewBehaviorFactory.cs
          ├── EmrFlowGetViewBehaviorFilterQuery.cs
          ├── EmrFlowGetViewBehaviorId.cs
          ├── EmrFlowGetViewBehaviorCode.cs
          └── EmrFlowGetViewBehaviorListId.cs

EMR.CheckBusiness/EmrFlow/
  ├── EmrFlowCheckVerifyValidData.cs            # FLOW_CODE + FLOW_NAME required
  ├── EmrFlowCheckVerifyId.cs
  ├── EmrFlowCheckVerifyExistsCode.cs           # CODE unique
  ├── EmrFlowCheckVerifyExistsNumOrder.cs       # NUM_ORDER unique per BUSINESS_ID
  ├── EmrFlowCheckVerifyIsLock.cs
  ├── EmrFlowCheckVerifyIsUnlock.cs
  ├── EmrFlowCheckVerifyConstraint.cs           # SIGNER_FLOW + SIGN check
  ├── EmrFlowCheckVerifyIsCreator.cs
  └── EmrFlowCheckVerifyIsAllowSign.cs          # Kiểm tra quyền ký

EMR.DAO/EmrFlow/
  ├── EmrFlowDAO.cs
  ├── EmrFlowDAOPlus_Full.cs                    # GetByCode, ExistsCode + View methods
  ├── EmrFlowCreate.cs
  ├── EmrFlowUpdate.cs
  ├── EmrFlowGet.cs                             # Get + GetView + GetByCode
  ├── EmrFlowDelete.cs
  ├── EmrFlowTruncate.cs
  └── EmrFlowCheck.cs                           # IsUnLock, ExistsCode

EMR.DAO/StagingObject/EmrFlowSO.cs             # Ev + View expressions
EMR.EFMODEL/DataModels/EMR_FLOW.cs
EMR.EFMODEL/DataModels/V_EMR_FLOW.cs           # View model
EMR.SDO/EmrFlowTempSDO.cs                      # SDO cho CreateTemp/UpdateTemp
EMR.Filter/EmrFlowFilter.cs
EMR.Filter/EmrFlowViewFilter.cs
EMR.URI/EmrFlow.cs
```
