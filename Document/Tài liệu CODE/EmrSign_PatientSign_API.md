# Tài liệu API — EmrSign / PatientSign (Bệnh nhân ký văn bản)
---
## 1. Tổng quan

Module **PatientSign** xử lý nghiệp vụ **bệnh nhân / người nhà ký điện tử** lên một văn bản
(`EMR_DOCUMENT`) trong bệnh án. Đây là luồng ký "gộp": nếu văn bản **chưa thiết lập lượt ký cho
bệnh nhân** thì hệ thống **tự tạo lượt ký mới** (add), sau đó **thực hiện ký** (sign) — nên endpoint
được đặt tên `PatientAddAndSign`.

> **Ví dụ dễ hiểu**: Bệnh nhân dùng màn hình ký (signature pad / app) để ký vào Phiếu cam kết phẫu
> thuật. Client gửi lên ID văn bản, ảnh chữ ký và tọa độ đặt chữ ký; hệ thống kiểm tra quyền, tạo/cập
> nhật bản ghi ký (`EMR_SIGN`), đóng dấu chữ ký lên file PDF và trả về bản ghi ký + version file mới.

### Điểm đặc biệt

1. **Add + Sign trong 1 lần gọi**: nếu chưa có lượt ký của bệnh nhân, tự khởi tạo `EMR_SIGN` mới.
2. **Bệnh nhân ký 1 lần**: `IS_SIGNING` được set null (không hỗ trợ ký nhiều bước cho bệnh nhân).
3. **Chuỗi kiểm tra dài**: kiểm tra văn bản, đợt điều trị, luồng ký, thứ tự ký, quyền bệnh nhân...
4. **Tự dọn version cũ**: sau khi ký, version dùng để ký được đưa vào `DeleteOldVersionProcessor`.
5. **Tác vụ phụ (best-effort)**: gửi email, gửi thông báo Firebase, đồng bộ tích hợp (lỗi các bước
   này **không** làm rollback giao dịch ký).

---

## 2. Thông tin endpoint

| Thuộc tính | Giá trị |
|---|---|
| HTTP Method | **POST** |
| URI | `api/EmrSign/PatientAddAndSign` |
| Controller | `EmrSignController.PatientAddAndSign` |
| Manager | `EmrSignManager.PatientSign` |
| Kiểu đầu vào | `ApiParam<EmrSignHsmSDO>` |
| Kiểu trả về | `ApiResultObject<EmrSignResultSDO>` |

---

## 3. Data Model

### 3.1. Đầu vào — `EmrSignHsmSDO`

| Trường | Kiểu | Bắt buộc | Mô tả |
|---|---|---|---|
| `EmrDocumentId` | `long` | **Có** | ID văn bản (`EMR_DOCUMENT`) cần ký |
| `SignedImageData` | `byte[]` | **Có** | Dữ liệu ảnh chữ ký (bắt buộc với ký bệnh nhân) |
| `PointSign` | `EmrPointSignSDO` | **Có** | Tọa độ / trang đặt chữ ký trên PDF |
| `EmrSignId` | `long` | Không | ID lượt ký đã thiết lập; `> 0` = ký theo luồng có sẵn, `0` = tự tạo lượt ký |
| `Description` | `string` | Không | Ghi chú, được nối vào mô tả bản ghi ký |
| `RelationName` | `string` | Không | Quan hệ người ký với BN (khi người nhà ký thay) |
| `RelationPeopleName` | `string` | Không | Tên người nhà ký thay |
| `RelationId` | `long?` | Không | ID quan hệ |
| `CardCode` | `string` | Không | Số thẻ BHYT/định danh |
| `CmndNumber` | `string` | Không | Số CMND/CCCD |
| `ServiceCode` | `string` | Không | Mã dịch vụ liên quan |
| `SignTime` | `long?` | Không | Thời điểm ký (hệ thống tự gán lại khi ký) |
| `IsFinishSign` | `bool` | Không | Cờ hoàn tất ký |
| `RoomCode` / `RoomTypeCode` | `string` | Không | Thông tin phòng |
| `LinkCode` | `string` | Không | Mã liên kết |
| `WorkingDepartmentName` | `string` | Không | Tên khoa làm việc |
| `IsSignElectronic` | `bool` | Không | Cờ ký điện tử |
| `IsSigning` | `bool?` | Không | Trạng thái đang ký (với BN sẽ bị ép null) |

#### `EmrPointSignSDO` (tọa độ chữ ký)

| Trường | Kiểu | Mô tả |
|---|---|---|
| `CoorXRectangle` | `float` | Tọa độ X góc chữ ký |
| `CoorYRectangle` | `float` | Tọa độ Y góc chữ ký |
| `PageNumber` | `int` | Trang đặt chữ ký |
| `MaxPageNumber` | `int` | Tổng số trang |
| `WidthRectangle` / `HeightRectangle` | `float?` | Kích thước khung chữ ký |
| `TextPosition` / `TypeDisplay` / `SizeFont` | `int?` | Kiểu hiển thị chữ ký |
| `IsDisplaySignature` | `bool?` | Có hiển thị hình ảnh chữ ký |
| `FormatRectangleText` | `string` | Định dạng text trong khung |
| `Alignment` / `IsBold` / `IsItalic` / `IsUnderlined` / `FontName` | — | Định dạng chữ |

### 3.2. Đầu ra — `EmrSignResultSDO`

| Trường | Kiểu | Mô tả |
|---|---|---|
| `EmrSign` | `EMR_SIGN` | Bản ghi lượt ký vừa tạo/cập nhật |
| `EmrVersion` | `EMR_VERSION` | Version file (PDF đã đóng dấu chữ ký) tương ứng |

---

## 4. Ví dụ Request / Response

### 4.1. Request

```
POST api/EmrSign/PatientAddAndSign
Content-Type: application/json
```
```json
{
  "ApiData": {
    "EmrDocumentId": 123456,
    "EmrSignId": 0,
    "Description": "Bệnh nhân đồng ý phẫu thuật",
    "RelationName": "Con",
    "RelationPeopleName": "Nguyễn Văn B",
    "PointSign": {
      "CoorXRectangle": 120.5,
      "CoorYRectangle": 640.0,
      "PageNumber": 1,
      "MaxPageNumber": 2,
      "WidthRectangle": 150,
      "HeightRectangle": 60,
      "IsDisplaySignature": true
    },
    "SignedImageData": "<base64 ảnh chữ ký>"
  }
}
```

### 5.2. Response (thành công)

```json
{
  "Success": true,
  "Param": { "HasException": false, "Messages": [], "BugCodes": [] },
  "Data": {
    "EmrSign": {
      "ID": 98765,
      "DOCUMENT_ID": 123456,
      "PATIENT_CODE": "BN0001",
      "NUM_ORDER": 1,
      "IS_SIGN_ELECTRONIC": 1,
      "IS_SIGN_BOARD": 1,
      "SIGN_TIME": 20260715101500,
      "RELATION_NAME": "Con",
      "RELATION_PEOPLE_NAME": "Nguyễn Văn B"
    },
    "EmrVersion": {
      "ID": 55555,
      "DOCUMENT_ID": 123456,
      "URL": "https://fss.../document_123456_signed.pdf"
    }
  }
}
```

### 5.3. Response (thất bại)

```json
{
  "Success": false,
  "Param": {
    "HasException": false,
    "BugCodes": ["EmrSign__NguoiKyDaKyVanBan"]
  },
  "Data": null
}
```

---

## 6. Error Codes (Bug Codes)

| Bug Code | Ý nghĩa | Khi nào xảy ra? |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu thông tin bắt buộc | `EmrDocumentId <= 0` hoặc không có `SignedImageData` |
| `Common__DuLieuDauVaoKhongHopLe` | Dữ liệu đầu vào không hợp lệ | Lượt ký (`raw`) trỏ tới văn bản khác `EmrDocumentId` |
| `Common__KXDDDuLieuCanXuLy` | Không tìm thấy dữ liệu cần xử lý | Không có version file hợp lệ / lỗi kiểm tra thứ tự ký |
| `Common__FactoryKhoiTaoDoiTuongThatBai` | Factory khởi tạo thất bại | `data` không phải kiểu `EmrSignHsmSDO` |
| `EmrSign__KhongCoSoTheHoacSoCmnd` | Không có số thẻ / CMND | Thiếu định danh bệnh nhân khi ký |
| `EmrSign__KhongPhaiBenhNhanKyCanCoThongTinQuanHe` | Người nhà ký thiếu thông tin quan hệ | Ký thay nhưng không có `RelationName`/`RelationPeopleName` |
| `EmrSign__NguoiKyDangChoKyNgoaiTuyenKhongChoPhepThucHienKyBenhNhan` | Đang chờ ký ngoại tuyến | Không cho phép ký bệnh nhân ở trạng thái này |
| `EmrSign__NguoiKyDaKyVanBan` | Người ký đã ký | Lượt ký đã có chữ ký (không cho ký lại) |
| `EmrSign__NguoiKyDaTuChoiKyVanBan` | Người ký đã từ chối | Lượt ký đã bị reject |
| `EmrSign__ChuaDenLuotKy` | Chưa đến lượt ký | Sai thứ tự ký (`NUM_ORDER`) khi ký tuần tự |
| `EmrSign__NguoiKyVaTaiKhoanKyKhacNhau` | Người ký ≠ tài khoản ký | Loginname không khớp với lượt ký |
| `EmrDocument__VanBanDaBiTuChoiKy` | Văn bản đã bị từ chối ký | Văn bản ở trạng thái reject |

---
