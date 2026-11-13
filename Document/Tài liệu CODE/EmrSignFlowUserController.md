# Tài Liệu Nghiệp Vụ - EmrSignFlowUserController

## Quản lý người dùng trong luồng ký số (Sign Flow User) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_SIGN_FLOW_USER** là bảng lưu **người dùng tham gia vào luồng ký số** trên một bản ghi ký cụ thể (EMR_SIGN). Bảng này liên kết **người dùng** (LOGINNAME) với **bản ghi ký** (SIGN_ID), cho biết ai cần tham gia/theo dõi quá trình ký.

> **Ví dụ dễ hiểu**: Khi 1 bệnh án cần ký, có thể nhiều người liên quan (người ký chính, người giám sát, người xác nhận...). Module **EmrSignFlowUser** quản lý danh sách "ai liên quan đến bản ghi ký này".

### Controller này có bao nhiêu API?

Tổng cộng **6 API**, nhưng **Create/Update/Delete bị comment out** (chưa hoạt động):

| Nhóm | API | Mục đích | Trạng thái |
|------|-----|----------|-----------|
| **Xem** | Get | Lấy danh sách | **Hoạt động** |
| **Tạo mới** | Create | Tạo liên kết người-ký | **Comment out** |
| **Cập nhật** | Update | Sửa liên kết | **Comment out** |
| **Khóa/Mở** | Lock | Khóa bản ghi | **Comment out** |
| | Unlock | Mở khóa bản ghi | **Comment out** |
| **Xóa** | Delete | Xóa liên kết | **Comment out** |

### Điểm đặc biệt - QUAN TRỌNG

1. **API Create/Update/Delete/Lock/Unlock bị COMMENT OUT**: Logic xử lý bị comment, API chỉ trả về null/false. Chỉ có **Get hoạt động đầy đủ**
2. **Pattern khác biệt**: Controller **không dùng ManagerContainer** như các module khác, mà gọi trực tiếp `new EmrSignFlowUserManager(param.CommonParam)`
3. **Thuộc EmrSignFlowUserBO riêng**: Có Business Object riêng biệt (`EmrSignFlowUserBO`)
4. **Entity đơn giản**: Chỉ 2 field nghiệp vụ: `SIGN_ID` + `LOGINNAME`
5. **DAO đầy đủ**: Dù API bị comment, DAO vẫn có đầy đủ CRUD - có thể được gọi từ **logic nội bộ** khác

---

## 2. Sơ đồ Entity Relationship

```
┌──────────────────────┐       ┌────────────────────────────┐
│  EMR_SIGN            │       │  EMR_SIGN_FLOW_USER        │
│  (Bản ghi ký)        │       │  (Người dùng trong luồng)  │
├──────────────────────┤       ├────────────────────────────┤
│ PK  ID               │──┐    │ PK  ID                     │
│     DOCUMENT_ID      │  │    │ FK  SIGN_ID               │
│     LOGINNAME        │  └──>│     LOGINNAME              │
│     SIGN_TIME        │ 1   N│     IS_ACTIVE              │
│     REJECT_TIME      │       │     IS_DELETE              │
│     ...              │       │     GROUP_CODE             │
└──────────────────────┘       │     ...audit fields        │
                               └────────────────────────────┘

Ví dụ:
  EMR_SIGN (ID=1, ký bệnh án nội khoa)
    ├── SIGN_FLOW_USER: SIGN_ID=1, LOGINNAME="bsNguyen"  (bác sĩ ký)
    ├── SIGN_FLOW_USER: SIGN_ID=1, LOGINNAME="tkTran"    (trưởng khoa giám sát)
    └── SIGN_FLOW_USER: SIGN_ID=1, LOGINNAME="ddLe"      (điều dưỡng theo dõi)
```

---

## 3. Data Model

### 3.1. EMR_SIGN_FLOW_USER - Bảng chính

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng (PK) | Tự động |
| `SIGN_ID` | `long?` | **FK → EMR_SIGN** (bản ghi ký nào) | Có (logic) |
| `LOGINNAME` | `string` | **Tên đăng nhập** người dùng | Có (logic) |
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = khóa | Mặc định |
| `IS_DELETE` | `short?` | `1` = đã xóa | Mặc định null |
| `GROUP_CODE` | `string` | Mã nhóm | Không |
| `CREATE_TIME` / `MODIFY_TIME` | `long?` | Thời gian | Hệ thống |
| `CREATOR` / `MODIFIER` | `string` | Người tạo/sửa (**không sửa được**) | Hệ thống |
| `APP_CREATOR` / `APP_MODIFIER` | `string` | Ứng dụng | Hệ thống |

> **DenyUpdate**: `CREATOR`, `APP_CREATOR`, `CREATE_TIME` không thể sửa sau khi tạo.

---

## 4. Trạng thái hiện tại của API

### API hoạt động

```
┌─────────────────────────────────────────────────────────────────────┐
│  ✅ GET - HOẠT ĐỘNG ĐẦY ĐỦ                                        │
│                                                                     │
│  Controller → EmrSignFlowUserGetManager → GetBhvrFactory → DAO    │
│  Trả về: List<EMR_SIGN_FLOW_USER>                                  │
└─────────────────────────────────────────────────────────────────────┘
```

### API bị comment out

```
┌─────────────────────────────────────────────────────────────────────┐
│  ❌ CREATE  - Logic bị comment → luôn trả về null                   │
│  ❌ UPDATE  - Logic bị comment → luôn trả về null                   │
│  ❌ DELETE  - Logic bị comment → luôn trả về false                  │
│  ❌ LOCK    - Logic bị comment → luôn trả về null                   │
│  ❌ UNLOCK  - Logic bị comment → luôn trả về null                   │
│                                                                     │
│  Tuy nhiên: Manager + BO + DAO VẪN CÓ ĐẦY ĐỦ code                │
│  → Dữ liệu được tạo/sửa/xóa từ logic nội bộ (backend)            │
└─────────────────────────────────────────────────────────────────────┘
```

> **Quan trọng**: Dù API bị comment, **tầng Manager, BO, DAO, CheckBusiness** vẫn hoạt động đầy đủ. Dữ liệu SIGN_FLOW_USER có thể được tạo/cập nhật bởi **logic nội bộ** (ví dụ: khi tạo EMR_SIGN, hệ thống tự tạo SIGN_FLOW_USER tương ứng).

---

## 5. Luồng xử lý API Get (API duy nhất hoạt động)

**Cách gọi**: `GET api/EmrSignFlowUser/Get?IS_ACTIVE=1`

```
Client          Controller                 GetManager            GetBhvrFQ          DAO            Database
  │                 │                          │                    │                │                │
  │ GET /Get?params │                          │                    │                │                │
  │────────────────>│                          │                    │                │                │
  │                 │ new EmrSignFlowUserGetMgr│                    │                │                │
  │                 │ mng.Get<List>(filterQry)  │                    │                │                │
  │                 │─────────────────────────>│                    │                │                │
  │                 │                          │ Query() → SO       │                │                │
  │                 │                          │───────────────────>│                │                │
  │                 │                          │                    │ Get(SO, param)  │                │
  │                 │                          │                    │───────────────>│                │
  │                 │                          │                    │                │  SELECT ...     │
  │                 │                          │                    │                │───────────────>│
  │                 │                          │                    │                │  List<Entity>   │
  │                 │                          │                    │                │<───────────────│
  │  ApiResult {Data, Success, Count}          │                    │                │                │
  │<────────────────│                          │                    │                │                │
```

> **Lưu ý pattern khác biệt**: Controller gọi trực tiếp `new EmrSignFlowUserGetManager(param.CommonParam)` thay vì dùng `ManagerContainer` như các module khác.

**Tham số filter**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `ID` / `IDs` | Lọc theo ID | `?ID=5` |
| `IS_ACTIVE` | Lọc trạng thái | `?IS_ACTIVE=1` |
| `CREATOR` / `MODIFIER` | Lọc theo người tạo/sửa | `?CREATOR=system` |
| `GROUP_CODE` | Lọc theo nhóm | `?GROUP_CODE=EMR` |
| `KEY_WORD` | Tìm keyword trên CREATOR, MODIFIER | `?KEY_WORD=admin` |
| `CREATE_TIME_FROM` / `CREATE_TIME_TO` | Khoảng thời gian | |
| `ORDER_FIELD` / `ORDER_DIRECTION` | Sắp xếp | |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=50` |

---

## 6. Validation (tầng backend - dùng nội bộ)

Dù API bị comment, validation vẫn hoạt động khi gọi từ backend:

```
╔══════════════════════════════════════════════════════════════════════════╗
║  CREATE (nội bộ)                                                         ║
║    ✓ Entity != null                   (CheckVerifyValidData)              ║
║        ▼                                                                 ║
║    ✅ OK → INSERT                                                         ║
║    ❌ Lỗi: EmrSignFlowUser_ThemMoiThatBai                                ║
╠══════════════════════════════════════════════════════════════════════════╣
║  UPDATE (nội bộ)                                                         ║
║    ✓ Bản ghi tồn tại                 (CheckVerifyId)                      ║
║    ✓ Entity != null                   (CheckVerifyValidData)              ║
║    ✓ IS_ACTIVE == 1                   (CheckVerifyIsUnlock)               ║
║        ▼                                                                 ║
║    ✅ OK → UPDATE                                                         ║
║    ❌ Lỗi: EmrSignFlowUser_CapNhatThatBai                                ║
╠══════════════════════════════════════════════════════════════════════════╣
║  LOCK:   ✓ tồn tại + IS_ACTIVE == 1 → IS_ACTIVE = 0                     ║
║  UNLOCK: ✓ tồn tại + IS_ACTIVE == 0 → IS_ACTIVE = 1                     ║
╠══════════════════════════════════════════════════════════════════════════╣
║  DELETE (Truncate - nội bộ)                                              ║
║    ✓ Bản ghi tồn tại + mở khóa                                           ║
║    ✓ Constraint check                  (TODO - chưa implement)           ║
║        ▼                                                                 ║
║    ✅ OK → TRUNCATE                                                       ║
╚══════════════════════════════════════════════════════════════════════════╝
```

---

## 7. Bảng tổng hợp API

| # | API | HTTP | URI | Trạng thái | Input | Output |
|---|---|---|---|---|---|---|
| 1 | **Get** | **GET** | `api/EmrSignFlowUser/Get` | **Hoạt động** | Filter query | `List<EMR_SIGN_FLOW_USER>` |
| 2 | Create | POST | `api/EmrSignFlowUser/Create` | Comment out | `EMR_SIGN_FLOW_USER` | null |
| 3 | Update | POST | `api/EmrSignFlowUser/Update` | Comment out | `EMR_SIGN_FLOW_USER` | null |
| 4 | Lock | POST | `api/EmrSignFlowUser/Lock` | Comment out | `EMR_SIGN_FLOW_USER` | null |
| 5 | Unlock | POST | `api/EmrSignFlowUser/Unlock` | Comment out | `EMR_SIGN_FLOW_USER` | null |
| 6 | Delete | POST | `api/EmrSignFlowUser/Delete` | Comment out | `long` (ID) | false |

---

## 8. Ví dụ Request / Response

### 8.1. GET (API duy nhất hoạt động)

```
GET api/EmrSignFlowUser/Get?IS_ACTIVE=1
```

Response:
```json
{
  "Success": true,
  "Count": 3,
  "Data": [
    {
      "ID": 1,
      "SIGN_ID": 100,
      "LOGINNAME": "bsNguyen",
      "IS_ACTIVE": 1,
      "CREATE_TIME": 20240115143000,
      "CREATOR": "system"
    },
    {
      "ID": 2,
      "SIGN_ID": 100,
      "LOGINNAME": "tkTran",
      "IS_ACTIVE": 1,
      "CREATE_TIME": 20240115143000,
      "CREATOR": "system"
    },
    {
      "ID": 3,
      "SIGN_ID": 101,
      "LOGINNAME": "bsNguyen",
      "IS_ACTIVE": 1,
      "CREATE_TIME": 20240115150000,
      "CREATOR": "system"
    }
  ]
}
```

---

## 9. Error Codes

| Bug Code | Ý nghĩa | Khi nào xảy ra? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | Entity null |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu | ID không tồn tại |
| `Common__DuLieuDangBiKhoa` | Dữ liệu đang bị khóa | Cố Update/Delete bản ghi đã Lock |
| `Common__DuLieuDangMoKhoa` | Dữ liệu đang mở khóa | Cố Unlock bản ghi đã mở |
| `Common__MaDaTonTaiTrenHeThong` | Mã đã tồn tại | ExistsCode trùng |
| `EmrSignFlowUser_ThemMoiThatBai` | Tạo thất bại | INSERT DB lỗi |
| `EmrSignFlowUser_CapNhatThatBai` | Cập nhật thất bại | UPDATE DB lỗi |

---

## 10. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: Chỉ API Get hoạt động
Create/Update/Delete/Lock/Unlock **bị comment out** trên Controller. Dữ liệu được tạo/sửa/xóa bởi **logic nội bộ backend**, không phải từ client.

### Quy tắc 2: Pattern gọi Manager khác biệt
Controller gọi **trực tiếp** `new EmrSignFlowUserManager(param.CommonParam)` thay vì dùng `ManagerContainer` reflection. Đây là pattern **cũ** - các module mới dùng ManagerContainer.

### Quy tắc 3: DAO đầy đủ dù API bị comment
Tầng DAO + BO + CheckBusiness **hoạt động bình thường**. Chỉ tầng API bị disable.

### Quy tắc 4: Thuộc EmrSignFlowUserBO riêng
Module có Business Object riêng biệt: `EmrSignFlowUserBO` + `EmrSignFlowUserBusinessObject`.

### Quy tắc 5: DenyUpdate fields
`CREATOR`, `APP_CREATOR`, `CREATE_TIME` không thể sửa.

### Quy tắc 6: Constraint check chưa implement
`CheckVerifyConstraint` hiện **rỗng (TODO)**.

---

## 11. So sánh các module liên quan đến luồng ký

| Tiêu chí | EmrSignerFlow | EmrSignFlowUser |
|-----------|--------------|----------------|
| **Vai trò** | Gán người ký vào **luồng mẫu** | Gán người dùng vào **bản ghi ký cụ thể** |
| **FK chính** | SIGNER_ID + FLOW_ID | **SIGN_ID** + LOGINNAME |
| **Level** | Cấu hình (template) | Thực thi (instance) |
| **API hoạt động** | Đầy đủ (10 APIs) | **Chỉ Get** (5 API comment out) |
| **Pattern** | ManagerContainer | **Gọi trực tiếp Manager** (pattern cũ) |
| **Business Object** | DocumentBO | **EmrSignFlowUserBO riêng** |
| **Batch API** | Có (CreateList, UpdateList, DeleteList) | Không |
| **View** | Có (V_EMR_SIGNER_FLOW) | Có (V_EMR_SIGN_FLOW_USER) |

> **EmrSignerFlow** = cấu hình "ai ký trong luồng nào" (template). **EmrSignFlowUser** = ghi nhận "ai tham gia bản ghi ký cụ thể nào" (instance).

---

## 12. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrSignFlowUserController.cs          # Create/Update/Delete/Lock/Unlock (COMMENT OUT)
  └── EmrSignFlowUserControllerGet.cs       # Get (hoạt động)

EMR.BusinessManager/
  ├── Manager/EmrSignFlowUserManager.cs     # Lock, Unlock, Delete (Create/Update comment)
  └── EmrSignFlowUserBO/EmrSignFlowUser/    # ← BO riêng biệt
      ├── EmrSignFlowUserBusinessObject.cs
      ├── Create/
      │   ├── EmrSignFlowUserCreateFactory.cs
      │   ├── EmrSignFlowUserCreateBehaviorEv.cs
      │   └── EmrSignFlowUserCreateBehaviorListEv.cs
      ├── Update/
      │   ├── EmrSignFlowUserUpdateFactory.cs
      │   ├── EmrSignFlowUserUpdateBehaviorEv.cs
      │   └── EmrSignFlowUserUpdateBehaviorListEv.cs
      ├── Truncate/
      │   ├── EmrSignFlowUserTruncateFactory.cs
      │   ├── EmrSignFlowUserTruncateBehaviorEv.cs
      │   ├── EmrSignFlowUserTruncateBehaviorId.cs
      │   ├── EmrSignFlowUserTruncateBehaviorListEv.cs
      │   └── EmrSignFlowUserTruncateBehaviorListId.cs
      └── ChangeLock/
          ├── Lock/    # LockFactory, BehaviorEv, BehaviorId
          └── Unlock/  # UnlockFactory, BehaviorEv, BehaviorId

EMR.GetManager/
  ├── Manager/EmrSignFlowUserGetManager.cs
  └── GetEmrSignFlowUserBO/EmrSignFlowUser/Ev/   # ← GetBO riêng
      ├── EmrSignFlowUserFilterQuery.cs
      ├── EmrSignFlowUserGetBehaviorFactory.cs
      ├── EmrSignFlowUserGetBehaviorFilterQuery.cs
      ├── EmrSignFlowUserGetBehaviorId.cs
      └── EmrSignFlowUserGetBehaviorListId.cs

EMR.CheckBusiness/EmrSignFlowUser/
  ├── EmrSignFlowUserCheckVerifyValidData.cs
  ├── EmrSignFlowUserCheckVerifyId.cs
  ├── EmrSignFlowUserCheckVerifyCode.cs
  ├── EmrSignFlowUserCheckVerifyExistsCode.cs
  ├── EmrSignFlowUserCheckVerifyIsLock.cs
  ├── EmrSignFlowUserCheckVerifyIsUnlock.cs
  └── EmrSignFlowUserCheckVerifyConstraint.cs    # TODO

EMR.DAO/EmrSignFlowUser/
  ├── EmrSignFlowUserDAO.cs + DAOPlus*.cs
  ├── EmrSignFlowUserCreate.cs, Update.cs, Delete.cs, Truncate.cs
  ├── EmrSignFlowUserGet.cs, GetView.cs, GetByCode.cs, GetViewById.cs
  ├── EmrSignFlowUserCheck.cs, CheckExistsCode.cs
  └── EmrSignFlowUserGetDicByCode.cs

EMR.DAO/StagingObject/EmrSignFlowUserSO.cs
EMR.EFMODEL/DataModels/EMR_SIGN_FLOW_USER.cs
EMR.EFMODEL/DataModels/V_EMR_SIGN_FLOW_USER.cs  # View entity
EMR.Filter/EmrSignFlowUserFilter.cs
EMR.Filter/EmrSignFlowUserViewFilter.cs
```
