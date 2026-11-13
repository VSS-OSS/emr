# Tài liệu tích hợp API — PatientAddAndSignPdf

## Bệnh nhân / người nhà ký điện tử + đóng dấu chữ ký lên file (server-side)

> Đối tượng đọc: lập trình viên client (web/app) tích hợp chức năng bệnh nhân ký văn bản.
> Tài liệu thiết kế nội bộ: [EmrSign_PatientAddAndSignPdf_Design.md](EmrSign_PatientAddAndSignPdf_Design.md)

---

## 1. API này dùng khi nào

Cho phép **bệnh nhân hoặc người nhà** ký lên một văn bản (`EMR_DOCUMENT`) đã tồn tại. Client gửi lên
**file gốc** (base64) + **tọa độ đặt chữ ký** + (tùy chọn) **ảnh chữ ký**. Server sẽ:

1. Tự tạo lượt ký cho bệnh nhân nếu chưa thiết lập (không cần biết trước `EmrSignId`).
2. Đóng dấu chữ ký lên file (ký số bằng chứng thư của BN nếu có, hoặc **ký điện tử bằng ảnh** nếu không).
3. Lưu file đã ký thành **version mới** trên hệ thống lưu trữ (FSS).
4. Trả về bản ghi lượt ký (`EmrSign`) + version file (`EmrVersion`).

**Khác biệt với các API ký khác:**

| API | Dùng cho | Nguồn file |
|---|---|---|
| **PatientAddAndSignPdf** (tài liệu này) | Bệnh nhân/người nhà ký | **Client gửi file gốc base64** |
| `PatientAddAndSign` | Bệnh nhân ký (ghi nhận, không đóng dấu server) | Không |
| `SignPdfHsm` | Cán bộ y tế ký bằng HSM | Server tải version hiện có |

---

## 2. Thông tin endpoint

| | |
|---|---|
| Method | **POST** |
| URL | `{BASE_URL}/api/EmrSign/PatientAddAndSignPdf` |
| Content-Type | `application/json` |
| Xác thực | Theo cơ chế token chung của hệ thống (header `Authorization`/`TokenCode` như các API EMR khác) |

---

## 3. Cấu trúc Request

Body bọc trong `ApiParam`:

Ví dụ dưới đây là **trường hợp bệnh nhân tự ký** (không phải người nhà ký thay):

```jsonc
{
  "ApiData": {
    "EmrDocumentId": 123456,          // (bắt buộc) ID văn bản cần ký
    "OriginalBase64Data": "JVBERi0x...", // (bắt buộc) file gốc PDF, base64 (KHÔNG kèm tiền tố data:...)

    "EmrSignId": 0,                   // 0 = tự tạo lượt ký cho BN; > 0 = ký theo lượt đã có
    "CmndNumber": "025xxxxxxxx",      // số CCCD/CMND của BN (để tra chứng thư số)
    "CardCode": "DN4xxxxxxxxx",       // số thẻ KCB (dùng cho một số loại HSM)

    "Description": "Bệnh nhân đồng ý phẫu thuật",
    "IsSignElectronic": true,         // true = ký điện tử; xem mục 5
    "SignedImageData": "iVBORw0KGgo...", // (tùy chọn) ảnh chữ ký/vân tay của BN, base64 byte[]

    "PointSign": {                    // (bắt buộc) vị trí đặt chữ ký
      "CoorXRectangle": 120.5,
      "CoorYRectangle": 640.0,
      "PageNumber": 1,
      "MaxPageNumber": 2
    }
  },
  "CommonParam": {}
}
```

> Nếu là **người nhà ký thay**: bổ sung thêm `RelationName` (quan hệ, vd "Con") và `RelationPeopleName` (họ tên người ký thay). Xem mục 3.1.

### 3.1. Trường đầu vào

**Bắt buộc**

| Trường | Kiểu | Mô tả |
|---|---|---|
| `EmrDocumentId` | number (long) | ID văn bản (`EMR_DOCUMENT`) cần ký |
| `OriginalBase64Data` | string | Nội dung file gốc (PDF) mã hóa **base64 thuần** (không có tiền tố `data:application/pdf;base64,`) |
| `PointSign` | object | Vị trí đặt chữ ký (xem 3.2) |

**Tùy chọn / theo ngữ cảnh**

| Trường | Kiểu | Mô tả |
|---|---|---|
| `EmrSignId` | number | `0`/bỏ trống → server tự tạo lượt ký cho BN. `> 0` → ký đúng lượt đã thiết lập |
| `CmndNumber` | string | CCCD/CMND — dùng tra chứng thư số bệnh nhân (`EMR_PATIENT_CERTIFICATE`) |
| `CardCode` | string | Số thẻ KCB |
| `LinkCode` | string | Mã liên kết (HSM BKAV) |
| `ServiceCode` | string | Mã dịch vụ |
| `RelationName` | string | Quan hệ người ký với BN — **điền khi người nhà ký thay** |
| `RelationPeopleName` | string | Họ tên người nhà ký thay |
| `RelationId` | number | ID quan hệ |
| `Description` | string | Ghi chú, được nối vào mô tả lượt ký |
| `IsSignElectronic` | bool | Cờ ký điện tử — xem **mục 5** để hiểu tác động |
| `IsSigning` | bool? | Trạng thái đang ký; với BN thường để `null` (ký 1 lần) |
| `SignedImageData` | string (base64) | Ảnh chữ ký/vân tay của BN. Có → đóng dấu ảnh lên file |
| `WorkingDepartmentName` | string | Tên khoa |
| `OriginalBase64DataJson` | string | File gốc JSON base64 (nếu văn bản dạng JSON) |
| `OriginalBase64DataXml` | string | File gốc XML base64 (nếu văn bản dạng XML) |

### 3.2. `PointSign`

| Trường | Kiểu | Mô tả |
|---|---|---|
| `CoorXRectangle` | float | Tọa độ X góc khung chữ ký |
| `CoorYRectangle` | float | Tọa độ Y góc khung chữ ký |
| `PageNumber` | int | Trang đặt chữ ký |
| `MaxPageNumber` | int | Tổng số trang |

> Chỉ cần gửi 4 trường trên. Các thuộc tính định dạng/hiển thị khác lấy theo cấu hình hệ thống.

> **Lưu ý base64:** tất cả trường `*Base64*` và `SignedImageData` là **base64 thuần**, không kèm tiền tố `data:...;base64,`. `SignedImageData` ánh xạ sang `byte[]` phía server.

---

## 4. Response

```jsonc
{
  "Success": true,
  "Param": { "HasException": false, "Messages": [], "BugCodes": [] },
  "Data": {
    "EmrSign": {
      "ID": 98765,
      "DOCUMENT_ID": 123456,
      "VERSION_ID": 55555,
      "PATIENT_CODE": "BN0001",
      "NUM_ORDER": 2,
      "IS_SIGN_ELECTRONIC": 1,
      "IS_SIGN_BOARD": 1,
      "SIGN_TIME": 20260716101500,
      "RELATION_NAME": "Con",
      "RELATION_PEOPLE_NAME": "Nguyễn Văn B"
    },
    "EmrVersion": {
      "ID": 55555,
      "DOCUMENT_ID": 123456,
      "URL": "https://fss.../document_123456_sign.pdf",
      "JSON_URL": null,
      "XML_URL": null
    }
  }
}
```

| Trường | Mô tả |
|---|---|
| `Success` | `true` nếu ký thành công |
| `Data.EmrSign` | Bản ghi lượt ký vừa tạo/cập nhật (`VERSION_ID` trỏ tới version **mới**) |
| `Data.EmrVersion` | Version file **đã ký** (URL file trên FSS để tải/hiển thị) |
| `Param.BugCodes` | Danh sách mã lỗi nghiệp vụ nếu thất bại |
| `Param.Messages` | Thông báo (vd: đã chuyển sang ký offline) |

---

## 5. Ba tình huống ký (client cần nắm)

Server quyết định cách ký dựa trên `IsSignElectronic`, `SignedImageData` và chứng thư số của BN:

| Tình huống | Điều kiện đầu vào | Server làm gì | File lưu |
|---|---|---|---|
| **A. Ký số chứng thư (CKS)** | BN có chứng thư số hợp lệ theo `CmndNumber` | Ký số qua HSM, đóng dấu ảnh (nếu có) | Bản **đã ký số** |
| **B. Ký điện tử bằng ảnh** | Không chứng thư, **có** `SignedImageData` (hoặc cấu hình BN luôn ký điện tử) | Đóng dấu ảnh chữ ký lên file | Bản **đã đóng ảnh** |
| **C. Ký điện tử thuần** | `IsSignElectronic = true` **và không** `SignedImageData` | **Không đóng dấu**, chỉ ghi nhận + lưu file gốc | Bản **gốc** |

> **Ký offline (isWait):** nếu server ký số nhưng **không kết nối được HSM**, hệ thống tự chuyển sang
> **ký offline**: lưu file chờ, tạo bản ghi chờ ký, và trả về message
> `EmrSign__KhongKetNoiDuocServerKyTuDongThucHienKyOffline`. Client nên hiển thị thông báo "đã tiếp nhận, chờ ký".

---

## 6. Ví dụ gọi (curl)

Trường hợp **bệnh nhân tự ký** (ký điện tử bằng ảnh chữ ký):

```bash
curl --location '{BASE_URL}/api/EmrSign/PatientAddAndSignPdf' \
  --header 'Content-Type: application/json' \
  --data '{
    "ApiData": {
      "EmrDocumentId": 123456,
      "OriginalBase64Data": "JVBERi0xLjQK...",
      "EmrSignId": 0,
      "CmndNumber": "025123456789",
      "CardCode": "DN4010112345",
      "Description": "Bệnh nhân đồng ý phẫu thuật",
      "IsSignElectronic": true,
      "SignedImageData": "iVBORw0KGgoAAAANS...",
      "PointSign": {
        "CoorXRectangle": 120.5,
        "CoorYRectangle": 640.0,
        "PageNumber": 1,
        "MaxPageNumber": 2
      }
    },
    "CommonParam": {}
  }'
```

---

## 7. Mã lỗi (BugCodes) & Message

| Code | Ý nghĩa | Cách xử lý phía client |
|---|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu `EmrDocumentId` / `OriginalBase64Data` / `PointSign` | Kiểm tra lại body |
| `Common__KXDDDuLieuCanXuLy` | `OriginalBase64Data` không hợp lệ / không giải mã được | Kiểm tra chuỗi base64 |
| `Common__DuLieuDauVaoKhongHopLe` | Lượt ký không khớp văn bản | Kiểm tra `EmrSignId`/`EmrDocumentId` |
| `EmrSign__NguoiKyDaKyVanBan` | Lượt ký đã ký rồi | Không cho ký lại |
| `EmrSign__NguoiKyDaTuChoiKyVanBan` | Lượt ký đã bị từ chối | — |
| `EmrSign__ChuaDenLuotKy` | Chưa đến lượt ký (ký tuần tự) | Chờ người trước ký |
| `EmrSign__KySoThatBai` | Đóng dấu/ký file thất bại | Thử lại / báo hỗ trợ |
| `EmrDocument__LuuFileThatBai` | Lưu file lên FSS thất bại | Thử lại |
| `EmrDocument__VanBanDaBiTuChoiKy` | Văn bản đã bị từ chối | — |
| Message `EmrSign__KhongKetNoiDuocServerKyTuDongThucHienKyOffline` | Đã chuyển ký offline | Hiển thị "chờ ký", không coi là lỗi |

---

## 7.1. Xử lý sự cố thường gặp

| Triệu chứng (log) | Nguyên nhân | Khắc phục phía client |
|---|---|---|
| `IndexOutOfRangeException at iTextSharp.text.Image.GetInstance` / `Ky so that bai` | `SignedImageData` **không phải ảnh hợp lệ**: gửi kèm tiền tố `data:image/png;base64,`, chuỗi base64 sai, hoặc để trống trong khi BN không có chứng thư số | Gửi `SignedImageData` là **base64 thuần** của **ảnh PNG hợp lệ** (không tiền tố `data:`). Với BN không có chứng thư số, cần có ảnh chữ ký để đóng dấu. |

> **Cơ chế an toàn phía server:** nếu ảnh chữ ký rỗng/không hợp lệ, server **không còn crash** — sẽ tự bỏ ảnh và ký hiển thị **dạng text** (thông tin ký, không có hình chữ ký). Muốn có hình chữ ký thì bắt buộc gửi ảnh hợp lệ.

---

## 8. Lưu ý tích hợp

1. **`OriginalBase64Data` là file gốc chưa ký** — client render/chuẩn bị PDF rồi gửi lên; server chịu trách nhiệm đóng dấu và tạo version.
2. **`SignedImageData` nên là PNG nền trong suốt** để đóng dấu đẹp; là base64 thuần.
3. **Tọa độ `PointSign`** theo hệ tọa độ của thư viện ký (gốc dưới-trái trang PDF). Cần thống nhất với đội EMR khi canh vị trí.
4. **Người nhà ký thay**: bắt buộc gửi `RelationName` + `RelationPeopleName`.
5. **`EmrSignId = 0`** cho phần lớn trường hợp bệnh nhân ký — server tự tạo lượt ký.
6. Sau khi ký, dùng `Data.EmrVersion.URL` để tải/hiển thị file đã ký.
7. API **không phá** luồng `PatientAddAndSign` cũ — nếu đang dùng luồng cũ thì giữ nguyên, luồng mới này là endpoint độc lập.
