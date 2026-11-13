# Luồng phân tích — Bổ sung "đóng dấu lên OriginalVersion" vào PatientSign

## Module đích: `EMR.BusinessManager.DocumentBO.EmrSign.PatientSign`

> **Trạng thái**: Tài liệu thiết kế / luồng phân tích. **Chưa sửa code.** Dùng để duyệt trước khi triển khai.

---

## 1. Mục tiêu & phạm vi

Bổ sung khả năng: **khi client gửi kèm `OriginalVersion` (file gốc base64)**, module PatientSign sẽ **đóng dấu chữ ký bệnh nhân/người nhà lên file đó ở server** rồi **tạo `EMR_VERSION` mới**, thay vì chỉ ghi nhận lượt ký như hiện tại.

**Ràng buộc bắt buộc:** tách nhánh rõ ràng — luồng PatientSign hiện hành **không được thay đổi hành vi** khi client **không** gửi `OriginalVersion`.

Ngoài phạm vi (không làm lần này): nhánh "ký điện tử thuần không ảnh" (else của CreateAndSign), luồng USB/SIM-CA.

---

## 2. Hiện trạng — PatientSign làm gì hôm nay

File: [EmrSignByPatientBehaviorSDO.cs](EMR.BusinessManager/DocumentBO/EmrSign/PatientSign/EmrSignByPatientBehaviorSDO.cs)

| Đặc điểm | Hiện tại |
|---|---|
| Input | `EmrSignHsmSDO` |
| `SignedImageData` | **Bắt buộc** ([ValidData line 324](EMR.BusinessManager/DocumentBO/EmrSign/PatientSign/EmrSignByPatientBehaviorSDO.cs#L324)) |
| Đóng dấu PDF ở server | **KHÔNG** — `ProcessSign` chỉ set field + Create/Update `EMR_SIGN` ([line 209](EMR.BusinessManager/DocumentBO/EmrSign/PatientSign/EmrSignByPatientBehaviorSDO.cs#L209)) |
| Tạo `EMR_VERSION` mới | **KHÔNG** — gắn `VERSION_ID` vào **version mới nhất chưa xóa** đã có ([ValidData line 275](EMR.BusinessManager/DocumentBO/EmrSign/PatientSign/EmrSignByPatientBehaviorSDO.cs#L275)) |
| Gọi HSM / chứng thư | **KHÔNG** |
| Cuối luồng | `DeleteVersion(this.recentVersion)` ([line 145](EMR.BusinessManager/DocumentBO/EmrSign/PatientSign/EmrSignByPatientBehaviorSDO.cs#L145)) |

**Tóm tắt luồng hiện tại (`Run()` line 85–157):**
```
ValidData(entity)                              # EmrDocumentId>0, SignedImageData != null
→ CheckVerifyId (document) + OutSideTreatment + IsUnlock + IsNotFailed
→ CheckVerify treatment (Id, IsUnlock, HasStore, ApprovalSign, ApprovalStore)
→ ValidData(document, ...) → chọn recentVersion (version mới nhất chưa xóa)
→ (nếu EmrSignId>0) CheckVerifyId + CheckVerifyPatient
→ ValidSign → chưa có lượt ký thì tạo EMR_SIGN mới cho BN
→ CheckVerify Loginname / IsUnlock / IsUnSigned / IsNoReject / (NumOrderSign) / PatientAllowSign
→ ProcessSign(raw, document)      # set VERSION_ID = recentVersion.ID, ghi nhận, KHÔNG stamp
→ UpdateDocument
→ SendEmail / SendNotification / SyncIntegrate
→ DeleteVersion(recentVersion)
```

> ⚠️ **Điểm nhạy cảm cần cô lập:** luồng hiện tại gắn lượt ký vào `recentVersion` **có sẵn** và gọi `DeleteVersion(recentVersion)`. Nhánh mới sẽ **tự tạo version ký mới**; tuyệt đối không để nhánh mới đi vào `DeleteVersion` với version vừa tạo.

---

## 3. Module tham chiếu — đã có sẵn logic đóng dấu

File: [EmrSignHsmPdfBehaviorSDO.cs](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs) (API `SignPdfHsm`)

Module này **đã** làm gần đúng thứ ta cần: đóng dấu server-side + tạo `EMR_VERSION` + có nhánh bệnh nhân ký (`isSignPatient`, tra `EMR_PATIENT_CERTIFICATE`). Điểm **khác biệt duy nhất về nguồn file**:

| | SignPdfHsm (tham chiếu) | PatientSign + OriginalVersion (đích) |
|---|---|---|
| Nguồn file để đóng dấu | **Tải version hiện có từ FSS** ([ValidData line 290/336](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L290)) | **`OriginalVersion.Base64*` do client gửi** (giống CreateAndSign) |
| Đóng dấu | `ProcessHsmSign` → `Signfile` ([line 378/959](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L378)) | **tái sử dụng nguyên tắc này** |
| Tạo version | `ProcessVersion` → `EMR_VERSION` ([line 1034](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L1034)) | **tái sử dụng nguyên tắc này** |
| Nhánh rẽ | `if (!IsSignElectronic || SignedImageData != null)` ([line 189](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L189)) | giữ nguyên trong nhánh mới |

**Kết luận thiết kế:** nhánh mới của PatientSign = "SignPdfHsm nhưng nguồn file lấy từ `OriginalVersion` thay vì tải FSS". Nghĩa là chỉ cần thay bước **lấy stream nguồn**.

---

## 4. Nguyên tắc tách nhánh (cốt lõi)

**Cờ kích hoạt** nhánh mới = **có `OriginalVersion` (Base64Data không rỗng)** trong input.

```
                 ┌─────────────────────────────┐
                 │  Input PatientSign           │
                 └──────────────┬──────────────┘
                                │
              OriginalVersion.Base64Data rỗng?
                    │                     │
              CÓ rỗng                KHÔNG rỗng
                    │                     │
                    ▼                     ▼
      ┌───────────────────────┐  ┌──────────────────────────────────┐
      │ LUỒNG CŨ (giữ nguyên) │  │ LUỒNG MỚI: stamp OriginalVersion  │
      │ EmrSignByPatient       │  │ (đóng dấu + tạo EMR_VERSION mới)  │
      │ BehaviorSDO — 0 đổi    │  │                                  │
      └───────────────────────┘  └──────────────────────────────────┘
```

Bảng đối chiếu hành vi:

| Bước | Luồng CŨ | Luồng MỚI (OriginalVersion) |
|---|---|---|
| Nguồn file | version hiện có (không đọc file) | `OriginalVersion.Base64*` |
| Đóng dấu server | không | **có** (`Signfile`) |
| Tạo `EMR_VERSION` | không | **có** (file đã ký) |
| `EMR_SIGN.VERSION_ID` | = recentVersion (cũ) | = version **mới tạo** |
| `SignedImageData` | bắt buộc | **tùy chọn** (có cert thì ký số; có ảnh thì ký điện tử) |
| `DeleteVersion` | có (recentVersion) | **KHÔNG** gọi trên version mới |
| Kết quả trả | `EmrSignResultSDO{EmrSign, EmrVersion=recentVersion}` | `EmrSignResultSDO{EmrSign, EmrVersion=version mới}` |

---

## 5. Thay đổi Input model — 3 phương án (cần chọn)

`OriginalVersion` trong CreateAndSign có kiểu `EMR.TDO.VersionTDO`. **Nhưng `EMR.SDO` hiện KHÔNG tham chiếu `EMR.TDO`** (chỉ tham chiếu `EMR.EFMODEL` — xem `EMR.SDO.csproj`). Do đó không thể bê thẳng `VersionTDO` vào `EmrSignHsmSDO` mà không thêm dependency.

| Phương án | Mô tả | Ưu | Nhược |
|---|---|---|---|
| **A. (Khuyến nghị)** Thêm SDO mới `EmrSignPatientOriginalSDO` | Kế thừa/độc lập, chứa: `EmrDocumentId, EmrSignId, Description, CardCode, CmndNumber, RelationName, RelationPeopleName, RelationId, PointSign, SignedImageData` + `OriginalBase64Data / OriginalBase64DataJson / OriginalBase64DataXml` | Tách hẳn input, factory dispatch sạch, **không đụng** `EmrSignHsmSDO` đang dùng chung nhiều nơi | Thêm 1 type + 1 nhánh factory |
| B. Thêm field vào `EmrSignHsmSDO` | Thêm 3 string `OriginalBase64*` (nullable) | Ít file | `EmrSignHsmSDO` dùng chung (SignPdfHsm, CreateAndSign...) → tăng bề mặt rủi ro |
| C. Thêm field kiểu `VersionTDO` | Như CreateAndSign | Đồng nhất TDO | Tạo dependency `EMR.SDO → EMR.TDO` (không nên) |

> **Ghi chú:** dùng 3 field `string` base64 (không phải `VersionTDO`) để **không** tạo dependency chéo project. `FileType` **không cần** thêm — suy ra từ `document.DOCUMENT_FILE_TYPE` như `ProcessVersion` của SignPdf.

**Khuyến nghị: Phương án A** — tách input + tách behavior là cách "chống lỗi luồng hiện tại" mạnh nhất.

---

## 6. Kiến trúc tách nhánh — 2 lựa chọn triển khai

### 6.1. (Khuyến nghị) Behavior riêng + Factory dispatch

```
EmrPatientSignBehaviorFactory.MakeIExecute(data)      [PatientSign/EmrPatientSignBehaviorFactory.cs]
  ├── data is EmrSignHsmSDO                → EmrSignByPatientBehaviorSDO         (LUỒNG CŨ, 0 đổi)
  └── data is EmrSignPatientOriginalSDO    → EmrSignByPatientOriginalBehaviorSDO (LUỒNG MỚI)   ← thêm
```
- Ưu: hai luồng **cô lập hoàn toàn**, không chung field/method → gần như không thể phá luồng cũ.
- Cần: controller/manager cho phép truyền type mới (xem mục 8).

### 6.2. (Thay thế) Cùng SDO, rẽ nhánh trong `Run()`

Nếu buộc giữ 1 endpoint/1 input: thêm ở đầu `Run()`:
```csharp
if (!string.IsNullOrWhiteSpace(this.entity.OriginalBase64Data))
    return this.RunWithOriginalVersion();   // method mới, tách riêng
// ... else giữ nguyên toàn bộ code cũ
```
- Ưu: 1 endpoint.
- Nhược: chung class/field → phải cẩn thận `recentVersion`, `DeleteVersion`, `ValidData(EmrSignHsmSDO)` (đang throw khi thiếu image).

---

## 7. Chi tiết nhánh MỚI (RunWithOriginalVersion)

Tái sử dụng nguyên tắc từ `EmrSignHsmPdfBehaviorSDO`, **chỉ đổi bước lấy nguồn**:

```
1. ValidData:
     - EmrDocumentId > 0
     - OriginalBase64Data không rỗng           ← điều kiện nhánh mới
     - (SignedImageData: KHÔNG bắt buộc)
2. CheckVerifyId(document) + Treatment(Id, IsUnlock, HasStore, ApprovalSign, ApprovalStore)
     + Document IsUnlock / IsNotFailed
3. Xác định lượt ký (raw):
     - EmrSignId > 0 → CheckVerifyId + CheckVerifyPatient
     - chưa có → tạo EMR_SIGN mới cho BN (như ValidSign hiện tại)
     - CheckVerify Loginname / IsUnlock / IsUnSigned / IsNoReject / PatientAllowSign
4. LẤY NGUỒN (điểm KHÁC BIỆT):
     oldStream    = ConvertUtil.Base64ToStream(entity.OriginalBase64Data)
     oldStreamJson= ConvertUtil.Base64ToStream(entity.OriginalBase64DataJson)   (nếu có)
     oldStreamXml = ConvertUtil.Base64ToStream(entity.OriginalBase64DataXml)    (nếu có)
     # KHÔNG tải version từ FSS
5. ProcessHsmSign (port từ SignPdf, nhánh isSignPatient):
     - dựng DisplayConfig từ PointSign + EmrSignCFG fallback
     - tra EMR_PATIENT_CERTIFICATE theo CmndNumber:
         · có cert hợp lệ  → ký số CMC (isSignElectronic=false)
         · không cert nhưng có SignedImageData → ký điện tử (isSignElectronic=true, BImage=SignedImageData)
     - áp PATIENT_SIGNATURE_DISPLAY_TYPE của document
     - resultStream = Signfile(oldStream, document.DOCUMENT_FILE_TYPE, cert, displayConfig, ...)
     - (offline: nếu CheckSignOffline → isWait=true)
6. ProcessVersion (port từ SignPdf):
     - isWait=false → upload resultStream (VERSION_SIGN) → tạo EMR_VERSION mới → recentVersion
     - isWait=true  → upload oldStream (chưa ký) + tạo EMR_OFFLINE_SIGN
7. ProcessSign:
     - raw.VERSION_ID = recentVersion.ID (MỚI)
     - IS_SIGNING = null (BN ký 1 lần), IS_SIGN_ELECTRONIC, tọa độ, IS_SIGN_BOARD nếu có image
     - Create/Update EMR_SIGN
8. UpdateDocument (NEXT_SIGNER/SIGNERS/...), ProcessContent (nếu MERGE_CODE)
9. SendEmail / SendNotification / SyncIntegrate / Sync EmrCloud
10. resultData = EmrSignResultSDO { EmrSign = raw, EmrVersion = recentVersion (mới) }
     # KHÔNG gọi DeleteVersion trên version mới
```

**Method dự kiến (port có chỉnh nguồn):**
- `ValidData(...)` — bỏ bước tải FSS, thay bằng `Base64ToStream(OriginalBase64*)`.
- `ProcessHsmSign(...)` — bê nguyên nhánh `isSignPatient` từ [SignPdf line 378](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L378).
- `Signfile(...)` — bê nguyên [SignPdf line 959](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L959).
- `ProcessVersion(...)` — bê nguyên [SignPdf line 1034](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L1034).
- `ProcessSign / ProcessOfflineSign / UpdateDocument / ProcessContent / SendEmail / SendNotification / SyncIntegrate / RollbackData` — bê nguyên.

---

## 8. Điểm chèn code cụ thể

| File | Thay đổi | Ghi chú |
|---|---|---|
| `EMR.SDO/EmrSignPatientOriginalSDO.cs` | **Tạo mới** (PA-A) | + đăng ký `<Compile>` vào `EMR.SDO.csproj` |
| `PatientSign/EmrSignByPatientOriginalBehaviorSDO.cs` | **Tạo mới** | port từ SignPdf, đổi nguồn sang OriginalVersion; + `<Compile>` vào `EMR.BusinessManager.csproj` |
| [EmrPatientSignBehaviorFactory.cs](EMR.BusinessManager/DocumentBO/EmrSign/PatientSign/EmrPatientSignBehaviorFactory.cs) | Thêm nhánh `else if (data is EmrSignPatientOriginalSDO)` | Giữ nguyên nhánh `EmrSignHsmSDO` |
| [EmrSignByPatientBehaviorSDO.cs](EMR.BusinessManager/DocumentBO/EmrSign/PatientSign/EmrSignByPatientBehaviorSDO.cs) | **KHÔNG sửa** | Đây là điều kiện "không phá luồng cũ" |
| `EMR.API/Controllers/EmrSignController.cs` | Thêm action mới (vd `PatientAddAndSignOriginal`) hoặc mở rộng input | Xem quyết định D3 |
| `PatientSign.cs` (dispatcher) [line 21](EMR.BusinessManager/DocumentBO/PatientSign.cs#L21) | Đảm bảo `TypeCollection.EmrSign.Contains(typeof(T))` vẫn đúng | dùng chung IExecute |
| `EMR.URI/EmrSign.cs` | Thêm hằng URI nếu tạo action mới | |

---

## 9. Rollback & tài nguyên

- Nhánh mới giữ đúng pattern rollback của SignPdf: mọi `CreateBehavior` (`EMR_VERSION`, `EMR_SIGN`, `EMR_OFFLINE_SIGN`, `EMR_DOCUMENT_CONTENT`) lưu vào field `IExecute` và rollback trong `catch → RollbackData()`.
- Stream: `Base64ToStream` + các `MemoryStream` kết quả cần `Position=0` trước khi upload/copy (theo đúng SignPdf). Cân nhắc `using`/dispose để tránh rò rỉ.
- **Không** gọi `DeleteOldVersionProcessor` trên version vừa tạo (khác biệt then chốt với luồng cũ).

---

## 10. Ma trận rủi ro với luồng hiện tại & cách phòng tránh

| Rủi ro | Nguyên nhân | Phòng tránh |
|---|---|---|
| Phá luồng PatientSign cũ | Sửa chung class/field | **PA-A**: behavior + SDO riêng, không đụng file cũ |
| Xóa nhầm version vừa ký | Tái dùng `DeleteVersion(recentVersion)` | Nhánh mới **không** gọi `DeleteVersion` |
| `ValidData` cũ throw khi thiếu image | `SignedImageData` bắt buộc ở luồng cũ | Nhánh mới có `ValidData` riêng, image **tùy chọn** |
| Dependency chéo project | `VersionTDO` từ EMR.TDO | Dùng 3 field `string` base64 trong EMR.SDO |
| Sai thứ tự ký song song/tuần tự | Khác cấu hình `IS_SIGN_PARALLEL` | Giữ nguyên `NumOrderSign`/`PatientAllowSign` như tham chiếu |
| Ký offline không nhất quán | HSM mất kết nối | Port đúng `isWait` + `EMR_OFFLINE_SIGN` từ SignPdf |

---

## 11. Checklist triển khai (khi được duyệt)

- [ ] Tạo `EmrSignPatientOriginalSDO` (+ csproj) — chốt tên field base64.
- [ ] Tạo `EmrSignByPatientOriginalBehaviorSDO` (+ csproj), port từ SignPdf, đổi nguồn.
- [ ] Sửa `EmrPatientSignBehaviorFactory` thêm nhánh dispatch.
- [ ] Thêm action controller + hằng URI (nếu chọn endpoint mới).
- [ ] Build `EMR.SDO` → `EMR.BusinessManager` → `EMR.API`.
- [ ] Test: (a) không OriginalVersion → luồng cũ y hệt; (b) có OriginalVersion + BN có cert; (c) + BN không cert có ảnh; (d) offline; (e) rollback khi upload FSS lỗi.

---

## 12. Quyết định còn mở (cần bạn chốt)

- **D1. Input model**: PA-A (SDO mới) / PA-B (thêm field vào `EmrSignHsmSDO`) / PA-C (VersionTDO). → *Khuyến nghị A.*
- **D2. Tách behavior** (mục 6.1) hay **rẽ nhánh trong Run()** (mục 6.2)? → *Khuyến nghị 6.1.*
- **D3. Endpoint**: action mới (`api/EmrSign/PatientAddAndSignOriginal`) hay tái dùng `PatientAddAndSign` và tự nhận biết OriginalVersion? → *Khuyến nghị action mới cho rõ ràng.*
- **D4. Có cần hỗ trợ JSON/XML** (`OriginalBase64DataJson/Xml`) ngay không, hay chỉ PDF ở bước 1?
- **D5. Ký offline (isWait)**: có port luôn không, hay chặn (chỉ cho ký khi HSM online) ở nhánh mới?
```
