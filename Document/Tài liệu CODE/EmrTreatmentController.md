# Tài Liệu Nghiệp Vụ - EmrTreatmentController

## Quản lý đợt điều trị / hồ sơ bệnh án (Treatment) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_TREATMENT** là bảng **trung tâm nhất** của hệ thống EMR - lưu thông tin **đợt điều trị** (một lần nhập viện/khám) của bệnh nhân. Mỗi treatment là **1 hồ sơ bệnh án hoàn chỉnh**: từ lúc nhập viện → điều trị → xuất viện → lưu trữ → ký duyệt.

> **Ví dụ dễ hiểu**: Khi bệnh nhân Nguyễn Văn A nhập viện ngày 15/01/2024, hệ thống tạo 1 EMR_TREATMENT. Trong suốt đợt điều trị, tất cả tài liệu (bệnh án, phiếu xét nghiệm, ảnh chụp...) đều gắn vào treatment này. Khi xuất viện, bác sĩ ký duyệt (ApproveSign), rồi lưu trữ.

### Controller này có bao nhiêu API?

Tổng cộng **11 API** (nhiều thứ 2 sau EmrSign):

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách đợt điều trị (EMR_TREATMENT) |
| | GetView | Lấy kèm thông tin tổng hợp (V_EMR_TREATMENT) |
| **Tạo mới** | Create | Tạo đợt điều trị mới |
| | **CreateOrUpdate** | **Tạo hoặc cập nhật** (nếu TREATMENT_CODE đã tồn tại → update) |
| **Cập nhật** | Update | Sửa thông tin đợt điều trị |
| **Khóa/Mở** | Lock | Khóa hồ sơ |
| | Unlock | Mở khóa hồ sơ |
| **Xóa** | Delete | Xóa đợt điều trị |
| **Ký duyệt** | **ApproveSign** | **Ký duyệt hồ sơ** (ký HSM tất cả tài liệu) |
| | **UnapproveSign** | **Hủy ký duyệt** |
| **Phân quyền** | **CheckViewer** | Kiểm tra quyền xem hồ sơ |

### Điểm đặc biệt - Tại sao đây là module quan trọng nhất?

1. **Bảng trung tâm**: Mọi module khác (Document, Sign, Attachment...) đều liên kết với Treatment
2. **50+ fields**: Entity phức tạp nhất (thông tin BN, chẩn đoán, thời gian, bảo hiểm, lưu trữ...)
3. **CreateOrUpdate**: API "thông minh" - tự phân biệt tạo mới hay cập nhật theo TREATMENT_CODE
4. **ApproveSign**: Ký duyệt **hàng loạt tài liệu** bằng HSM (download PDF → ký số → upload)
5. **CheckViewer**: Logic phân quyền xem phức tạp (theo khoa, phòng, lưu trữ, thời gian...)
6. **APPROVAL_SIGN_STATUS**: 4 trạng thái ký duyệt (CXL→CHW→DXL→HT)
7. **Cloud Sync**: Tự động đồng bộ lên cloud khi CreateOrUpdate
8. **Thuộc TreatmentBO riêng**: Business Object riêng biệt
9. **V_EMR_TREATMENT**: View tổng hợp thêm COUNT_DOCUMENT, COUNT_NEXT_SIGN, COUNT_TYPE_COMPLETE

---

## 2. Sơ đồ Entity Relationship

```
                            ┌──────────────────────────────────────────────┐
                            │            EMR_TREATMENT                      │
                            │            (Đợt điều trị - TRUNG TÂM)       │
                            ├──────────────────────────────────────────────┤
                            │ PK  ID                                       │
                            │ UQ  TREATMENT_CODE                           │
                            │     PATIENT_CODE, FIRST_NAME, DOB...         │
                            │     IN_TIME, OUT_TIME, STORE_TIME            │
                            │     ICD_CODE, ICD_NAME                       │
                            │     APPROVAL_SIGN_STATUS (0/1/2/3)          │
                            │ FK  LAST_APPROVAL_SIGNER_ID → EMR_SIGNER    │
                            │     50+ fields...                            │
                            └───┬──────────┬──────────┬──────────┬─────────┘
                                │          │          │          │
                    ┌───────────┘          │          │          └──────────┐
                    │                      │          │                     │
                    ▼                      ▼          ▼                     ▼
          ┌──────────────────┐  ┌──────────────┐ ┌────────────────┐ ┌────────────┐
          │  EMR_DOCUMENT    │  │  EMR_VIEWER  │ │ EMR_DOCUMENT   │ │ EMR_SIGNER │
          │  (Tài liệu BA)   │  │  (Quyền xem)│ │ _SCANED        │ │ (Người ký) │
          ├──────────────────┤  │              │ │ (Scan)         │ │            │
          │ TREATMENT_ID     │  │ TREATMENT_ID │ │ TREATMENT_ID   │ │ ID         │
          │ DOCUMENT_NAME    │  └──────────────┘ └────────────────┘ └────────────┘
          │ → EMR_SIGN       │
          │ → EMR_ATTACHMENT │
          │ → EMR_VERSION    │
          └──────────────────┘

  1 Treatment ──(có nhiều)──> Documents ──(có nhiều)──> Signs, Attachments, Versions
  1 Treatment ──(có nhiều)──> Viewers (quyền xem)
  1 Treatment ──(ký bởi)──> Signer (LAST_APPROVAL_SIGNER_ID)
```

---

## 3. Data Model (50+ fields)

### 3.1. Nhóm: Thông tin BN (denormalized)

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `PATIENT_CODE` | `string` | Mã bệnh nhân | **Có** |
| `FIRST_NAME` | `string` | Tên bệnh nhân | **Có** |
| `LAST_NAME` | `string` | Họ bệnh nhân | Không |
| `DOB` | `long` | Ngày sinh (timestamp) | **Có** (> 0) |
| `GENDER_CODE` / `GENDER_NAME` | `string` | Giới tính | **Có** |
| `CARD_CODE` | `string` | Số CMND/CCCD | Không |
| `HEIN_CARD_NUMBER` | `string` | Số thẻ BHYT | Không |
| `CCCD_NUMBER` / `CCCD_DATE` / `CCCD_PLACE` | | Thông tin CCCD | Không |
| `PERSON_CODE` | `string` | Mã cá nhân | Không |
| `AVATAR_URL` | `string` | Ảnh đại diện | Không |
| `VIR_PATIENT_NAME` | `string` | Họ tên đầy đủ (virtual) | Không |
| `PATIENT_NAME_UNSIGN` | `string` | Tên không dấu (tìm kiếm) | Không |

### 3.2. Nhóm: Thông tin điều trị

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `TREATMENT_CODE` | `string` | **Mã đợt điều trị** (UNIQUE) | **Có** |
| `TREATMENT_TYPE_CODE` / `NAME` | `string` | Loại điều trị | **Có** |
| `TREATMENT_RESULT_CODE` / `NAME` | `string` | Kết quả điều trị | Không |
| `TREATMENT_END_TYPE_CODE` / `NAME` | `string` | Cách kết thúc | Không |
| `ICD_CODE` / `ICD_NAME` / `ICD_SUB_CODE` / `ICD_TEXT` | `string` | Chẩn đoán ICD | Không |
| `IS_EMERGENCY` | `short?` | Ca cấp cứu? | Không |
| `PATIENT_TYPE_CODE` / `NAME` | `string` | Loại bệnh nhân | Không |
| `HEIN_TREATMENT_TYPE_CODE` | `string` | Mã loại KCB BHYT | Không |

### 3.3. Nhóm: Thời gian

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `IN_TIME` | `long` | **Thời gian nhập viện** | **Có** (> 0) |
| `IN_DATE` | `long` | Ngày nhập viện | **Có** |
| `IN_CODE` | `string` | Mã nhập viện | Không |
| `CLINICAL_IN_TIME` | `long?` | Thời gian vào lâm sàng | Không |
| `OUT_TIME` | `long?` | Thời gian xuất viện | Không (null = đang nằm viện) |
| `OUT_DATE` | `long?` | Ngày xuất viện | Không |
| `STORE_TIME` | `long?` | Thời gian lưu trữ | Không (null = chưa lưu trữ) |
| `STORE_DATE` | `long?` | Ngày lưu trữ | Không |

### 3.4. Nhóm: Tổ chức & Vị trí

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `BRANCH_CODE` | `string` | Mã chi nhánh/BV | **Có** |
| `MEDI_ORG_CODE` | `string` | Mã cơ sở y tế | Không |
| `CURRENT_DEPARTMENT_CODE` / `NAME` | `string` | Khoa hiện tại | **Có** |
| `DATA_STORE_CODE` / `NAME` | `string` | Kho lưu trữ | Không |
| `STORAGE_FOLDER_NAME` | `string` | Tên thư mục FSS | Không (auto) |

### 3.5. Nhóm: Ký duyệt & Trạng thái

| Field | Type | Mô tả |
|---|---|---|
| `APPROVAL_SIGN_STATUS` | `short` | **Trạng thái ký duyệt** (0/1/2/3) |
| `LAST_APPROVAL_SIGNER_ID` | `long?` | FK → EMR_SIGNER (người ký duyệt cuối) |
| `IS_ACTIVE` | `short?` | Khóa/Mở khóa |
| `IS_DELETE` | `short?` | Đã xóa |
| `IS_SCANED` | `short?` | Đã scan |
| `IS_SYNC_CLOUD` | `short?` | Đã đồng bộ cloud |

### 3.6. APPROVAL_SIGN_STATUS - 4 trạng thái ký duyệt

| Giá trị | Constant | Ý nghĩa |
|---------|----------|---------|
| **0** | CXL | **Chưa xử lý** / Đã hủy ký duyệt |
| **1** | CHW | **Chờ xử lý** (Draft) |
| **2** | DXL | **Đang xử lý** (ký duyệt đang diễn ra) |
| **3** | HT | **Hoàn thành** (đã ký duyệt xong) |

### 3.7. V_EMR_TREATMENT - View tổng hợp

Tất cả field của EMR_TREATMENT + thêm:

| Field | Type | Mô tả |
|---|---|---|
| `COUNT_NEXT_SIGN` | `decimal?` | Số tài liệu **chờ ký** |
| `COUNT_DOCUMENT` | `decimal?` | **Tổng số tài liệu** |
| `COUNT_TYPE_COMPLETE` | `decimal?` | Số loại tài liệu đã hoàn thành |

---

## 4. Sơ đồ State Machine

```
  ┌──────────────────┐
  │  TẠO MỚI         │
  │  (Create /        │
  │   CreateOrUpdate) │
  │  STATUS = CHW (1) │
  └────────┬─────────┘
           │
           ▼
  ┌─────────────────────────────────┐
  │  CHỜ KÝ DUYỆT (CHW = 1)       │
  │                                  │
  │  ✓ Update, Lock, Delete          │
  │  ✓ ApproveSign                   │
  └────┬──────────┬─────────────────┘
       │          │
  API  │     API ApproveSign
  Lock │     (Ký HSM hàng loạt)
       │          │
       ▼          ▼
  ┌──────────┐  ┌───────────────────────────┐
  │ ĐÃ KHÓA │  │ ĐANG KÝ DUYỆT (DXL = 2) │
  │(IS_ACTIVE│  │                           │
  │ = 0)     │  │ Hệ thống đang ký HSM     │
  └──────────┘  │ từng tài liệu...          │
                └─────────┬─────────────────┘
                          │
                     Ký xong tất cả
                          │
                          ▼
                ┌───────────────────────────┐
                │ HOÀN THÀNH (HT = 3)      │
                │                           │
                │ ✓ UnapproveSign (hủy ký)  │
                │ ✗ Không Update/Delete     │
                └─────────┬─────────────────┘
                          │
                   API UnapproveSign
                          │
                          ▼
                ┌───────────────────────────┐
                │ ĐÃ HỦY KÝ (CXL = 0)     │
                │                           │
                │ Quay về trạng thái ban đầu│
                │ Có thể ApproveSign lại    │
                └───────────────────────────┘
```

---

## 5. Luồng xử lý chi tiết

### 5.1. GET / GetView

**Cách gọi**:
- `GET api/EmrTreatment/Get?PATIENT_CODE__EXACT=BN001&IS_ACTIVE=1`
- `GET api/EmrTreatment/GetView?HAS_COUNT_NEXT_SIGN=true&BRANCH_CODE__EXACT=BV01`

**Filter phong phú nhất hệ thống** (~30 tham số):

| Tham số | Ý nghĩa |
|---------|---------|
| `TREATMENT_CODE__EXACT` / `TREATMENT_CODEs` | Lọc theo mã đợt điều trị |
| `PATIENT_CODE__EXACT` | Lọc theo bệnh nhân |
| `BRANCH_CODE__EXACT` | Lọc theo chi nhánh |
| `CURRENT_DEPARTMENT_CODE__EXACT` | Lọc theo khoa |
| `ICD_CODE__EXACT` | Lọc theo mã bệnh |
| `IN_TIME_FROM` / `IN_TIME_TO` | Khoảng thời gian nhập viện |
| `OUT_TIME_FROM` / `OUT_TIME_TO` | Khoảng thời gian xuất viện |
| `STORE_TIME_FROM` / `STORE_TIME_TO` | Khoảng thời gian lưu trữ |
| `APPROVAL_SIGN_STATUS` | Trạng thái ký duyệt (0/1/2/3) |
| `HAS_OUT_TIME` | Đã xuất viện chưa? (View only) |
| `HAS_COUNT_NEXT_SIGN` | Có tài liệu chờ ký? (View only) |
| `KEY_WORD` | Tìm toàn bộ |

### 5.2. CreateOrUpdate - API "thông minh"

```
  1. Validate dữ liệu (9 required fields)
  2. Tìm TREATMENT_CODE trong DB
       │
       ├── Nếu ĐÃ TỒN TẠI → UPDATE (merge fields)
       │
       └── Nếu CHƯA CÓ → CREATE
             → Tạo STORAGE_FOLDER_NAME tự động
  3. Background: Tạo/cập nhật EMR_PATIENT_CERTIFICATE (CCCD)
  4. Async: Đồng bộ lên cloud (IS_SYNC_CLOUD = 1)
```

> **Use case chính**: HIS gọi API này khi bệnh nhân nhập viện. Nếu BN đã có treatment → cập nhật thông tin. Nếu chưa → tạo mới.

### 5.3. ApproveSign - Ký duyệt hồ sơ (PHỨC TẠP)

**Cách gọi**: `POST api/EmrTreatment/ApproveSign` với `{ "ApiData": 123 }` (Treatment ID)

```
  1. Validate: mở khóa + chưa ký duyệt
  2. Set STATUS = DXL (2) - Đang xử lý
  3. Set LAST_APPROVAL_SIGNER_ID = người ký hiện tại
  4. Lấy tất cả EMR_DOCUMENT của treatment
  5. Với MỖI document:
       │
       ├── Download file PDF từ FSS
       ├── Ký số bằng HSM (certificate + ảnh chữ ký + timestamp)
       ├── Upload file đã ký lên FSS
       ├── Tạo EMR_VERSION mới
       └── Update APPROVAL_SIGNER_ID trên document
  6. Set STATUS = HT (3) - Hoàn thành
  7. Log sự kiện
```

> **ApproveSign** = ký duyệt **TOÀN BỘ** tài liệu trong hồ sơ bệnh án. Khác với EmrSign (ký từng tài liệu).

### 5.4. UnapproveSign - Hủy ký duyệt

```
  1. Validate: mở khóa + đã ký duyệt (STATUS = HT hoặc DXL)
  2. Set STATUS = CXL (0)
  3. Clear LAST_APPROVAL_SIGNER_ID
  4. Log sự kiện
```

### 5.5. CheckViewer - Kiểm tra quyền xem

```
  Input: TreatmentCheckViewerSDO (TreatmentId, DepartmentCode, RoomCode, IsRoomLT)

  Logic phức tạp:
  1. Nếu IsRoomLT → Cho phép xem (phòng đặc biệt)
  2. Nếu DATA_STORE_CODE == RoomCode → Cho phép (cùng kho lưu trữ)
  3. Nếu cùng khoa + chưa xuất viện/lưu trữ → Cho phép
  4. Nếu đã lưu trữ → Kiểm tra EMR_VIEWER + thời gian phê duyệt
  5. Ngược lại → Cho phép

  Output: true/false
```

---

## 6. Bảng tổng hợp API

| # | API | HTTP | URI | Input | Output |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrTreatment/Get` | Filter query | `List<EMR_TREATMENT>` |
| 2 | GetView | **GET** | `api/EmrTreatment/GetView` | View filter query | `List<V_EMR_TREATMENT>` |
| 3 | Create | **POST** | `api/EmrTreatment/Create` | `EMR_TREATMENT` | `EMR_TREATMENT` |
| 4 | **CreateOrUpdate** | **POST** | `api/EmrTreatment/CreateOrUpdate` | `EMR_TREATMENT` | `EMR_TREATMENT` |
| 5 | Update | **POST** | `api/EmrTreatment/Update` | `EMR_TREATMENT` | `EMR_TREATMENT` |
| 6 | Lock | **POST** | `api/EmrTreatment/Lock` | `EMR_TREATMENT` (ID) | `EMR_TREATMENT` |
| 7 | Unlock | **POST** | `api/EmrTreatment/Unlock` | `EMR_TREATMENT` (ID) | `EMR_TREATMENT` |
| 8 | Delete | **POST** | `api/EmrTreatment/Delete` | `long` (ID) | `bool` |
| 9 | **ApproveSign** | **POST** | `api/EmrTreatment/ApproveSign` | `long` (ID) | `bool` |
| 10 | **UnapproveSign** | **POST** | `api/EmrTreatment/UnapproveSign` | `long` (ID) | `bool` |
| 11 | **CheckViewer** | **POST** | `api/EmrTreatment/CheckViewer` | `TreatmentCheckViewerSDO` | `bool` |

---

## 7. Validation

```
╔══════════════════════════════════════════════════════════════════════════╗
║  CREATE / CREATE_OR_UPDATE                                               ║
║    ✓ TREATMENT_CODE not empty         (9 required fields)                ║
║    ✓ PATIENT_CODE not empty                                               ║
║    ✓ FIRST_NAME not empty                                                 ║
║    ✓ DOB > 0                                                              ║
║    ✓ GENDER_CODE not empty                                                ║
║    ✓ TREATMENT_TYPE_CODE not empty                                        ║
║    ✓ BRANCH_CODE not empty                                                ║
║    ✓ IN_TIME > 0                                                          ║
║    ✓ CURRENT_DEPARTMENT_CODE not empty                                    ║
║    ✓ CODE unique (Create) / tìm theo CODE (CreateOrUpdate)              ║
║        ▼                                                                 ║
║    ✅ OK → INSERT/UPDATE + Cloud Sync + Patient Certificate               ║
╠══════════════════════════════════════════════════════════════════════════╣
║  APPROVE SIGN (Ký duyệt hồ sơ)                                          ║
║    ✓ Mở khóa                          (CheckVerifyIsUnlock)               ║
║    ✓ STATUS != HT (3) và != DXL (2)   (CheckVerifyApprovalSign)         ║
║    ✓ Có tài liệu để ký                                                   ║
║    ✓ Có chứng thư HSM hợp lệ                                             ║
║        ▼                                                                 ║
║    ✅ OK → STATUS=DXL → Ký từng PDF → STATUS=HT                          ║
╠══════════════════════════════════════════════════════════════════════════╣
║  UNAPPROVE SIGN (Hủy ký duyệt)                                          ║
║    ✓ Mở khóa                                                             ║
║    ✓ STATUS == HT (3) hoặc DXL (2)   (CheckVerifyUnapprovalSign)        ║
║        ▼                                                                 ║
║    ✅ OK → STATUS=CXL (0), Clear SIGNER_ID                               ║
╠══════════════════════════════════════════════════════════════════════════╣
║  CHECK VIEWER (Kiểm tra quyền xem)                                      ║
║    ✓ Treatment tồn tại + mở khóa                                         ║
║    ✓ Logic phân quyền theo khoa/phòng/lưu trữ/thời gian                 ║
║        ▼                                                                 ║
║    ✅ true (được xem) / false (không được xem)                            ║
╚══════════════════════════════════════════════════════════════════════════╝
```

---

## 8. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: 9 required fields khi tạo
TREATMENT_CODE, PATIENT_CODE, FIRST_NAME, DOB, GENDER_CODE, TREATMENT_TYPE_CODE, BRANCH_CODE, IN_TIME, CURRENT_DEPARTMENT_CODE.

### Quy tắc 2: TREATMENT_CODE unique
Mỗi đợt điều trị có **mã duy nhất**. CreateOrUpdate dùng code để quyết định tạo mới hay cập nhật.

### Quy tắc 3: ApproveSign = Ký hàng loạt
ApproveSign ký **tất cả tài liệu** trong treatment bằng HSM. Khác với EmrSign.SignPdf (ký từng tài liệu). Dùng khi bác sĩ/admin muốn ký duyệt **toàn bộ hồ sơ** 1 lần.

### Quy tắc 4: 4 trạng thái ký duyệt
CXL (0) → CHW (1) → DXL (2) → HT (3). Chỉ HT mới coi là "đã ký duyệt xong".

### Quy tắc 5: CreateOrUpdate tự động
API "thông minh": tìm theo TREATMENT_CODE → nếu có thì update, nếu không thì create. Phù hợp cho tích hợp HIS (gọi 1 API cho cả 2 trường hợp).

### Quy tắc 6: Cloud Sync bất đồng bộ
Khi CreateOrUpdate, hệ thống **tự động** đồng bộ lên cloud (async). Nếu cloud lỗi → không ảnh hưởng transaction chính.

### Quy tắc 7: Lưu trữ (STORE_TIME) ảnh hưởng quyền xem
Khi hồ sơ đã lưu trữ (STORE_TIME != null), quyền xem **bị hạn chế** - phải có EMR_VIEWER approval.

### Quy tắc 8: Thuộc TreatmentBO riêng
Module có Business Object riêng biệt - không dùng chung với module nào khác.

---

## 9. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrTreatmentController.cs            # Create, CreateOrUpdate, Update, Lock, Unlock, Delete,
  │                                         # ApproveSign, UnapproveSign, CheckViewer
  └── EmrTreatmentControllerGet.cs         # Get, GetView

EMR.BusinessManager/
  ├── Manager/EmrTreatmentManager.cs       # Create, Update, Lock, Unlock, Delete, CheckViewer,
  │                                         # ApproveSign, UnapproveSign
  ├── Manager/EmrTreatmentManagerPlus.cs   # CreateOrUpdate
  └── TreatmentBO/EmrTreatment/            # ← TreatmentBO riêng biệt
      ├── Create/                           # CreateFactory, CreateBehaviorEv, CreateBehaviorListEv
      ├── Update/                           # UpdateFactory, UpdateBehaviorEv, UpdateBehaviorListEv
      ├── Delete/                           # DeleteFactory, DeleteBehaviorEv, DeleteBehaviorListEv
      ├── Truncate/                         # TruncateFactory, TruncateBehaviorEv/Id/ListEv/ListId
      ├── ChangeLock/Lock/                  # LockFactory, BehaviorEv, BehaviorId
      ├── ChangeLock/Unlock/                # UnlockFactory, BehaviorEv, BehaviorId
      ├── CreateOrUpdate/                   # ← API đặc biệt
      │   └── EmrTreatmentCreateOrUpdateBehaviorEv.cs
      ├── ApproveSign/                      # ← Ký duyệt hồ sơ
      │   ├── Approve/EmrTreatmentApproveBehaviorEv.cs    # Ký HSM hàng loạt
      │   └── Unapprove/EmrTreatmentUnapproveBehaviorEv.cs # Hủy ký duyệt
      └── CheckViewer/                      # ← Kiểm tra quyền xem
          └── EmrTreatmentCheckViewerBehaviorEv.cs

EMR.GetManager/
  ├── Manager/EmrTreatmentGetManager.cs    # Get + GetView
  └── GetTreatmentBO/EmrTreatment/
      ├── Ev/                               # Entity behaviors + FilterQuery
      └── V/                                # View behaviors + ViewFilterQuery

EMR.CheckBusiness/EmrTreatment/
  ├── EmrTreatmentCheckVerifyValidData.cs   # 9 required fields
  ├── EmrTreatmentCheckVerifyCode.cs
  ├── EmrTreatmentCheckVerifyExistsCode.cs  # TREATMENT_CODE unique
  ├── EmrTreatmentCheckVerifyId.cs
  ├── EmrTreatmentCheckVerifyIsLock.cs
  ├── EmrTreatmentCheckVerifyIsUnlock.cs
  ├── EmrTreatmentCheckVerifyApprovalSign.cs     # Chưa ký duyệt?
  ├── EmrTreatmentCheckVerifyUnapprovalSign.cs   # Đã ký duyệt?
  ├── EmrTreatmentCheckVerifyHasStoreWithKeyConfig.cs  # Đã lưu trữ?
  ├── EmrTreatmentCheckVerifyHasNoStoreTime.cs
  └── EmrTreatmentCheckVerifyConstraint.cs  # TODO

EMR.DAO/EmrTreatment/
  ├── EmrTreatmentDAO.cs + workers
  └── EmrTreatmentSO.cs (StagingObject)

EMR.SDO/TreatmentCheckViewerSDO.cs         # SDO cho CheckViewer
EMR.Filter/EmrTreatmentFilter.cs           # ~30 filter params
EMR.Filter/EmrTreatmentViewFilter.cs       # + HAS_OUT_TIME, HAS_COUNT_NEXT_SIGN
EMR.ConfigManager/EmrTreatmentCFG.cs       # Config: SIGN_DISPLAY_OPTION, STORED_MUST_REQ_TO_VIEW
EMR.BusinessManager/Sync/EmrCloud/CreateOrUpdateTreatment.cs  # Cloud sync
EMR.URI/EmrTreatment.cs
```
