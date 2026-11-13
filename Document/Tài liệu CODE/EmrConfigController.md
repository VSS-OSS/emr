# Tài Liệu Nghiệp Vụ - EmrConfigController

## Quản lý cấu hình hệ thống (Config) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_CONFIG** là bảng lưu trữ **cấu hình** (settings) của hệ thống bệnh án điện tử. Mỗi bản ghi là một cặp **KEY - VALUE**, giống như file `appsettings.json` nhưng lưu trong database để có thể thay đổi runtime mà không cần restart ứng dụng.

> **Ví dụ dễ hiểu**: Giống như phần "Cài đặt" trên điện thoại. Mỗi mục cài đặt có 1 tên (KEY) và 1 giá trị (VALUE). Ví dụ: KEY = "MAX_UPLOAD_SIZE", VALUE = "10MB".

### Controller này có bao nhiêu API?

Tổng cộng **8 API**, chia làm 5 nhóm:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách cấu hình (filter, tìm kiếm keyword, phân trang) |
| **Tạo mới** | Create | Tạo 1 cấu hình mới |
| **Cập nhật** | Update | Sửa 1 cấu hình |
| | UpdateList | Sửa **nhiều** cấu hình cùng lúc (batch update) |
| **Khóa/Mở** | Lock | Khóa cấu hình → không ai sửa/xóa được |
| | Unlock | Mở khóa cấu hình → cho phép sửa/xóa |
| **Xóa** | Delete | Xóa cấu hình |
| **Đặc biệt** | ResetAll | Reload toàn bộ cấu hình từ DB vào bộ nhớ (cache) |

### Điểm đặc biệt so với các module khác

1. **KEY phải duy nhất**: Mỗi cấu hình có 1 KEY unique, hệ thống dùng KEY để tra cứu
2. **ResetAll**: API đặc biệt để reload cache cấu hình - không có ở controller nào khác
3. **UpdateList**: Hỗ trợ cập nhật hàng loạt nhiều config trong 1 request
4. **Tra cứu bằng KEY**: Ngoài tra cứu bằng ID, còn hỗ trợ tra cứu bằng KEY (string)
5. **Dùng ConfigBO**: Thay vì `DocumentBusinessObject` như các module khác, module này dùng `ConfigBusinessObject`

---

## 2. Sơ đồ kiến trúc tổng quan

```
┌──────────────────────────────────────────────────────────────────────┐
│                          API LAYER                                    │
│  Nhiệm vụ: Nhận HTTP request, parse dữ liệu, trả HTTP response      │
│                                                                       │
│  ┌──────────────────────────────┐  ┌──────────────────────────────┐  │
│  │  EmrConfigController         │  │  EmrConfigControllerGet      │  │
│  │  Create, Update, UpdateList, │  │  Get                         │  │
│  │  Lock, Unlock, Delete,       │  │                              │  │
│  │  ResetAll                    │  │                              │  │
│  └──────────────┬───────────────┘  └──────────────┬───────────────┘  │
└─────────────────┼─────────────────────────────────┼──────────────────┘
                  │ ManagerContainer                │ ManagerContainer
                  │                                 │
          ┌───────┴───────┐                         │
          │               │                         │
          ▼               ▼                         ▼
┌─────────────────────────────────────────────────────────────────────┐
│                     MANAGER LAYER                                    │
│                                                                      │
│  ┌────────────────────┐  ┌────────────────┐  ┌───────────────────┐  │
│  │ EmrConfigManager   │  │ ConfigReset    │  │EmrConfigGetManager│  │
│  │ (CUD + Lock/Unlock)│  │ (ResetAll)     │  │ (Đọc dữ liệu)    │  │
│  └─────────┬──────────┘  └────────────────┘  └─────────┬─────────┘  │
└────────────┼─────────────────────────────────────────────┼──────────┘
             ▼                                             ▼
┌─────────────────────────────────────────────────────────────────────┐
│                   BUSINESS LOGIC LAYER                                │
│                                                                      │
│  ┌─────────────────────────────┐  ┌──────────────────────────────┐  │
│  │  ConfigBusinessObject       │  │  GetConfigBusiness           │  │
│  │  (Khác DocumentBO!)         │  │  (Chỉ đọc dữ liệu)          │  │
│  └──────────────┬──────────────┘  └──────────────┬───────────────┘  │
└─────────────────┼────────────────────────────────┼──────────────────┘
                  ▼                                ▼
┌─────────────────────────────────────────────────────────────────────┐
│                      FACTORY LAYER                                    │
│                                                                      │
│  ┌──────────┐┌──────────┐┌──────────┐┌──────────┐┌──────────────┐  │
│  │ Create   ││ Update   ││Truncate  ││  Lock/   ││ GetBehavior  │  │
│  │ Factory  ││ Factory  ││ Factory  ││ Unlock   ││   Factory    │  │
│  │          ││          ││          ││ Factory  ││              │  │
│  └────┬─────┘└────┬─────┘└────┬─────┘└────┬─────┘└──────┬───────┘  │
└───────┼───────────┼───────────┼───────────┼──────────────┼──────────┘
        ▼           ▼           ▼           ▼              ▼
┌─────────────────────────────────────────────────────────────────────┐
│                     BEHAVIOR LAYER                                    │
│                                                                      │
│  ┌────────────┐┌────────────┐┌────────────┐┌────────┐┌───────────┐ │
│  │CreateBhvr  ││UpdateBhvr  ││TruncBhvr   ││Lock/   ││GetBhvr    │ │
│  │ Ev /       ││ Ev /       ││ Ev / Id /  ││Unlock  ││FilterQuery│ │
│  │ ListEv     ││ ListEv     ││ ListEv /   ││Bhvr    ││ / Id /    │ │
│  │            ││            ││ ListId     ││Ev / Id ││ Key /     │ │
│  │            ││            ││            ││        ││ ListId    │ │
│  └──────┬─────┘└──────┬─────┘└──────┬─────┘└───┬────┘└──────┬────┘ │
└─────────┼─────────────┼─────────────┼──────────┼────────────┼──────┘
          ▼             ▼             ▼          ▼            │
┌────────────────────────────────────────────────────┐       │
│             VALIDATION LAYER                        │       │
│                                                     │       │
│  ┌────────────────┐ ┌─────────────────────────┐    │       │
│  │CheckVerifyValid│ │ CheckVerifyId            │    │       │
│  │Data (KEY req.) │ │                          │    │       │
│  ├────────────────┤ ├─────────────────────────┤    │       │
│  │CheckVerifyIs   │ │ CheckVerifyIsUnlock     │    │       │
│  │Lock            │ │                          │    │       │
│  ├────────────────┤ ├─────────────────────────┤    │       │
│  │CheckVerify     │ │ CheckVerifyIsCreator    │    │       │
│  │ExistsKey       │ │                          │    │       │
│  ├────────────────┤ ├─────────────────────────┤    │       │
│  │CheckVerify     │ │                          │    │       │
│  │Constraint      │ │                          │    │       │
│  └────────────────┘ └─────────────────────────┘    │       │
└────────────────────────┬───────────────────────────┘       │
                         ▼                                    ▼
┌─────────────────────────────────────────────────────────────────────┐
│                        DAO LAYER                                     │
│                                                                      │
│  ┌────────────────────────────────────────────────────────────┐     │
│  │                    EmrConfigDAO                              │     │
│  └───┬────────┬────────┬────────┬─────────┬────────┬──────────┘     │
│      ▼        ▼        ▼        ▼         ▼        ▼               │
│  ┌──────┐┌───────┐┌──────┐┌────────┐┌───────┐┌────────────────┐   │
│  │Create││Update ││ Get  ││Truncate││ Check ││ Plus Methods   │   │
│  │Worker││Worker ││Worker││ Worker ││ Worker││ GetByKey       │   │
│  │      ││       ││      ││        ││       ││ GetDicByKey    │   │
│  │      ││       ││      ││        ││       ││ ExistsKey      │   │
│  └──────┘└───────┘└──────┘└────────┘└───────┘└────────────────┘   │
└──────────────────────────┬──────────────────────────────────────────┘
                           ▼
┌─────────────────────────────────────────────────────────────────────┐
│                      HỆ THỐNG BÊN NGOÀI                             │
│  ┌──────────────────────────────────────────────────────────────┐   │
│  │    Oracle Database - Bảng EMR_CONFIG                          │   │
│  └──────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────┘
```

---

## 3. Sơ đồ State Machine (Vòng đời trạng thái)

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
              │     │  ✓ Được phép UpdateList   │     │
              │     │  ✓ Được phép Delete       │     │
              │     │  ✓ Được phép Lock         │     │
              │     └─────┬──────────┬──────────┘     │
              │           │          │                │
              │   API Lock│          │API Delete      │ API Unlock
              │           │          │                │
              │           ▼          ▼                │
              │  ┌──────────────┐  ┌────────────────┐ │
              │  │  ĐÃ KHÓA    │  │  ĐÃ XÓA       │ │
              │  │ (IS_ACTIVE=0)│  │ (Truncate)     │ │
              │  │              │  │                │ │
              │  │ ✗ Ko Update  │  │                │ │
              │  │ ✗ Ko Delete  │  │                │ │
              │  │              │  │                │ │
              │  │ Phải Unlock  │  │                │ │
              │  │ trước        │  │                │ │
              └──┤              │  └────────────────┘ │
                 └──────┬───────┘                     │
                        └─────────────────────────────┘
```

---

## 4. Data Model (Mô hình dữ liệu)

### 4.1. EMR_CONFIG - Bảng cấu hình chính

Mỗi bản ghi là **1 cặp KEY-VALUE** cấu hình của hệ thống.

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng | Tự động |
| `KEY` | `string` | Tên cấu hình (**phải duy nhất**) | **Có** |
| `VALUE` | `string` | Giá trị cấu hình | Không |
| `DEFAULT_VALUE` | `string` | Giá trị mặc định | Không |
| `DESCRIPTION` | `string` | Mô tả ý nghĩa cấu hình | Không |
| `MODULE_LINKS` | `string` | Module liên quan | Không |
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = đã khóa | Mặc định 1 |
| `IS_DELETE` | `short?` | `1` = đã xóa mềm | Mặc định null |
| `GROUP_CODE` | `string` | Mã nhóm / module | Không |
| `CREATE_TIME` | `long?` | Thời gian tạo | Hệ thống tự gán |
| `MODIFY_TIME` | `long?` | Thời gian sửa cuối | Hệ thống tự gán |
| `CREATOR` | `string` | Người tạo | Hệ thống tự gán |
| `MODIFIER` | `string` | Người sửa cuối | Hệ thống tự gán |
| `APP_CREATOR` | `string` | Ứng dụng tạo | Hệ thống tự gán |
| `APP_MODIFIER` | `string` | Ứng dụng sửa cuối | Hệ thống tự gán |

> **Ví dụ dữ liệu**:
> | KEY | VALUE | DEFAULT_VALUE | DESCRIPTION |
> |-----|-------|---------------|-------------|
> | MAX_UPLOAD_SIZE | 10 | 5 | Dung lượng upload tối đa (MB) |
> | ENABLE_SIGN | true | false | Bật/tắt chức năng ký số |
> | DEFAULT_DEPARTMENT | KHOA_NOI | KHOA_NOI | Khoa mặc định khi tạo BA |

### 4.2. EmrConfigFilter - Filter dùng cho Get

Kế thừa từ `FilterBase`, bổ sung:

| Field | Type | Mô tả |
|---|---|---|
| `KEY__EXACT` | `string` | Lọc chính xác theo KEY |
| `KEY_WORD` | `string` | Tìm kiếm toàn văn (tìm trong: KEY, VALUE, DEFAULT_VALUE, DESCRIPTION, GROUP_CODE, CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER) |

---

## 5. Luồng xử lý chi tiết từng API

### 5.1. GET - Lấy danh sách cấu hình

**Mục đích**: Xem danh sách cấu hình, hỗ trợ filter theo KEY, tìm kiếm keyword, phân trang.

**Cách gọi**: `GET api/EmrConfig/Get?KEY__EXACT=MAX_UPLOAD_SIZE` hoặc `?KEY_WORD=upload&Start=0&Limit=20`

**Đặc biệt**: Hỗ trợ tra cứu bằng KEY (string) ngoài ID - rất tiện khi biết tên cấu hình.

```
Client               Controller          ManagerCtn        GetManager       GetConfigBiz      GetBhvrFactory    GetBhvrFQ         FilterQuery       DAO               Database
  │                       │                   │                 │                 │                 │                 │                 │                 │                 │
  │ GET /Get?params       │                   │                 │                 │                 │                 │                 │                 │                 │
  │──────────────────────>│                   │                 │                 │                 │                 │                 │                 │                 │
  │                       │ Parse query       │                 │                 │                 │                 │                 │                 │                 │
  │                       │ → FilterQuery     │                 │                 │                 │                 │                 │                 │                 │
  │                       │──────────────────>│                 │                 │                 │                 │                 │                 │                 │
  │                       │                   │ Get<List>()     │                 │                 │                 │                 │                 │                 │
  │                       │                   │────────────────>│                 │                 │                 │                 │                 │                 │
  │                       │                   │                 │ Get<List>()     │                 │                 │                 │                 │                 │
  │                       │                   │                 │────────────────>│                 │                 │                 │                 │                 │
  │                       │                   │                 │                 │ MakeIGet()      │                 │                 │                 │                 │
  │                       │                   │                 │                 │────────────────>│                 │                 │                 │                 │
  │                       │                   │                 │                 │                 │                 │                 │                 │                 │
  │                       │                   │                 │                 │                 │  Chọn behavior:  │                 │                 │                 │
  │                       │                   │                 │                 │                 │  FilterQuery     │                 │                 │                 │
  │                       │                   │                 │                 │                 │  / Id / Key      │                 │                 │                 │
  │                       │                   │                 │                 │                 │  / ListId        │                 │                 │                 │
  │                       │                   │                 │                 │                 │                 │                 │                 │                 │
  │                       │                   │                 │                 │ Get()            │                 │                 │                 │                 │
  │                       │                   │                 │                 │────────────────────────────────>│                 │                 │                 │
  │                       │                   │                 │                 │                 │                 │ Query()          │                 │                 │
  │                       │                   │                 │                 │                 │                 │────────────────>│                 │                 │
  │                       │                   │                 │                 │                 │                 │                 │ Build LINQ:     │                 │
  │                       │                   │                 │                 │                 │                 │                 │ + KEY__EXACT    │                 │
  │                       │                   │                 │                 │                 │                 │                 │ + KEY_WORD      │                 │
  │                       │                   │                 │                 │                 │                 │                 │ + ID, IS_ACTIVE │                 │
  │                       │                   │                 │                 │                 │                 │ EmrConfigSO      │                 │                 │
  │                       │                   │                 │                 │                 │                 │<────────────────│                 │                 │
  │                       │                   │                 │                 │                 │                 │ Get(SO, param)   │                 │                 │
  │                       │                   │                 │                 │                 │                 │────────────────────────────────>│                 │
  │                       │                   │                 │                 │                 │                 │                 │                 │ SELECT ...      │
  │                       │                   │                 │                 │                 │                 │                 │                 │────────────────>│
  │                       │                   │                 │                 │                 │                 │                 │                 │ List<Entity>    │
  │                       │                   │                 │                 │                 │                 │                 │                 │<────────────────│
  │                       │                   │                 │                 │                 │                 │ List<Entity>     │                 │                 │
  │                       │                   │                 │                 │                 │                 │<────────────────────────────────│                 │
  │  ApiResult            │                   │                 │                 │                 │                 │                 │                 │                 │
  │  {Data, Count}        │                   │                 │                 │                 │                 │                 │                 │                 │
  │<──────────────────────│                   │                 │                 │                 │                 │                 │                 │                 │
```

**Tham số filter**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `KEY__EXACT` | Tìm chính xác theo KEY | `?KEY__EXACT=MAX_UPLOAD_SIZE` |
| `KEY_WORD` | Tìm kiếm toàn văn (9 fields) | `?KEY_WORD=upload` |
| `ID` | Lấy theo ID | `?ID=5` |
| `IDs` | Lấy theo danh sách ID | `?IDs=1,2,3` |
| `IS_ACTIVE` | Lọc trạng thái khóa | `?IS_ACTIVE=1` |
| `GROUP_CODE` | Lọc theo nhóm/module | `?GROUP_CODE=EMR` |
| `CREATOR` | Lọc theo người tạo | `?CREATOR=admin` |
| `ORDER_FIELD` | Sắp xếp (mặc định: MODIFY_TIME) | `?ORDER_FIELD=KEY` |
| `ORDER_DIRECTION` | Chiều sắp xếp | `?ORDER_DIRECTION=ASC` |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=20` |

---

### 5.2. CREATE - Tạo cấu hình mới

**Mục đích**: Thêm 1 cấu hình mới vào hệ thống.

**Cách gọi**: `POST api/EmrConfig/Create` với body JSON chứa `EMR_CONFIG`

**Điều kiện**: `KEY` phải có giá trị và **chưa tồn tại** trong hệ thống.

```
Client          Controller       ManagerCtn    Manager       ConfigBizObj  CreateFactory   BehaviorEv       Validation       DAO            Database
  │                 │                │             │              │              │              │                │              │                │
  │ POST /Create    │                │             │              │              │              │                │              │                │
  │ {EMR_CONFIG}    │                │             │              │              │              │                │              │                │
  │────────────────>│───────────────>│────────────>│─────────────>│─────────────>│              │                │              │                │
  │                 │                │             │              │  BehaviorEv  │              │                │              │                │
  │                 │                │             │              │<─────────────│              │                │              │                │
  │                 │                │             │              │──────────────────────────>│                │              │                │
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │ BƯỚC 1: VALIDATE             │                │
  │                 │                │             │              │              │              │───────────────>│              │                │
  │                 │                │             │              │              │              │  ✓ KEY not empty              │                │
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │ BƯỚC 2: KIỂM TRA KEY TRÙNG   │                │
  │                 │                │             │              │              │              │───────────────>│              │                │
  │                 │                │             │              │              │              │  ✓ KEY chưa tồn tại          │                │
  │                 │                │             │              │              │              │    trong DB                   │                │
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │ BƯỚC 3: LƯU VÀO DB           │                │
  │                 │                │             │              │              │              │────────────────────────────>│                │
  │                 │                │             │              │              │              │                │              │ INSERT INTO    │
  │                 │                │             │              │              │              │                │              │ EMR_CONFIG     │
  │                 │                │             │              │              │              │                │              │───────────────>│
  │                 │                │             │              │              │              │                │              │  success       │
  │                 │                │             │              │              │              │                │              │<───────────────│
  │                 │                │             │              │              │              │                │              │                │
  │                 │                │             │              │              │              │  Nếu thất bại → ROLLBACK     │                │
  │                 │                │             │              │              │              │  Truncate bản ghi vừa tạo    │                │
  │                 │                │             │              │              │              │                │              │                │
  │  ApiResult      │                │             │              │              │              │                │              │                │
  │  {EMR_CONFIG}   │                │             │              │              │              │                │              │                │
  │<────────────────│                │             │              │              │              │                │              │                │
```

---

### 5.3. UPDATE - Cập nhật 1 cấu hình

**Mục đích**: Sửa giá trị VALUE, DESCRIPTION, hoặc các thông tin khác của 1 cấu hình.

**Cách gọi**: `POST api/EmrConfig/Update` với body JSON chứa `EMR_CONFIG` đầy đủ

**Điều kiện**: Bản ghi phải mở khóa, KEY phải hợp lệ, nếu đổi KEY thì KEY mới phải unique.

```
Client          Controller       ManagerCtn    Manager       ConfigBizObj  Validation        DAO            Database
  │                 │                │             │              │              │              │                │
  │ POST /Update    │                │             │              │              │              │                │
  │ {EMR_CONFIG}    │                │             │              │              │              │                │
  │────────────────>│───────────────>│────────────>│─────────────>│              │              │                │
  │                 │                │             │              │              │              │                │
  │                 │                │             │              │ VALIDATE:    │              │                │
  │                 │                │             │              │───────────>│              │                │
  │                 │                │             │              │  ✓ Bản ghi tồn tại (ID)   │                │
  │                 │                │             │              │  ✓ KEY not empty           │                │
  │                 │                │             │              │  ✓ IS_ACTIVE == 1 (mở khóa)│                │
  │                 │                │             │              │  ✓ KEY unique (nếu đổi)    │                │
  │                 │                │             │              │              │              │                │
  │                 │                │             │              │  Update(entity)             │                │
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

### 5.4. UPDATE LIST - Cập nhật nhiều cấu hình cùng lúc

**Mục đích**: Sửa nhiều cấu hình trong 1 request. Rất tiện khi admin thay đổi nhiều settings cùng lúc.

**Cách gọi**: `POST api/EmrConfig/UpdateList` với body JSON chứa `List<EMR_CONFIG>`

**Nói đơn giản**: Giống Update nhưng truyền 1 **mảng** thay vì 1 object. Hệ thống validate và update từng cái, nếu 1 cái lỗi thì **rollback toàn bộ**.

```
Client          Controller                         ManagerCtn    Manager       ConfigBizObj  Validation        DAO            Database
  │                 │                                   │             │              │              │              │                │
  │ POST            │                                   │             │              │              │              │                │
  │ /UpdateList     │                                   │             │              │              │              │                │
  │ [Config1,       │                                   │             │              │              │              │                │
  │  Config2,       │                                   │             │              │              │              │                │
  │  Config3]       │                                   │             │              │              │              │                │
  │────────────────>│                                   │             │              │              │              │                │
  │                 │                                   │             │              │              │              │                │
  │                 │ ManagerCtn("Update", listData)     │             │              │              │              │                │
  │                 │──────────────────────────────────>│             │              │              │              │                │
  │                 │                                   │────────────>│              │              │              │                │
  │                 │                                   │             │─────────────>│              │              │                │
  │                 │                                   │             │              │              │              │                │
  │                 │                                   │             │              │ Factory nhận List<Entity>    │                │
  │                 │                                   │             │              │ → UpdateBehaviorListEv       │                │
  │                 │                                   │             │              │              │              │                │
  │                 │                                   │             │              │ VALIDATE MỖI ITEM:           │                │
  │                 │                                   │             │              │───────────>│              │                │
  │                 │                                   │             │              │  ✓ ID tồn tại              │                │
  │                 │                                   │             │              │  ✓ KEY not empty           │                │
  │                 │                                   │             │              │  ✓ IS_ACTIVE == 1          │                │
  │                 │                                   │             │              │  ✓ KEY unique cho mỗi item │                │
  │                 │                                   │             │              │              │              │                │
  │                 │                                   │             │              │ UpdateList(listData)        │                │
  │                 │                                   │             │              │────────────────────────────>│                │
  │                 │                                   │             │              │              │              │ BATCH UPDATE   │
  │                 │                                   │             │              │              │              │───────────────>│
  │                 │                                   │             │              │              │              │  success/fail  │
  │                 │                                   │             │              │              │              │<───────────────│
  │                 │                                   │             │              │              │              │                │
  │                 │                                   │             │              │  Nếu thất bại → ROLLBACK   │                │
  │                 │                                   │             │              │  TẤT CẢ (khôi phục cũ)     │                │
  │                 │                                   │             │              │              │              │                │
  │  ApiResult      │                                   │             │              │              │              │                │
  │  {List<Config>} │                                   │             │              │              │              │                │
  │<────────────────│                                   │             │              │              │              │                │
```

---

### 5.5. LOCK / UNLOCK

Giống các module khác:
- **Lock**: Kiểm tra tồn tại + đang mở → set IS_ACTIVE = 0
- **Unlock**: Kiểm tra tồn tại + đang khóa → set IS_ACTIVE = 1

---

### 5.6. DELETE - Xóa cấu hình

**Cách gọi**: `POST api/EmrConfig/Delete` với body `{ "ApiData": 123 }` (long ID)

**Điều kiện**: Bản ghi tồn tại, đang mở khóa, không vi phạm constraint.

Luồng xử lý giống Delete của các module khác: Controller gửi `long` ID → Manager gọi `Truncate`.

---

### 5.7. RESET ALL - Reload toàn bộ cache cấu hình (API ĐẶC BIỆT)

**Mục đích**: Khi admin thay đổi cấu hình trong database, ứng dụng cần **reload lại cache** để áp dụng giá trị mới. API này làm điều đó.

**Cách gọi**: `POST api/EmrConfig/ResetAll` (không cần body)

**Nói đơn giản**: Giống như bạn sửa file cấu hình rồi bấm nút "Reload" để ứng dụng đọc lại.

**Đặc biệt**: API này **không đi qua ManagerContainer**. Nó gọi trực tiếp `ConfigReset.ResetAll()`.

```
Client          Controller       ConfigReset        Loader           Các class CFG (reflection)
  │                 │                 │                 │                 │
  │ POST /ResetAll  │                 │                 │                 │
  │ (không cần body)│                 │                 │                 │
  │────────────────>│                 │                 │                 │
  │                 │                 │                 │                 │
  │                 │  new ConfigReset()                │                 │
  │                 │  .ResetAll()    │                 │                 │
  │                 │────────────────>│                 │                 │
  │                 │                 │                 │                 │
  │                 │                 │ BƯỚC 1: Reload DB config          │
  │                 │                 │ Loader.RefreshConfig()            │
  │                 │                 │────────────────>│                 │
  │                 │                 │                 │ Đọc lại toàn bộ │
  │                 │                 │                 │ EMR_CONFIG từ DB │
  │                 │                 │                 │ vào bộ nhớ       │
  │                 │                 │<────────────────│                 │
  │                 │                 │                 │                 │
  │                 │                 │ BƯỚC 2: Tìm tất cả class *CFG    │
  │                 │                 │ trong namespace EMR.ConfigManager │
  │                 │                 │ (dùng Reflection)                 │
  │                 │                 │                 │                 │
  │                 │                 │ BƯỚC 3: Gọi Reload() trên mỗi CFG│
  │                 │                 │─────────────────────────────────>│
  │                 │                 │                 │                 │ CFG_A.Reload()
  │                 │                 │                 │                 │ CFG_B.Reload()
  │                 │                 │                 │                 │ CFG_C.Reload()
  │                 │                 │                 │                 │ ...
  │                 │                 │  true            │                 │
  │                 │                 │<─────────────────────────────────│
  │                 │  ApiResult      │                 │                 │
  │                 │  {Data: true}   │                 │                 │
  │                 │<────────────────│                 │                 │
  │  ApiResult      │                 │                 │                 │
  │  {Data: true}   │                 │                 │                 │
  │<────────────────│                 │                 │                 │
```

> **Khi nào cần gọi ResetAll?** Sau khi dùng API Update/UpdateList/Create/Delete thay đổi config trong DB, gọi ResetAll để ứng dụng áp dụng giá trị mới ngay lập tức mà không cần restart.

---

## 6. Sơ đồ Validation - Mỗi API kiểm tra gì?

```
╔══════════════════════════════════════════════════════════════════════════╗
║  CREATE                                                                  ║
║    ✓ KEY not empty              (CheckVerifyValidData)                   ║
║    ✓ KEY chưa tồn tại          (CheckVerifyExistsKey)                   ║
║        ▼                                                                 ║
║    ✅ OK → INSERT EMR_CONFIG                                              ║
╠══════════════════════════════════════════════════════════════════════════╣
║  UPDATE / UPDATE LIST                                                    ║
║    ✓ Bản ghi tồn tại (ID)      (CheckVerifyId)                          ║
║    ✓ KEY not empty              (CheckVerifyValidData)                   ║
║    ✓ IS_ACTIVE == 1 (mở khóa)  (CheckVerifyIsUnlock)                    ║
║    ✓ KEY unique (nếu đổi)      (CheckVerifyExistsKey)                    ║
║        ▼                                                                 ║
║    ✅ OK → UPDATE EMR_CONFIG                                              ║
╠══════════════════════════════════════════════════════════════════════════╣
║  LOCK                                                                    ║
║    ✓ Bản ghi tồn tại           (CheckVerifyId)                          ║
║    ✓ IS_ACTIVE == 1 (đang mở)  (CheckVerifyIsUnlock)                    ║
║        ▼                                                                 ║
║    ✅ OK → SET IS_ACTIVE = 0                                              ║
╠══════════════════════════════════════════════════════════════════════════╣
║  UNLOCK                                                                  ║
║    ✓ Bản ghi tồn tại           (CheckVerifyId)                          ║
║    ✓ IS_ACTIVE != 1 (đang khóa)(CheckVerifyIsLock)                      ║
║        ▼                                                                 ║
║    ✅ OK → SET IS_ACTIVE = 1                                              ║
╠══════════════════════════════════════════════════════════════════════════╣
║  DELETE                                                                  ║
║    ✓ Bản ghi tồn tại           (CheckVerifyId)                          ║
║    ✓ IS_ACTIVE == 1 (mở khóa)  (CheckVerifyIsUnlock)                    ║
║    ✓ Không vi phạm constraint   (CheckVerifyConstraint)                  ║
║        ▼                                                                 ║
║    ✅ OK → TRUNCATE                                                       ║
╠══════════════════════════════════════════════════════════════════════════╣
║  RESET ALL                                                               ║
║    Không có validation - chỉ reload cache                                ║
╚══════════════════════════════════════════════════════════════════════════╝
```

---

## 7. Factory Pattern - Chọn Behavior

```
╔══════════════════════════════════════════════════════════════════╗
║  CREATE FACTORY                                                  ║
║  Input ──> Kiểu dữ liệu?                                        ║
║              ├── EMR_CONFIG        ──> CreateBehaviorEv           ║
║              └── List<EMR_CONFIG>  ──> CreateBehaviorListEv       ║
╠══════════════════════════════════════════════════════════════════╣
║  UPDATE FACTORY                                                  ║
║  Input ──> Kiểu dữ liệu?                                        ║
║              ├── EMR_CONFIG        ──> UpdateBehaviorEv           ║
║              └── List<EMR_CONFIG>  ──> UpdateBehaviorListEv       ║
║                                       (dùng cho UpdateList API)  ║
╠══════════════════════════════════════════════════════════════════╣
║  TRUNCATE FACTORY                                                ║
║  Input ──> Kiểu dữ liệu?                                        ║
║              ├── EMR_CONFIG        ──> TruncateBehaviorEv         ║
║              ├── long              ──> TruncateBehaviorId         ║
║              ├── List<EMR_CONFIG>  ──> TruncateBehaviorListEv     ║
║              └── List<long>        ──> TruncateBehaviorListId     ║
╠══════════════════════════════════════════════════════════════════╣
║  LOCK / UNLOCK FACTORY                                           ║
║  Input ──> Kiểu dữ liệu?                                        ║
║              ├── EMR_CONFIG ──> Lock/UnlockBehaviorEv             ║
║              └── long       ──> Lock/UnlockBehaviorId             ║
╠══════════════════════════════════════════════════════════════════╣
║  GET BEHAVIOR FACTORY                                            ║
║  Input ──> Kiểu dữ liệu?                                        ║
║              ├── EmrConfigFilterQuery ──> GetBehaviorFilterQuery  ║
║              ├── long                ──> GetBehaviorId            ║
║              ├── string              ──> GetBehaviorKey           ║
║              └── List<long>          ──> GetBehaviorListId        ║
╚══════════════════════════════════════════════════════════════════╝
```

---

## 8. Bảng tổng hợp API

| # | API | HTTP Method | URI | Gửi lên (Input) | Nhận về (Output) |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrConfig/Get` | Query string (filter) | Danh sách `EMR_CONFIG` |
| 2 | Create | **POST** | `api/EmrConfig/Create` | JSON: `EMR_CONFIG` | 1 `EMR_CONFIG` vừa tạo |
| 3 | Update | **POST** | `api/EmrConfig/Update` | JSON: `EMR_CONFIG` | `EMR_CONFIG` sau khi sửa |
| 4 | UpdateList | **POST** | `api/EmrConfig/UpdateList` | JSON: `List<EMR_CONFIG>` | `List<EMR_CONFIG>` sau khi sửa |
| 5 | Lock | **POST** | `api/EmrConfig/Lock` | JSON: `EMR_CONFIG` (cần ID) | `EMR_CONFIG` đã khóa |
| 6 | Unlock | **POST** | `api/EmrConfig/Unlock` | JSON: `EMR_CONFIG` (cần ID) | `EMR_CONFIG` đã mở khóa |
| 7 | Delete | **POST** | `api/EmrConfig/Delete` | JSON: `long` (ID) | `true` / `false` |
| 8 | ResetAll | **POST** | `api/EmrConfig/ResetAll` | **Không cần body** | `true` / `false` |

---

## 9. Ví dụ Request / Response

### 9.1. GET

```
GET api/EmrConfig/Get?KEY__EXACT=MAX_UPLOAD_SIZE
```

Response:
```json
{
  "Success": true,
  "Count": 1,
  "Data": [
    {
      "ID": 1,
      "KEY": "MAX_UPLOAD_SIZE",
      "VALUE": "10",
      "DEFAULT_VALUE": "5",
      "DESCRIPTION": "Dung lượng upload tối đa (MB)",
      "MODULE_LINKS": "EMR.Upload",
      "GROUP_CODE": "SYSTEM",
      "IS_ACTIVE": 1,
      "CREATE_TIME": 1700000000,
      "CREATOR": "admin"
    }
  ]
}
```

GET với keyword search:
```
GET api/EmrConfig/Get?KEY_WORD=upload&GROUP_CODE=SYSTEM&Start=0&Limit=20
```

### 9.2. CREATE

```
POST api/EmrConfig/Create
Content-Type: application/json
```
```json
{
  "ApiData": {
    "KEY": "ENABLE_AUTO_SIGN",
    "VALUE": "true",
    "DEFAULT_VALUE": "false",
    "DESCRIPTION": "Bật/tắt ký tự động",
    "MODULE_LINKS": "EMR.Sign",
    "GROUP_CODE": "SIGN"
  }
}
```

### 9.3. UPDATE

```
POST api/EmrConfig/Update
Content-Type: application/json
```
```json
{
  "ApiData": {
    "ID": 1,
    "KEY": "MAX_UPLOAD_SIZE",
    "VALUE": "20",
    "DEFAULT_VALUE": "5",
    "DESCRIPTION": "Dung lượng upload tối đa (MB) - đã tăng",
    "IS_ACTIVE": 1
  }
}
```

### 9.4. UPDATE LIST (Batch)

```
POST api/EmrConfig/UpdateList
Content-Type: application/json
```
```json
{
  "ApiData": [
    {
      "ID": 1,
      "KEY": "MAX_UPLOAD_SIZE",
      "VALUE": "20",
      "IS_ACTIVE": 1
    },
    {
      "ID": 2,
      "KEY": "ENABLE_AUTO_SIGN",
      "VALUE": "false",
      "IS_ACTIVE": 1
    },
    {
      "ID": 3,
      "KEY": "DEFAULT_DEPARTMENT",
      "VALUE": "KHOA_NGOAI",
      "IS_ACTIVE": 1
    }
  ]
}
```

> **Lưu ý**: Nếu 1 trong 3 config validate fail → toàn bộ 3 config đều **không được update** (rollback).

### 9.5. LOCK

```json
{ "ApiData": { "ID": 1 } }
```

### 9.6. UNLOCK

```json
{ "ApiData": { "ID": 1 } }
```

### 9.7. DELETE

```json
{ "ApiData": 1 }
```

### 9.8. RESET ALL

```
POST api/EmrConfig/ResetAll
(Không cần body, không cần Content-Type)
```

Response:
```json
{
  "Success": true,
  "Data": true
}
```

---

## 10. Bảng Error Codes (Mã lỗi)

| Bug Code | Ý nghĩa | Khi nào xảy ra? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | KEY bị null hoặc rỗng |
| `Common__MaDaTonTaiTrenHeThong` | Mã đã tồn tại | KEY bị trùng với bản ghi khác |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại hoặc đã bị xóa |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Update/Delete bản ghi đã Lock |
| `Common__DuLieuDangMoKhoa` | Dữ liệu đang mở khóa | Cố Unlock bản ghi đã mở |
| `Common__DuLieuDoNguoiKhacTao` | Dữ liệu do người khác tạo | Kiểm tra quyền sở hữu |
| `Common__FactoryKhoiTaoDoiTuongThatBai` | Factory thất bại | Truyền sai kiểu dữ liệu |
| `EmrConfig__TaoThatBai` | Tạo config thất bại | Lỗi INSERT vào DB |
| `EmrConfig__SuaThatBai` | Sửa config thất bại | Lỗi UPDATE vào DB |

---

## 11. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: KEY phải duy nhất
Mỗi cấu hình có 1 `KEY` unique. Khi Create hoặc Update, hệ thống kiểm tra KEY không bị trùng.

### Quy tắc 2: Khóa / Mở khóa
Bản ghi đã khóa (`IS_ACTIVE = 0`) **không thể sửa hoặc xóa**. Phải Unlock trước.

### Quy tắc 3: UpdateList là transaction
Nếu 1 item trong danh sách validate fail → **toàn bộ danh sách đều không được update** (rollback all).

### Quy tắc 4: ResetAll để áp dụng config mới
Sau khi thay đổi config trong DB, cần gọi `ResetAll` để ứng dụng reload cache. Nếu không gọi, ứng dụng vẫn dùng giá trị cũ trong bộ nhớ.

### Quy tắc 5: ConfigBusinessObject thay vì DocumentBusinessObject
Module này dùng `ConfigBusinessObject` (không phải `DocumentBusinessObject` như các module khác). Cấu trúc tương tự nhưng nằm trong folder `ConfigBO/` thay vì `DocumentBO/`.

---

## 12. So sánh với EmrAttachment & EmrBusiness

| Tiêu chí | EmrAttachment | EmrBusiness | EmrConfig |
|-----------|---------------|-------------|-----------|
| **Bảng chính** | EMR_ATTACHMENT | EMR_BUSINESS | EMR_CONFIG |
| **Kiểu dữ liệu** | File đính kèm | Nghiệp vụ / quy trình | Cấu hình KEY-VALUE |
| **Tạo đa bảng** | Không | Có (3 bảng) | Không |
| **Upload file** | Có (FSS) | Không | Không |
| **Mã unique** | Không | BUSINESS_CODE | **KEY** |
| **Batch update** | Không | Không | **Có (UpdateList)** |
| **Reset cache** | Không | Không | **Có (ResetAll)** |
| **Tra cứu bằng code/key** | Không | Có (code) | **Có (key)** |
| **Keyword search** | Không | Có | **Có (9 fields)** |
| **Business Object** | DocumentBO | DocumentBO | **ConfigBO** |

---

## 13. Lỗi thường gặp khi code (FAQ)

### Lỗi 1: "Mã đã tồn tại trên hệ thống"
**Nguyên nhân**: KEY bị trùng.
**Cách sửa**: Kiểm tra KEY đã tồn tại chưa bằng `GET ?KEY__EXACT=...` trước khi Create.

### Lỗi 2: UpdateList báo lỗi nhưng không biết item nào sai
**Nguyên nhân**: Hệ thống validate từng item, nếu 1 item fail thì rollback all.
**Cách sửa**: Kiểm tra từng item: KEY not empty, ID tồn tại, IS_ACTIVE = 1, KEY unique.

### Lỗi 3: Đổi config nhưng ứng dụng không thay đổi
**Nguyên nhân**: Quên gọi `ResetAll` sau khi Update.
**Cách sửa**: Gọi `POST api/EmrConfig/ResetAll` sau khi thay đổi config.

### Lỗi 4: ResetAll fail
**Nguyên nhân**: Có class *CFG trong ConfigManager bị lỗi khi Reload().
**Cách sửa**: Kiểm tra log lỗi, có thể 1 class CFG bị exception khi đọc config mới.

### Lỗi 5: Factory thất bại khi gọi UpdateList
**Nguyên nhân**: API `UpdateList` ở Controller gọi Manager method "Update" (không phải "UpdateList"). Factory nhận `List<EMR_CONFIG>` → chọn `UpdateBehaviorListEv`.
**Cách sửa**: Đảm bảo truyền đúng `List<EMR_CONFIG>` trong ApiData.

---

## 14. Cấu trúc thư mục code liên quan

```
EMR.API/Controllers/
  ├── EmrConfigController.cs                # Create, Update, UpdateList, Lock, Unlock, Delete, ResetAll
  └── EmrConfigControllerGet.cs             # Get

EMR.BusinessManager/
  ├── Manager/EmrConfigManager.cs           # Manager điều phối CUD + Lock/Unlock
  └── ConfigBO/                             # Khác với DocumentBO!
      ├── ConfigBusinessObject.cs           # Business Object chính (thay DocumentBO)
      └── EmrConfig/
          ├── Create/
          │   ├── EmrConfigCreateFactory.cs
          │   ├── EmrConfigCreateBehaviorEv.cs       # Tạo 1 config
          │   └── EmrConfigCreateBehaviorListEv.cs   # Tạo hàng loạt
          ├── Update/
          │   ├── EmrConfigUpdateFactory.cs
          │   ├── EmrConfigUpdateBehaviorEv.cs       # Sửa 1 config
          │   └── EmrConfigUpdateBehaviorListEv.cs   # Sửa hàng loạt (UpdateList)
          ├── Delete/
          │   ├── EmrConfigDeleteFactory.cs
          │   └── EmrConfigDeleteBehaviorEv.cs
          ├── Truncate/
          │   ├── EmrConfigTruncateFactory.cs
          │   ├── EmrConfigTruncateBehaviorEv.cs
          │   ├── EmrConfigTruncateBehaviorId.cs
          │   ├── EmrConfigTruncateBehaviorListEv.cs
          │   └── EmrConfigTruncateBehaviorListId.cs
          └── ChangeLock/
              ├── Lock/    # LockFactory, LockBehaviorEv, LockBehaviorId
              └── Unlock/  # UnlockFactory, UnlockBehaviorEv, UnlockBehaviorId

EMR.ConfigManager/
  └── ConfigReset.cs                        # ResetAll - reload cache bằng reflection

EMR.GetManager/
  ├── Manager/EmrConfigGetManager.cs
  └── GetConfigBO/EmrConfig/Ev/             # Khác với GetDocumentBO!
      ├── EmrConfigFilterQuery.cs           # Build LINQ + keyword search
      ├── EmrConfigGetBehaviorFactory.cs
      ├── EmrConfigGetBehaviorFilterQuery.cs
      ├── EmrConfigGetBehaviorId.cs
      ├── EmrConfigGetBehaviorKey.cs        # Tra cứu bằng KEY (string)
      └── EmrConfigGetBehaviorListId.cs

EMR.CheckBusiness/EmrConfig/
  ├── EmrConfigCheckVerifyValidData.cs      # Kiểm tra KEY bắt buộc
  ├── EmrConfigCheckVerifyId.cs             # Kiểm tra bản ghi tồn tại
  ├── EmrConfigCheckVerifyExistsKey.cs      # Kiểm tra KEY trùng
  ├── EmrConfigCheckVerifyIsLock.cs         # Kiểm tra đang khóa
  ├── EmrConfigCheckVerifyIsUnlock.cs       # Kiểm tra đang mở
  ├── EmrConfigCheckVerifyIsCreator.cs      # Kiểm tra người tạo
  └── EmrConfigCheckVerifyConstraint.cs     # Kiểm tra ràng buộc (TODO)

EMR.DAO/EmrConfig/
  ├── EmrConfigDAO.cs                       # DAO chính
  ├── EmrConfigDAOPlus_Full_NoView.cs       # GetByKey, GetDicByKey, ExistsKey
  ├── EmrConfigCreate.cs
  ├── EmrConfigUpdate.cs
  ├── EmrConfigGet.cs
  ├── EmrConfigGetByKey.cs                  # Worker tra cứu bằng KEY
  ├── EmrConfigGetDicByKey.cs               # Worker trả Dictionary<KEY, Config>
  ├── EmrConfigTruncate.cs
  ├── EmrConfigDelete.cs
  ├── EmrConfigCheck.cs
  └── EmrConfigCheckExistsKey.cs            # Worker kiểm tra KEY trùng

EMR.DAO/StagingObject/
  └── EmrConfigSO.cs

EMR.EFMODEL/DataModels/EMR_CONFIG.cs
EMR.Filter/EmrConfigFilter.cs
EMR.URI/EmrConfig.cs
```
