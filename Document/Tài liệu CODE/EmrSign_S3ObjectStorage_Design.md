# Thiết kế — Lưu file hồ sơ bệnh án đã ký số lên S3 Object Storage

## Đưa tầng lưu trữ của FSS từ ổ cứng cục bộ sang S3, không đụng vào mã nguồn EMR ở pha 1

> **Trạng thái**: Pha 1 đã viết xong mã, đã build, **đã chạy thông trên hạ tầng S3 thật của CMC Telecom (11/09/2026)**. Còn chờ chốt mã bệnh viện và lịch bật `StorageMode`. Pha 2 mới ở mức thiết kế + DDL bàn giao.
> **Vấn đề**: ổ lưu file ký của bệnh viện sắp đầy; HISPRO EMR chưa có đường ghi file lên S3; mount S3 trên Windows không ổn định.
> **Mức ưu tiên**: P0 — hạn 03 ngày.
> **Mã nguồn pha 1**: `FSS\FSS.API\Base\S3*.cs`, `FSS\FSS.API\Utility\S3*.cs`, `FSS\FSS.API\Controllers\S3Controller.cs`, sửa `FileController.cs`.
> **Liên quan**: `EMR.BusinessManager\DocumentBO\EmrSign\SignPdf\*.cs`, `EMR.BusinessManager\Generator\DocumentSaveFolderGenerator.cs`, `EMR_VERSION`, `EMR_DOCUMENT.LAST_VERSION_URL`.

---

## 1. Hiện trạng — đo bằng mã nguồn, không suy đoán

### 1.1. EMR không tự ghi file ký xuống đĩa

Toàn bộ vào/ra file của EMR đi qua **một cổng duy nhất** là thư viện `Inventec.Fss.Client`, gọi sang dịch vụ **FSS**:

| Việc | Nơi gọi trong EMR | Hàm |
|---|---|---|
| Ghi file sau ký HSM | `EmrSignHsmPdfBehaviorSDO.cs:1104` | `FileUpload.UploadFile` |
| Ghi file sau ký SIM CA | `EmrSignSimCaPdfBehaviorSDO.cs:802` | `FileUpload.UploadFile` |
| Ghi file sau ký USB | `EmrSignUsbPdfBehaviorSDO.cs:232` | `FileUpload.UploadFile` |
| Ghi file sau ký của người bệnh | `EmrSignByPatientPdfBehaviorSDO.cs:1128` | `FileUpload.UploadFile` |
| Đọc file | 10 điểm (Cancel, Delete, Merge, CreateHashData, UpdatePatientSign…) | `FileDownload.GetFile` |
| Xoá file | 6 điểm (DocumentContent Create/Truncate) | `FileDelete.DeleteFile` |

Kết quả trả về (`FileUploadInfo.Url`) được EMR ghi thẳng vào `EMR_VERSION.URL / JSON_URL / XML_URL` và `EMR_DOCUMENT.LAST_VERSION_URL`.

**Hệ quả thiết kế**: chỉ cần FSS biết nói chuyện với S3 là mọi backend đang dùng FSS (34 mã client trong `fss.allowed.client`) đều được hưởng, và EMR **không phải sửa một dòng nào**.

### 1.2. FSS đã có sẵn khe cắm nhiều tầng lưu trữ

`FSS.API\Base\MongoFileService.cs` đã định nghĩa `enum StorageMode { PhysicalOnly, GridFSOnly, Both }`, chọn theo `fss.Api.StorageMode` trong Web.config hoặc theo header `fss-StorageMode` của từng request. Thêm S3 là **mở rộng khe cắm đã có**, không phải khoét kiến trúc mới.

Quan trọng hơn: luồng upload hiện tại **đã đúng mẫu spool an toàn** mà yêu cầu số 7 đòi hỏi —
`MultipartFormDataStreamProvider` ghi file xuống đĩa trước → mới đẩy sang GridFS → thành công thì mới xoá bản đĩa. S3 chỉ việc thay chỗ GridFS.

### 1.3. Hợp đồng URL hiện tại — ràng buộc quan trọng nhất

`Inventec.Fss.Client.FileDownload.GetFile` phân nhánh theo ký tự đầu của URL:

| Dạng URL | Cách client đọc |
|---|---|
| Bắt đầu bằng `\` (ví dụ `\Upload\EMR\HS001\abc.pdf`) | **GET tĩnh** thẳng vào `BASE_URI + url` |
| Không bắt đầu bằng `\` (ObjectId của GridFS) | POST `api/File/Download` |

Thư viện này EMR tham chiếu **từ `D:\IMSys\RELEASE\Inventec.Fss.Client\`, không phải project reference**. Sửa nó nghĩa là phải build lại và thả DLL mới cho mọi backend đang dùng — điều không nên làm trong 3 ngày.

**Đây là ràng buộc dẫn dắt toàn bộ quyết định D3 bên dưới.**

---

## 2. Bảng quyết định

| Mã | Quyết định | Phương án đã chọn | Lý do bác các phương án khác |
|---|---|---|---|
| **D1** | Tầng tích hợp | **Pha 1 ở FSS, pha 2 bổ sung sổ trạng thái ở EMR** | Sửa ở EMR phải đụng 4 nhánh ký + build lại EMR + đổi DDL, mà các module khác (MOS, SDA, COS…) vẫn tiếp tục làm đầy đĩa. Sửa ở FSS chặn đầy đĩa cho toàn hệ thống, chỉ deploy 1 dịch vụ. |
| **D2** | Thư viện S3 | **AWSSDK.S3 3.7.511.8 + AWSSDK.Core 3.7.501.1** (bản cuối còn hỗ trợ `net45`) | Tự ký SigV4 tốn công kiểm chứng và dễ sai ở phần chunked payload. Bản 4.x đã bỏ net45 nên không dùng được. Gói đã tải sẵn vào `FSS\packages\`, không phụ thuộc mạng lúc build. |
| **D3** | Dạng URL ghi vào CSDL | **`\S3\{object-key}`** | Vẫn bắt đầu bằng `\` nên `FileDownload.GetFile` cũ và mọi frontend ghép `BASE_URI + url` **chạy nguyên không sửa** — FSS bắt đường này bằng route `S3/{*key}`. Nếu dùng `s3://…` hay ObjectId thì phải sửa thư viện client và thả lại DLL cho 34 backend. |
| **D4** | Bucket private | **Mọi lượt đọc đi qua FSS, không dùng presigned URL** | Presigned URL làm lộ địa chỉ S3 ra trình duyệt và khó thu hồi. Đi qua FSS giữ đúng mô hình phân quyền hiện tại (EMR kiểm quyền rồi trả base64, xem `EmrDocumentFileSDO`). |
| **D5** | Khi upload thất bại | **Giữ file trên đĩa, ghi hàng đợi, vẫn trả URL `\S3\…`; đường đọc tự rơi về bản trên đĩa** | Nếu trả URL vật lý khi lỗi thì CSDL giữ địa chỉ cũ, sau này đẩy lên S3 xong không ai cập nhật lại → file kẹt trên đĩa vĩnh viễn. Trả địa chỉ cuối cùng ngay từ đầu làm CSDL bất biến, hàng đợi chỉ là chuyện nội bộ của FSS. |
| **D6** | Bí mật kết nối | Mã đọc theo thứ tự: **biến môi trường `FSS_S3_ACCESS_KEY` / `FSS_S3_SECRET_KEY` trước**, không có thì lấy `fss.s3.accessKey` / `fss.s3.secretKey` trong Web.config. **Triển khai thực tế (11/09/2026): chủ đầu tư chọn ghi khoá thẳng vào Web.config.** | Cơ chế biến môi trường vẫn còn nguyên và vẫn được ưu tiên, có thể chuyển sang bất cứ lúc nào mà không phải sửa mã. Xem mục 6.3 về hệ quả của lựa chọn hiện tại. |
| **D7** | Sổ trạng thái + hàng đợi | **Pha 1: tệp sổ trên đĩa của FSS. Pha 2: bảng `EMR_RS.EMR_FILE_STORAGE`** | FSS là hạ tầng dùng chung cho 34 client, không nên phụ thuộc vào schema Oracle của riêng EMR. Sổ nghiệp vụ (yêu cầu số 3) thuộc về EMR và do EMR ghi. |
| **D8** | Chuyển file cũ | **FSS mở 2 API `Migrate` và `PurgeLocal`; EMR/script điều phối theo đợt** | Ghi và xoá tách làm hai lượt gọi, xoá chỉ chạy sau khi đối soát đạt — không bao giờ mất file giữa chừng. |

---

## 3. Pha 1 — đã làm

### 3.1. Các tệp mới

| Tệp | Vai trò |
|---|---|
| `FSS.API\Utility\S3Setting.cs` | Đọc cấu hình. Access key/secret key ưu tiên biến môi trường. `DescribeForLog()` không bao giờ chứa khoá. |
| `FSS.API\Utility\S3KeyBuilder.cs` | Sinh và kiểm object key; đổi qua lại giữa key và URL `\S3\…`; chặn vượt thư mục. |
| `FSS.API\Base\S3FileService.cs` | PUT/GET/HEAD/DELETE. Tính MD5 + SHA-256 một lần đọc, gửi `Content-MD5` để S3 tự kiểm, đối chiếu lại ETag sau khi ghi. Bật TLS 1.2 (net45 mặc định chưa bật). |
| `FSS.API\Base\S3StorageService.cs` | Điều phối: ghi thành công thì xoá bản đĩa; thất bại thì giữ file + ghi hàng đợi. `ResolveStream` ưu tiên bản đĩa khi file còn trong hàng đợi. |
| `FSS.API\Base\S3SpoolStore.cs` | Sổ hàng đợi dạng tệp JSON, đặt tên theo băm SHA-1 của object key nên tra cứu O(1). |
| `FSS.API\Base\S3SpoolRetryWorker.cs` | Tiến trình nền đẩy lại, lùi thời gian tăng dần tối đa 30 phút, ghi log `CANH BAO S3` khi ùn lâu hoặc hết lượt thử. |
| `FSS.API\Base\S3MigrationService.cs` | Chuyển file cũ và xoá bản cũ sau đối soát. |
| `FSS.API\Base\StorageModeUtil.cs` | Gom việc đọc/diễn giải `StorageMode` về một chỗ; giá trị lạ không còn ném exception như trước. |
| `FSS.API\Controllers\S3Controller.cs` | `GET /S3/{key}`, `GET /api/S3/Status`, `POST /api/S3/Retry`, `POST /api/S3/Migrate`, `POST /api/S3/PurgeLocal`. |

### 3.2. Các tệp đã sửa

- `Base\MongoFileService.cs` — thêm `S3Only = 3`, `PhysicalAndS3 = 4` vào `enum StorageMode`, giữ nguyên 0/1/2.
- `Controllers\FileController.cs` — nhánh S3 trong `Upload`, `Download`, `Delete`; gom đọc StorageMode về `StorageModeUtil`.
- `App_Start\WebApiConfig.cs` — route `S3/{*key}`, **đăng ký trước** `DefaultApi`.
- `Global.asax.cs` — `S3SpoolRetryWorker.Start()/Stop()` cạnh `FolderHelper`; thêm `Application_BeginRequest` gộp dấu gạch kép (xem 3.2.1).
- `Utility\Constant.cs` — header `fss-object-key`.
- `Web.config` — cấu hình S3 **và một handler mapping bắt buộc** (xem 3.2.1), `packages.config`, `FSS.API.csproj`.

### 3.2.1. Hai cái bẫy IIS đã phát hiện khi chạy thử thật — bắt buộc giữ

Cả hai chỉ lộ ra khi chạy trên IIS thật, không lộ ra ở tầng unit test. Cả hai đều đã sửa và đã kiểm chứng lại.

**Bẫy 1 — StaticFile cướp request.** Object key kết thúc bằng `.pdf`, mà module định tuyến của ASP.NET (`UrlRoutingModule-4.0`) chỉ chạy với điều kiện `managedHandler`. Request `/S3/…/abc.pdf` bị IIS giao thẳng cho handler `StaticFile`, trả 404 và **không bao giờ chạm tới route `S3/{*key}`**. Khắc phục bằng một handler mapping giới hạn đúng đường `S3/*` trong `Web.config`:

```xml
<add name="S3ObjectHandler" path="S3/*" verb="GET,HEAD"
     type="System.Web.Handlers.TransferRequestHandler"
     preCondition="integratedMode,runtimeVersionv4.0"
     resourceType="Unspecified" requireAccess="Script" />
```

Cố ý **không** dùng `runAllManagedModulesForAllRequests="true"` — cách đó cũng chữa được nhưng bắt mọi file tĩnh dưới `\Upload` phải đi qua đường ống quản lý, trong khi đó đang là phần lớn lưu lượng của FSS.

**Bẫy 2 — dấu gạch kép ở đầu đường dẫn.** `BASE_URI` của các client đều có dấu `/` ở cuối, ghép với URL bắt đầu bằng `\` ra `http://host/\S3\…`. `System.Uri` chuẩn hoá dấu gạch ngược thành gạch xuôi (điều này tốt, và cũng chính là lý do hợp đồng URL cũ `\Upload\…` chạy được bấy lâu nay), nhưng kết quả là **`//S3/…` chứ không phải `/S3/…`**. Handler mapping vẫn khớp, nhưng để route khớp thì `Application_BeginRequest` gộp lại một dấu — chỉ động vào đường bắt đầu bằng `//S3/`, không đụng gì khác.

### 3.3. Đường ghi

```
EMR ký xong
  └─ FileUpload.UploadFile (không đổi)
       └─ FSS FileController.Upload
            1. MultipartFormDataStreamProvider ghi file xuống \Upload\{client}\{location}\{guid}.pdf   ← file đã an toàn từ đây
            2. StorageMode = 3 hoặc 4 → S3StorageService.Store
                 2a. sinh object key theo khuôn cấu hình
                 2b. tính MD5 + SHA-256
                 2c. PUT kèm Content-MD5, metadata sha256
                 2d. đối chiếu ETag với MD5
                 2e. THÀNH CÔNG → xoá bản đĩa (nếu chế độ 3), trả \S3\{key}
                 2f. THẤT BẠI  → GIỮ bản đĩa, ghi hàng đợi, vẫn trả \S3\{key}
            3. EMR ghi URL vào EMR_VERSION.URL
```

### 3.4. Đường đọc

```
EMR cần đọc file
  └─ FileDownload.GetFile("\S3\emr\BV001\2026\09\11\…\abc.pdf")
       URL bắt đầu bằng "\" → GET tĩnh BASE_URI + url  (thư viện client KHÔNG đổi)
         └─ route S3/{*key} → S3Controller.Get
              └─ S3StorageService.ResolveStream
                   • còn trong hàng đợi và bản đĩa còn → trả bản đĩa
                   • ngược lại → GET từ S3
```

### 3.5. Khuôn object key

Cấu hình `fss.s3.key.template`, mặc định:

```
{client}/{hospital}/{yyyy}/{MM}/{dd}/{location}/{file}
```

Ví dụ thực tế: `emr/BV001/2026/09/11/20260911/BN0001/3f2a....pdf`

`{location}` chính là giá trị `fileStoreLocation` mà EMR đang gửi, do `DocumentSaveFolderGenerator` sinh ra theo cấu hình `EMR.DOCUMENT.SAVE_FOLDER_FORMAT` (hỗ trợ `<#TREATMENT_CODE;>`, `<#PATIENT_CODE;>`, `<#IN_DATE;>`…). Muốn key có mã người bệnh đúng như ví dụ trong yêu cầu thì đặt `SAVE_FOLDER_FORMAT` = `<#PATIENT_CODE;>` là đủ, **không phải sửa mã**.

Muốn chỉ định key tuyệt đối (pha 2, để nhét `document-id` vào tên tệp) thì gửi header `fss-object-key`; key này được `S3KeyBuilder.Sanitize` kiểm chặn vượt thư mục trước khi dùng.

### 3.6. Cấu hình (Web.config đã thêm sẵn, giá trị rỗng)

| Khoá | Mặc định | Ghi chú |
|---|---|---|
| `fss.Api.StorageMode` | `0` | **`3` = chỉ S3**, `4` = cả đĩa lẫn S3 (chạy song song để đối soát) |
| `fss.s3.bucket` | **`emr`** | Đã đặt theo bucket CMC cấp |
| `fss.s3.serviceUrl` | **`https://s3.hcm-5.cloud.cmctelecom.vn`** | Đã đặt. Rỗng = AWS thật; điền endpoint `https://…` cho MinIO/Ceph |
| `fss.s3.region` | `us-east-1` | Đã kiểm chứng chạy đúng với CMC |
| `fss.s3.forcePathStyle` | `true` | Đã kiểm chứng chạy đúng với CMC |
| `fss.s3.hospitalCode` | `default` | **Còn phải chốt** — hỏi BA/bệnh viện trước khi bật `StorageMode = 3` |
| `fss.s3.key.template` | xem 3.5 | |
| `fss.s3.sse` | *(rỗng)* | Giữ rỗng: CMC hcm-5 trả `InvalidArgument` khi bật `AES256` |
| `fss.s3.timeoutSeconds` | `120` | |
| `fss.s3.maxErrorRetry` | `3` | Số lần SDK tự thử lại trong một lượt gọi |
| `fss.s3.useChunkEncoding` | `false` | Tắt giúp tương thích MinIO/Ceph và reverse proxy |
| `fss.s3.allowInsecure` | `false` | Để `false` ở môi trường thật; `true` thì mới cho phép endpoint `http://` |
| `fss.s3.retry.intervalSeconds` | `60` | `0` = tắt tiến trình đẩy lại |
| `fss.s3.retry.maxAttempts` | `10` | Vượt ngưỡng → ghi log `CANH BAO S3`, vẫn giữ file |
| `fss.s3.alert.pendingMinutes` | `30` | Ùn quá số phút này → cảnh báo |
| `fss.s3.spool.folder` | *(rỗng)* | Rỗng = `App_Data\S3Spool` |

Khoá kết nối: hiện đang đặt trực tiếp ở `fss.s3.accessKey` / `fss.s3.secretKey` trong Web.config theo quyết định của chủ đầu tư. Hai biến môi trường `FSS_S3_ACCESS_KEY` / `FSS_S3_SECRET_KEY` vẫn được mã ưu tiên đọc trước, nên muốn chuyển sang cách an toàn hơn thì chỉ cần đặt biến môi trường và xoá rỗng hai khoá trong Web.config — không phải sửa mã, không phải build lại.

---

## 4. Pha 2 — thiết kế, chưa làm

### 4.1. Bảng sổ trạng thái (DDL bàn giao DBA)

Repo không chứa tệp `.sql`; script dưới đây là phần bàn giao cho DBA.

```sql
-- EMR_RS.EMR_FILE_STORAGE — sổ theo dõi vòng đời file trên S3
CREATE TABLE EMR_RS.EMR_FILE_STORAGE
(
  ID                 NUMBER(20)     NOT NULL,
  CREATE_TIME        NUMBER(14),
  MODIFY_TIME        NUMBER(14),
  CREATOR            VARCHAR2(50 CHAR),
  MODIFIER           VARCHAR2(50 CHAR),
  APP_CREATOR        VARCHAR2(50 CHAR),
  APP_MODIFIER       VARCHAR2(50 CHAR),
  IS_ACTIVE          NUMBER(1)      DEFAULT 1 NOT NULL,
  IS_DELETE          NUMBER(1)      DEFAULT 0 NOT NULL,
  GROUP_CODE         VARCHAR2(50 CHAR),
  DOCUMENT_ID        NUMBER(20),
  VERSION_ID         NUMBER(20),
  TREATMENT_CODE     VARCHAR2(50 CHAR),
  FILE_KIND          NUMBER(2)      NOT NULL,   -- 1=PDF ký, 2=JSON, 3=XML, 4=đính kèm
  OBJECT_KEY         VARCHAR2(1024 CHAR) NOT NULL,
  LEGACY_URL         VARCHAR2(1024 CHAR),       -- đường dẫn vật lý cũ, phục vụ đối soát đợt chuyển
  STORAGE_STT        NUMBER(2)      NOT NULL,   -- 1=chờ, 2=đã lên S3, 3=lỗi kéo dài, 4=đã đối soát, 9=đã xoá bản đĩa
  FILE_SIZE          NUMBER(20),
  SHA256             VARCHAR2(64 CHAR),
  ATTEMPT_NUM        NUMBER(5)      DEFAULT 0 NOT NULL,
  LAST_ATTEMPT_TIME  NUMBER(14),
  LAST_ERROR         VARCHAR2(2000 CHAR),
  UPLOAD_TIME        NUMBER(14),
  VERIFY_TIME        NUMBER(14),
  CONSTRAINT EMR_FILE_STORAGE_PK PRIMARY KEY (ID)
)
TABLESPACE EMR_RS_DATA;

CREATE SEQUENCE EMR_RS.EMR_FILE_STORAGE_SEQ START WITH 1 INCREMENT BY 1 NOCACHE;

-- Tra theo văn bản/phiên bản (màn hình tra cứu, đối soát theo hồ sơ)
CREATE INDEX EMR_RS.EMR_FILE_STORAGE_IDX01 ON EMR_RS.EMR_FILE_STORAGE (DOCUMENT_ID, FILE_KIND) TABLESPACE EMR_RS_INDEX;
CREATE INDEX EMR_RS.EMR_FILE_STORAGE_IDX02 ON EMR_RS.EMR_FILE_STORAGE (VERSION_ID) TABLESPACE EMR_RS_INDEX;

-- Job quét việc còn dở: chỉ số hẹp theo trạng thái + thời điểm thử gần nhất
CREATE INDEX EMR_RS.EMR_FILE_STORAGE_IDX03 ON EMR_RS.EMR_FILE_STORAGE (STORAGE_STT, LAST_ATTEMPT_TIME) TABLESPACE EMR_RS_INDEX;

-- Một object key chỉ có một dòng sống
CREATE UNIQUE INDEX EMR_RS.EMR_FILE_STORAGE_IDX04 ON EMR_RS.EMR_FILE_STORAGE (OBJECT_KEY) TABLESPACE EMR_RS_INDEX;

-- Cấu hình cho job (bảng cấu hình runtime sẵn có của EMR)
INSERT INTO EMR_RS.EMR_CONFIG (KEY, VALUE, DEFAULT_VALUE, MODULE_LINKS)
VALUES ('EMR.S3.MIGRATE.BATCH_SIZE', '200', '200', 'EMR');
INSERT INTO EMR_RS.EMR_CONFIG (KEY, VALUE, DEFAULT_VALUE, MODULE_LINKS)
VALUES ('EMR.S3.MIGRATE.ENABLE', '0', '0', 'EMR');
COMMIT;
```

> **Lưu ý khi triển khai pha 2**: `EMR.EFMODEL` dùng edmx sinh sẵn — thêm bảng phải cập nhật model, và mọi tệp `.cs` mới phải được liệt kê tường minh trong `.csproj` (đặc thù .NET Framework, không tự nhặt theo thư mục).

### 4.2. Ba job Quartz cần thêm

Theo đúng khuôn `SwapBlobToFileTrigger` / `SwapBlobToFileJob` sẵn có, đăng ký trong `EMR.QuartzScheduler\JobProcessor.AddJob()`, chu kỳ đọc từ `ConfigurationManager.AppSettings`:

| Job | Việc | Chu kỳ đề xuất |
|---|---|---|
| `S3ReconcileJob` | Gọi `GET /api/S3/Status`; dòng `STORAGE_STT = 2` thì HEAD lại object, khớp kích thước thì chuyển `4` và ghi `VERIFY_TIME`. `Alert = true` hoặc có dòng `STORAGE_STT = 3` thì bắn cảnh báo. | 5 phút |
| `S3MigrateLegacyJob` | Quét `EMR_VERSION` còn URL dạng `\Upload\`, mỗi đợt `EMR.S3.MIGRATE.BATCH_SIZE` dòng: gọi `Migrate` → ghi sổ + cập nhật `EMR_VERSION.URL` → gọi `PurgeLocal`. Chỉ chạy khi `EMR.S3.MIGRATE.ENABLE = 1`. | 10 phút, khung giờ thấp điểm |
| `S3AlertJob` | Gom cảnh báo gửi kênh trực (tái dùng `EMR.Firebase` hoặc kênh cảnh báo đang dùng). | 15 phút |

### 4.3. Ghi sổ lúc ký (pha 2)

Bốn nhánh ký thêm một lượt ghi `EMR_FILE_STORAGE` ngay sau khi `ProcessVersion` tạo `EMR_VERSION`. Lưu ý quy ước của repo: **không có transaction bao trùm trong behavior**, nên bước ghi sổ phải chịu được lỗi riêng lẻ (ghi hỏng thì job đối soát nhặt lại theo `EMR_VERSION`), tuyệt đối không được làm hỏng luồng ký.

---

## 5. Đối chiếu với yêu cầu

| # | Yêu cầu | Pha | Cách đáp ứng |
|---|---|---|---|
| 1 | Ký xong tự động upload | 1 | `FileController.Upload` → `S3StorageService.Store`, đồng bộ trong chính lượt ký |
| 2 | Cấu trúc key thống nhất | 1 | `fss.s3.key.template`, xem mục 3.5 |
| 3 | Ghi object key + trạng thái vào CSDL | 1 (một phần) / 2 | Pha 1: `EMR_VERSION.URL` = `\S3\{key}` + sổ hàng đợi trên đĩa FSS. Pha 2: bảng `EMR_FILE_STORAGE` |
| 4 | Xem/tải theo phân quyền hiện tại | 1 | Không đổi đường phân quyền: EMR vẫn kiểm quyền rồi trả base64; FSS chỉ đổi nơi lấy byte |
| 5 | Bucket không public | 1 | Không đặt ACL, không presigned URL; mọi lượt đọc qua FSS |
| 6 | Upload lỗi: giữ file, ghi trạng thái, tự thử lại, ghi log, cảnh báo | 1 | `S3SpoolStore` + `S3SpoolRetryWorker`; lùi thời gian tăng dần; log `CANH BAO S3`; `GET /api/S3/Status` |
| 7 | Không ghi nhận hoàn tất nếu chưa an toàn | 1 | File nằm trên đĩa trước khi có bất kỳ lượt gọi S3 nào; chỉ xoá bản đĩa sau khi PUT thành công **và** ETag khớp MD5 |
| 8 | Nội dung không đổi | 1 | Truyền nguyên byte, không sinh lại PDF; `Content-MD5` để S3 tự từ chối gói hỏng |
| 9 | Kiểm toàn vẹn trước và sau | 1 | SHA-256 + MD5 tính trước khi ghi; đối chiếu ETag sau khi ghi; SHA-256 lưu vào metadata của object |
| 10 | Chuyển file cũ theo đợt, có đối soát | 1 (công cụ) / 2 (điều phối) | `POST /api/S3/Migrate` rồi `POST /api/S3/PurgeLocal`; xoá chỉ chạy sau khi đối soát kích thước đạt |
| — | HTTPS/TLS | 1 | Bật TLS 1.2 ở `S3FileService`; từ chối endpoint `http://` trừ khi bật cờ `allowInsecure` |
| — | Quyền tối thiểu | — | Việc của DevOps, xem mục 6.1 |
| — | Không hard-code khoá | 1 | Mã nguồn không chứa khoá và `DescribeForLog()` không bao giờ in khoá. Nhưng **khoá hiện nằm trong Web.config, tức nằm trong SVN** — xem mục 6.3, đây là điểm chưa đạt so với yêu cầu phi chức năng, do chủ đầu tư quyết. |
| — | Không log khoá / dữ liệu người bệnh | 1 | Log chỉ có object key, kích thước, sha256, thông điệp lỗi |
| — | Mã hoá khi lưu | 1 | `fss.s3.sse` = `AES256` hoặc `aws:kms` khi hạ tầng hỗ trợ |
| — | Timeout / retry / giới hạn kết nối | 1 | `timeoutSeconds`, `maxErrorRetry`, `maxConnections` |
| — | Không làm chậm việc ký | 1 | Thêm đúng một lượt PUT vào luồng ký. Nếu vẫn chậm: xem mục 8 |
| — | Nhật ký truy vết | 1 | Ghi/đọc/lỗi đều qua `LogSystem` sẵn có |
| — | Phục hồi sau khi S3 trở lại | 1 | Tiến trình quét tự đẩy tiếp; `POST /api/S3/Retry` để đẩy ngay |

---

## 6. Việc của DevOps

### 6.1. Chính sách quyền tối thiểu cho tài khoản FSS

```json
{
  "Version": "2012-10-17",
  "Statement": [
    {
      "Effect": "Allow",
      "Action": ["s3:PutObject", "s3:GetObject", "s3:DeleteObject"],
      "Resource": "arn:aws:s3:::<bucket>/*"
    },
    {
      "Effect": "Allow",
      "Action": ["s3:ListBucket"],
      "Resource": "arn:aws:s3:::<bucket>"
    }
  ]
}
```

Không cấp `s3:PutBucketAcl`, `s3:PutBucketPolicy`, `s3:DeleteBucket`.

### 6.2. Bucket

- Chặn public access ở cả 4 mức (AWS) hoặc policy mặc định private (MinIO/Ceph).
- Bật versioning nếu hạ tầng cho phép — thêm một lớp chống xoá nhầm.
- Bật mã hoá lúc lưu; nếu bật SSE-KMS thì cấp thêm `kms:GenerateDataKey`, `kms:Decrypt`.

### 6.3. Thông tin xác thực S3

**Hiện trạng (11/09/2026)**: khoá đặt trực tiếp trong `FSS\FSS.API\Web.config`:

```xml
<add key="fss.s3.accessKey" value="…" />
<add key="fss.s3.secretKey" value="…" />
```

Đây là lựa chọn của chủ đầu tư sau khi đã được nêu rủi ro. Ba hệ quả cần ghi nhận để bộ phận vận hành biết mà xử lý:

- Web.config nằm trong SVN ⇒ khoá đi vào **lịch sử phiên bản** và vào mọi bản sao repo của mọi lập trình viên. Xoá về sau không gỡ được khỏi lịch sử.
- Ai đọc được repo là đọc được khoá, kể cả người không liên quan đến vận hành hệ thống lưu trữ.
- Khi cần thu hồi thì cách duy nhất có hiệu lực là **xin CMC cấp lại cặp khoá mới**, không phải xoá dòng cấu hình.

**Cách an toàn hơn, đổi được bất cứ lúc nào mà không sửa mã**: để rỗng hai khoá trên rồi đặt biến môi trường ở mức application pool của FSS (mã luôn ưu tiên đọc biến môi trường trước):

```
FSS_S3_ACCESS_KEY=<access key>
FSS_S3_SECRET_KEY=<secret key>
```

Đặt xong thì recycle application pool hoặc `iisreset`. Kiểm lại bằng `GET /api/S3/Status`, phải thấy `"Enabled": true`.

---

## 7. Kịch bản triển khai 3 ngày

| Ngày | Việc | Điều kiện chuyển bước |
|---|---|---|
| **1 sáng** | DevOps dựng bucket + tài khoản + biến môi trường. Dev deploy FSS mới với `StorageMode = 0` (chưa đổi hành vi). | FSS chạy bình thường như cũ |
| **1 chiều** | Bật `StorageMode = 4` (ghi cả đĩa lẫn S3) trên môi trường dev/test. Ký thử đủ 4 nhánh (HSM, SIM CA, USB, người bệnh). | File lên S3, `GET /api/S3/Status` sạch, mở lại tài liệu đọc được |
| **2 sáng** | Diễn tập sự cố: ngắt S3, ký tiếp, xác nhận file được giữ và vẫn xem được; nối lại, xác nhận hàng đợi tự rỗng. | Hàng đợi về 0 không cần can thiệp |
| **2 chiều** | Bật `StorageMode = 3` trên production vào giờ thấp điểm. Theo dõi log + `Status` 2 giờ. | Không có dòng `CANH BAO S3` |
| **3** | Bật `S3MigrateLegacyJob` theo đợt nhỏ (batch 200), đối soát, rồi mới `PurgeLocal`. Theo dõi dung lượng ổ giảm dần. | Đối soát 100% đợt đầu đạt |

**Đường lùi**: đổi `fss.Api.StorageMode` về `0` và recycle pool. File đã lên S3 vẫn đọc được bình thường vì route `S3/{*key}` không phụ thuộc StorageMode. Không có bước nào phá huỷ dữ liệu cũ.

---

## 8. Rủi ro còn lại

| Rủi ro | Mức | Xử lý |
|---|---|---|
| **Frontend có nơi nào tự bóc tách chuỗi `\Upload\` bằng tay?** Mã frontend nằm ngoài repo này nên chưa kiểm chứng được. | Thấp | Đã chứng minh ở 9.3 rằng cả `BASE_URI + url` (ra `//S3/…`) lẫn `/S3/…` đều trả file đúng, nên mọi cách *ghép* URL đều chạy. Chỉ còn rủi ro ở chỗ nào *phân tích* chuỗi URL — cần đội frontend xác nhận. |
| Ký chậm thêm vì chờ PUT | Trung bình | Đo ở bước ngày 1 chiều. Nếu chậm đáng kể thì chuyển sang ghi bất đồng bộ: `Store` chỉ ghi hàng đợi rồi trả ngay, để tiến trình nền đẩy lên — đường đọc đã sẵn sàng cho tình huống này nên chỉ là đổi một nhánh rẽ, không phải thiết kế lại. |
| Ổ đĩa vẫn đầy nếu S3 lỗi kéo dài | Cao | Đây là hệ quả không tránh được của yêu cầu số 6+7 (không được mất file). Giảm thiểu bằng cảnh báo sớm `alert.pendingMinutes` và trực theo dõi 48 giờ đầu. |
| CMC không hỗ trợ mã hoá lúc lưu (SSE-S3 trả `InvalidArgument`) | Trung bình | `fss.s3.sse` để trống. Dữ liệu vẫn được mã hoá **trên đường truyền** (HTTPS). Cần hỏi CMC xem có bật được mã hoá ở tầng hạ tầng của họ không; nếu yêu cầu tuân thủ bắt buộc mã hoá lúc lưu thì đây là khoảng trống phải ghi nhận. |
| Object key đụng nhau | Thấp | Tên tệp do FSS sinh bằng `Guid.NewGuid()`; thêm nữa key có cả ngày và thư mục lưu trữ. |

---

## 9. Kiểm thử đã chạy

### 9.1. Logic sinh và kiểm object key — 13/13 đạt

Biên dịch riêng `S3KeyBuilder` + `S3Setting` rồi chạy đối chiếu: khuôn key mặc định, `location` rỗng, `location` có dấu cách và ký tự lạ, chặn `../`, gộp dấu gạch chéo lặp, đổi qua lại key ↔ URL, và **URL `\Upload\…` cũ không bị nhận nhầm là URL S3**.

### 9.2. Vòng đời đầy đủ với S3 giả lập — 3 pha, 25/25 đạt

S3 giả lập kiểm `Content-MD5` phía máy chủ, path-style, PUT/GET/HEAD/DELETE.

| Pha | Kiểm | Kết quả |
|---|---|---|
| S3 bình thường | Đẩy lên thành công; URL trả về dạng `\S3\`; key đúng khuôn; xoá bản đĩa; đọc lại đúng nội dung; **SHA-256 trước và sau khi lên S3 trùng nhau**; hàng đợi rỗng; xoá object | Đạt |
| S3 không với tới | Báo chưa lên được; vẫn trả URL `\S3\`; **không xoá file trên đĩa**; ghi hàng đợi đúng đường dẫn và đúng lỗi; **vẫn đọc được file từ bản tạm trên đĩa** | Đạt |
| Khôi phục kết nối | Một lượt quét đẩy lên đúng 1 file; hàng đợi về rỗng; dọn bản đĩa; đọc lại từ S3 đúng nội dung | Đạt |

### 9.3. Chạy thật trên IIS Express với toàn bộ ngăn xếp HTTP — đạt

Dựng FSS.API lên IIS Express (`StorageMode = 3`, endpoint trỏ vào S3 giả lập), gọi bằng curl đúng như các client đang gọi:

| Phép thử | Kết quả |
|---|---|
| `POST /api/File/Upload` multipart, header `fss-client-code: EMR`, `fss-file-store-location: 20260911/BN0002` | 200, trả `\S3\emr\BV001\2026\09\11\20260911\BN0002\{guid}.pdf`; log ghi `bytes=49; sha256=96ff3c…` |
| Thư mục `\Upload` sau khi upload | **Rỗng** — bản trên đĩa đã được dọn |
| Object nằm đúng chỗ trên S3 | 200 |
| `GET /S3/{key}` (một dấu gạch) | 200, `content-type: application/pdf`, đúng nội dung |
| `GET //S3/{key}` (hai dấu gạch — **đúng cách thư viện client cũ ghép URL**) | 200, đúng nội dung |
| `POST /api/File/Download` với `ApiData = "\S3\…"` | 200, base64 khớp nguyên văn nội dung gốc |
| `POST /api/File/Delete` với `ApiData = "\S3\…"` | `Success: true`, object trên S3 trả 404 sau đó |
| `GET /S3/{key}` với key không tồn tại | 404 |
| `GET /S3/emr/../../../Web.config` | 403 (IIS chặn), và `S3KeyBuilder.Sanitize` chặn thêm một lớp |
| `GET /api/S3/Status` | 200, JSON tình trạng hàng đợi |

Đây là bằng chứng cho quyết định D3: **thư viện `Inventec.Fss.Client` cũ không cần sửa một dòng nào.**

### 9.4. Chạy thật trên hạ tầng CMC Telecom — 12/12 đạt (11/09/2026)

Endpoint `https://s3.hcm-5.cloud.cmctelecom.vn`, bucket `emr`. Đây là **Ceph RadosGW**, nhận ra qua định dạng `RequestId` (`tx0000…`) và `HostId` (`…-default-default`) trong XML lỗi.

| Phép thử | Kết quả |
|---|---|
| DNS + TLS | Phân giải về `202.134.23.230`, chứng chỉ hợp lệ (`ssl_verify_result = 0`) |
| `GET /` ẩn danh | 200, trả `ListAllMyBucketsResult` rỗng — đúng hành vi S3 |
| `GET /emr` ẩn danh | **403 `AccessDenied`** — bucket không public, đạt yêu cầu số 5 |
| Xác thực SigV4 với khoá được cấp | Thành công, `region = us-east-1`, `forcePathStyle = true` |
| Ghi → đối chiếu → đọc lại → xoá, trọn vòng | 12/12 đạt, gồm SHA-256 trước và sau khi lên S3 trùng nhau |
| Đọc ẩn danh chính object vừa ghi | **403** — xác nhận object cũng không public, không chỉ bucket |
| Dọn dẹp | Object thử đã xoá, bucket sạch |

**SSE-S3 không dùng được**: đặt `fss.s3.sse = AES256` thì PUT trả `InvalidArgument`. Đã để trống lại. Lần thử hỏng này tình cờ là một lượt diễn tập sự cố ngoài kế hoạch, và hệ thống xử sự đúng thiết kế: **file được giữ lại trên đĩa, vào hàng đợi, và vẫn đọc lại được bình thường**.

Ba giá trị đã kiểm chứng và đã ghi vào `Web.config`: `bucket = emr`, `serviceUrl = https://s3.hcm-5.cloud.cmctelecom.vn`, `region = us-east-1`, `forcePathStyle = true`, `sse` để trống.

### 9.5. Chưa kiểm

- File lớn > 100MB và ngưỡng chuyển sang multipart upload.
- Tải đồng thời nhiều lượt ký, và độ trễ thật mà một lượt PUT thêm vào quy trình ký.
- Bốn nhánh ký chạy thật qua EMR — mới chỉ kiểm ở tầng FSS.
- `Migrate` / `PurgeLocal` mới kiểm được ở mức mã nguồn, chưa chạy trên dữ liệu cũ thật.
- Quyền của tài khoản: mới chứng minh được có `GetObject`, `PutObject`, `DeleteObject`. Chưa kiểm `ListBucket`, và chưa xác nhận tài khoản **không** có các quyền thừa (`PutBucketAcl`, `PutBucketPolicy`, `DeleteBucket`).
