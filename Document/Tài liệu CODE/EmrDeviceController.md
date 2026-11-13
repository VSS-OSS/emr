# Tài Liệu Nghiệp Vụ - EmrDeviceController

## Quản lý thiết bị (Device) trong hệ thống bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_DEVICE** quản lý các **thiết bị** (điện thoại, máy tính bảng, máy tính...) được đăng ký sử dụng trong hệ thống bệnh án điện tử. Mỗi thiết bị có 1 token xác thực, gắn với 1 user, và có thể bị khóa/mở khóa.

> **Ví dụ dễ hiểu**: Giống như việc bạn đăng nhập ứng dụng ngân hàng trên điện thoại - ngân hàng ghi nhận thiết bị của bạn (DEVICE_CODE + TOKEN). Khi đổi điện thoại mới, bạn đăng ký lại. Nếu mất điện thoại, admin khóa thiết bị cũ.

### Controller này có bao nhiêu API?

Tổng cộng **5 API**, chia làm 3 nhóm:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách thiết bị đã đăng ký (filter, keyword, phân trang) |
| **Đăng ký** | Register | Đăng ký thiết bị mới / cập nhật thiết bị đã có |
| | Remove | Hủy đăng ký thiết bị |
| **Khóa/Mở** | Lock | Khóa thiết bị → không sử dụng được |
| | Unlock | Mở khóa thiết bị → cho phép sử dụng lại |

### Điểm đặc biệt so với các module khác

1. **Không có Create/Update/Delete thông thường**: Thay vào đó dùng **Register** (đăng ký) và **Remove** (hủy đăng ký)
2. **Register thông minh**: Tự động tạo mới nếu chưa có, cập nhật nếu đã có, xóa bản trùng nếu có nhiều
3. **Remove idempotent**: Gọi Remove nhiều lần không lỗi - nếu thiết bị không tồn tại vẫn trả success
4. **Auto-cleanup 90 ngày**: Có scheduled job tự động xóa thiết bị không đăng ký lại trong 90 ngày
5. **Debug Logging**: API Register và Remove có log debug input/output (khác các API khác không log)
6. **Cache**: Sau Register/Remove đều reset cache `EmrDeviceCFG`
7. **Dùng DeviceBO**: Thay vì `DocumentBO`, module này dùng `DeviceBO`

---

## 2. Sơ đồ kiến trúc tổng quan

```
┌──────────────────────────────────────────────────────────────────────┐
│                          API LAYER                                    │
│  Nhiệm vụ: Nhận HTTP request, parse dữ liệu, trả HTTP response      │
│                                                                       │
│  ┌──────────────────────────────┐  ┌──────────────────────────────┐  │
│  │  EmrDeviceController         │  │  EmrDeviceControllerGet      │  │
│  │  Register, Remove,           │  │  Get                         │  │
│  │  Lock, Unlock                │  │                              │  │
│  │                              │  │                              │  │
│  │  [Debug Log: Register,       │  │                              │  │
│  │   Remove có log input/output]│  │                              │  │
│  └──────────────┬───────────────┘  └──────────────┬───────────────┘  │
└─────────────────┼─────────────────────────────────┼──────────────────┘
                  │ ManagerContainer                │ ManagerContainer
                  ▼                                 ▼
┌──────────────────────────────────────────────────────────────────────┐
│                     MANAGER LAYER                                     │
│                                                                       │
│  ┌────────────────────────┐         ┌────────────────────────────┐   │
│  │ EmrDeviceManager       │         │ EmrDeviceGetManager        │   │
│  │ Register, Remove,      │         │ Get (ID/Code/Filter)       │   │
│  │ Create, Update, Lock,  │         │                            │   │
│  │ Unlock, Delete         │         │                            │   │
│  └────────────┬───────────┘         └────────────┬───────────────┘   │
└───────────────┼──────────────────────────────────┼───────────────────┘
                ▼                                  ▼
┌──────────────────────────────────────────────────────────────────────┐
│                   BUSINESS LOGIC LAYER                                 │
│                                                                       │
│  ┌─────────────────────────────┐  ┌───────────────────────────────┐  │
│  │  DeviceBusinessObject       │  │  GetDeviceBusiness            │  │
│  │  (Khác DocumentBO!)         │  │  (Chỉ đọc dữ liệu)           │  │
│  └──────────────┬──────────────┘  └───────────────┬───────────────┘  │
└─────────────────┼─────────────────────────────────┼──────────────────┘
                  ▼                                 ▼
┌──────────────────────────────────────────────────────────────────────┐
│                      FACTORY + BEHAVIOR LAYER                         │
│                                                                       │
│  ┌───────────┐┌───────────┐┌──────────┐┌──────────┐┌─────────────┐  │
│  │ Register   ││ Remove    ││  Lock/   ││ Create/  ││ GetBehavior │  │
│  │ Factory    ││ Factory   ││ Unlock   ││ Update/  ││   Factory   │  │
│  │            ││           ││ Factory  ││ Delete/  ││             │  │
│  │ → BhvrSDO  ││ → BhvrSDO ││          ││ Truncate ││             │  │
│  └─────┬──────┘└─────┬─────┘└────┬─────┘└────┬─────┘└──────┬──────┘  │
└────────┼─────────────┼───────────┼───────────┼──────────────┼────────┘
         │             │           │           │              │
         ▼             ▼           ▼           ▼              │
┌────────────────────────────────────────────────────┐       │
│             VALIDATION LAYER                        │       │
│                                                     │       │
│  ┌────────────────┐ ┌─────────────────────────┐    │       │
│  │CheckVerifyValid│ │ CheckVerifyId            │    │       │
│  │Data            │ │                          │    │       │
│  ├────────────────┤ ├─────────────────────────┤    │       │
│  │CheckVerifyIs   │ │ CheckVerifyIsUnlock     │    │       │
│  │Lock            │ │                          │    │       │
│  ├────────────────┤ ├─────────────────────────┤    │       │
│  │CheckVerifyCode │ │ CheckVerifyExistsCode   │    │       │
│  └────────────────┘ └─────────────────────────┘    │       │
└────────────────────────┬───────────────────────────┘       │
                         ▼                                    ▼
┌──────────────────────────────────────────────────────────────────────┐
│                        DAO LAYER                                      │
│  ┌────────────────────────────────────────────────────────────┐      │
│  │                    EmrDeviceDAO                              │      │
│  └───┬────────┬────────┬────────┬─────────┬────────┬──────────┘      │
│      ▼        ▼        ▼        ▼         ▼        ▼                │
│  ┌──────┐┌───────┐┌──────┐┌────────┐┌───────┐┌────────────────┐    │
│  │Create││Update ││ Get  ││Truncate││ Check ││ Plus Methods   │    │
│  │      ││       ││      ││        ││       ││ GetByCode      │    │
│  │      ││       ││      ││        ││       ││ ExistsCode     │    │
│  └──────┘└───────┘└──────┘└────────┘└───────┘└────────────────┘    │
└──────────────────────────┬──────────────────────────────────────────┘
                           ▼
┌──────────────────────────────────────────────────────────────────────┐
│  ┌────────────────────────────┐  ┌────────────────────────────────┐  │
│  │  Oracle Database            │  │  EmrDeviceCFG (Cache)          │  │
│  │  EMR_DEVICE table           │  │  Reset sau Register/Remove     │  │
│  └────────────────────────────┘  └────────────────────────────────┘  │
│                                                                       │
│  ┌────────────────────────────────────────────────────────────────┐  │
│  │  Quartz Scheduler                                              │  │
│  │  EmrDeviceRemoveJob: Tự động xóa thiết bị > 90 ngày           │  │
│  └────────────────────────────────────────────────────────────────┘  │
└──────────────────────────────────────────────────────────────────────┘
```

---

## 3. Data Model

### 3.1. EMR_DEVICE - Bảng thiết bị chính

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng | Tự động |
| `DEVICE_CODE` | `string` | Mã thiết bị (định danh) | **Có** |
| `TOKEN_DEVICE` | `string` | Token xác thực thiết bị | **Có** |
| `LOGINNAME` | `string` | Tên đăng nhập của user | **Có** |
| `USERNAME` | `string` | Tên hiển thị của user | Không |
| `DEVICE_TYPE` | `short` | Loại thiết bị (1=phone, 2=tablet...) | **Có** (> 0) |
| `LAST_REGISTER_TIME` | `long?` | Thời điểm đăng ký gần nhất | Hệ thống tự gán |
| `VIR_LAST_REGISTER_DATE` | `decimal?` | Ngày đăng ký (dạng số, dùng cho filter auto-cleanup) | Hệ thống tự gán |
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

### 3.2. EmrDeviceSDO - Object dùng cho Register / Remove

| Field | Type | Mô tả | Register | Remove |
|---|---|---|---|---|
| `DeviceId` | `string` | Mã thiết bị | **Bắt buộc** | **Bắt buộc** |
| `TokenDevice` | `string` | Token xác thực | **Bắt buộc** | **Bắt buộc** |
| `DeviceType` | `short` | Loại thiết bị | **> 0** | Không cần |

### 3.3. EmrDeviceFilter - Filter dùng cho Get

| Field | Type | Mô tả |
|---|---|---|
| `DEVICE_CODE` | `string` | Lọc chính xác theo mã thiết bị |
| `TOKEN_DEVICE` | `string` | Lọc chính xác theo token |
| `VIR_LAST_REGISTER_DATE_TO` | `long?` | Lọc thiết bị đăng ký trước ngày này (dùng cho auto-cleanup) |
| `KEY_WORD` | `string` | Tìm kiếm toàn văn (DEVICE_CODE, TOKEN_DEVICE, LOGINNAME, USERNAME, CREATOR, MODIFIER) |

---

## 4. Sơ đồ State Machine

Thiết bị có vòng đời khác các module khác - dùng **Register/Remove** thay vì Create/Delete:

```
                  ┌──────────────────────────┐
                  │   ĐĂNG KÝ MỚI            │
                  │   (API Register)          │
                  │                           │
                  │   Thiết bị chưa tồn tại   │
                  │   → Tạo mới EMR_DEVICE    │
                  └────────────┬──────────────┘
                               │
                  ┌────────────┼──────────────────────────────┐
                  │            │                               │
                  │            ▼                               │
                  │  ┌───────────────────────────┐            │
            ┌────>│  │   MỞ KHÓA (IS_ACTIVE=1)  │<────┐      │
            │     │  │                           │     │      │
            │     │  │  ✓ Được Register lại      │     │      │
            │     │  │  ✓ Được Remove            │     │      │
            │     │  │  ✓ Được Lock              │     │      │
            │     │  └─────┬──────────┬──────────┘     │      │
            │     │        │          │                │      │
            │     │API Lock│          │API Remove      │      │
            │     │        │          │                │      │
            │     │        ▼          ▼                │      │
            │     │ ┌───────────┐  ┌────────────────┐  │      │
            │     │ │ ĐÃ KHÓA  │  │  ĐÃ HỦY       │  │      │
            │     │ │(IS_ACTIVE │  │  ĐĂNG KÝ      │  │      │
            │     │ │  = 0)     │  │  (Truncate)    │  │      │
            │     │ │           │  │                │  │      │
            │     │ │ ✗ Ko      │  │                │  │      │
            │     │ │   Remove  │  │                │  │      │
            │     │ │ ✗ Ko      │  │                │  │      │
            │     │ │   Update  │  │                │  │      │
            │     └─┤           │  └────────────────┘  │      │
            │       └─────┬─────┘                      │      │
            │             │ API Unlock                  │      │
            │             └────────────────────────────┘      │
            │                                                  │
            │     ┌──────────────────────────┐                │
            │     │  ĐĂNG KÝ LẠI             │                │
            └─────│  (API Register)           │────────────────┘
                  │                           │
                  │  Thiết bị đã tồn tại      │
                  │  → Cập nhật thông tin      │
                  │  → Xóa bản trùng (nếu có) │
                  └───────────────────────────┘

  ┌─────────────────────────────────────────────────────────────┐
  │  QUARTZ SCHEDULER (chạy tự động)                            │
  │                                                             │
  │  EmrDeviceRemoveJob:                                        │
  │  Cứ định kỳ, tự động xóa thiết bị                          │
  │  không đăng ký lại trong 90 ngày                            │
  └─────────────────────────────────────────────────────────────┘
```

---

## 5. Luồng xử lý chi tiết từng API

### 5.1. GET - Lấy danh sách thiết bị

**Cách gọi**: `GET api/EmrDevice/Get?DEVICE_CODE=ABC123&IS_ACTIVE=1`

**Tham số filter**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `DEVICE_CODE` | Lọc chính xác theo mã thiết bị | `?DEVICE_CODE=ABC123` |
| `TOKEN_DEVICE` | Lọc chính xác theo token | `?TOKEN_DEVICE=xyz` |
| `KEY_WORD` | Tìm toàn văn (6 fields) | `?KEY_WORD=iphone` |
| `IS_ACTIVE` | Lọc trạng thái | `?IS_ACTIVE=1` |
| `VIR_LAST_REGISTER_DATE_TO` | Thiết bị đăng ký trước ngày | Dùng cho auto-cleanup |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=20` |

---

### 5.2. REGISTER - Đăng ký thiết bị (API ĐẶC BIỆT)

**Mục đích**: Đăng ký 1 thiết bị mới hoặc cập nhật thiết bị đã đăng ký. Đây là API **thông minh nhất** trong controller - tự xử lý 3 trường hợp.

**Cách gọi**: `POST api/EmrDevice/Register`

**3 trường hợp xử lý**:

| Trường hợp | Điều kiện | Hành động |
|------------|-----------|-----------|
| **Thiết bị mới** | Không tìm thấy TOKEN_DEVICE trong DB | Tạo mới EMR_DEVICE |
| **Thiết bị đã có** | Tìm thấy đúng 1 bản ghi | Cập nhật thông tin |
| **Nhiều bản trùng** | Tìm thấy > 1 bản ghi cùng TOKEN | Giữ bản mới nhất, cập nhật nó, **xóa các bản còn lại** |

```
Client          Controller                   ManagerCtn    Manager       DeviceBizObj   RegisterFactory  RegisterBhvr     Validation       DAO            Cache          Database
  │                 │                             │             │              │              │              │                │              │              │              │
  │ POST /Register  │                             │             │              │              │              │                │              │              │              │
  │ {EmrDeviceSDO}  │                             │             │              │              │              │                │              │              │              │
  │────────────────>│                             │             │              │              │              │                │              │              │              │
  │                 │ LogSystem.Debug(Input)       │             │              │              │              │                │              │              │              │
  │                 │                             │             │              │              │              │                │              │              │              │
  │                 │────────────────────────────>│             │              │              │              │                │              │              │              │
  │                 │                             │────────────>│              │              │              │                │              │              │              │
  │                 │                             │             │─────────────>│              │              │                │              │              │              │
  │                 │                             │             │              │─────────────>│              │                │              │              │              │
  │                 │                             │             │              │  RegisterBhvr│              │                │              │              │              │
  │                 │                             │             │              │<─────────────│              │                │              │              │              │
  │                 │                             │             │              │──────────────────────────>│                │              │              │              │
  │                 │                             │             │              │              │              │                │              │              │              │
  │                 │                             │             │              │              │              │ BƯỚC 1: VALIDATE SDO          │              │              │
  │                 │                             │             │              │              │              │───────────────>│              │              │              │
  │                 │                             │             │              │              │              │  ✓ DeviceId not empty         │              │              │
  │                 │                             │             │              │              │              │  ✓ TokenDevice not empty      │              │              │
  │                 │                             │             │              │              │              │  ✓ DeviceType > 0             │              │              │
  │                 │                             │             │              │              │              │                │              │              │              │
  │                 │                             │             │              │              │              │ BƯỚC 2: TÌM THIẾT BỊ BẰNG TOKEN                │              │
  │                 │                             │             │              │              │              │────────────────────────────>│              │              │
  │                 │                             │             │              │              │              │                │              │ SELECT WHERE │              │
  │                 │                             │             │              │              │              │                │              │ TOKEN_DEVICE │              │
  │                 │                             │             │              │              │              │                │              │ = ?           │              │
  │                 │                             │             │              │              │              │                │              │─────────────────────────>│
  │                 │                             │             │              │              │              │  list devices   │              │              │              │
  │                 │                             │             │              │              │              │<────────────────────────────│              │              │
  │                 │                             │             │              │              │              │                │              │              │              │
  │                 │                             │             │              │              │              │ BƯỚC 3: XỬ LÝ THEO SỐ LƯỢNG TÌM THẤY          │              │
  │                 │                             │             │              │              │              │                │              │              │              │
  │                 │                             │             │              │              │              │  ┌─ CASE 0: THIẾT BỊ MỚI ─────────────┐       │              │
  │                 │                             │             │              │              │              │  │ Tạo EMR_DEVICE mới                   │       │              │
  │                 │                             │             │              │              │              │  │ Gán: DEVICE_CODE, TOKEN_DEVICE,      │       │              │
  │                 │                             │             │              │              │              │  │ LOGINNAME, USERNAME, DEVICE_TYPE,    │       │              │
  │                 │                             │             │              │              │              │  │ LAST_REGISTER_TIME = now             │       │              │
  │                 │                             │             │              │              │              │  │ → DAO.Create(entity)                 │       │              │
  │                 │                             │             │              │              │              │  └──────────────────────────────────────┘       │              │
  │                 │                             │             │              │              │              │                │              │              │              │
  │                 │                             │             │              │              │              │  ┌─ CASE 1: THIẾT BỊ ĐÃ CÓ ──────────┐       │              │
  │                 │                             │             │              │              │              │  │ Cập nhật thông tin                   │       │              │
  │                 │                             │             │              │              │              │  │ → DAO.Update(entity)                 │       │              │
  │                 │                             │             │              │              │              │  └──────────────────────────────────────┘       │              │
  │                 │                             │             │              │              │              │                │              │              │              │
  │                 │                             │             │              │              │              │  ┌─ CASE >1: NHIỀU BẢN TRÙNG ─────────┐       │              │
  │                 │                             │             │              │              │              │  │ Giữ bản mới nhất, cập nhật          │       │              │
  │                 │                             │             │              │              │              │  │ → DAO.Update(newest)                 │       │              │
  │                 │                             │             │              │              │              │  │ Xóa các bản còn lại                 │       │              │
  │                 │                             │             │              │              │              │  │ → DAO.TruncateList(others)           │       │              │
  │                 │                             │             │              │              │              │  └──────────────────────────────────────┘       │              │
  │                 │                             │             │              │              │              │                │              │              │              │
  │                 │                             │             │              │              │              │ BƯỚC 4: RESET CACHE                            │              │
  │                 │                             │             │              │              │              │──────────────────────────────────────────────>│              │
  │                 │                             │             │              │              │              │                │              │ EmrDeviceCFG │              │
  │                 │                             │             │              │              │              │                │              │ .Reset()     │              │
  │                 │                             │             │              │              │              │                │              │              │              │
  │                 │                             │             │  true/false   │              │              │                │              │              │              │
  │                 │                             │             │<──────────────────────────────────────────│                │              │              │              │
  │                 │                             │<────────────│              │              │              │                │              │              │              │
  │                 │  bool                       │             │              │              │              │                │              │              │              │
  │                 │<────────────────────────────│             │              │              │              │                │              │              │              │
  │                 │ LogSystem.Debug(Output)      │             │              │              │              │                │              │              │              │
  │  ApiResult      │                             │             │              │              │              │                │              │              │              │
  │  {Data: true}   │                             │             │              │              │              │                │              │              │              │
  │<────────────────│                             │             │              │              │              │                │              │              │              │
```

---

### 5.3. REMOVE - Hủy đăng ký thiết bị (API ĐẶC BIỆT)

**Mục đích**: Hủy đăng ký 1 thiết bị. Thiết bị sẽ bị xóa khỏi hệ thống.

**Cách gọi**: `POST api/EmrDevice/Remove`

**Đặc điểm**:
- **Idempotent**: Nếu thiết bị không tồn tại → vẫn trả success (không lỗi)
- Thiết bị phải đang **mở khóa** mới remove được
- Sau khi remove → reset cache

```
Client          Controller                   ManagerCtn    Manager       DeviceBizObj   RemoveFactory    RemoveBhvr       Validation       DAO            Cache          Database
  │                 │                             │             │              │              │              │                │              │              │              │
  │ POST /Remove    │                             │             │              │              │              │                │              │              │              │
  │ {EmrDeviceSDO}  │                             │             │              │              │              │                │              │              │              │
  │────────────────>│                             │             │              │              │              │                │              │              │              │
  │                 │ LogSystem.Debug(Input)       │             │              │              │              │                │              │              │              │
  │                 │────────────────────────────>│────────────>│─────────────>│─────────────>│              │                │              │              │              │
  │                 │                             │             │              │  RemoveBhvr  │              │                │              │              │              │
  │                 │                             │             │              │<─────────────│              │                │              │              │              │
  │                 │                             │             │              │──────────────────────────>│                │              │              │              │
  │                 │                             │             │              │              │              │                │              │              │              │
  │                 │                             │             │              │              │              │ VALIDATE:      │              │              │              │
  │                 │                             │             │              │              │              │───────────────>│              │              │              │
  │                 │                             │             │              │              │              │  ✓ DeviceId not empty         │              │              │
  │                 │                             │             │              │              │              │  ✓ TokenDevice not empty      │              │              │
  │                 │                             │             │              │              │              │                │              │              │              │
  │                 │                             │             │              │              │              │ TÌM THIẾT BỊ BẰNG TOKEN       │              │              │
  │                 │                             │             │              │              │              │────────────────────────────>│              │              │
  │                 │                             │             │              │              │              │  list devices   │              │              │              │
  │                 │                             │             │              │              │              │<────────────────────────────│              │              │
  │                 │                             │             │              │              │              │                │              │              │              │
  │                 │                             │             │              │              │              │  Nếu TÌM THẤY:               │              │              │
  │                 │                             │             │              │              │              │    ✓ Kiểm tra IS_ACTIVE = 1  │              │              │
  │                 │                             │             │              │              │              │    → TruncateList(devices)   │              │              │
  │                 │                             │             │              │              │              │────────────────────────────>│              │              │
  │                 │                             │             │              │              │              │                │              │ DELETE       │              │
  │                 │                             │             │              │              │              │                │              │───────────>│              │
  │                 │                             │             │              │              │              │                │              │              │              │
  │                 │                             │             │              │              │              │  Nếu KHÔNG TÌM THẤY:         │              │              │
  │                 │                             │             │              │              │              │    → return true (idempotent) │              │              │
  │                 │                             │             │              │              │              │                │              │              │              │
  │                 │                             │             │              │              │              │ RESET CACHE                   │              │              │
  │                 │                             │             │              │              │              │──────────────────────────────────────────>│              │
  │                 │                             │             │              │              │              │                │              │ CFG.Reset()  │              │
  │                 │                             │             │              │              │              │                │              │              │              │
  │                 │ LogSystem.Debug(Output)      │             │              │              │              │                │              │              │              │
  │  ApiResult      │                             │             │              │              │              │                │              │              │              │
  │  {Data: true}   │                             │             │              │              │              │                │              │              │              │
  │<────────────────│                             │             │              │              │              │                │              │              │              │
```

---

### 5.4. LOCK / UNLOCK

Giống các module khác:
- **Lock**: Kiểm tra tồn tại + đang mở → IS_ACTIVE = 0
- **Unlock**: Kiểm tra tồn tại + đang khóa → IS_ACTIVE = 1

---

### 5.5. Auto-Cleanup (Quartz Scheduler - chạy ngầm)

**Mục đích**: Tự động xóa thiết bị không đăng ký lại trong **90 ngày**.

**Nói đơn giản**: Nếu 1 thiết bị 90 ngày không gọi Register lại, hệ thống tự xóa nó.

```
  Quartz Scheduler (chạy định kỳ)
       │
       ▼
  EmrDeviceRemoveJob.Execute()
       │
       ▼
  EmrDeviceRemoveProcessor.Run()
       │
       │  1. Tạo filter: VIR_LAST_REGISTER_DATE_TO = Today - 90 ngày
       │  2. Tìm tất cả thiết bị match filter
       │  3. Truncate (xóa) toàn bộ
       │  4. Reset cache
       │
       ▼
  Done (chạy lại theo lịch)
```

---

## 6. Sơ đồ Validation

```
╔══════════════════════════════════════════════════════════════════════╗
║  REGISTER                                                            ║
║    ✓ DeviceId not empty                                              ║
║    ✓ TokenDevice not empty                                           ║
║    ✓ DeviceType > 0                                                  ║
║        ▼                                                             ║
║    ✅ OK → Tìm token → Tạo mới / Cập nhật / Xóa trùng               ║
╠══════════════════════════════════════════════════════════════════════╣
║  REMOVE                                                              ║
║    ✓ DeviceId not empty                                              ║
║    ✓ TokenDevice not empty                                           ║
║    ✓ Thiết bị đang mở khóa (nếu tìm thấy)                          ║
║        ▼                                                             ║
║    ✅ OK → Truncate (hoặc return true nếu không tìm thấy)            ║
╠══════════════════════════════════════════════════════════════════════╣
║  LOCK                                                                ║
║    ✓ Bản ghi tồn tại (CheckVerifyId)                                ║
║    ✓ IS_ACTIVE == 1 (đang mở)                                       ║
║        ▼                                                             ║
║    ✅ OK → IS_ACTIVE = 0                                              ║
╠══════════════════════════════════════════════════════════════════════╣
║  UNLOCK                                                              ║
║    ✓ Bản ghi tồn tại (CheckVerifyId)                                ║
║    ✓ IS_ACTIVE != 1 (đang khóa)                                     ║
║        ▼                                                             ║
║    ✅ OK → IS_ACTIVE = 1                                              ║
╚══════════════════════════════════════════════════════════════════════╝
```

---

## 7. Bảng tổng hợp API

| # | API | HTTP Method | URI | Gửi lên (Input) | Nhận về (Output) |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrDevice/Get` | Query string (filter) | Danh sách `EMR_DEVICE` |
| 2 | Register | **POST** | `api/EmrDevice/Register` | JSON: `EmrDeviceSDO` | `true` / `false` |
| 3 | Remove | **POST** | `api/EmrDevice/Remove` | JSON: `EmrDeviceSDO` | `true` / `false` |
| 4 | Lock | **POST** | `api/EmrDevice/Lock` | JSON: `EMR_DEVICE` (cần ID) | `EMR_DEVICE` đã khóa |
| 5 | Unlock | **POST** | `api/EmrDevice/Unlock` | JSON: `EMR_DEVICE` (cần ID) | `EMR_DEVICE` đã mở |

---

## 8. Ví dụ Request / Response

### 8.1. GET

```
GET api/EmrDevice/Get?IS_ACTIVE=1&KEY_WORD=iphone&Start=0&Limit=10
```

Response:
```json
{
  "Success": true,
  "Count": 1,
  "Data": [
    {
      "ID": 1,
      "DEVICE_CODE": "iPhone14_BsNguyen",
      "TOKEN_DEVICE": "fcm_token_abc123xyz",
      "LOGINNAME": "bsnguyen",
      "USERNAME": "Bs. Nguyễn Văn A",
      "DEVICE_TYPE": 1,
      "LAST_REGISTER_TIME": 1700000000,
      "IS_ACTIVE": 1,
      "CREATE_TIME": 1699000000,
      "CREATOR": "bsnguyen"
    }
  ]
}
```

### 8.2. REGISTER

```
POST api/EmrDevice/Register
Content-Type: application/json
```
```json
{
  "ApiData": {
    "DeviceId": "iPhone14_BsNguyen",
    "TokenDevice": "fcm_token_abc123xyz",
    "DeviceType": 1
  }
}
```

Response:
```json
{
  "Success": true,
  "Data": true
}
```

> **3 trường hợp xảy ra**:
> - Token chưa có → tạo EMR_DEVICE mới
> - Token đã có 1 bản ghi → cập nhật bản ghi đó
> - Token có nhiều bản ghi → giữ bản mới nhất, xóa bản cũ

### 8.3. REMOVE

```
POST api/EmrDevice/Remove
Content-Type: application/json
```
```json
{
  "ApiData": {
    "DeviceId": "iPhone14_BsNguyen",
    "TokenDevice": "fcm_token_abc123xyz",
    "DeviceType": 0
  }
}
```

> **Lưu ý**: `DeviceType` không cần thiết cho Remove (có thể = 0). Nếu thiết bị không tìm thấy → vẫn trả `true`.

### 8.4. LOCK

```json
{ "ApiData": { "ID": 1 } }
```

### 8.5. UNLOCK

```json
{ "ApiData": { "ID": 1 } }
```

---

## 9. Error Codes

| Bug Code | Ý nghĩa | Khi nào xảy ra? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | DeviceId, TokenDevice, hoặc DeviceType thiếu |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại (Lock/Unlock) |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Remove thiết bị đã Lock |
| `Common__DuLieuDangMoKhoa` | Dữ liệu đang mở khóa | Cố Unlock thiết bị đã mở |
| `Common__MaDaTonTaiTrenHeThong` | Mã đã tồn tại | DEVICE_CODE bị trùng |
| `Common__FactoryKhoiTaoDoiTuongThatBai` | Factory thất bại | Truyền sai kiểu dữ liệu |

---

## 10. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: Register là "Create hoặc Update"
Register không đơn thuần là tạo mới. Nó tự động xử lý 3 trường hợp: tạo mới, cập nhật, hoặc xóa trùng + cập nhật.

### Quy tắc 2: Remove là idempotent
Gọi Remove nhiều lần cho cùng 1 thiết bị không gây lỗi. Nếu không tìm thấy → vẫn trả true.

### Quy tắc 3: Phải mở khóa mới Remove được
Thiết bị đã Lock (`IS_ACTIVE = 0`) không thể Remove. Phải Unlock trước.

### Quy tắc 4: Auto-cleanup 90 ngày
Scheduled job tự động xóa thiết bị không Register lại trong 90 ngày.

### Quy tắc 5: Cache phải reset sau mỗi thay đổi
Register và Remove đều gọi `EmrDeviceCFG.Reset()` để xóa cache. Nếu thao tác trực tiếp DB mà không reset cache → dữ liệu cũ vẫn được dùng.

### Quy tắc 6: Debug logging
API Register và Remove có **log debug** input/output. Khi troubleshoot, kiểm tra log debug để xem dữ liệu gửi lên và kết quả trả về.

---

## 11. So sánh với các module khác

| Tiêu chí | EmrAttachment | EmrBusiness | EmrConfig | EmrDevice |
|-----------|---------------|-------------|-----------|-----------|
| **API chính** | Create/Update/Delete | Create/CreateBySdo | Create/Update/UpdateList | **Register/Remove** |
| **Tạo mới** | Create (upload file) | Create/CreateBySdo | Create | **Register** (smart) |
| **Xóa** | Delete (soft) | Delete (truncate) | Delete (truncate) | **Remove** (idempotent) |
| **Batch** | Không | Không | UpdateList | Không |
| **Upload file** | Có (FSS) | Không | Không | Không |
| **Cache reset** | Không | Không | ResetAll | **Tự động** (sau Register/Remove) |
| **Auto-cleanup** | Không | Không | Không | **90 ngày** (Quartz) |
| **Debug log** | Không | Không | Không | **Có** (Register, Remove) |
| **Business Object** | DocumentBO | DocumentBO | ConfigBO | **DeviceBO** |

---

## 12. Lỗi thường gặp (FAQ)

### Lỗi 1: Register thành công nhưng thiết bị cũ vẫn còn
**Nguyên nhân**: Thiết bị cũ có TOKEN_DEVICE khác → không bị xóa.
**Cách sửa**: Register chỉ xóa bản trùng TOKEN. Nếu muốn xóa thiết bị cũ có token khác, gọi Remove riêng.

### Lỗi 2: Remove trả true nhưng thiết bị vẫn hiển thị
**Nguyên nhân**: Cache chưa được reset, hoặc client đang đọc từ cache cũ.
**Cách sửa**: Kiểm tra `EmrDeviceCFG.Reset()` có được gọi không. Gọi lại API Get để lấy dữ liệu mới.

### Lỗi 3: "Dữ liệu đang bị khóa" khi Remove
**Nguyên nhân**: Thiết bị đã bị Lock (`IS_ACTIVE = 0`).
**Cách sửa**: Gọi Unlock trước, rồi mới Remove.

### Lỗi 4: Thiết bị tự biến mất sau 90 ngày
**Nguyên nhân**: Đây là **by design** - Quartz job tự xóa thiết bị không Register lại trong 90 ngày.
**Cách sửa**: Đảm bảo thiết bị gọi Register định kỳ (< 90 ngày). Hoặc Lock thiết bị để ngăn auto-cleanup.

---

## 13. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrDeviceController.cs                # Register, Remove, Lock, Unlock
  └── EmrDeviceControllerGet.cs             # Get

EMR.BusinessManager/
  ├── Manager/EmrDeviceManager.cs           # Manager: Register, Remove, Create, Update, Lock, Unlock, Delete
  └── DeviceBO/EmrDevice/                   # Khác DocumentBO!
      ├── Register/
      │   ├── EmrDeviceRegisterFactory.cs
      │   └── EmrDeviceRegisterBehaviorSDO.cs   # Logic 3 cases: tạo/update/xóa trùng
      ├── Remove/
      │   ├── EmrDeviceRemoveFactory.cs
      │   ├── EmrDeviceRemoveBehaviorSDO.cs     # Tìm token → truncate (idempotent)
      │   └── EmrDeviceRemoveProcessor.cs       # Auto-cleanup 90 ngày
      ├── Create/
      │   ├── EmrDeviceCreateFactory.cs
      │   ├── EmrDeviceCreateBehaviorEv.cs
      │   └── EmrDeviceCreateBehaviorListEv.cs
      ├── Update/
      │   ├── EmrDeviceUpdateFactory.cs
      │   ├── EmrDeviceUpdateBehaviorEv.cs
      │   └── EmrDeviceUpdateBehaviorListEv.cs
      ├── Delete/
      │   ├── EmrDeviceDeleteFactory.cs
      │   ├── EmrDeviceDeleteBehaviorEv.cs
      │   └── EmrDeviceDeleteBehaviorListEv.cs
      ├── Truncate/
      │   ├── EmrDeviceTruncateFactory.cs
      │   ├── EmrDeviceTruncateBehaviorEv.cs
      │   ├── EmrDeviceTruncateBehaviorId.cs
      │   ├── EmrDeviceTruncateBehaviorListEv.cs
      │   └── EmrDeviceTruncateBehaviorListId.cs
      └── ChangeLock/
          ├── Lock/    # LockFactory, LockBehaviorEv, LockBehaviorId
          └── Unlock/  # UnlockFactory, UnlockBehaviorEv, UnlockBehaviorId

EMR.GetManager/
  ├── Manager/EmrDeviceGetManager.cs
  └── GetDeviceBO/EmrDevice/Ev/             # Khác GetDocumentBO!
      ├── EmrDeviceFilterQuery.cs
      ├── EmrDeviceGetBehaviorFactory.cs
      ├── EmrDeviceGetBehaviorFilterQuery.cs
      ├── EmrDeviceGetBehaviorId.cs
      ├── EmrDeviceGetBehaviorCode.cs
      └── EmrDeviceGetBehaviorListId.cs

EMR.CheckBusiness/EmrDevice/
  ├── EmrDeviceCheckVerifyValidData.cs      # Validate SDO + Entity
  ├── EmrDeviceCheckVerifyId.cs
  ├── EmrDeviceCheckVerifyCode.cs           # Tìm theo code/token
  ├── EmrDeviceCheckVerifyExistsCode.cs
  ├── EmrDeviceCheckVerifyIsLock.cs
  ├── EmrDeviceCheckVerifyIsUnlock.cs
  └── EmrDeviceCheckVerifyConstraint.cs     # (TODO)

EMR.DAO/EmrDevice/
  ├── EmrDeviceDAO.cs
  ├── EmrDeviceDAOPlus_Full_NoView.cs       # GetByCode, ExistsCode
  ├── EmrDeviceCreate.cs
  ├── EmrDeviceUpdate.cs
  ├── EmrDeviceGet.cs
  ├── EmrDeviceGetByCode.cs
  ├── EmrDeviceGetDicByCode.cs
  ├── EmrDeviceTruncate.cs
  ├── EmrDeviceDelete.cs
  ├── EmrDeviceCheck.cs
  └── EmrDeviceCheckExistsCode.cs

EMR.ConfigManager/
  └── EmrDeviceCFG.cs                       # Cache thiết bị (Reset sau Register/Remove)

EMR.QuartzScheduler/EmrDevice/
  ├── EmrDeviceRemoveJob.cs                 # Job tự động xóa thiết bị > 90 ngày
  └── EmrDeviceRemoveTrigger.cs             # Lịch chạy job

EMR.DAO/StagingObject/EmrDeviceSO.cs
EMR.EFMODEL/DataModels/EMR_DEVICE.cs
EMR.SDO/EmrDeviceSDO.cs
EMR.Filter/EmrDeviceFilter.cs
EMR.URI/EmrDevice.cs
```
