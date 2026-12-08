# EMR Storage Migrator — Chuyển file EMR từ ổ đĩa FSS sang MongoDB

Tool chép file EMR đang lưu trên ổ đĩa FSS (URL dạng `\Upload2\EMR\...`) vào MongoDB GridFS, rồi đổi URL trong CSDL EMR thành ObjectId. Đây là đúng định dạng FSS đang dùng cho file lưu trong Mongo. Bản sao URL trong MOS (`HIS_TRACKING`, `HIS_INFUSION`) cũng được đổi theo.

**Tool không xóa, không di chuyển, không đổi tên file trên ổ đĩa. FSS không phải sửa code.**

## 1. Thành phần

| Thành phần | Thay đổi |
|---|---|
| EMR | 3 API mới: `api/EmrStorageMigrate/Check`, `Migrate`, `Rollback` (file `EmrStorageMigrateController`, `StorageMigrate\*`, `EmrStorageMigrateSDO`, `StorageMigrateGridFsService`) |
| MOS | 1 API mới: `api/EmrIntegrate/DocumentUrlUpdate` (chỉ đổi `EMR_DOCUMENT_URL`, không đổi trạng thái ký). Source: `MOS.API\Controllers\EmrIntegrateControllerUrl.cs`, `MOS.MANAGER\EmrIntegrate\DocumentStatusManagerUrl.cs`, `DocumentUrlUpdate.cs`, `MOS.SDO\EmrDocumentUrlChangeSDO.cs` |
| Tool | `EMR.StorageMigrator.exe` (WinForms, .NET 4.5, không cần cài đặt) |

## 2. Cấu hình EMR (Web.config của EMR.API)

```xml
<add key="EMR.StorageMigrate.Enabled" value="false" />          <!-- chỉ bật true khi chạy tool -->
<add key="EMR.StorageMigrate.MongoDatabase" value="appdb" />    <!-- PHẢI trùng fss.Api.MongoDB.DatabaseName của FSS -->
<add key="EMR.StorageMigrate.MongoConnectionName" value="Mongodb" />
<add key="EMR.StorageMigrate.BucketName" value="fs" />
<add key="EMR.StorageMigrate.AllowedPrefixes" value="\Upload2\EMR\" />
```

EMR dùng chuỗi kết nối `Mongodb` sẵn có. Chuỗi này phải trỏ cùng cụm MongoDB với FSS. Nếu sai database hoặc cụm, bước đối soát sẽ thất bại và **không đổi URL**.

## 3. Cách chạy

1. Deploy EMR và MOS bản mới (MOS phải có API `DocumentUrlUpdate`; bản 2.422.0 chưa có). Bật `EMR.StorageMigrate.Enabled = true`.
2. Chép thư mục `bin\Release` của tool lên server FSS. Chạy `EMR.StorageMigrator.exe`.
3. Nhập **EMR API**, **MOS API**, **Thư mục gốc FSS** (vd `E:\FSS`), rồi bấm **Lưu cấu hình** và **Kiểm tra kết nối**.
4. Chọn nguồn:
   - **Theo mã hồ sơ**: nhập hoặc dán mã điều trị, hoặc **Nhập từ file** (.txt/.csv, mỗi dòng một mã).
   - **Theo thư mục**: chọn thư mục, ví dụ `E:\FSS\Upload2\EMR`, một tháng, hoặc một hồ sơ.
5. Bấm **1. Kiểm tra (chạy thử)**. Không có gì bị ghi. Xem cột Trạng thái:
   - `CHUA QUET`: hồ sơ chưa được job quét tài liệu scan xử lý (`IS_SCANED` ≠ 1). Nên chờ job quét xong rồi mới chuyển.
   - `MISSING`: file đã mất trên ổ đĩa. URL được giữ nguyên.
   - `NOT_IN_DB` / `NO_TREATMENT`: file có trên ổ đĩa nhưng không có dòng CSDL nào trỏ tới. Tool bỏ qua file này.
6. Thử **2. Chuyển sang MongoDB** cho 1–2 hồ sơ trước. Kiểm tra xem, ký, gộp tài liệu trên EMR và mở tờ điều trị trên HIS. Sau đó mới chạy hàng loạt.
7. Chạy xong thì đặt lại `EMR.StorageMigrate.Enabled = false`.

**Hồ sơ có trạng thái `AN TOAN de xoa tren o dia`** là hồ sơ đã đổi URL ở cả EMR và MOS. Chỉ những hồ sơ này mới được xóa file trên ổ đĩa (nếu muốn). Sau khi chuyển, **không bật Scan cho thư mục `Upload2`**, để tránh tạo bản ghi scan trùng.

## 4. Log và kết quả (thư mục `Logs` cạnh file exe)

| File | Nội dung |
|---|---|
| `EmrStorageMigrator_yyyyMMdd.log` | Log mọi thao tác: bắt đầu/kết thúc, từng hồ sơ, từng file (URL cũ → ObjectId, kích thước, SHA256, vị trí CSDL), kết quả MOS, lỗi chi tiết |
| `KetQua_{Che do}_{thoi gian}.csv` | Kết quả từng file của lần chạy |
| `MosUrls_{Che do}_{thoi gian}.csv` | Các cặp URL đã gửi MOS và kết quả. Dùng cho **Đồng bộ lại MOS** |

Log phía server nằm trong log của EMR và MOS (tiền tố `StorageMigrate` và `DocumentUrlUpdate`).

## 5. Xử lý sự cố

- **MOS lỗi** (`MOS LOI`): URL EMR đã đổi xong. Bấm **Đồng bộ lại MOS (từ CSV)** rồi chọn file `MosUrls_*.csv` của lần chạy đó. Tool chỉ gửi lại các cặp chưa OK.
- **Hoàn tác**: chọn lại đúng nguồn (mã hồ sơ hoặc thư mục), rồi bấm **Hoàn tác**. URL EMR và MOS được đổi về đường dẫn cũ. Chỉ hoàn tác được file còn tồn tại trên ổ đĩa. Object trong GridFS được giữ lại.
- **Chạy lại** an toàn: file đã có trong GridFS (cùng nội dung) được dùng lại, không sinh bản trùng. Dòng CSDL đã đổi thì không bị đổi lần nữa.
- Mỗi lần chỉ chạy **một** tool. EMR cũng từ chối nếu đang có một tiến trình Chuyển/Hoàn tác khác chạy.
