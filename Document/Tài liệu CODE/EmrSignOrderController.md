# Tài Liệu Nghiệp Vụ - EmrSignOrderController

## Quản lý thứ tự ký trong mẫu ký số (Sign Order) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_SIGN_ORDER** là bảng lưu **thứ tự ký** trong một **mẫu ký** (EMR_SIGN_TEMP). Nói đơn giản: bảng này trả lời câu hỏi **"Trong mẫu ký này, ai ký trước, ai ký sau, thứ tự là gì?"**.

> **Ví dụ dễ hiểu**: Mẫu ký "Bệnh án nội khoa" quy định:
> - Thứ tự 1 (NUM_ORDER=1): BS điều trị ký
> - Thứ tự 2 (NUM_ORDER=2): Trưởng khoa ký
> - Thứ tự 3 (NUM_ORDER=3): Bệnh nhân ký (IS_PATIENT_SIGN=true)
>
> Mỗi dòng trong bảng này là **1 vị trí ký** trong mẫu. Khi tạo bệnh án mới, hệ thống dựa vào mẫu này để tạo danh sách EMR_SIGN tương ứng.

### Controller này có bao nhiêu API?

**Chỉ có 2 API đọc** (GET only):

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách thứ tự ký (EMR_SIGN_ORDER) |
| | GetView | Lấy danh sách kèm thông tin chi tiết (V_EMR_SIGN_ORDER) |

### Tại sao chỉ có API Get?

Controller **chỉ expose 2 API Get** (qua file `EmrSignOrderControllerGet.cs`). **Không có file controller CRUD** riêng.

Tuy nhiên, **tầng Manager + BO + DAO có đầy đủ** Create/Update/Delete/Lock/Unlock. Dữ liệu Sign Order được tạo/sửa/xóa từ:
- **Logic nội bộ** khi admin cấu hình mẫu ký (Sign Template)
- **EmrSignTempController** có thể gọi trực tiếp Manager

### Điểm đặc biệt

1. **READ-ONLY qua API**: Chỉ có Get + GetView, không có CRUD API
2. **Thuộc SignTempBO**: Nằm trong `SignTempBusinessObject` - cùng nhóm với EmrSignTemp (mẫu ký)
3. **FK đến EMR_SIGN_TEMP + EMR_SIGNER**: Liên kết mẫu ký với người ký
4. **IS_PATIENT_SIGN**: Flag đặc biệt - vị trí ký dành cho **bệnh nhân** (không cần SIGNER_ID)
5. **Duplicate check**: Kiểm tra trùng SIGNER_ID và NUM_ORDER trong cùng mẫu
6. **View phong phú**: V_EMR_SIGN_ORDER join thêm SIGN_TEMP_CODE/NAME, LOGINNAME, USERNAME, TITLE, DEPARTMENT_NAME

---

## 2. Sơ đồ Entity Relationship

```
┌──────────────────────┐       ┌────────────────────────────┐       ┌──────────────────────┐
│  EMR_SIGN_TEMP       │       │  EMR_SIGN_ORDER            │       │  EMR_SIGNER          │
│  (Mẫu ký)            │       │  (Thứ tự ký trong mẫu)    │       │  (Người ký)          │
├──────────────────────┤       ├────────────────────────────┤       ├──────────────────────┤
│ PK  ID               │──┐    │ PK  ID                     │    ┌──│ PK  ID               │
│     SIGN_TEMP_CODE   │  │    │ FK  SIGN_TEMP_ID           │    │  │ UQ  LOGINNAME        │
│     SIGN_TEMP_NAME   │  └──>│ FK  SIGNER_ID  (nullable)──┼────┘  │     USERNAME         │
│     ...              │ 1   N│     NUM_ORDER              │ N   1│     TITLE            │
└──────────────────────┘       │     IS_PATIENT_SIGN        │       │     DEPARTMENT_NAME  │
                               │     IS_ACTIVE              │       └──────────────────────┘
                               │     ...audit fields        │
                               └────────────────────────────┘

Ví dụ: Mẫu ký "Bệnh án nội khoa" (SIGN_TEMP_ID=1)
  ├── SignOrder: NUM_ORDER=1, SIGNER_ID=1 (bsNguyen - BS điều trị)
  ├── SignOrder: NUM_ORDER=2, SIGNER_ID=2 (tkTran - Trưởng khoa)
  └── SignOrder: NUM_ORDER=3, SIGNER_ID=null, IS_PATIENT_SIGN=1 (Bệnh nhân ký)

V_EMR_SIGN_ORDER (View - join 2 bảng):
  = EMR_SIGN_ORDER + SIGN_TEMP_CODE, SIGN_TEMP_NAME + LOGINNAME, USERNAME, TITLE, DEPARTMENT_NAME
```

---

## 3. Data Model

### 3.1. EMR_SIGN_ORDER - Bảng thứ tự ký

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng (PK) | Tự động |
| `SIGN_TEMP_ID` | `long` | **FK → EMR_SIGN_TEMP** (thuộc mẫu ký nào) | **Có** (> 0) |
| `NUM_ORDER` | `long` | **Thứ tự ký** (0, 1, 2, 3...) | **Có** (>= 0) |
| `SIGNER_ID` | `long?` | **FK → EMR_SIGNER** (ai ký) | **Có nếu** IS_PATIENT_SIGN != true |
| `IS_PATIENT_SIGN` | `short?` | `1` = vị trí **bệnh nhân ký** | Không |
| `IS_ACTIVE` | `short?` | `1` = mở khóa, `0` = khóa | Mặc định 1 |
| `IS_DELETE` | `short?` | `1` = đã xóa | Mặc định null |
| `GROUP_CODE` | `string` | Mã nhóm | Không |
| `CREATE_TIME` / `MODIFY_TIME` | `long?` | Thời gian | Hệ thống |
| `CREATOR` / `MODIFIER` | `string` | Người tạo/sửa | Hệ thống |
| `APP_CREATOR` / `APP_MODIFIER` | `string` | Ứng dụng | Hệ thống |

**Quy tắc quan trọng**: Mỗi dòng phải có **SIGNER_ID** (ai ký) **HOẶC** `IS_PATIENT_SIGN = true` (bệnh nhân ký). Không thể cả 2 đều null.

### 3.2. V_EMR_SIGN_ORDER - View (join thêm thông tin)

| Field | Type | Nguồn | Mô tả |
|---|---|---|---|
| `SIGN_TEMP_CODE` | `string` | EMR_SIGN_TEMP | Mã mẫu ký |
| `SIGN_TEMP_NAME` | `string` | EMR_SIGN_TEMP | Tên mẫu ký |
| `LOGINNAME` | `string` | EMR_SIGNER | Tên đăng nhập người ký |
| `USERNAME` | `string` | EMR_SIGNER | Họ tên |
| `TITLE` | `string` | EMR_SIGNER | Chức danh |
| `DEPARTMENT_NAME` | `string` | EMR_SIGNER | Tên khoa |

### 3.3. EmrSignOrderSDO - Dùng cho logic batch

| Field | Type | Mô tả |
|---|---|---|
| `SignerId` | `long?` | ID người ký |
| `NumOrder` | `long` | Thứ tự ký |
| `IsPatientSign` | `bool` | Vị trí bệnh nhân ký? |

---

## 4. Luồng xử lý

### 4.1. GET - Lấy danh sách thứ tự ký

**Cách gọi**: `GET api/EmrSignOrder/Get?SIGN_TEMP_ID=1&IS_ACTIVE=1`

**Tham số filter (Entity)**:

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `ID` / `IDs` | Lọc theo ID | `?ID=5` |
| `SIGN_TEMP_ID` / `SIGN_TEMP_IDs` | Lọc theo mẫu ký | `?SIGN_TEMP_ID=1` |
| `SIGNER_ID` / `SIGNER_IDs` | Lọc theo người ký | `?SIGNER_ID=1` |
| `IS_PATIENT_SIGN` | Lọc vị trí bệnh nhân ký | `?IS_PATIENT_SIGN=true` |
| `IS_ACTIVE` | Lọc trạng thái | `?IS_ACTIVE=1` |
| `KEY_WORD` | Tìm keyword trên CREATOR, MODIFIER, APP_CREATOR... | `?KEY_WORD=admin` |
| `ORDER_FIELD` / `ORDER_DIRECTION` | Sắp xếp | `?ORDER_FIELD=NUM_ORDER` |
| `Start` / `Limit` | Phân trang | `?Start=0&Limit=50` |

### 4.2. GetView - Lấy kèm thông tin người ký + mẫu ký

**Cách gọi**: `GET api/EmrSignOrder/GetView?SIGN_TEMP_ID=1&ORDER_FIELD=NUM_ORDER`

**Tham số filter bổ sung (View)**:
- `KEY_WORD` tìm thêm trên: SIGN_TEMP_CODE, SIGN_TEMP_NAME, LOGINNAME, USERNAME, TITLE, DEPARTMENT_NAME

---

## 5. Sơ đồ Validation (tầng backend)

```
╔══════════════════════════════════════════════════════════════════════════╗
║  CREATE (nội bộ)                                                         ║
║    ✓ SIGN_TEMP_ID > 0                 (phải thuộc 1 mẫu ký)              ║
║    ✓ NUM_ORDER >= 0                   (phải có thứ tự)                   ║
║    ✓ SIGNER_ID != null HOẶC IS_PATIENT_SIGN = true                      ║
║      (phải có người ký hoặc là vị trí bệnh nhân ký)                     ║
║        ▼                                                                 ║
║    ✅ OK → INSERT                                                         ║
║    ❌ Lỗi: EmrSignOrder__TaoThatBai                                       ║
╠══════════════════════════════════════════════════════════════════════════╣
║  BATCH CREATE (nội bộ - dùng EmrSignOrderSDO)                            ║
║    ✓ Tất cả validation của Create                                         ║
║    ✓ Không trùng SIGNER_ID            (1 người chỉ ký 1 lần trong mẫu)  ║
║      → Lỗi: "Một tài khoản được thiết lập ký hai lần"                   ║
║    ✓ Không trùng NUM_ORDER            (mỗi thứ tự chỉ có 1 người)       ║
║      → Lỗi: "Tồn tại số thứ tự ký trùng nhau"                          ║
║        ▼                                                                 ║
║    ✅ OK → INSERT ALL                                                     ║
╠══════════════════════════════════════════════════════════════════════════╣
║  UPDATE (nội bộ)                                                         ║
║    ✓ Bản ghi tồn tại                 (CheckVerifyId)                      ║
║    ✓ IS_ACTIVE == 1                   (CheckVerifyIsUnlock)               ║
║    ✓ Validation data giống Create                                         ║
║        ▼                                                                 ║
║    ✅ OK → UPDATE                                                         ║
╠══════════════════════════════════════════════════════════════════════════╣
║  LOCK:   ✓ tồn tại + IS_ACTIVE == 1 → IS_ACTIVE = 0                     ║
║  UNLOCK: ✓ tồn tại + IS_ACTIVE == 0 → IS_ACTIVE = 1                     ║
╠══════════════════════════════════════════════════════════════════════════╣
║  DELETE (nội bộ - Truncate)                                              ║
║    ✓ Bản ghi tồn tại + mở khóa                                           ║
║    ✓ Constraint check                  (TODO - chưa implement)           ║
║        ▼                                                                 ║
║    ✅ OK → TRUNCATE                                                       ║
╚══════════════════════════════════════════════════════════════════════════╝
```

---

## 6. Bảng tổng hợp API

| # | API | HTTP | URI | Input | Output |
|---|---|---|---|---|---|
| 1 | **Get** | **GET** | `api/EmrSignOrder/Get` | Filter query | `List<EMR_SIGN_ORDER>` |
| 2 | **GetView** | **GET** | `api/EmrSignOrder/GetView` | View filter query | `List<V_EMR_SIGN_ORDER>` |

> **Chỉ có 2 API đọc**. CRUD được quản lý từ backend/logic nội bộ.

---

## 7. Ví dụ Request / Response

### 7.1. Get - Lấy thứ tự ký của mẫu "Bệnh án nội khoa"

```
GET api/EmrSignOrder/Get?SIGN_TEMP_ID=1&IS_ACTIVE=1&ORDER_FIELD=NUM_ORDER&ORDER_DIRECTION=ASC
```

Response:
```json
{
  "Success": true,
  "Count": 3,
  "Data": [
    {
      "ID": 1,
      "SIGN_TEMP_ID": 1,
      "NUM_ORDER": 1,
      "SIGNER_ID": 1,
      "IS_PATIENT_SIGN": null,
      "IS_ACTIVE": 1
    },
    {
      "ID": 2,
      "SIGN_TEMP_ID": 1,
      "NUM_ORDER": 2,
      "SIGNER_ID": 2,
      "IS_PATIENT_SIGN": null,
      "IS_ACTIVE": 1
    },
    {
      "ID": 3,
      "SIGN_TEMP_ID": 1,
      "NUM_ORDER": 3,
      "SIGNER_ID": null,
      "IS_PATIENT_SIGN": 1,
      "IS_ACTIVE": 1
    }
  ]
}
```

### 7.2. GetView - Kèm thông tin chi tiết

```
GET api/EmrSignOrder/GetView?SIGN_TEMP_ID=1&ORDER_FIELD=NUM_ORDER
```

Response:
```json
{
  "Success": true,
  "Count": 3,
  "Data": [
    {
      "ID": 1,
      "SIGN_TEMP_ID": 1,
      "SIGN_TEMP_CODE": "BA_NOI_KHOA",
      "SIGN_TEMP_NAME": "Bệnh án nội khoa",
      "NUM_ORDER": 1,
      "SIGNER_ID": 1,
      "LOGINNAME": "bsNguyen",
      "USERNAME": "Nguyễn Văn A",
      "TITLE": "Bác sĩ",
      "DEPARTMENT_NAME": "Khoa Nội",
      "IS_PATIENT_SIGN": null
    },
    {
      "ID": 2,
      "SIGN_TEMP_ID": 1,
      "SIGN_TEMP_CODE": "BA_NOI_KHOA",
      "SIGN_TEMP_NAME": "Bệnh án nội khoa",
      "NUM_ORDER": 2,
      "SIGNER_ID": 2,
      "LOGINNAME": "tkTran",
      "USERNAME": "Trần Văn B",
      "TITLE": "Trưởng khoa",
      "DEPARTMENT_NAME": "Khoa Nội",
      "IS_PATIENT_SIGN": null
    },
    {
      "ID": 3,
      "SIGN_TEMP_ID": 1,
      "SIGN_TEMP_CODE": "BA_NOI_KHOA",
      "SIGN_TEMP_NAME": "Bệnh án nội khoa",
      "NUM_ORDER": 3,
      "SIGNER_ID": null,
      "LOGINNAME": null,
      "USERNAME": null,
      "TITLE": null,
      "DEPARTMENT_NAME": null,
      "IS_PATIENT_SIGN": 1
    }
  ]
}
```

**Đọc kết quả**: Mẫu ký "Bệnh án nội khoa" có 3 vị trí ký:
1. BS Nguyễn Văn A (Bác sĩ, Khoa Nội) ký đầu tiên
2. Trần Văn B (Trưởng khoa, Khoa Nội) ký thứ hai
3. **Bệnh nhân** ký cuối cùng (SIGNER_ID=null, IS_PATIENT_SIGN=1)

---

## 8. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: SIGN_TEMP_ID + NUM_ORDER bắt buộc
Mỗi dòng phải thuộc **1 mẫu ký** và có **thứ tự** rõ ràng.

### Quy tắc 2: SIGNER_ID hoặc IS_PATIENT_SIGN
Phải có **1 trong 2**: người ký cụ thể (SIGNER_ID) hoặc vị trí bệnh nhân ký (IS_PATIENT_SIGN=true). Không thể cả 2 đều null.

### Quy tắc 3: Không trùng SIGNER_ID trong cùng mẫu
Mỗi người ký chỉ xuất hiện **1 lần** trong 1 mẫu. Lỗi: "Một tài khoản được thiết lập ký hai lần".

### Quy tắc 4: Không trùng NUM_ORDER trong cùng mẫu
Mỗi thứ tự chỉ có **1 vị trí ký**. Lỗi: "Tồn tại số thứ tự ký trùng nhau".

### Quy tắc 5: READ-ONLY qua API
Controller chỉ có Get + GetView. CRUD được quản lý từ backend (khi admin cấu hình mẫu ký).

### Quy tắc 6: Thuộc SignTempBO
Module nằm trong **SignTempBusinessObject** - cùng nhóm với EMR_SIGN_TEMP (mẫu ký).

### Quy tắc 7: Mối quan hệ với EmrSign
Khi tạo bệnh án mới, hệ thống dựa vào SignOrder để **tự động tạo EMR_SIGN** tương ứng. SignOrder là "mẫu", EMR_SIGN là "thực thi".

---

## 9. So sánh các module thứ tự/luồng ký

| Tiêu chí | EmrSignOrder | EmrSignerFlow | EmrSign |
|-----------|-------------|--------------|---------|
| **Vai trò** | **Thứ tự ký trong mẫu** | Gán người vào luồng | Chữ ký thực tế trên BA |
| **Level** | **Template** (cấu hình) | Configuration | **Instance** (thực thi) |
| **FK cha** | EMR_SIGN_TEMP | EMR_FLOW | EMR_DOCUMENT |
| **FK người ký** | SIGNER_ID (optional) | SIGNER_ID | LOGINNAME |
| **Bệnh nhân ký** | **IS_PATIENT_SIGN** | Không | PATIENT_CODE |
| **NUM_ORDER** | **Có** (bắt buộc) | Không | Có |
| **API** | **Get + GetView only** | 10 APIs (đầy đủ) | 16 APIs |
| **Business Object** | **SignTempBO** | DocumentBO | DocumentBO |
| **Duplicate check** | **Có** (SIGNER_ID + NUM_ORDER) | Không | Có (CheckVerifyDuplicate) |

> **Tóm tắt**: SignOrder là **mẫu thứ tự ký** (template). Khi tạo bệnh án, hệ thống dựa vào mẫu này để tạo danh sách EMR_SIGN thực tế.

---

## 10. Cấu trúc thư mục code

```
EMR.API/Controllers/
  └── EmrSignOrderControllerGet.cs         # Get, GetView (CHỈ CÓ FILE NÀY)

EMR.BusinessManager/
  ├── Manager/EmrSignOrderManager.cs       # Create, Update, Lock, Unlock, Delete (nội bộ)
  └── SignTempBO/EmrSignOrder/             # ← SignTempBO (cùng với SignTemp)
      ├── Create/
      │   ├── EmrSignOrderCreateFactory.cs
      │   ├── EmrSignOrderCreateBehaviorEv.cs
      │   └── EmrSignOrderCreateBehaviorListEv.cs
      ├── Update/
      │   ├── EmrSignOrderUpdateFactory.cs
      │   ├── EmrSignOrderUpdateBehaviorEv.cs
      │   └── EmrSignOrderUpdateBehaviorListEv.cs
      ├── Delete/
      │   ├── EmrSignOrderDeleteFactory.cs
      │   ├── EmrSignOrderDeleteBehaviorEv.cs
      │   └── EmrSignOrderDeleteBehaviorListEv.cs
      ├── Truncate/
      │   ├── EmrSignOrderTruncateFactory.cs
      │   ├── EmrSignOrderTruncateBehaviorEv.cs
      │   └── EmrSignOrderTruncateBehaviorListEv.cs
      └── ChangeLock/
          ├── Lock/    # LockFactory, BehaviorEv
          └── Unlock/  # UnlockFactory, BehaviorEv

EMR.GetManager/
  ├── Manager/EmrSignOrderGetManager.cs    # Get + GetView
  └── GetSignTempBO/EmrSignOrder/          # ← GetSignTempBO
      ├── Ev/                               # Entity behaviors
      │   ├── EmrSignOrderFilterQuery.cs
      │   ├── EmrSignOrderGetBehaviorFactory.cs
      │   ├── EmrSignOrderGetBehaviorFilterQuery.cs
      │   ├── EmrSignOrderGetBehaviorId.cs
      │   └── EmrSignOrderGetBehaviorListId.cs
      └── V/                                # View behaviors
          ├── EmrSignOrderViewFilterQuery.cs
          ├── EmrSignOrderGetViewBehaviorFactory.cs
          ├── EmrSignOrderGetViewBehaviorFilterQuery.cs
          ├── EmrSignOrderGetViewBehaviorId.cs
          └── EmrSignOrderGetViewBehaviorListId.cs

EMR.CheckBusiness/EmrSignOrder/
  ├── EmrSignOrderCheckVerifyValidData.cs   # SIGN_TEMP_ID, NUM_ORDER, SIGNER_ID/IS_PATIENT_SIGN
  ├── EmrSignOrderCheckVerifyDuplicate.cs   # Trùng SIGNER_ID, trùng NUM_ORDER
  ├── EmrSignOrderCheckVerifyId.cs
  ├── EmrSignOrderCheckVerifyIsLock.cs
  ├── EmrSignOrderCheckVerifyIsUnlock.cs
  └── EmrSignOrderCheckVerifyConstraint.cs  # TODO

EMR.DAO/EmrSignOrder/
  ├── EmrSignOrderDAO.cs
  ├── EmrSignOrderCreate.cs, Update.cs, Delete.cs, Truncate.cs
  ├── EmrSignOrderGet.cs, GetView.cs
  └── EmrSignOrderCheck.cs

EMR.SDO/EmrSignOrderSDO.cs                 # SDO: SignerId, NumOrder, IsPatientSign
EMR.DAO/StagingObject/EmrSignOrderSO.cs
EMR.EFMODEL/DataModels/EMR_SIGN_ORDER.cs
EMR.EFMODEL/DataModels/V_EMR_SIGN_ORDER.cs  # View entity
EMR.Filter/EmrSignOrderFilter.cs            # SIGN_TEMP_ID, SIGNER_ID, IS_PATIENT_SIGN
EMR.Filter/EmrSignOrderViewFilter.cs
```
