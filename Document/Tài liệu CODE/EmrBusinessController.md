# Tài Liệu Nghiệp Vụ - EmrBusinessController

## Quản lý nghiệp vụ (Business) trong hệ thống bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_BUSINESS** đại diện cho một **nghiệp vụ** (quy trình) trong hệ thống bệnh án điện tử. Mỗi nghiệp vụ có thể chứa nhiều **luồng xử lý** (EMR_FLOW), và mỗi luồng có thể gán nhiều **người ký** (EMR_SIGNER_FLOW).

> **Ví dụ dễ hiểu**: Nghiệp vụ "Khám bệnh nội trú" có thể gồm các luồng: "Bước 1: Tiếp nhận → Bước 2: Khám → Bước 3: Kê đơn → Bước 4: Ký duyệt". Mỗi bước có người phụ trách ký.

### Controller này có bao nhiêu API?

Tổng cộng **7 API**, chia làm 4 nhóm:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách nghiệp vụ (có filter, phân trang, tìm kiếm keyword) |
| **Tạo mới** | Create | Tạo nghiệp vụ từ entity EMR_BUSINESS trực tiếp |
| | CreateBySdo | Tạo nghiệp vụ kèm luồng xử lý + người ký (1 request tạo 3 bảng) |
| **Cập nhật** | Update | Sửa thông tin nghiệp vụ |
| **Khóa/Mở** | Lock | Khóa nghiệp vụ → không ai sửa/xóa được |
| | Unlock | Mở khóa nghiệp vụ → cho phép sửa/xóa trở lại |
| **Xóa** | Delete | Xóa nghiệp vụ |

### Điểm đặc biệt so với các module khác

Module này **phức tạp hơn** các module thông thường vì:
1. **Tạo đa bảng**: API `CreateBySdo` tạo cùng lúc 3 bảng (EMR_BUSINESS + EMR_FLOW + EMR_SIGNER_FLOW) trong 1 transaction
2. **Kiểm tra mã trùng**: BUSINESS_CODE phải duy nhất trên toàn hệ thống
3. **Validate phức tạp**: Kiểm tra luồng trùng, kiểm tra người ký tồn tại
4. **Tìm kiếm keyword**: Hỗ trợ tìm kiếm full-text qua nhiều field cùng lúc

---

## 2. Sơ đồ kiến trúc tổng quan (Layer Architecture)

Sơ đồ dưới đây cho thấy **toàn bộ các class liên quan** và chúng nằm ở tầng nào.

```
┌──────────────────────────────────────────────────────────────────────┐
│                          API LAYER                                    │
│  Nhiệm vụ: Nhận HTTP request, parse dữ liệu, trả HTTP response      │
│                                                                       │
│  ┌─────────────────────────────┐  ┌───────────────────────────────┐  │
│  │  EmrBusinessController      │  │  EmrBusinessControllerGet     │  │
│  │  Create, CreateBySdo,       │  │  Get                          │  │
│  │  Update, Lock, Unlock,      │  │                               │  │
│  │  Delete                     │  │                               │  │
│  └──────────────┬──────────────┘  └───────────────┬───────────────┘  │
└─────────────────┼─────────────────────────────────┼──────────────────┘
                  │ ManagerContainer                │ ManagerContainer
                  ▼                                 ▼
┌──────────────────────────────────────────────────────────────────────┐
│                        MANAGER LAYER                                  │
│  Nhiệm vụ: Nhận data từ Controller, gọi xuống Business Object        │
│                                                                       │
│  ┌─────────────────────────────┐  ┌───────────────────────────────┐  │
│  │  EmrBusinessManager         │  │  EmrBusinessGetManager        │  │
│  │  (extends ManagerBase)      │  │  (extends ManagerBase)        │  │
│  └──────────────┬──────────────┘  └───────────────┬───────────────┘  │
└─────────────────┼─────────────────────────────────┼──────────────────┘
                  ▼                                 ▼
┌──────────────────────────────────────────────────────────────────────┐
│                    BUSINESS LOGIC LAYER                                │
│  Nhiệm vụ: Điều phối logic, gọi Factory để chọn Behavior phù hợp    │
│                                                                       │
│  ┌─────────────────────────────┐  ┌───────────────────────────────┐  │
│  │  DocumentBusinessObject     │  │  GetDocumentBusiness          │  │
│  │  (Tạo/Sửa/Xóa/Khóa)       │  │  (Chỉ đọc dữ liệu)           │  │
│  └──────────────┬──────────────┘  └───────────────┬───────────────┘  │
└─────────────────┼─────────────────────────────────┼──────────────────┘
                  ▼                                 ▼
┌──────────────────────────────────────────────────────────────────────┐
│                       FACTORY LAYER                                    │
│  Nhiệm vụ: Nhìn kiểu data đầu vào, chọn đúng Behavior để xử lý     │
│                                                                       │
│  ┌──────────┐┌──────────┐┌──────────┐┌──────────┐┌──────────┐┌─────┐│
│  │ Create   ││ Update   ││ Delete   ││Truncate  ││  Lock    ││Get  ││
│  │ Factory  ││ Factory  ││ Factory  ││ Factory  ││/Unlock   ││Bhvr ││
│  │          ││          ││          ││          ││ Factory  ││Fctry││
│  └────┬─────┘└────┬─────┘└────┬─────┘└────┬─────┘└────┬─────┘└──┬──┘│
└───────┼───────────┼───────────┼───────────┼───────────┼──────────┼───┘
        ▼           ▼           ▼           ▼           ▼          ▼
┌──────────────────────────────────────────────────────────────────────┐
│                      BEHAVIOR LAYER                                    │
│  Nhiệm vụ: Thực thi logic thật sự (validate, tạo multi-table, DAO)  │
│                                                                       │
│  ┌────────────┐┌────────────┐┌────────────┐┌────────┐┌────────────┐ │
│  │CreateBhvr  ││UpdateBhvr  ││DeleteBhvr  ││Lock/   ││GetBehavior │ │
│  │ Ev / SDO / ││ Ev /       ││ Ev /       ││Unlock  ││FilterQuery │ │
│  │ ListEv     ││ ListEv     ││ ListEv     ││Bhvr    ││ / Id /     │ │
│  │            ││            ││            ││Ev / Id ││ Code /     │ │
│  │            ││            ││            ││        ││ ListId     │ │
│  └──────┬─────┘└──────┬─────┘└──────┬─────┘└───┬────┘└──────┬─────┘ │
└─────────┼─────────────┼─────────────┼──────────┼────────────┼────────┘
          │             │             │          │            │
          ▼             ▼             ▼          ▼            │
┌────────────────────────────────────────────────────┐       │
│             VALIDATION LAYER                        │       │
│  Nhiệm vụ: Kiểm tra dữ liệu có hợp lệ không      │       │
│                                                     │       │
│  ┌────────────────┐ ┌─────────────────────────┐    │       │
│  │CheckVerifyValid│ │ CheckVerifyId            │    │       │
│  │Data            │ │                          │    │       │
│  ├────────────────┤ ├─────────────────────────┤    │       │
│  │CheckVerifyIs   │ │ CheckVerifyIsUnlock     │    │       │
│  │Lock            │ │                          │    │       │
│  ├────────────────┤ ├─────────────────────────┤    │       │
│  │CheckVerifyCode │ │ CheckVerifyExistsCode   │    │       │
│  ├────────────────┤ ├─────────────────────────┤    │       │
│  │CheckVerify     │ │ CheckVerifyIsCreator    │    │       │
│  │Duplicate       │ │                          │    │       │
│  ├────────────────┤ ├─────────────────────────┤    │       │
│  │CheckVerify     │ │                          │    │       │
│  │Constraint      │ │                          │    │       │
│  └────────────────┘ └─────────────────────────┘    │       │
└────────────────────────┬───────────────────────────┘       │
                         │                                    │
                         ▼                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│                         DAO LAYER                                      │
│  Nhiệm vụ: Thao tác trực tiếp với Database (CRUD)                    │
│                                                                       │
│  ┌───────────────────────────────────────────────────────────────┐   │
│  │                    EmrBusinessDAO                               │   │
│  └───┬─────────┬─────────┬──────────┬──────────┬──────────┬─────┘   │
│      ▼         ▼         ▼          ▼          ▼          ▼         │
│  ┌───────┐┌────────┐┌────────┐┌──────────┐┌────────┐┌────────┐     │
│  │Create ││Update  ││ Get    ││ Delete   ││Truncate││ Check  │     │
│  │Worker ││Worker  ││Worker  ││ Worker   ││ Worker ││ Worker │     │
│  └───────┘└────────┘└────────┘└──────────┘└────────┘└────────┘     │
│                                                                     │
│  + EmrFlowDAO (quản lý EMR_FLOW)                                   │
│  + EmrSignerFlowDAO (quản lý EMR_SIGNER_FLOW)                      │
└──────────────────────────┬──────────────────────────────────────────┘
                           ▼
┌──────────────────────────────────────────────────────────────────────┐
│                      HỆ THỐNG BÊN NGOÀI                              │
│  ┌──────────────────────────────────────────────────────────────┐   │
│  │    Oracle Database                                            │   │
│  │    EMR_BUSINESS + EMR_FLOW + EMR_SIGNER_FLOW                  │   │
│  └──────────────────────────────────────────────────────────────┘   │
└──────────────────────────────────────────────────────────────────────┘
```

---

## 3. Sơ đồ Entity Relationship (Quan hệ giữa các bảng)

Đây là mối quan hệ giữa 3 bảng chính mà module này quản lý. Khi tạo nghiệp vụ bằng API `CreateBySdo`, hệ thống sẽ tạo cả 3 bảng cùng lúc.

```
┌────────────────────┐       ┌────────────────────┐       ┌─────────────────────┐
│  EMR_BUSINESS      │       │   EMR_FLOW         │       │  EMR_SIGNER_FLOW    │
│  (Nghiệp vụ)      │       │   (Luồng xử lý)    │       │  (Người ký - Luồng) │
├────────────────────┤       ├────────────────────┤       ├─────────────────────┤
│ PK  ID             │──┐    │ PK  ID             │──┐    │ PK  ID              │
│     BUSINESS_CODE  │  │    │ FK  BUSINESS_ID    │  │    │ FK  FLOW_ID         │
│     BUSINESS_NAME  │  │    │     FLOW_CODE      │  │    │ FK  SIGNER_ID       │
│     DEPARTMENT_CODE│  │    │     FLOW_NAME      │  │    │     ...             │
│     DEPARTMENT_NAME│  │    │     NUM_ORDER      │  └──>│                     │
│     IS_ACTIVE      │  │    │     ROOM_CODE      │ 1   N│                     │
│     IS_DELETE      │  │    │     ROOM_NAME      │       │                     │
│     GROUP_CODE     │  │    │     ROOM_TYPE_CODE │       │                     │
│     CREATE_TIME    │  └──>│     IS_ACTIVE      │       │                     │
│     MODIFY_TIME    │ 1   N│     IS_DELETE      │       │                     │
│     CREATOR        │       │     ...            │       │                     │
│     MODIFIER       │       │                    │       │                     │
│     APP_CREATOR    │       │                    │       │                     │
│     APP_MODIFIER   │       │                    │       │                     │
└────────────────────┘       └────────────────────┘       └─────────────────────┘

                        ┌────────────────────┐
                        │  EMR_SIGNER        │
                        │  (Người ký)        │
                        ├────────────────────┤
                        │ PK  ID             │<── EMR_SIGNER_FLOW.SIGNER_ID tham chiếu đến đây
                        │     SIGNER_NAME    │
                        │     ...            │
                        └────────────────────┘

Quan hệ:
  1 Nghiệp vụ ──(có nhiều)──> Luồng xử lý ──(có nhiều)──> Người ký - Luồng
                                                                │
                                                                └── tham chiếu ──> Người ký (EMR_SIGNER)
```

---

## 4. Sơ đồ State Machine (Vòng đời trạng thái)

Giống các module khác, nghiệp vụ cũng có cơ chế khóa/mở khóa:

```
                         ┌──────────────────┐
                         │   TẠO MỚI        │
                         │   (API Create /   │
                         │    CreateBySdo)   │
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
              │  │              │  │  Bản ghi bị    │ │
              │  │ ✗ Ko Update  │  │  xóa khỏi DB  │ │
              │  │ ✗ Ko Delete  │  │                │ │
              │  │              │  │                │ │
              │  │ Phải Unlock  │  │                │ │
              │  │ trước mới    │  │                │ │
              │  │ làm gì được  │  │                │ │
              └──┤              │  └────────────────┘ │
                 └──────┬───────┘                     │
                        │ API Unlock                  │
                        └─────────────────────────────┘
```

> **Lưu ý**: Khác với EmrAttachment (xóa mềm), API Delete của EmrBusiness gọi `Truncate` - có thể là **xóa cứng** tùy cấu hình. Trước khi xóa, hệ thống kiểm tra ràng buộc (Constraint) để đảm bảo không phá vỡ dữ liệu liên quan.

---

## 5. Data Model (Mô hình dữ liệu)

### 5.1. EMR_BUSINESS - Bảng nghiệp vụ chính

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng, hệ thống tự sinh | Tự động |
| `BUSINESS_CODE` | `string` | Mã nghiệp vụ (**phải duy nhất**) | Không bắt buộc nhưng nếu có phải unique |
| `BUSINESS_NAME` | `string` | Tên nghiệp vụ | **Có** |
| `DEPARTMENT_CODE` | `string` | Mã khoa/phòng | Không |
| `DEPARTMENT_NAME` | `string` | Tên khoa/phòng | Không |
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = đã khóa | Mặc định 1 |
| `IS_DELETE` | `short?` | `1` = đã xóa mềm | Mặc định null |
| `GROUP_CODE` | `string` | Mã nhóm tổ chức | Không |
| `CREATE_TIME` | `long?` | Thời gian tạo (unix timestamp) | Hệ thống tự gán |
| `MODIFY_TIME` | `long?` | Thời gian sửa cuối | Hệ thống tự gán |
| `CREATOR` | `string` | Tên người tạo (**không sửa được**) | Hệ thống tự gán |
| `MODIFIER` | `string` | Tên người sửa cuối | Hệ thống tự gán |
| `APP_CREATOR` | `string` | Ứng dụng tạo (**không sửa được**) | Hệ thống tự gán |
| `APP_MODIFIER` | `string` | Ứng dụng sửa cuối | Hệ thống tự gán |

> **Lưu ý**: Các field `CREATOR`, `APP_CREATOR`, `CREATE_TIME` được bảo vệ bởi **DenyUpdateDecorator** - sau khi tạo sẽ **không thể sửa** dù gọi API Update.

### 5.2. EmrBusinessCreateSDO - Object dùng khi CreateBySdo

Khi tạo nghiệp vụ kèm luồng xử lý + người ký, client gửi SDO này:

| Field | Type | Mô tả | Validate |
|---|---|---|---|
| `BusinessCode` | `string` | Mã nghiệp vụ | Phải unique (nếu có) |
| `BusinessName` | `string` | Tên nghiệp vụ | **Không rỗng** |
| `EmrFlows` | `List<EmrFlowCreateSDO>` | Danh sách luồng xử lý | **Ít nhất 1 item** |

Mỗi `EmrFlowCreateSDO` gồm:

| Field | Type | Mô tả | Validate |
|---|---|---|---|
| `FlowCode` | `string` | Mã luồng | **Không rỗng** |
| `FlowName` | `string` | Tên luồng | **Không rỗng** |
| `NumOrder` | `long` | Thứ tự bước | **> 0** |
| `RoomCode` | `string` | Mã phòng | Không bắt buộc |
| `RoomName` | `string` | Tên phòng | Không bắt buộc |
| `RoomTypeCode` | `string` | Mã loại phòng | Không bắt buộc |
| `SignerIds` | `List<long>` | Danh sách ID người ký | **Ít nhất 1 ID**, phải tồn tại trong EMR_SIGNER |

### 5.3. EmrBusinessFilter - Filter dùng cho Get

Kế thừa từ `FilterBase`, bổ sung:

| Field | Type | Mô tả |
|---|---|---|
| `BUSINESS_CODE__EXACT` | `string` | Lọc chính xác theo mã nghiệp vụ |
| `KEY_WORD` | `string` | Tìm kiếm toàn văn (tìm trong: CREATOR, MODIFIER, BUSINESS_CODE, BUSINESS_NAME, GROUP_CODE, APP_CREATOR, APP_MODIFIER) |

---

## 6. Luồng xử lý chi tiết từng API

### 6.1. GET - Lấy danh sách nghiệp vụ

**Mục đích**: Xem danh sách nghiệp vụ, hỗ trợ filter, tìm kiếm keyword, phân trang.

**Cách gọi**: `GET api/EmrBusiness/Get?KEY_WORD=noi_tru&IS_ACTIVE=1&Start=0&Limit=20`

**Luồng xử lý**:
1. Client gửi GET với query string chứa các tham số filter
2. `[ApiParamFilter]` parse query string → `EmrBusinessFilterQuery`
3. FilterQuery build LINQ expressions (bao gồm keyword search nếu có)
4. DAO chạy query trên database với WHERE + ORDER BY + SKIP/TAKE
5. Trả về danh sách + tổng số bản ghi

```
Client               Controller          ManagerCtn         GetManager        GetDocBiz          GetBhvrFactory     GetBhvrFQ          FilterQuery        DAO                Database
  │                       │                   │                  │                  │                  │                  │                  │                  │                  │
  │ GET /Get?params       │                   │                  │                  │                  │                  │                  │                  │                  │
  │──────────────────────>│                   │                  │                  │                  │                  │                  │                  │                  │
  │                       │ Parse query       │                  │                  │                  │                  │                  │                  │                  │
  │                       │ string → FilterQry│                  │                  │                  │                  │                  │                  │                  │
  │                       │──────────────────>│                  │                  │                  │                  │                  │                  │                  │
  │                       │                   │ Get<List>()      │                  │                  │                  │                  │                  │                  │
  │                       │                   │─────────────────>│                  │                  │                  │                  │                  │                  │
  │                       │                   │                  │ Get<List>()      │                  │                  │                  │                  │                  │
  │                       │                   │                  │─────────────────>│                  │                  │                  │                  │                  │
  │                       │                   │                  │                  │ MakeIGet()       │                  │                  │                  │                  │
  │                       │                   │                  │                  │─────────────────>│                  │                  │                  │                  │
  │                       │                   │                  │                  │  GetBhvrFQ       │                  │                  │                  │                  │
  │                       │                   │                  │                  │<─────────────────│                  │                  │                  │                  │
  │                       │                   │                  │                  │ Get()             │                  │                  │                  │                  │
  │                       │                   │                  │                  │─────────────────────────────────────>│                  │                  │                  │
  │                       │                   │                  │                  │                  │                  │ Query()           │                  │                  │
  │                       │                   │                  │                  │                  │                  │─────────────────>│                  │                  │
  │                       │                   │                  │                  │                  │                  │                  │ Build LINQ:      │                  │
  │                       │                   │                  │                  │                  │                  │                  │ + ID, IS_ACTIVE  │                  │
  │                       │                   │                  │                  │                  │                  │                  │ + BUSINESS_CODE  │                  │
  │                       │                   │                  │                  │                  │                  │                  │ + KEY_WORD search│                  │
  │                       │                   │                  │                  │                  │                  │                  │ + Time range     │                  │
  │                       │                   │                  │                  │                  │                  │  EmrBusinessSO   │                  │                  │
  │                       │                   │                  │                  │                  │                  │<─────────────────│                  │                  │
  │                       │                   │                  │                  │                  │                  │ Get(SO, param)    │                  │                  │
  │                       │                   │                  │                  │                  │                  │─────────────────────────────────────>│                  │
  │                       │                   │                  │                  │                  │                  │                  │                  │  SELECT ...       │
  │                       │                   │                  │                  │                  │                  │                  │                  │───────────────>│
  │                       │                   │                  │                  │                  │                  │                  │                  │  List<Entity>   │
  │                       │                   │                  │                  │                  │                  │                  │                  │<───────────────│
  │                       │                   │                  │                  │                  │                  │  List<Entity>     │                  │                  │
  │                       │                   │                  │                  │                  │                  │<─────────────────────────────────────│                  │
  │  ApiResult            │                   │                  │                  │                  │                  │                  │                  │                  │
  │  {Data, Count}        │                   │                  │                  │                  │                  │                  │                  │                  │
  │<──────────────────────│                   │                  │                  │                  │                  │                  │                  │                  │
```

**Các tham số filter có thể dùng**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `ID` | Lấy đúng 1 bản ghi theo ID | `?ID=5` |
| `IDs` | Lấy nhiều bản ghi theo IDs | `?IDs=1,2,3` |
| `BUSINESS_CODE__EXACT` | Tìm chính xác theo mã | `?BUSINESS_CODE__EXACT=NOI_TRU` |
| `KEY_WORD` | Tìm kiếm toàn văn (tìm trong nhiều field) | `?KEY_WORD=noi` |
| `IS_ACTIVE` | Lọc trạng thái khóa | `?IS_ACTIVE=1` |
| `CREATOR` | Lọc theo người tạo | `?CREATOR=admin` |
| `CREATE_TIME_FROM` / `TO` | Khoảng thời gian tạo | `?CREATE_TIME_FROM=1700000000` |
| `ORDER_FIELD` | Sắp xếp theo field | `?ORDER_FIELD=CREATE_TIME` |
| `ORDER_DIRECTION` | Chiều sắp xếp | `?ORDER_DIRECTION=DESC` |
| `Start` | Phân trang - bỏ qua N bản ghi | `?Start=0` |
| `Limit` | Phân trang - lấy tối đa N bản ghi | `?Limit=20` |

> **Về KEY_WORD**: Khi truyền `KEY_WORD=abc`, hệ thống sẽ tìm chuỗi "abc" trong các field: CREATOR, MODIFIER, BUSINESS_CODE, BUSINESS_NAME, GROUP_CODE, APP_CREATOR, APP_MODIFIER. Chỉ cần 1 field chứa chuỗi này là match.

---

### 6.2. CREATE - Tạo nghiệp vụ từ entity

**Mục đích**: Tạo 1 bản ghi EMR_BUSINESS đơn giản (chỉ tạo bảng nghiệp vụ, **không tạo luồng xử lý**).

**Cách gọi**: `POST api/EmrBusiness/Create` với body JSON chứa `EMR_BUSINESS`

**Khi nào dùng**: Khi chỉ cần tạo nghiệp vụ mà chưa cần định nghĩa luồng xử lý.

```
Client          Controller       ManagerCtn    Manager       DocBizObj     CreateFactory   BehaviorEv       Validation        DAO            Database
  │                 │                │             │              │              │              │                │              │                │
  │ POST /Create    │                │             │              │              │              │                │              │                │
  │ {EMR_BUSINESS}  │                │             │              │              │              │                │              │                │
  │────────────────>│                │             │              │              │              │                │              │                │
  │                 │───────────────>│             │              │              │              │                │              │                │
  │                 │                │────────────>│              │              │              │                │              │                │
  │                 │                │             │─────────────>│              │              │                │              │                │
  │                 │                │             │              │─────────────>│              │                │              │                │
  │                 │                │             │              │  BehaviorEv  │              │                │              │                │
  │                 │                │             │              │<─────────────│              │                │              │                │
  │                 │                │             │              │──────────────────────────>│                │              │                │
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │ BƯỚC 1: VALIDATE             │                │
  │                 │                │             │              │              │              │───────────────>│              │                │
  │                 │                │             │              │              │              │  ✓ BUSINESS_NAME not empty   │                │
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │ BƯỚC 2: KIỂM TRA MÃ TRÙNG   │                │
  │                 │                │             │              │              │              │───────────────>│              │                │
  │                 │                │             │              │              │              │  ✓ BUSINESS_CODE chưa tồn tại│                │
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │ BƯỚC 3: LƯU VÀO DB           │                │
  │                 │                │             │              │              │              │────────────────────────────>│                │
  │                 │                │             │              │              │              │                │              │ INSERT INTO    │
  │                 │                │             │              │              │              │                │              │ EMR_BUSINESS   │
  │                 │                │             │              │              │              │                │              │───────────────>│
  │                 │                │             │              │              │              │                │              │  success       │
  │                 │                │             │              │              │              │                │              │<───────────────│
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │  Nếu thất bại → ROLLBACK:    │                │
  │                 │                │             │              │              │              │  Truncate entity (xóa mềm)   │                │
  │                 │                │             │              │              │              │                │              │                │
  │  ApiResult      │                │             │              │              │              │                │              │                │
  │  {EMR_BUSINESS} │                │             │              │              │              │                │              │                │
  │<────────────────│                │             │              │              │              │                │              │                │
```

---

### 6.3. CREATE BY SDO - Tạo nghiệp vụ + luồng + người ký (1 request tạo 3 bảng)

**Mục đích**: Tạo đầy đủ nghiệp vụ kèm các bước luồng xử lý và người ký cho mỗi bước. Đây là API **phức tạp nhất** trong controller.

**Cách gọi**: `POST api/EmrBusiness/CreateBySdo` với body JSON chứa `EmrBusinessCreateSDO`

**Điều gì xảy ra bên trong**: 1 request tạo dữ liệu trên **3 bảng**:
1. Tạo `EMR_BUSINESS` (nghiệp vụ)
2. Tạo nhiều `EMR_FLOW` (các bước luồng) - gán `BUSINESS_ID` = ID nghiệp vụ vừa tạo
3. Tạo nhiều `EMR_SIGNER_FLOW` (liên kết người ký - luồng)

**Nếu bất kỳ bước nào thất bại** → hệ thống **rollback toàn bộ** (xóa tất cả những gì đã tạo).

```
Client          Controller       ManagerCtn    Manager       DocBizObj     CreateFactory   BehaviorSDO      Validation       BusinessDAO    FlowDAO      SignerFlowDAO  Database
  │                 │                │             │              │              │              │                │              │              │              │              │
  │ POST            │                │             │              │              │              │                │              │              │              │              │
  │ /CreateBySdo    │                │             │              │              │              │                │              │              │              │              │
  │ {SDO data}      │                │             │              │              │              │                │              │              │              │              │
  │────────────────>│                │             │              │              │              │                │              │              │              │              │
  │                 │───────────────>│             │              │              │              │                │              │              │              │              │
  │                 │                │────────────>│              │              │              │                │              │              │              │              │
  │                 │                │             │─────────────>│              │              │                │              │              │              │              │
  │                 │                │             │              │─────────────>│              │                │              │              │              │              │
  │                 │                │             │              │  BehaviorSDO │              │                │              │              │              │              │
  │                 │                │             │              │<─────────────│              │                │              │              │              │              │
  │                 │                │             │              │──────────────────────────>│                │              │              │              │              │
  │                 │                │             │              │              │              │                │              │              │              │              │
  │                 │                │             │              │              │              │ BƯỚC 1: VALIDATE SDO          │              │              │              │
  │                 │                │             │              │              │              │───────────────>│              │              │              │              │
  │                 │                │             │              │              │              │  ✓ BusinessName not empty     │              │              │              │
  │                 │                │             │              │              │              │  ✓ EmrFlows có ít nhất 1 item │              │              │              │
  │                 │                │             │              │              │              │  ✓ Mỗi Flow: FlowCode,       │              │              │              │
  │                 │                │             │              │              │              │    FlowName not empty         │              │              │              │
  │                 │                │             │              │              │              │  ✓ Mỗi Flow: NumOrder > 0     │              │              │              │
  │                 │                │             │              │              │              │  ✓ Mỗi Flow: SignerIds        │              │              │              │
  │                 │                │             │              │              │              │    có ít nhất 1 ID            │              │              │              │
  │                 │                │             │              │              │              │                │              │              │              │              │
  │                 │                │             │              │              │              │ BƯỚC 2: KIỂM TRA TRÙNG       │              │              │              │
  │                 │                │             │              │              │              │───────────────>│              │              │              │              │
  │                 │                │             │              │              │              │  ✓ Không có Flow trùng        │              │              │              │
  │                 │                │             │              │              │              │    (FlowCode + NumOrder)      │              │              │              │
  │                 │                │             │              │              │              │  ✓ Tất cả SignerIds tồn tại   │              │              │              │
  │                 │                │             │              │              │              │    trong bảng EMR_SIGNER      │              │              │              │
  │                 │                │             │              │              │              │                │              │              │              │              │
  │                 │                │             │              │              │              │ BƯỚC 3: TẠO EMR_BUSINESS      │              │              │              │
  │                 │                │             │              │              │              │────────────────────────────>│              │              │              │
  │                 │                │             │              │              │              │                │              │ INSERT INTO  │              │              │
  │                 │                │             │              │              │              │                │              │ EMR_BUSINESS │              │              │
  │                 │                │             │              │              │              │                │              │─────────────────────────────────────────>│
  │                 │                │             │              │              │              │  Nhận ID vừa tạo              │              │              │              │
  │                 │                │             │              │              │              │<────────────────────────────│              │              │              │
  │                 │                │             │              │              │              │                │              │              │              │              │
  │                 │                │             │              │              │              │ BƯỚC 4: TẠO CÁC EMR_FLOW     │              │              │              │
  │                 │                │             │              │              │              │  Gán BUSINESS_ID cho mỗi flow │              │              │              │
  │                 │                │             │              │              │              │──────────────────────────────────────────>│              │              │
  │                 │                │             │              │              │              │                │              │              │ INSERT INTO  │              │
  │                 │                │             │              │              │              │                │              │              │ EMR_FLOW (N) │              │
  │                 │                │             │              │              │              │                │              │              │─────────────────────────>│
  │                 │                │             │              │              │              │  Nhận IDs vừa tạo             │              │              │              │
  │                 │                │             │              │              │              │<──────────────────────────────────────────│              │              │
  │                 │                │             │              │              │              │                │              │              │              │              │
  │                 │                │             │              │              │              │ BƯỚC 5: TẠO CÁC EMR_SIGNER_FLOW           │              │              │
  │                 │                │             │              │              │              │  Liên kết Signer + Flow       │              │              │              │
  │                 │                │             │              │              │              │────────────────────────────────────────────────────────>│              │
  │                 │                │             │              │              │              │                │              │              │              │ INSERT INTO  │
  │                 │                │             │              │              │              │                │              │              │              │ EMR_SIGNER_  │
  │                 │                │             │              │              │              │                │              │              │              │ FLOW (N)     │
  │                 │                │             │              │              │              │                │              │              │              │─────────────>│
  │                 │                │             │              │              │              │                │              │              │              │  success     │
  │                 │                │             │              │              │              │                │              │              │              │<─────────────│
  │                 │                │             │              │              │              │                │              │              │              │              │
  │                 │                │             │              │              │              │  NẾU BẤT KỲ BƯỚC NÀO THẤT BẠI:           │              │              │
  │                 │                │             │              │              │              │  → Rollback EMR_SIGNER_FLOW (nếu đã tạo)  │              │              │
  │                 │                │             │              │              │              │  → Rollback EMR_FLOW (nếu đã tạo)         │              │              │
  │                 │                │             │              │              │              │  → Rollback EMR_BUSINESS (nếu đã tạo)     │              │              │
  │                 │                │             │              │              │              │                │              │              │              │              │
  │  ApiResult      │                │             │              │              │              │                │              │              │              │              │
  │  {EMR_BUSINESS} │                │             │              │              │              │                │              │              │              │              │
  │<────────────────│                │             │              │              │              │                │              │              │              │              │
```

---

### 6.4. UPDATE - Cập nhật nghiệp vụ

**Mục đích**: Sửa thông tin nghiệp vụ (tên, mã, khoa/phòng...).

**Cách gọi**: `POST api/EmrBusiness/Update` với body JSON chứa `EMR_BUSINESS` đầy đủ

**Lưu ý quan trọng**:
- Bản ghi phải đang **mở khóa** (IS_ACTIVE = 1)
- Nếu đổi `BUSINESS_CODE`, mã mới **phải unique**
- Các field `CREATOR`, `APP_CREATOR`, `CREATE_TIME` **không thể sửa** (DenyUpdate)

```
Client          Controller       ManagerCtn    Manager       DocBizObj     Validation        DAO            Database
  │                 │                │             │              │              │              │                │
  │ POST /Update    │                │             │              │              │              │                │
  │ {EMR_BUSINESS}  │                │             │              │              │              │                │
  │────────────────>│                │             │              │              │              │                │
  │                 │───────────────>│             │              │              │              │                │
  │                 │                │────────────>│              │              │              │                │
  │                 │                │             │─────────────>│              │              │                │
  │                 │                │             │              │              │              │                │
  │                 │                │             │              │ VALIDATE:    │              │                │
  │                 │                │             │              │───────────>│              │                │
  │                 │                │             │              │  ✓ BUSINESS_NAME not empty │                │
  │                 │                │             │              │  ✓ Bản ghi tồn tại (ID)   │                │
  │                 │                │             │              │  ✓ BUSINESS_CODE unique    │                │
  │                 │                │             │              │    (nếu đổi mã)            │                │
  │                 │                │             │              │  ✓ IS_ACTIVE == 1 (mở khóa)│                │
  │                 │                │             │              │              │              │                │
  │                 │                │             │              │  Update(entity)             │                │
  │                 │                │             │              │  [DenyUpdate: CREATOR,      │                │
  │                 │                │             │              │   APP_CREATOR, CREATE_TIME] │                │
  │                 │                │             │              │────────────────────────────>│                │
  │                 │                │             │              │              │              │ UPDATE SET...  │
  │                 │                │             │              │              │              │───────────────>│
  │                 │                │             │              │              │              │  success/fail  │
  │                 │                │             │              │              │              │<───────────────│
  │                 │                │             │              │              │              │                │
  │                 │                │             │              │  Nếu thất bại → ROLLBACK   │                │
  │                 │                │             │              │  (khôi phục giá trị cũ)     │                │
  │                 │                │             │              │              │              │                │
  │  ApiResult      │                │             │              │              │              │                │
  │<────────────────│                │             │              │              │              │                │
```

---

### 6.5. LOCK - Khóa nghiệp vụ

**Mục đích**: Khóa nghiệp vụ để ngăn sửa/xóa. Bản ghi phải đang **mở khóa** mới khóa được.

```
Client          Controller       ManagerCtn    Manager       DocBizObj     LockFactory    LockBhvrEv       Validation        DAO            Database
  │                 │                │             │              │              │              │                │              │                │
  │ POST /Lock      │                │             │              │              │              │                │              │                │
  │ {Entity{ID}}    │                │             │              │              │              │                │              │                │
  │────────────────>│───────────────>│────────────>│─────────────>│─────────────>│              │                │              │                │
  │                 │                │             │              │  LockBhvrEv  │              │                │              │                │
  │                 │                │             │              │<─────────────│              │                │              │                │
  │                 │                │             │              │──────────────────────────>│                │              │                │
  │                 │                │             │              │              │              │ VALIDATE:      │              │                │
  │                 │                │             │              │              │              │───────────────>│              │                │
  │                 │                │             │              │              │              │  ✓ Bản ghi tồn tại           │                │
  │                 │                │             │              │              │              │  ✓ Chưa bị xóa               │                │
  │                 │                │             │              │              │              │  ✓ IS_ACTIVE == 1 (đang mở)  │                │
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │ THỰC THI:      │              │                │
  │                 │                │             │              │              │              │  raw.IS_ACTIVE = 0 (KHÓA)    │                │
  │                 │                │             │              │              │              │────────────────────────────>│                │
  │                 │                │             │              │              │              │                │              │ UPDATE SET     │
  │                 │                │             │              │              │              │                │              │ IS_ACTIVE=0    │
  │                 │                │             │              │              │              │                │              │───────────────>│
  │                 │                │             │              │              │              │                │              │  success       │
  │                 │                │             │              │              │              │                │              │<───────────────│
  │  ApiResult      │                │             │              │              │              │                │              │                │
  │  Entity đã khóa │                │             │              │              │              │                │              │                │
  │<────────────────│                │             │              │              │              │                │              │                │
```

---

### 6.6. UNLOCK - Mở khóa nghiệp vụ

**Luồng giống hệt Lock**, chỉ khác:

| Khác biệt | Lock | Unlock |
|------------|------|--------|
| Factory tạo | LockBehaviorEv | UnlockBehaviorEv |
| Validation | IS_ACTIVE phải == 1 (đang mở) | IS_ACTIVE phải != 1 (đang khóa) |
| Hành động | IS_ACTIVE = 0 (khóa) | IS_ACTIVE = 1 (mở khóa) |

---

### 6.7. DELETE - Xóa nghiệp vụ

**Mục đích**: Xóa nghiệp vụ. Hệ thống gọi `Truncate` bên trong Manager.

**Cách gọi**: `POST api/EmrBusiness/Delete` với body chứa ID (kiểu long)

**Điều kiện**: Bản ghi phải đang **mở khóa** và **không có ràng buộc** (constraint) với dữ liệu khác.

**Lưu ý đặc biệt**: Khác với EmrAttachment, ở Delete Controller truyền `long` ID trực tiếp xuống Manager (không tạo entity wrapper).

```
Client          Controller       ManagerCtn    Manager       DocBizObj     Validation        DAO            Database
  │                 │                │             │              │              │              │                │
  │ POST /Delete    │                │             │              │              │              │                │
  │ {ApiData: 123}  │                │             │              │              │              │                │
  │  (gửi ID)       │                │             │              │              │              │                │
  │────────────────>│                │             │              │              │              │                │
  │                 │───────────────>│             │              │              │              │                │
  │                 │                │────────────>│              │              │              │                │
  │                 │                │             │ Truncate()   │              │              │                │
  │                 │                │             │─────────────>│              │              │                │
  │                 │                │             │              │              │              │                │
  │                 │                │             │              │ VALIDATE:    │              │                │
  │                 │                │             │              │───────────>│              │                │
  │                 │                │             │              │  ✓ Bản ghi tồn tại        │                │
  │                 │                │             │              │  ✓ Chưa bị xóa            │                │
  │                 │                │             │              │  ✓ IS_ACTIVE == 1 (mở khóa)│                │
  │                 │                │             │              │  ✓ Không vi phạm constraint│                │
  │                 │                │             │              │    (không có EMR_FLOW      │                │
  │                 │                │             │              │     đang tham chiếu?)      │                │
  │                 │                │             │              │              │              │                │
  │                 │                │             │              │  Truncate(entity)           │                │
  │                 │                │             │              │────────────────────────────>│                │
  │                 │                │             │              │              │              │ DELETE FROM    │
  │                 │                │             │              │              │              │ EMR_BUSINESS   │
  │                 │                │             │              │              │              │ WHERE ID = ?   │
  │                 │                │             │              │              │              │───────────────>│
  │                 │                │             │              │              │              │  success/fail  │
  │                 │                │             │              │              │              │<───────────────│
  │  ApiResult      │                │             │              │              │              │                │
  │  {Data: bool}   │                │             │              │              │              │                │
  │<────────────────│                │             │              │              │              │                │
```

---

## 7. Sơ đồ Validation - Mỗi API kiểm tra gì?

```
╔══════════════════════════════════════════════════════════════════════════════╗
║  CREATE (Entity)                                                              ║
║                                                                               ║
║  ✓ BUSINESS_NAME not empty          (CheckVerifyValidData)                    ║
║  ✓ BUSINESS_CODE chưa tồn tại      (CheckVerifyExistsCode)                   ║
║        │                                                                      ║
║        ▼                                                                      ║
║    ✅ OK → INSERT EMR_BUSINESS                                                 ║
╠══════════════════════════════════════════════════════════════════════════════╣
║  CREATE BY SDO (Tạo nghiệp vụ + luồng + người ký)                            ║
║                                                                               ║
║  Bước 1: Kiểm tra SDO                                                        ║
║    ✓ BusinessName not empty                                                   ║
║    ✓ EmrFlows có ít nhất 1 item                                               ║
║    ✓ Mỗi Flow: FlowCode not empty                                            ║
║    ✓ Mỗi Flow: FlowName not empty                                            ║
║    ✓ Mỗi Flow: NumOrder > 0                                                  ║
║    ✓ Mỗi Flow: SignerIds có ít nhất 1 ID                                     ║
║        │                                                                      ║
║        ▼                                                                      ║
║  Bước 2: Kiểm tra trùng lặp                                                  ║
║    ✓ Không có 2 Flow trùng (FlowCode + NumOrder)     (CheckVerifyDuplicate)   ║
║    ✓ Tất cả SignerIds tồn tại trong bảng EMR_SIGNER                          ║
║        │                                                                      ║
║        ▼                                                                      ║
║    ✅ OK → INSERT EMR_BUSINESS + EMR_FLOW (N) + EMR_SIGNER_FLOW (N)           ║
╠══════════════════════════════════════════════════════════════════════════════╣
║  UPDATE                                                                       ║
║                                                                               ║
║    ✓ BUSINESS_NAME not empty          (CheckVerifyValidData)                  ║
║    ✓ Bản ghi tồn tại và chưa xóa     (CheckVerifyId)                         ║
║    ✓ BUSINESS_CODE unique (nếu đổi)   (CheckVerifyExistsCode)                 ║
║    ✓ IS_ACTIVE == 1 (mở khóa)         (CheckVerifyIsUnlock)                  ║
║        │                                                                      ║
║        ▼                                                                      ║
║    ✅ OK → UPDATE (DenyUpdate: CREATOR, APP_CREATOR, CREATE_TIME)              ║
╠══════════════════════════════════════════════════════════════════════════════╣
║  LOCK                                                                         ║
║                                                                               ║
║    ✓ Bản ghi tồn tại và chưa xóa     (CheckVerifyId)                         ║
║    ✓ IS_ACTIVE == 1 (đang mở)         (CheckVerifyIsUnlock)                   ║
║        │                                                                      ║
║        ▼                                                                      ║
║    ✅ OK → SET IS_ACTIVE = 0                                                   ║
╠══════════════════════════════════════════════════════════════════════════════╣
║  UNLOCK                                                                       ║
║                                                                               ║
║    ✓ Bản ghi tồn tại và chưa xóa     (CheckVerifyId)                         ║
║    ✓ IS_ACTIVE != 1 (đang khóa)       (CheckVerifyIsLock)                     ║
║        │                                                                      ║
║        ▼                                                                      ║
║    ✅ OK → SET IS_ACTIVE = 1                                                   ║
╠══════════════════════════════════════════════════════════════════════════════╣
║  DELETE                                                                       ║
║                                                                               ║
║    ✓ Bản ghi tồn tại và chưa xóa     (CheckVerifyId)                         ║
║    ✓ IS_ACTIVE == 1 (mở khóa)         (CheckVerifyIsUnlock)                  ║
║    ✓ Không vi phạm ràng buộc          (CheckVerifyConstraint)                 ║
║        │                                                                      ║
║        ▼                                                                      ║
║    ✅ OK → DELETE / TRUNCATE                                                   ║
╚══════════════════════════════════════════════════════════════════════════════╝
```

---

## 8. Factory Pattern - Chọn Behavior theo kiểu dữ liệu

```
╔══════════════════════════════════════════════════════════════════════╗
║  CREATE FACTORY                                                      ║
║                                                                      ║
║  Input ──> Kiểu dữ liệu?                                            ║
║              │                                                       ║
║              ├── EmrBusinessCreateSDO ──> CreateBySdoBehaviorSDO     ║
║              │                           (Tạo 3 bảng: Business +    ║
║              │                            Flow + SignerFlow)         ║
║              │                                                       ║
║              ├── EMR_BUSINESS         ──> CreateBehaviorEv           ║
║              │                           (Tạo 1 bảng trực tiếp)     ║
║              │                                                       ║
║              └── List<EMR_BUSINESS>   ──> CreateBehaviorListEv       ║
║                                           (Tạo hàng loạt)           ║
╠══════════════════════════════════════════════════════════════════════╣
║  UPDATE FACTORY                                                      ║
║                                                                      ║
║  Input ──> Kiểu dữ liệu?                                            ║
║              ├── EMR_BUSINESS         ──> UpdateBehaviorEv           ║
║              └── List<EMR_BUSINESS>   ──> UpdateBehaviorListEv       ║
╠══════════════════════════════════════════════════════════════════════╣
║  DELETE FACTORY                                                      ║
║                                                                      ║
║  Input ──> Kiểu dữ liệu?                                            ║
║              ├── EMR_BUSINESS         ──> DeleteBehaviorEv           ║
║              └── List<EMR_BUSINESS>   ──> DeleteBehaviorListEv       ║
╠══════════════════════════════════════════════════════════════════════╣
║  TRUNCATE FACTORY                                                    ║
║                                                                      ║
║  Input ──> Kiểu dữ liệu?                                            ║
║              ├── EMR_BUSINESS         ──> TruncateBehaviorEv         ║
║              ├── long                 ──> TruncateBehaviorId         ║
║              ├── List<EMR_BUSINESS>   ──> TruncateBehaviorListEv     ║
║              └── List<long>           ──> TruncateBehaviorListId     ║
╠══════════════════════════════════════════════════════════════════════╣
║  LOCK / UNLOCK FACTORY                                               ║
║                                                                      ║
║  Input ──> Kiểu dữ liệu?                                            ║
║              ├── EMR_BUSINESS ──> Lock/UnlockBehaviorEv              ║
║              └── long         ──> Lock/UnlockBehaviorId              ║
╠══════════════════════════════════════════════════════════════════════╣
║  GET BEHAVIOR FACTORY                                                ║
║                                                                      ║
║  Input ──> Kiểu dữ liệu?                                            ║
║              ├── EmrBusinessFilterQuery ──> GetBehaviorFilterQuery   ║
║              ├── long                  ──> GetBehaviorId             ║
║              ├── string                ──> GetBehaviorCode           ║
║              └── List<long>            ──> GetBehaviorListId         ║
╚══════════════════════════════════════════════════════════════════════╝
```

---

## 9. Bảng tổng hợp API

| # | API | HTTP Method | URI | Gửi lên (Input) | Nhận về (Output) |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrBusiness/Get` | Query string (filter params) | Danh sách `EMR_BUSINESS` |
| 2 | Create | **POST** | `api/EmrBusiness/Create` | JSON: `EMR_BUSINESS` | 1 `EMR_BUSINESS` vừa tạo |
| 3 | CreateBySdo | **POST** | `api/EmrBusiness/CreateBySdo` | JSON: `EmrBusinessCreateSDO` | 1 `EMR_BUSINESS` vừa tạo |
| 4 | Update | **POST** | `api/EmrBusiness/Update` | JSON: `EMR_BUSINESS` đầy đủ | `EMR_BUSINESS` sau khi sửa |
| 5 | Lock | **POST** | `api/EmrBusiness/Lock` | JSON: `EMR_BUSINESS` (cần ID) | `EMR_BUSINESS` đã khóa |
| 6 | Unlock | **POST** | `api/EmrBusiness/Unlock` | JSON: `EMR_BUSINESS` (cần ID) | `EMR_BUSINESS` đã mở khóa |
| 7 | Delete | **POST** | `api/EmrBusiness/Delete` | JSON: `long` (ID bản ghi) | `true` / `false` |
| 8 | DeleteList | **POST** | `api/EmrBusiness/DeleteList` | JSON: `List<long>` (IDs) | `true` / `false` |

> TK-328: `Delete` và `DeleteList` chỉ cho **người tạo** (`CREATOR` = tài khoản đăng nhập) xóa — kiểm tra `EmrBusinessCheckVerifyIsCreator` đặt trong `Truncate/EmrBusinessTruncateBehaviorId` và `...ListId` (nhánh mà `EmrBusinessManager.Delete` thực sự gọi).

---

## 10. Ví dụ Request / Response cho từng API

### 10.1. GET

```
GET api/EmrBusiness/Get?KEY_WORD=noi_tru&IS_ACTIVE=1&Start=0&Limit=10
```

Response:
```json
{
  "Success": true,
  "Count": 1,
  "Data": [
    {
      "ID": 1,
      "BUSINESS_CODE": "NOI_TRU_01",
      "BUSINESS_NAME": "Quy trình khám nội trú",
      "DEPARTMENT_CODE": "KHOA_NOI",
      "DEPARTMENT_NAME": "Khoa Nội",
      "IS_ACTIVE": 1,
      "IS_DELETE": null,
      "CREATE_TIME": 1700000000,
      "CREATOR": "admin"
    }
  ]
}
```

### 10.2. CREATE (Entity)

```
POST api/EmrBusiness/Create
Content-Type: application/json
```
```json
{
  "ApiData": {
    "BUSINESS_CODE": "NOI_TRU_01",
    "BUSINESS_NAME": "Quy trình khám nội trú",
    "DEPARTMENT_CODE": "KHOA_NOI",
    "DEPARTMENT_NAME": "Khoa Nội"
  }
}
```

### 10.3. CREATE BY SDO (Tạo nghiệp vụ + luồng + người ký)

```
POST api/EmrBusiness/CreateBySdo
Content-Type: application/json
```
```json
{
  "ApiData": {
    "BusinessCode": "NOI_TRU_01",
    "BusinessName": "Quy trình khám nội trú",
    "EmrFlows": [
      {
        "FlowCode": "TIEP_NHAN",
        "FlowName": "Bước 1: Tiếp nhận bệnh nhân",
        "NumOrder": 1,
        "RoomCode": "PHONG_101",
        "RoomName": "Phòng tiếp nhận",
        "RoomTypeCode": "TIEP_NHAN",
        "SignerIds": [10, 11]
      },
      {
        "FlowCode": "KHAM",
        "FlowName": "Bước 2: Khám bệnh",
        "NumOrder": 2,
        "RoomCode": "PHONG_201",
        "RoomName": "Phòng khám",
        "RoomTypeCode": "KHAM_BENH",
        "SignerIds": [20]
      },
      {
        "FlowCode": "KY_DUYET",
        "FlowName": "Bước 3: Ký duyệt",
        "NumOrder": 3,
        "SignerIds": [30, 31, 32]
      }
    ]
  }
}
```

> **Giải thích**: Request trên sẽ tạo:
> - 1 EMR_BUSINESS (nghiệp vụ "Quy trình khám nội trú")
> - 3 EMR_FLOW (3 bước: Tiếp nhận → Khám → Ký duyệt)
> - 5 EMR_SIGNER_FLOW (tổng 2+1+3 người ký liên kết với các bước)

### 10.4. UPDATE

```
POST api/EmrBusiness/Update
Content-Type: application/json
```
```json
{
  "ApiData": {
    "ID": 1,
    "BUSINESS_CODE": "NOI_TRU_02",
    "BUSINESS_NAME": "Quy trình khám nội trú (cập nhật)",
    "DEPARTMENT_CODE": "KHOA_NOI",
    "DEPARTMENT_NAME": "Khoa Nội tổng hợp",
    "IS_ACTIVE": 1
  }
}
```

### 10.5. LOCK

```
POST api/EmrBusiness/Lock
Content-Type: application/json
```
```json
{
  "ApiData": {
    "ID": 1
  }
}
```

### 10.6. UNLOCK

```
POST api/EmrBusiness/Unlock
Content-Type: application/json
```
```json
{
  "ApiData": {
    "ID": 1
  }
}
```

### 10.7. DELETE

```
POST api/EmrBusiness/Delete
Content-Type: application/json
```
```json
{
  "ApiData": 1
}
```

---

## 11. Bảng Error Codes (Mã lỗi)

| Bug Code | Ý nghĩa | Khi nào xảy ra? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | Truyền thiếu BUSINESS_NAME, FlowCode, FlowName, SignerIds... |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại hoặc đã bị xóa |
| `Common__MaDaTonTaiTrenHeThong` | Mã đã tồn tại | BUSINESS_CODE bị trùng |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Update/Delete bản ghi đã Lock |
| `Common__DuLieuDangMoKhoa` | Dữ liệu đang mở khóa | Cố Lock bản ghi đã mở rồi |
| `Common__DuLieuDoNguoiKhacTao` | Dữ liệu do người khác tạo | Cố thao tác bản ghi không phải mình tạo |
| `Common__FactoryKhoiTaoDoiTuongThatBai` | Factory tạo đối tượng thất bại | Truyền sai kiểu dữ liệu |
| `EmrBusiness__TaoThatBai` | Tạo nghiệp vụ thất bại | Lỗi INSERT vào DB |
| `EmrBusiness__SuaThatBai` | Sửa nghiệp vụ thất bại | Lỗi UPDATE vào DB |
| `EmrBusiness__XoaThatBai` | Xóa nghiệp vụ thất bại | Lỗi DELETE hoặc vi phạm constraint |

---

## 12. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: Khóa / Mở khóa
Bản ghi đã khóa (`IS_ACTIVE = 0`) **không thể sửa hoặc xóa**. Muốn sửa/xóa phải gọi API Unlock trước.

### Quy tắc 2: Mã nghiệp vụ phải duy nhất
`BUSINESS_CODE` phải **unique** trên toàn hệ thống. Khi Create hoặc Update đều kiểm tra.

### Quy tắc 3: CreateBySdo tạo 3 bảng trong 1 transaction
API `CreateBySdo` tạo cùng lúc EMR_BUSINESS + EMR_FLOW + EMR_SIGNER_FLOW. Nếu bất kỳ bước nào thất bại → **rollback toàn bộ**.

### Quy tắc 4: Validate luồng phức tạp
Khi CreateBySdo:
- Không được có 2 Flow trùng (cùng FlowCode + NumOrder)
- Tất cả SignerIds phải tồn tại trong bảng EMR_SIGNER
- Mỗi Flow phải có ít nhất 1 Signer

### Quy tắc 5: DenyUpdate - Không sửa được field tạo
Các field `CREATOR`, `APP_CREATOR`, `CREATE_TIME` **không thể thay đổi** sau khi tạo, dù gọi API Update.

### Quy tắc 6: Kiểm tra constraint trước khi xóa
API Delete kiểm tra ràng buộc (constraint) trước khi xóa. Nếu nghiệp vụ đang có EMR_FLOW tham chiếu → không cho xóa.

---

## 13. So sánh với EmrAttachment (để dev dễ hình dung)

| Tiêu chí | EmrAttachment | EmrBusiness |
|-----------|---------------|-------------|
| **Bảng chính** | EMR_ATTACHMENT | EMR_BUSINESS |
| **Bảng liên quan** | Không | EMR_FLOW, EMR_SIGNER_FLOW |
| **Create đơn giản** | Có (entity) | Có (entity) |
| **Create phức tạp** | CreateWithFile (multipart upload) | CreateBySdo (tạo 3 bảng) |
| **Upload file** | Có (FSS) | Không |
| **Mã unique** | Không | Có (BUSINESS_CODE) |
| **Keyword search** | Không | Có (KEY_WORD filter) |
| **Delete** | Xóa mềm (IS_DELETE=1) | Truncate (có thể xóa cứng) |
| **DenyUpdate fields** | Không | CREATOR, APP_CREATOR, CREATE_TIME |
| **Constraint check** | Không | Có (trước khi xóa) |

---

## 14. Lỗi thường gặp khi code (FAQ)

### Lỗi 1: "Mã đã tồn tại trên hệ thống"
**Nguyên nhân**: BUSINESS_CODE bị trùng với bản ghi khác.
**Cách sửa**: Đổi BUSINESS_CODE hoặc kiểm tra bằng API Get trước khi tạo.

### Lỗi 2: "Thiếu thông tin bắt buộc" khi CreateBySdo
**Nguyên nhân**: Thiếu 1 trong các field required: BusinessName, FlowCode, FlowName, NumOrder, SignerIds.
**Cách sửa**: Kiểm tra lại JSON request, đảm bảo mỗi Flow có đủ FlowCode, FlowName, NumOrder > 0, và ít nhất 1 SignerId.

### Lỗi 3: Tạo bySdo thành công nhưng thiếu SignerFlow
**Nguyên nhân**: SignerIds chứa ID không tồn tại trong bảng EMR_SIGNER → validation fail → rollback.
**Cách sửa**: Kiểm tra SignerIds có tồn tại trong EMR_SIGNER trước khi gọi API.

### Lỗi 4: Update nhưng CREATOR bị đổi
**Nguyên nhân**: Hiểu nhầm - `CREATOR`, `APP_CREATOR`, `CREATE_TIME` được bảo vệ, dù gửi giá trị mới cũng bị ignore.
**Cách sửa**: Không cần sửa, đây là by design. Các field này không bao giờ thay đổi.

### Lỗi 5: Delete bị từ chối dù bản ghi đang mở khóa
**Nguyên nhân**: Nghiệp vụ đang có EMR_FLOW tham chiếu → constraint check fail.
**Cách sửa**: Xóa các EMR_FLOW liên quan trước, hoặc dùng logic xóa cascade nếu có.

### Lỗi 6: Factory khởi tạo đối tượng thất bại
**Nguyên nhân**: Gọi API Create nhưng truyền sai kiểu data (ví dụ gửi `long` thay vì `EMR_BUSINESS`).
**Cách sửa**: Kiểm tra kiểu data đúng với API đang gọi (Create cần Entity, CreateBySdo cần SDO).

---

## 15. Cấu trúc thư mục code liên quan

```
EMR.API/Controllers/
  ├── EmrBusinessController.cs              # Create, CreateBySdo, Update, Lock, Unlock, Delete
  └── EmrBusinessControllerGet.cs           # Get

EMR.BusinessManager/
  ├── Manager/EmrBusinessManager.cs         # Manager điều phối Create/Update/Lock/Unlock/Delete
  └── DocumentBO/EmrBusiness/
      ├── Create/
      │   ├── EmrBusinessCreateFactory.cs           # Chọn behavior tạo mới
      │   ├── EmrBusinessCreateBehaviorEv.cs        # Tạo từ entity (1 bảng)
      │   ├── EmrBusinessCreateBehaviorListEv.cs    # Tạo hàng loạt
      │   └── EmrBusinessCreateBySdoBehaviorSDO.cs  # Tạo từ SDO (3 bảng)
      ├── Update/
      │   ├── EmrBusinessUpdateFactory.cs
      │   ├── EmrBusinessUpdateBehaviorEv.cs
      │   └── EmrBusinessUpdateBehaviorListEv.cs
      ├── Delete/
      │   ├── EmrBusinessDeleteFactory.cs
      │   ├── EmrBusinessDeleteBehaviorEv.cs
      │   └── EmrBusinessDeleteBehaviorListEv.cs
      ├── Truncate/
      │   ├── EmrBusinessTruncateFactory.cs
      │   ├── EmrBusinessTruncateBehaviorEv.cs
      │   ├── EmrBusinessTruncateBehaviorId.cs
      │   ├── EmrBusinessTruncateBehaviorListEv.cs
      │   └── EmrBusinessTruncateBehaviorListId.cs
      └── ChangeLock/
          ├── Lock/    # LockFactory, LockBehaviorEv, LockBehaviorId
          └── Unlock/  # UnlockFactory, UnlockBehaviorEv, UnlockBehaviorId

EMR.GetManager/
  ├── Manager/EmrBusinessGetManager.cs
  └── GetBusinessBO/EmrBusiness/Ev/
      ├── EmrBusinessFilterQuery.cs             # Build LINQ filter + keyword search
      ├── EmrBusinessGetBehaviorFactory.cs
      ├── EmrBusinessGetBehaviorFilterQuery.cs  # Đọc theo filter
      ├── EmrBusinessGetBehaviorId.cs           # Đọc theo 1 ID
      ├── EmrBusinessGetBehaviorCode.cs         # Đọc theo code
      └── EmrBusinessGetBehaviorListId.cs       # Đọc theo list ID

EMR.CheckBusiness/EmrBusiness/
  ├── EmrBusinessCheckVerifyValidData.cs    # Kiểm tra data đầu vào hợp lệ
  ├── EmrBusinessCheckVerifyId.cs           # Kiểm tra bản ghi tồn tại
  ├── EmrBusinessCheckVerifyCode.cs         # Kiểm tra bản ghi theo code
  ├── EmrBusinessCheckVerifyExistsCode.cs   # Kiểm tra mã trùng
  ├── EmrBusinessCheckVerifyDuplicate.cs    # Kiểm tra Flow trùng + Signer tồn tại
  ├── EmrBusinessCheckVerifyIsLock.cs       # Kiểm tra đang khóa
  ├── EmrBusinessCheckVerifyIsUnlock.cs     # Kiểm tra đang mở khóa
  ├── EmrBusinessCheckVerifyIsCreator.cs    # Kiểm tra người tạo
  └── EmrBusinessCheckVerifyConstraint.cs   # Kiểm tra ràng buộc trước khi xóa

EMR.DAO/EmrBusiness/
  ├── EmrBusinessDAO.cs           # DAO chính, điều phối workers
  ├── EmrBusinessCreate.cs        # Worker tạo bản ghi
  ├── EmrBusinessUpdate.cs        # Worker cập nhật
  ├── EmrBusinessGet.cs           # Worker đọc (hỗ trợ cả View)
  ├── EmrBusinessTruncate.cs      # Worker xóa cứng
  ├── EmrBusinessDelete.cs        # Worker xóa
  └── EmrBusinessCheck.cs         # Worker kiểm tra trạng thái

EMR.DAO/StagingObject/
  └── EmrBusinessSO.cs            # Chứa LINQ expressions cho query

EMR.EFMODEL/DataModels/EMR_BUSINESS.cs     # Entity model (map với bảng DB)
EMR.SDO/EmrBusinessCreateSDO.cs            # SDO cho CreateBySdo
EMR.SDO/EmrFlowCreateSDO.cs               # SDO cho Flow (con của BusinessCreateSDO)
EMR.Filter/EmrBusinessFilter.cs            # Filter fields (dùng cho Get)
EMR.URI/EmrBusiness.cs                     # Hằng số URI cho từng API
```
