# Tài Liệu Nghiệp Vụ - EmrSignController

## Quản lý ký số (Digital Signing) trong bệnh án điện tử (EMR)

---

## 1. Tổng quan

### Mô-đun này làm gì?

**EMR_SIGN** là bảng lưu **thông tin ký số** trên bệnh án điện tử. Đây là **module phức tạp nhất** trong toàn bộ hệ thống EMR - quản lý toàn bộ vòng đời của chữ ký số trên tài liệu: **ai ký, ký khi nào, ký bằng phương thức gì** (HSM, USB token, SIM CA), **từ chối ký**, **hủy ký**, **ký bệnh nhân**, v.v.

> **Ví dụ dễ hiểu**: Khi bệnh án điện tử cần được ký (giống như ký giấy), hệ thống tạo 1 danh sách người cần ký (bác sĩ điều trị, trưởng khoa, bệnh nhân...). Mỗi người ký tạo 1 bản ghi EMR_SIGN. Module này quản lý **toàn bộ quy trình** đó: tạo yêu cầu ký → ký số → từ chối → hủy → hoàn tất.

### Controller này có bao nhiêu API?

Tổng cộng **16 API** (nhiều nhất trong hệ thống), chia làm 7 nhóm:

| Nhóm | API | Mục đích |
|------|-----|----------|
| **Xem** | Get | Lấy danh sách ký số (EMR_SIGN) |
| | GetView | Lấy danh sách ký số kèm thông tin luồng (V_EMR_SIGN) |
| **Tạo mới** | Create | Tạo 1 yêu cầu ký |
| | CreateList | Tạo nhiều yêu cầu ký cùng lúc |
| **Cập nhật** | Update | Sửa 1 yêu cầu ký |
| | UpdateList | Sửa nhiều yêu cầu ký |
| | UpdateSdo | Cập nhật hàng loạt (tạo + sửa cùng lúc) |
| **Ký số** | SignPdfHsm | **Ký PDF bằng HSM** (chứng thư số phần cứng) |
| | SignPdfUsb | **Ký PDF bằng USB Token** |
| | SignPdfSimCa | **Ký PDF bằng SIM CA** (chữ ký số qua SIM) |
| | SignXmlBhyt | **Ký XML cho BHYT** (bảo hiểm y tế) |
| | PatientAddAndSign | **Bệnh nhân ký số** |
| **Luồng ký** | Reject | **Từ chối ký** (hủy bệnh án về người tạo) |
| | Finish | **Hoàn tất ký** (đánh dấu đã ký xong) |
| | Cancel | **Hủy chữ ký** đã ký |
| **Khóa/Mở** | Lock | Khóa bản ghi ký |
| | Unlock | Mở khóa bản ghi ký |
| **Xóa** | Delete | Xóa 1 bản ghi ký |
| | DeleteList | Xóa nhiều bản ghi ký |

### Điểm đặc biệt - Tại sao đây là module phức tạp nhất?

1. **16 API** - nhiều nhất trong hệ thống (thông thường chỉ 6)
2. **3 phương thức ký**: HSM, USB Token, SIM CA
3. **6 SDO** (Service Data Object) - nhiều nhất (thông thường chỉ 0-2)
4. **19 file CheckBusiness** - nhiều nhất (thông thường chỉ 5-7)
5. **35+ file Behavior** - nhiều nhất
6. **Tích hợp nhiều hệ thống**: HSM, FSS, Firebase, Email, BHYT
7. **Ký bệnh nhân**: Logic phức tạp với validation quan hệ (cha/mẹ/vợ/chồng ký thay)
8. **Thứ tự ký**: Kiểm tra NUM_ORDER - phải ký theo thứ tự (trừ ký song song)

---

## 2. Sơ đồ kiến trúc tổng quan

```
┌─────────────────────────────────────────────────────────────────────┐
│                          API LAYER (16 APIs)                        │
│  ┌─────────────────────────────────────────────────────────────┐    │
│  │  EmrSignController                                          │    │
│  │  Create, CreateList, Update, UpdateList, UpdateSdo          │    │
│  │  Lock, Unlock, Delete, DeleteList                           │    │
│  │  SignPdfHsm, SignPdfUsb, SignPdfSimCa, SignXmlBhyt          │    │
│  │  Reject, Finish, Cancel, PatientAddAndSign                  │    │
│  └──────────────┬──────────────────────────────────────────────┘    │
│  ┌──────────────┴──────────────────────────────────────────────┐    │
│  │  EmrSignControllerGet: Get, GetView                         │    │
│  └──────────────┬──────────────────────────────────────────────┘    │
└─────────────────┼──────────────────────────────────────────────────┘
                  ▼
┌─────────────────────────────────────────────────────────────────────┐
│  MANAGER LAYER                                                      │
│  ┌─────────────────────┐  ┌─────────────────────────────────────┐  │
│  │EmrSignManager       │  │EmrSignManagerPlus                    │  │
│  │ Create, Update,     │  │ SignPdf, Reject, Finish,             │  │
│  │ Lock, Unlock, Delete│  │ UpdateSdo, PatientSign, Cancel       │  │
│  └──────────┬──────────┘  └──────────────┬──────────────────────┘  │
│  ┌──────────┴────────────────────────────┴──────────────────────┐  │
│  │EmrSignGetManager: Get (EMR_SIGN), GetView (V_EMR_SIGN)      │  │
│  └──────────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────────┘
                  │
                  ▼
┌─────────────────────────────────────────────────────────────────────┐
│  BUSINESS LOGIC LAYER (DocumentBO/EmrSign/) - 35+ behaviors         │
│                                                                     │
│  ┌───────┐ ┌───────┐ ┌────────┐ ┌───────┐ ┌────────┐ ┌──────────┐│
│  │Create │ │Update │ │SignPdf │ │Reject │ │Finish  │ │Cancel    ││
│  │Factory│ │Factory│ │Factory │ │Factory│ │Factory │ │Factory   ││
│  └───┬───┘ └───┬───┘ └───┬────┘ └───┬───┘ └───┬────┘ └────┬─────┘│
│      ▼         ▼         ▼         ▼         ▼           ▼       │
│  ┌───────┐ ┌───────┐ ┌────────┐ ┌───────┐ ┌────────┐ ┌──────────┐│
│  │BhvrEv │ │BhvrEv │ │HsmBhvr│ │BhvrSDO│ │BhvrId  │ │BhvrSDO   ││
│  │BhvrLst│ │BhvrLst│ │UsbBhvr│ │       │ │        │ │          ││
│  │       │ │BhvrSDO│ │SimBhvr│ │       │ │        │ │          ││
│  │       │ │       │ │XmlBhvr│ │       │ │        │ │          ││
│  └───┬───┘ └───┬───┘ └───┬────┘ └───┬───┘ └───┬────┘ └────┬─────┘│
└──────┼─────────┼─────────┼─────────┼─────────┼────────────┼───────┘
       ▼         ▼         ▼         ▼         ▼            ▼
┌─────────────────────────────────────────────────────────────────────┐
│  VALIDATION LAYER (19 CheckBusiness files)                          │
│  ┌──────────────┐ ┌──────────────┐ ┌──────────────┐ ┌────────────┐│
│  │VerifyId      │ │VerifyIsSigned│ │VerifyLoginname│ │VerifyPatient│
│  │VerifyValidData│ │VerifyIsUnsign│ │VerifyNumOrder│ │VerifyPtAllow│
│  │VerifyIsLock  │ │VerifyNoReject│ │VerifyDuplicate│ │VerifyDelete││
│  │VerifyIsUnlock│ │VerifyNotFail │ │VerifyHasVer  │ │VerifyConstr││
│  │              │ │VerifyUnFinish│ │VerifyHasNoVer│ │            ││
│  └──────────────┘ └──────────────┘ └──────────────┘ └────────────┘│
└─────────────────────────────────────────────────────────────────────┘
       │
       ▼
┌─────────────────────────────────────────────────────────────────────┐
│  DAO + HỆ THỐNG BÊN NGOÀI                                          │
│  ┌──────────┐  ┌──────────┐  ┌───────────┐  ┌──────────────────┐  │
│  │ Database │  │   HSM    │  │    FSS    │  │ Firebase + Email │  │
│  │ (Oracle) │  │ (Ký số) │  │(Lưu file) │  │  (Thông báo)     │  │
│  └──────────┘  └──────────┘  └───────────┘  └──────────────────┘  │
└─────────────────────────────────────────────────────────────────────┘
```

---

## 3. Data Model

### 3.1. EMR_SIGN - Bảng chính (40+ fields)

**Nhóm 1: Định danh & liên kết**

| Field | Type | Mô tả | Bắt buộc? |
|---|---|---|---|
| `ID` | `long` | Mã tự tăng (PK) | Tự động |
| `DOCUMENT_ID` | `long` | **FK → EMR_DOCUMENT** (tài liệu cần ký) | **Có** |
| `NUM_ORDER` | `long` | **Thứ tự ký** (1, 2, 3...) | **Có** |
| `VERSION_ID` | `long?` | FK → EMR_VERSION (phiên bản đã ký) | Hệ thống gán |
| `FLOW_ID` | `long?` | FK → EMR_FLOW (luồng ký) | Tùy chọn |

**Nhóm 2: Thông tin người ký (nhân viên)**

| Field | Type | Mô tả |
|---|---|---|
| `LOGINNAME` | `string` | Tên đăng nhập người ký |
| `USERNAME` | `string` | Họ tên hiển thị |
| `TITLE` | `string` | Chức danh (BS, ĐD...) |
| `DEPARTMENT_CODE` | `string` | Mã khoa |
| `DEPARTMENT_NAME` | `string` | Tên khoa |

**Nhóm 3: Thông tin bệnh nhân ký**

| Field | Type | Mô tả |
|---|---|---|
| `PATIENT_CODE` | `string` | Mã bệnh nhân (null nếu nhân viên ký) |
| `FIRST_NAME` | `string` | Tên |
| `LAST_NAME` | `string` | Họ |
| `VIR_PATIENT_NAME` | `string` | Họ tên đầy đủ |
| `CARD_CODE` | `string` | Mã thẻ BHYT |
| `RELATION_NAME` | `string` | Tên quan hệ (nếu người nhà ký thay) |
| `RELATION_PEOPLE_NAME` | `string` | Tên người nhà ký thay |

**Nhóm 4: Trạng thái & thời gian**

| Field | Type | Mô tả |
|---|---|---|
| `SIGN_STT_ID` | `long?` | **Trạng thái ký**: 1=Thành công, 2=Đang chờ, 3=Thất bại |
| `SIGN_TIME` | `long?` | Thời gian ký |
| `SIGN_DATE` | `long?` | Ngày ký |
| `REJECT_TIME` | `long?` | Thời gian từ chối |
| `REJECT_DATE` | `long?` | Ngày từ chối |
| `REJECT_REASON` | `string` | Lý do từ chối |
| `CANCEL_TIME` | `long?` | Thời gian hủy ký |
| `CANCEL_REASON` | `string` | Lý do hủy ký |
| `IS_SIGNING` | `short?` | `1` = đang trong quá trình ký |
| `IS_SIGN_ELECTRONIC` | `short?` | `1` = ký điện tử |

**Nhóm 5: Vị trí ký trên tài liệu**

| Field | Type | Mô tả |
|---|---|---|
| `COOR_X_RECTANGLE` | `decimal?` | Tọa độ X vùng ký |
| `COOR_Y_RECTANGLE` | `decimal?` | Tọa độ Y vùng ký |
| `PAGE_NUMBER` | `long?` | Trang ký |
| `MAX_PAGE_NUMBER` | `long?` | Tổng số trang |

**Nhóm 6: Bảo mật & hình ảnh**

| Field | Type | Mô tả |
|---|---|---|
| `SIGN_IMAGE` | `byte[]` | Ảnh chữ ký (binary) |
| `PASSWORD` | `string` | Mật khẩu ký |
| `SECRET_KEY` | `string` | Khóa bí mật |
| `PCA_SERIAL` | `string` | Serial chứng thư số |

**Nhóm 7: Khác**

| Field | Type | Mô tả |
|---|---|---|
| `IS_ACTIVE` | `short?` | Trạng thái khóa |
| `IS_DELETE` | `short?` | Đánh dấu xóa |
| `IS_SIGN_BOARD` | `short?` | Ký bằng bảng ký |
| `ATTEMPT_NUMBER` | `long?` | Số lần thử ký |
| `LINK_CODE` | `string` | Mã liên kết |
| `DESCRIPTION` | `string` | Mô tả |
| `UN_SIGNERS` | `string` | Danh sách người chưa ký |
| `ROOM_CODE` / `ROOM_NAME` | `string` | Phòng khám |
| `SERVICE_CODE` | `string` | Mã dịch vụ |

### 3.2. V_EMR_SIGN - View (bổ sung thông tin luồng)

Giống EMR_SIGN + thêm:
- `FLOW_CODE` - Mã luồng ký
- `FLOW_NAME` - Tên luồng ký

### 3.3. Các SDO (Service Data Object)

| SDO | Dùng cho API | Fields chính |
|-----|-------------|-------------|
| `EmrSignHsmSDO` | SignPdfHsm, PatientAddAndSign | EmrDocumentId, EmrSignId, SignTime, CardCode, CmndNumber, SignedImageData, PointSign... |
| `EmrSignUsbSDO` | SignPdfUsb | EmrDocumentId, EmrSignId, Base64FileData, Base64FileDataJson, Base64FileDataXml... |
| `EmrSignSimCaSDO` | SignPdfSimCa | Giống HsmSDO nhưng không có SignedImageData |
| `EmrSignRejectSDO` | Reject | EmrSignId, RejectReason, RejectTime, RoomCode... |
| `EmrSignUpdateSDO` | UpdateSdo | DocumentId, List<Updates>, List<Creates> |
| `EmrSignResultSDO` | Output của Sign | EmrSign (entity), EmrVersion (phiên bản tạo mới) |
| `SignCancelSDO` | Cancel | (chứa thông tin hủy ký) |
| `SignXmlBhytSDO` | SignXmlBhyt | (ký XML cho BHYT) |

---

## 4. Sơ đồ Entity Relationship

```
┌──────────────────┐       ┌───────────────────┐       ┌──────────────────┐
│  EMR_DOCUMENT    │       │    EMR_SIGN       │       │  EMR_VERSION     │
│  (Tài liệu BA)   │       │  (Chữ ký số)      │       │  (Phiên bản)     │
├──────────────────┤       ├───────────────────┤       ├──────────────────┤
│ PK  ID           │──┐    │ PK  ID            │    ┌─│ PK  ID           │
│     DOCUMENT_NAME│  │    │ FK  DOCUMENT_ID   │    │ │     VERSION_NUM  │
│     NEXT_SIGNER  │  │    │ FK  VERSION_ID  ──┼────┘ │     FILE_URL     │
│     UN_SIGNERS   │  └──>│     NUM_ORDER     │       └──────────────────┘
│                  │ 1   N│     LOGINNAME     │
│                  │       │     PATIENT_CODE  │       ┌──────────────────┐
│                  │       │     SIGN_TIME     │       │  EMR_FLOW        │
│                  │       │     REJECT_TIME   │       │  (Luồng ký)      │
│                  │       │     CANCEL_TIME   │       ├──────────────────┤
│                  │       │     SIGN_STT_ID   │    ┌─│ PK  ID           │
│                  │       │ FK  FLOW_ID     ──┼────┘ │     FLOW_CODE    │
│                  │       │     IS_SIGNING    │       │     FLOW_NAME    │
│                  │       │     SIGN_IMAGE    │       └──────────────────┘
│                  │       │     PASSWORD      │
│                  │       │     ...40+ fields │
└──────────────────┘       └───────────────────┘
```

---

## 5. Sơ đồ State Machine - Vòng đời chữ ký

```
  ┌──────────────────┐
  │  TẠO MỚI         │
  │  (API Create)     │
  │  SIGN_TIME=null   │
  │  VERSION_ID=null  │
  └────────┬─────────┘
           │
           ▼
  ┌─────────────────────────────────┐
  │  CHỜ KÝ                         │
  │  (SIGN_TIME = null)              │
  │                                  │
  │  ✓ Được phép: Update, Delete     │
  │  ✓ Được phép: SignPdf*, Reject   │
  │  ✓ Điều kiện ký:                 │
  │    - Phải đúng người (LOGINNAME) │
  │    - Phải đúng thứ tự (NUM_ORDER)│
  │    - Người trước phải ký xong    │
  └───┬──────────┬──────────┬────────┘
      │          │          │
  API │    API   │    API   │
  Sign│   Reject │   Delete │
  Pdf*│          │          │
      ▼          ▼          ▼
  ┌──────────┐ ┌──────────┐ ┌──────────┐
  │ ĐANG KÝ  │ │ TỪ CHỐI  │ │ ĐÃ XÓA  │
  │IS_SIGNING │ │REJECT_TIME│ │          │
  │= 1        │ │!= null    │ │          │
  │           │ │           │ │          │
  │ Chờ HSM/ │ │ Hủy bệnh │ │          │
  │ USB/SIM  │ │ án về     │ │          │
  │ trả kết  │ │ người tạo │ │          │
  │ quả      │ │           │ │          │
  └─────┬────┘ └───────────┘ └──────────┘
        │
   API Finish
        │
        ▼
  ┌──────────────────────┐
  │  ĐÃ KÝ               │
  │  SIGN_TIME != null    │
  │  VERSION_ID != null   │
  │  IS_SIGNING = null    │
  │                       │
  │  ✓ Được phép: Cancel  │
  │  ✗ Không Update/Delete│
  └───────────┬───────────┘
              │
         API Cancel
              │
              ▼
  ┌──────────────────────┐
  │  ĐÃ HỦY KÝ          │
  │  CANCEL_TIME != null  │
  │  CANCEL_REASON = ...  │
  └──────────────────────┘
```

---

## 6. Luồng nghiệp vụ chính

### 6.1. Luồng ký số (Signing Flow)

```
  1. Create EMR_SIGN         Tạo yêu cầu ký (DOCUMENT_ID, NUM_ORDER, LOGINNAME)
       │
  2. Validate                Kiểm tra: đúng người, đúng thứ tự, chưa ký, chưa reject
       │
  3. SignPdf (HSM/USB/SIM)   Gọi hệ thống ký số tạo chữ ký điện tử
       │                     → HSM: Ký bằng chứng thư số phần cứng
       │                     → USB: Client gửi file đã ký (Base64)
       │                     → SIM CA: Ký bằng SIM điện thoại
       │
  4. Update EMR_SIGN         Gán SIGN_TIME, SIGN_DATE, IS_SIGNING=1
       │
  5. Create EMR_VERSION      Tạo phiên bản tài liệu đã ký
       │
  6. Finish                  Đánh dấu IS_SIGNING=null (hoàn tất)
       │
  7. Update EMR_DOCUMENT     Cập nhật NEXT_SIGNER, UN_SIGNERS
       │
  8. Gửi thông báo           Firebase + Email cho người ký tiếp theo
```

### 6.2. Luồng từ chối (Rejection Flow)

```
  1. Reject(EmrSignRejectSDO)    Client gửi: SignId + RejectReason
       │
  2. Validate                    Kiểm tra: đúng người, chưa ký, chưa reject
       │
  3. Update EMR_SIGN             Gán REJECT_TIME, REJECT_DATE, REJECT_REASON
       │
  4. Cancel EMR_DOCUMENT         Hủy tài liệu → quay về người tạo
       │
  5. Update Document TDL         Reset NEXT_SIGNER, UN_SIGNERS
       │
  6. Gửi thông báo               Firebase + Email → người tạo tài liệu
       │
  7. Sync hệ thống ngoài         Đồng bộ trạng thái
```

### 6.3. Luồng hủy ký (Cancel Flow)

```
  1. Cancel(SignCancelSDO)       Client gửi: thông tin hủy
       │
  2. Validate                    Kiểm tra: đã ký, không có người sau đang chờ
       │
  3. Update EMR_SIGN             Gán CANCEL_TIME, CANCEL_REASON
       │
  4. Update EMR_DOCUMENT         Tính lại luồng ký
       │
  5. Update EMR_VERSION          Xóa tham chiếu version nếu cần
       │
  6. Gửi thông báo
```

---

## 7. Sơ đồ Validation (19 CheckBusiness)

```
╔══════════════════════════════════════════════════════════════════════════╗
║  CREATE                                                                  ║
║    ✓ DOCUMENT_ID > 0                  (phải thuộc 1 tài liệu)            ║
║    ✓ NUM_ORDER > 0                    (phải có thứ tự ký)                ║
║    ✓ LOGINNAME hoặc PATIENT_CODE hoặc FLOW_ID (phải có 1 trong 3)      ║
║        ▼                                                                 ║
║    ✅ OK → INSERT                                                         ║
╠══════════════════════════════════════════════════════════════════════════╣
║  SIGN PDF (HSM/USB/SIM)                                                  ║
║    ✓ Sign tồn tại                     (CheckVerifyId)                     ║
║    ✓ Chưa ký                          (CheckVerifyIsUnSigned)             ║
║    ✓ Chưa từ chối                     (CheckVerifyIsNoReject)             ║
║    ✓ Trạng thái != Failed             (CheckVerifyIsNotFailed)            ║
║    ✓ Đúng người ký                    (CheckVerifyLoginname)              ║
║    ✓ Đúng thứ tự                      (CheckVerifyNumOrderSign)           ║
║    ✓ Mở khóa                          (CheckVerifyIsUnlock)               ║
║        ▼                                                                 ║
║    ✅ OK → Gọi HSM/USB/SIM → Tạo Version → Finish                       ║
╠══════════════════════════════════════════════════════════════════════════╣
║  REJECT                                                                  ║
║    ✓ Sign tồn tại                     (CheckVerifyId)                     ║
║    ✓ Mở khóa                          (CheckVerifyIsUnlock)               ║
║    ✓ Đúng người ký                    (CheckVerifyLoginname)              ║
║    ✓ Chưa từ chối trước đó            (CheckVerifyIsNoReject)             ║
║        ▼                                                                 ║
║    ✅ OK → Gán REJECT_TIME/REASON → Hủy Document → Notify                ║
╠══════════════════════════════════════════════════════════════════════════╣
║  PATIENT SIGN (Bệnh nhân ký)                                            ║
║    ✓ Sign tồn tại                                                         ║
║    ✓ Có thông tin bệnh nhân (CardCode hoặc CmndNumber)                   ║
║    ✓ Nếu người nhà ký thay: phải có RelationName + RelationPeopleName   ║
║    ✓ Người ký trước không đang chờ hệ thống ngoài                        ║
║        ▼                                                                 ║
║    ✅ OK → Ký bằng HSM (chứng thư bệnh nhân) → Tạo Version              ║
╠══════════════════════════════════════════════════════════════════════════╣
║  CANCEL                                                                  ║
║    ✓ Sign tồn tại + đã ký (có SIGN_TIME)                                 ║
║    ✓ Không có người sau đang pending                                      ║
║        ▼                                                                 ║
║    ✅ OK → Gán CANCEL_TIME/REASON → Tính lại luồng ký                    ║
╠══════════════════════════════════════════════════════════════════════════╣
║  DELETE                                                                  ║
║    ✓ Mở khóa                          (CheckVerifyIsUnlock)               ║
║    ✓ Chưa có VERSION_ID               (CheckVerifyHasNoVersion)           ║
║    ✓ Kiểm tra Document                (CheckVerifyDeleteDocument)         ║
║        ▼                                                                 ║
║    ✅ OK → Truncate + Cập nhật Document TDL                               ║
╚══════════════════════════════════════════════════════════════════════════╝
```

---

## 8. Bảng tổng hợp API

| # | API | HTTP | URI | Input | Output |
|---|---|---|---|---|---|
| 1 | Get | **GET** | `api/EmrSign/Get` | Filter query | `List<EMR_SIGN>` |
| 2 | GetView | **GET** | `api/EmrSign/GetView` | View filter query | `List<V_EMR_SIGN>` |
| 3 | Create | **POST** | `api/EmrSign/Create` | `EMR_SIGN` | `EMR_SIGN` |
| 4 | CreateList | **POST** | `api/EmrSign/CreateList` | `List<EMR_SIGN>` | `List<EMR_SIGN>` |
| 5 | Update | **POST** | `api/EmrSign/Update` | `EMR_SIGN` | `EMR_SIGN` |
| 6 | UpdateList | **POST** | `api/EmrSign/UpdateList` | `List<EMR_SIGN>` | `List<EMR_SIGN>` |
| 7 | UpdateSdo | **POST** | `api/EmrSign/UpdateSdo` | `EmrSignUpdateSDO` | `List<EMR_SIGN>` |
| 8 | Lock | **POST** | `api/EmrSign/Lock` | `EMR_SIGN` (ID) | `EMR_SIGN` |
| 9 | Unlock | **POST** | `api/EmrSign/Unlock` | `EMR_SIGN` (ID) | `EMR_SIGN` |
| 10 | Delete | **POST** | `api/EmrSign/Delete` | `long` (ID) | `bool` |
| 11 | DeleteList | **POST** | `api/EmrSign/DeleteList` | `List<long>` | `bool` |
| 12 | **SignPdfHsm** | **POST** | `api/EmrSign/SignPdfHsm` | `EmrSignHsmSDO` | `EmrSignResultSDO` |
| 13 | **SignPdfUsb** | **POST** | `api/EmrSign/SignPdfUsb` | `EmrSignUsbSDO` | `EmrSignResultSDO` |
| 14 | **SignPdfSimCa** | **POST** | `api/EmrSign/SignPdfSimCa` | `EmrSignSimCaSDO` | `EmrSignResultSDO` |
| 15 | **SignXmlBhyt** | **POST** | `api/EmrSign/SignXmlBhyt` | `SignXmlBhytSDO` | `string` |
| 16 | **Reject** | **POST** | `api/EmrSign/Reject` | `EmrSignRejectSDO` | `EMR_SIGN` |
| 17 | **Finish** | **POST** | `api/EmrSign/Finish` | `long` (ID) | `EMR_SIGN` |
| 18 | **PatientAddAndSign** | **POST** | `api/EmrSign/PatientAddAndSign` | `EmrSignHsmSDO` | `EmrSignResultSDO` |
| 19 | **Cancel** | **POST** | `api/EmrSign/Cancel` | `SignCancelSDO` | `bool` |

---

## 9. Filter - Tham số lọc cho API Get / GetView

| Tham số | Ý nghĩa | Ví dụ |
|---------|---------|-------|
| `DOCUMENT_ID` / `DOCUMENT_IDs` | Lọc theo tài liệu | `?DOCUMENT_ID=100` |
| `VERSION_ID` / `VERSION_IDs` | Lọc theo phiên bản | `?VERSION_ID=50` |
| `FLOW_ID` / `FLOW_IDs` | Lọc theo luồng ký | `?FLOW_ID=1` |
| `SIGN_STT_ID` / `SIGN_STT_IDs` | Lọc theo trạng thái | `?SIGN_STT_ID=1` |
| `LOGINNAME__EXACT` | Lọc chính xác theo người ký | `?LOGINNAME__EXACT=bsNguyen` |
| `DEPARTMENT_CODE__EXACT` | Lọc theo khoa | `?DEPARTMENT_CODE__EXACT=NOI` |
| `PATIENT_CODE__EXACT` | Lọc theo bệnh nhân | `?PATIENT_CODE__EXACT=BN001` |
| `SIGN_TIME_FROM` / `SIGN_TIME_TO` | Khoảng thời gian ký | `?SIGN_TIME_FROM=1700000000` |
| `REJECT_TIME_FROM` / `REJECT_TIME_TO` | Khoảng thời gian từ chối | |
| `HAS_SIGN_TIME` | Lọc đã ký / chưa ký | `?HAS_SIGN_TIME=1` |
| `FLOW_CODE__EXACT` | Lọc theo mã luồng (chỉ GetView) | `?FLOW_CODE__EXACT=LUONG_KY_1` |

---

## 10. SIGN_STT_ID - Trạng thái ký

| Giá trị | Constant | Ý nghĩa |
|---------|----------|---------|
| **1** | `EMR_SIGN_STT.ID__SUCCESS` | **Thành công** - đã ký xong |
| **2** | `EMR_SIGN_STT.ID__WAITING` | **Đang chờ** - chờ hệ thống ngoài xác nhận |
| **3** | `EMR_SIGN_STT.ID__FAILED` | **Thất bại** - ký lỗi |

---

## 11. So sánh 3 phương thức ký PDF

| Tiêu chí | SignPdfHsm | SignPdfUsb | SignPdfSimCa |
|-----------|-----------|-----------|-------------|
| **Thiết bị** | HSM server | USB Token | SIM điện thoại |
| **SDO** | EmrSignHsmSDO | EmrSignUsbSDO | EmrSignSimCaSDO |
| **File ký** | Server tự ký | **Client gửi file đã ký** (Base64) | Server tự ký |
| **Cần ảnh chữ ký?** | Có (SignedImageData) | Không | Không |
| **Cần mật khẩu?** | Không (HSM tự xác thực) | Không (USB tự ký) | Không (SIM xác thực) |
| **Manager method** | SignPdf | SignPdf | SignPdf |
| **Factory dispatch** | EmrSignHsmPdfBehaviorSDO | EmrSignUsbPdfBehaviorSDO | EmrSignSimCaPdfBehaviorSDO |
| **Tốc độ** | Nhanh (server-side) | Phụ thuộc client | Trung bình |
| **Use case** | Bác sĩ ký trên hệ thống | Bác sĩ ký bằng USB cá nhân | Bác sĩ ký qua điện thoại |

---

## 12. Quy tắc nghiệp vụ quan trọng (CẦN NHỚ)

### Quy tắc 1: Phải có 1 trong 3 - LOGINNAME hoặc PATIENT_CODE hoặc FLOW_ID
Khi tạo EMR_SIGN, bắt buộc phải có ít nhất 1 trong 3 field: `LOGINNAME` (nhân viên ký), `PATIENT_CODE` (bệnh nhân ký), hoặc `FLOW_ID` (ký theo luồng).

### Quy tắc 2: Thứ tự ký (NUM_ORDER)
Người có NUM_ORDER nhỏ phải ký trước. Ví dụ: BS điều trị (NUM_ORDER=1) → Trưởng khoa (NUM_ORDER=2) → Bệnh nhân (NUM_ORDER=3). Trường hợp **ký song song** thì không bắt buộc thứ tự.

### Quy tắc 3: Ký xong tạo VERSION
Khi ký thành công, hệ thống tự tạo **EMR_VERSION** (phiên bản tài liệu đã ký). VERSION_ID được gán vào EMR_SIGN.

### Quy tắc 4: Từ chối = Hủy bệnh án
Khi 1 người **Reject**, toàn bộ tài liệu bị **hủy** và quay về người tạo. Các chữ ký khác không bị ảnh hưởng nhưng tài liệu cần được tạo lại.

### Quy tắc 5: SignPdfHsm và SignPdfUsb cùng gọi Manager "SignPdf"
Cả 3 API ký (HSM, USB, SimCa) đều gọi cùng 1 method `SignPdf` trên Manager. **Factory** sẽ nhìn kiểu SDO để dispatch đến đúng Behavior.

### Quy tắc 6: Chưa ký mới được xóa
API Delete yêu cầu `VERSION_ID == null` (CheckVerifyHasNoVersion). Đã ký rồi → phải Cancel, không thể Delete.

### Quy tắc 7: Bệnh nhân ký qua PatientAddAndSign
Bệnh nhân không dùng SignPdfHsm/Usb/SimCa mà dùng API riêng `PatientAddAndSign`. Logic phức tạp hơn: cần CardCode/CmndNumber, cần thông tin quan hệ nếu người nhà ký thay.

### Quy tắc 8: IS_SIGNING flag
Khi bắt đầu ký → `IS_SIGNING = 1`. Khi hoàn tất → API `Finish` clear `IS_SIGNING = null`. Dùng để biết đang trong quá trình ký (chờ HSM trả kết quả).

---

## 13. Cấu trúc thư mục code

```
EMR.API/Controllers/
  ├── EmrSignController.cs                    # 16 APIs (Create, Update, Sign, Reject, Finish, Cancel, Delete...)
  └── EmrSignControllerGet.cs                 # Get, GetView

EMR.BusinessManager/
  ├── Manager/EmrSignManager.cs               # Create, Update, Lock, Unlock, Delete
  ├── Manager/EmrSignManagerPlus.cs           # SignPdf, Reject, Finish, UpdateSdo, PatientSign, Cancel
  └── DocumentBO/EmrSign/
      ├── Create/                              # CreateFactory, BehaviorEv, BehaviorListEv
      ├── Update/                              # UpdateFactory, BehaviorEv, BehaviorListEv, BehaviorSDO
      ├── Delete/                              # DeleteFactory, BehaviorEv, BehaviorListEv
      ├── Truncate/                            # TruncateFactory, BehaviorEv, BehaviorListEv
      ├── ChangeLock/Lock/                     # LockFactory, BehaviorEv, BehaviorId
      ├── ChangeLock/Unlock/                   # UnlockFactory, BehaviorEv, BehaviorId
      ├── SignPdf/                              # ← Ký số
      │   ├── EmrSignPdfBehaviorFactory.cs     # Dispatch: HSM / USB / SimCa / XmlBhyt
      │   ├── EmrSignHsmPdfBehaviorSDO.cs      # Ký bằng HSM
      │   ├── EmrSignUsbPdfBehaviorSDO.cs      # Ký bằng USB Token
      │   ├── EmrSignSimCaPdfBehaviorSDO.cs    # Ký bằng SIM CA
      │   └── EmrSignXmlBhytBehaviorSDO.cs     # Ký XML cho BHYT
      ├── Reject/                              # RejectFactory, RejectBehaviorSDO
      ├── Finish/                              # FinishFactory, FinishBehaviorId
      ├── SignCancel/                           # CancelFactory, CancelBehaviorSDO
      ├── PatientSign/                         # EmrSignByPatientBehaviorSDO
      └── EmrSignUtil.cs                       # Helper: SendMail, GetSignByDocumentId

EMR.GetManager/
  ├── Manager/EmrSignGetManager.cs             # Get, GetView
  └── GetDocumentBO/EmrSign/
      ├── Ev/EmrSignFilterQuery.cs             # Filter cho EMR_SIGN
      ├── Ev/EmrSignGetBehaviorFilterQuery.cs
      └── V/EmrSignViewFilterQuery.cs          # Filter cho V_EMR_SIGN

EMR.CheckBusiness/EmrSign/                     # 19 files validation
  ├── EmrSignCheckVerifyValidData.cs           # DOCUMENT_ID, NUM_ORDER, LOGINNAME/PATIENT_CODE
  ├── EmrSignCheckVerifyId.cs
  ├── EmrSignCheckVerifyIsSigned.cs            # Đã ký chưa (kiểm tra thứ tự)
  ├── EmrSignCheckVerifyIsUnSigned.cs          # Chưa ký
  ├── EmrSignCheckVerifyIsNoReject.cs          # Chưa từ chối
  ├── EmrSignCheckVerifyIsNotFailed.cs         # Không ở trạng thái thất bại
  ├── EmrSignCheckVerifyIsUnFinish.cs          # Chưa hoàn tất (IS_SIGNING)
  ├── EmrSignCheckVerifyHasVersion.cs          # Có VERSION_ID (đã ký)
  ├── EmrSignCheckVerifyHasNoVersion.cs        # Chưa có VERSION_ID (chưa ký)
  ├── EmrSignCheckVerifyLoginname.cs           # Đúng người ký
  ├── EmrSignCheckVerifyNumOrderSign.cs        # Đúng thứ tự ký
  ├── EmrSignCheckVerifyPatient.cs             # Validation bệnh nhân / người nhà
  ├── EmrSignCheckVerifyPatientAllowSign.cs    # BN được phép ký
  ├── EmrSignCheckVerifyDuplicate.cs           # Không trùng lặp
  ├── EmrSignCheckVerifyDeleteDocument.cs      # Kiểm tra Document trước khi xóa
  ├── EmrSignCheckVerifyIsLock.cs
  ├── EmrSignCheckVerifyIsUnlock.cs
  └── EmrSignCheckVerifyConstraint.cs

EMR.DAO/EmrSign/
  ├── EmrSignDAO.cs + DAOPlus_Full*.cs
  ├── EmrSignCreate.cs, Update.cs, Delete.cs, Truncate.cs
  ├── EmrSignGet.cs, EmrSignGetView.cs
  └── EmrSignCheck.cs + CheckExistsCode.cs

EMR.SDO/
  ├── EmrSignUpdateSDO.cs, EmrSignRejectSDO.cs, EmrSignResultSDO.cs
  ├── EmrSignHsmSDO.cs, EmrSignUsbSDO.cs, EmrSignSimCaSDO.cs
  ├── SignCancelSDO.cs, SignXmlBhytSDO.cs
  └── EmrPointSignSDO.cs

EMR.Filter/EmrSignFilter.cs, EmrSignViewFilter.cs
EMR.URI/EmrSign.cs
IMSys.DbConfig.EMR_RS/EMR_SIGN_STT.cs          # Hằng số: SUCCESS=1, WAITING=2, FAILED=3
```
