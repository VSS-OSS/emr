# Luồng phân tích — Tích hợp nghiệp vụ đóng dấu (SignPdf) vào PatientSign

## Module đích: `EMR.BusinessManager.DocumentBO.EmrSign.PatientSign`
## Module nguồn (khuôn mẫu): `EMR.BusinessManager.DocumentBO.EmrSign.SignPdf`

> **Trạng thái**: Tài liệu thiết kế / luồng phân tích. **Chưa sửa code.** Duyệt trước khi triển khai.
> Liên quan: [EmrSign_PatientSign_API.md](EmrSign_PatientSign_API.md), [EmrSign_PatientSign_OriginalVersion_AnalysisFlow.md](EmrSign_PatientSign_OriginalVersion_AnalysisFlow.md)

---

## 1. Mục tiêu

Đưa **nghiệp vụ đóng dấu chữ ký server-side** của `EmrSignHsmPdfBehaviorSDO` (SignPdf) vào PatientSign, để `PatientAddAndSign`:
- **Thực sự đóng dấu** chữ ký bệnh nhân/người nhà lên file (CKS chứng thư số **hoặc** ký điện tử bằng ảnh),
- **Tạo `EMR_VERSION` mới** cho bản đã ký,
- Vẫn giữ đặc trưng riêng: **tự tạo lượt ký** cho bệnh nhân nếu chưa thiết lập (`ValidSign`),
- **Không phá** hành vi luồng PatientSign hiện tại.

---

## 2. So sánh năng lực — PatientSign hiện tại ↔ SignPdf

| Bước nghiệp vụ | PatientSign hiện tại ([EmrSignByPatientBehaviorSDO](EMR.BusinessManager/DocumentBO/EmrSign/PatientSign/EmrSignByPatientBehaviorSDO.cs)) | SignPdf ([EmrSignHsmPdfBehaviorSDO](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs)) |
|---|---|---|
| Tự tạo lượt ký (add) | **CÓ** — `ValidSign` ([line 167](EMR.BusinessManager/DocumentBO/EmrSign/PatientSign/EmrSignByPatientBehaviorSDO.cs#L167)) | Không (bắt buộc `EmrSignId`) |
| Tải file nguồn để ký | Không tải | **CÓ** — `ValidData` tải FSS ([line 290/336](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L290)) |
| Đóng dấu PDF (`Signfile`) | **KHÔNG** | **CÓ** ([line 959](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L959)) |
| Tra chứng thư BN (`EMR_PATIENT_CERTIFICATE`) | Không | **CÓ** ([line 664/706](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L664)) |
| Kết nối HSM / ký offline (`isWait`) | Không | **CÓ** ([line 778–816](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L778)) |
| Tạo `EMR_VERSION` mới | Không (gắn vào version cũ) | **CÓ** ([line 1034](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L1034)) |
| `EMR_OFFLINE_SIGN` | Không | **CÓ** ([line 1214](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L1214)) |
| `EMR_DOCUMENT_CONTENT` (MERGE) | Không | **CÓ** — `ProcessContentEdit` ([line 228](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L228)) |
| Ghi nhận lượt ký | `ProcessSign` **Create hoặc Update** | `ProcessSign` **chỉ Update** ([line 1144](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L1144)) |
| `SignedImageData` | **Bắt buộc** ([line 324](EMR.BusinessManager/DocumentBO/EmrSign/PatientSign/EmrSignByPatientBehaviorSDO.cs#L324)) | Tùy chọn |
| Cuối luồng | `DeleteVersion(recentVersion)` ([line 145](EMR.BusinessManager/DocumentBO/EmrSign/PatientSign/EmrSignByPatientBehaviorSDO.cs#L145)) | `DeleteVersion` **bị comment** ([line 211](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L211)) |

**Đọc bảng:** PatientSign = SignPdf **thiếu toàn bộ khối đóng dấu**, nhưng **có thêm** khả năng tự tạo lượt ký. Tích hợp = ghép "khối đóng dấu của SignPdf" vào "khung add-turn của PatientSign".

---

## 3. Ba nhóm cần xử lý

### 3.1. GIỮ NGUYÊN (đặc trưng PatientSign)
- `ValidSign` — tự tạo `EMR_SIGN` cho BN khi chưa có lượt ký ([line 167](EMR.BusinessManager/DocumentBO/EmrSign/PatientSign/EmrSignByPatientBehaviorSDO.cs#L167)).
- Chuỗi check bệnh nhân: `Loginname / IsUnlock / IsUnSigned / IsNoReject / PatientAllowSign`.
- `ProcessSign` phân biệt **Create** (lượt ký mới, `raw.ID == 0`) vs **Update** (đã có).

### 3.2. THÊM MỚI (port từ SignPdf, gần như nguyên bản)
- `ProcessHsmSign` — **chỉ nhánh `signerHsm == null` (bệnh nhân)** ([line 629–738](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L629)) + khối certificate/offline ([line 775–893](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L775)) + `Signfile` ([line 920–936](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L920)). Bỏ nhánh bác sĩ (không cần).
- `Signfile` ([line 959](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L959)) — nguyên bản.
- `ProcessVersion` ([line 1034](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L1034)) — nguyên bản (tạo version mới).
- `ProcessOfflineSign` ([line 1214](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L1214)), `ProcessContent` ([line 228](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L228)) — nguyên bản.
- Lấy file nguồn: tải từ FSS version mới nhất chưa xóa (logic `ValidData` [line 275–367](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L275)).

### 3.3. HÒA GIẢI XUNG ĐỘT (điểm dễ gây lỗi — cần quyết định rõ)

| # | Xung đột | PatientSign cũ | SignPdf | Đề xuất khi tích hợp |
|---|---|---|---|---|
| C1 | `VERSION_ID` của lượt ký | = version cũ (recentVersion) | = version **mới tạo** | Gắn = **version mới tạo** (bản đã ký) |
| C2 | Xóa version | `DeleteVersion(recentVersion)` | comment | Xóa **version nguồn cũ** (giống CreateAndSign), **KHÔNG** xóa version vừa tạo |
| C3 | Create/Update EMR_SIGN | cả hai | chỉ Update | Giữ **cả hai** (theo `ValidSign`) |
| C4 | `SignedImageData` | bắt buộc | tùy chọn | Bỏ ràng buộc bắt buộc để hỗ trợ ký CKS chứng thư |
| C5 | Nguồn file | không tải | tải FSS | Tải FSS **hoặc** nhận `OriginalVersion` (xem D2) |

---

## 4. Luồng tích hợp đề xuất (Run mới)

```
1. ValidData(entity)                          # EmrDocumentId > 0  (KHÔNG bắt buộc SignedImageData nữa — C4)
2. CheckVerify document (Id, OutSideTreatment, IsUnlock, IsNotFailed)
3. CheckVerify treatment (Id, IsUnlock, HasStore, ApprovalSign, ApprovalStore)
4. Chọn nguồn + version:
     - listSign, oldSigned
     - recentVersionOld = version mới nhất chưa xóa (IS_DELETE != 1)
     - oldVerStream = tải FSS(recentVersionOld.URL) [+ JSON/XML]    # C5 (mặc định)
5. Xác định lượt ký (raw)  ← GIỮ của PatientSign
     - EmrSignId > 0 → CheckVerifyId + CheckVerifyPatient
     - chưa có → ValidSign tạo EMR_SIGN mới cho BN (raw.ID == 0)
     - CheckVerify Loginname/IsUnlock/IsUnSigned/IsNoReject/(NumOrderSign)/PatientAllowSign
6. Rẽ nhánh (port nguyên từ SignPdf):
     if (!entity.IsSignElectronic || entity.SignedImageData != null)
         ProcessHsmSign(...)  # nhánh isSignPatient: tra cert → CKS/điện tử; offline→isWait
         ProcessVersion(..., isWait)      # tạo EMR_VERSION mới (đã ký hoặc chờ)
     else
         ProcessVersion(..., true)        # ký điện tử thuần: lưu bản gốc
7. ProcessSign(raw, ...)  ← GIỮ Create/Update của PatientSign
     - raw.VERSION_ID = recentVersion (MỚI)       # C1
     - IS_SIGNING=null (BN 1 lần), IS_SIGN_ELECTRONIC, tọa độ, IS_SIGN_BOARD nếu có ảnh
     - raw.ID == 0 → CreateBehavior ; else UpdateBehavior     # C3
8. ProcessOfflineSign (nếu isWait)   ← THÊM
9. UpdateDocument (NEXT_SIGNER/SIGNERS/...)
10. ProcessContent (nếu MERGE_CODE)  ← THÊM
11. SendEmail / SendNotification / SyncIntegrate / Sync EmrCloud
12. DeleteVersion(recentVersionOld)   # C2: chỉ xóa nguồn CŨ, KHÔNG xóa version mới
13. resultData = EmrSignResultSDO { EmrSign = raw, EmrVersion = recentVersion (mới) }
```

---

## 5. Chiến lược tách nhánh (chống phá luồng cũ) — 3 lựa chọn

| PA | Cách làm | Ưu | Nhược |
|---|---|---|---|
| **A. (Khuyến nghị) Behavior mới song song** | Tạo `EmrSignByPatientSignPdfBehaviorSDO` (add-turn + đóng dấu). Factory dispatch bằng **input mới** hoặc **action mới**. Giữ `EmrSignByPatientBehaviorSDO` nguyên vẹn. | Cô lập tuyệt đối, rollback-friendly, dễ chạy song song để so sánh | Trùng lặp một phần code khung |
| B. Rẽ nhánh trong `Run()` cùng class | Đầu `Run()`: `if (cần đóng dấu) return RunWithStamp();` | 1 endpoint | Chung field (`recentVersion`, `DeleteVersion`) → dễ lẫn C1/C2 |
| C. Thay thẳng luồng cũ | Sửa `EmrSignByPatientBehaviorSDO` để đóng dấu | Không trùng code | **Rủi ro cao nhất**, đổi hành vi endpoint đang chạy |

> Khuyến nghị **PA-A**: an toàn nhất cho "không phá luồng hiện tại". Nếu nghiệp vụ yêu cầu `PatientAddAndSign` **luôn** đóng dấu (bỏ hành vi cũ), cân nhắc PA-C nhưng phải có kế hoạch test/rollback rõ.

---

## 6. Điểm chèn code (theo PA-A)

| File | Thay đổi |
|---|---|
| `PatientSign/EmrSignByPatientSignPdfBehaviorSDO.cs` | **Tạo mới**: khung add-turn (từ PatientSign) + `ProcessHsmSign/Signfile/ProcessVersion/ProcessOfflineSign/ProcessContent` (từ SignPdf). + `<Compile>` vào csproj |
| [EmrPatientSignBehaviorFactory.cs](EMR.BusinessManager/DocumentBO/EmrSign/PatientSign/EmrPatientSignBehaviorFactory.cs) | Thêm nhánh dispatch tới behavior mới (theo input/flag mới) |
| [EmrSignByPatientBehaviorSDO.cs](EMR.BusinessManager/DocumentBO/EmrSign/PatientSign/EmrSignByPatientBehaviorSDO.cs) | **KHÔNG sửa** |
| `EMR.API/Controllers/EmrSignController.cs` | Thêm action (vd `PatientAddAndSignPdf`) nếu chọn endpoint riêng |
| `EMR.URI/EmrSign.cs` | Thêm hằng URI nếu có action mới |

---

## 7. Ma trận rủi ro

| Rủi ro | Nguyên nhân | Phòng tránh |
|---|---|---|
| Xóa nhầm version vừa ký | Tái dùng `DeleteVersion` sai đối tượng (C2) | Chỉ `DeleteVersion(recentVersionOld)`; tuyệt đối không xóa `recentVersion` mới |
| Lượt ký trỏ version sai | C1 | `raw.VERSION_ID = recentVersion (mới)` sau `ProcessVersion` |
| Vỡ luồng cũ | Sửa class dùng chung | PA-A: behavior + input riêng |
| Tải file FSS thất bại (Not Found) | Version cũ đã bị xóa vật lý | Chỉ lấy version `IS_DELETE != 1` (đúng logic SignPdf) |
| Ký offline không nhất quán | HSM mất kết nối | Port đủ 3 điều kiện `isWait` ([SignPdf line 797–816](EMR.BusinessManager/DocumentBO/EmrSign/SignPdf/EmrSignHsmPdfBehaviorSDO.cs#L797)) + `EMR_OFFLINE_SIGN` |
| Rollback thiếu | Nhiều lệnh Create/Update | Lưu mọi `IExecute` + `RollbackData()` trong `catch` |
| Sai định danh BN | Thiếu thẻ/CMND/quan hệ | Giữ `EmrSignCheckVerifyPatient` |

---

## 8. Checklist triển khai (khi duyệt)

- [ ] Chốt nguồn file (D2) và input (D1).
- [ ] Tạo behavior mới, port khối đóng dấu từ SignPdf, ghép add-turn từ PatientSign.
- [ ] Xử lý C1–C5 đúng như mục 4.
- [ ] Factory dispatch + (tùy chọn) action/URI mới.
- [ ] Build `EMR.SDO`(nếu thêm input) → `EMR.BusinessManager` → `EMR.API`.
- [ ] Test: (a) luồng PatientSign cũ **không đổi**; (b) BN có chứng thư → ký CKS + version mới; (c) BN không chứng thư + có ảnh → ký điện tử; (d) chưa có lượt ký → tự tạo rồi ký; (e) HSM offline → `isWait` + `EMR_OFFLINE_SIGN`; (f) rollback khi upload FSS lỗi; (g) version cũ được dọn, version mới còn.

---

## 9. Quyết định còn mở (cần chốt)

- **D1. Input**: dùng lại `EmrSignHsmSDO` (đã đủ field: `PointSign, CmndNumber, CardCode, LinkCode, RelationName, SignedImageData...`) hay tạo SDO mới? → *Khuyến nghị dùng lại `EmrSignHsmSDO` vì đã đủ; tách bằng action/behavior.*
- **D2. Nguồn file để đóng dấu**:
  - (a) **Tải version hiện có từ FSS** — đúng "nghiệp vụ SignPdf", client không phải gửi file. *(Khuyến nghị)*
  - (b) **`OriginalVersion` base64 client gửi** — như CreateAndSign / tài liệu trước.
  - (c) Hỗ trợ cả hai (có OriginalVersion thì ưu tiên, không thì tải FSS).
- **D3. Endpoint**: action mới `PatientAddAndSignPdf` hay tái dùng `PatientAddAndSign` (đổi hành vi)? → *Khuyến nghị action mới để chạy song song, không phá cũ.*
- **D4. Số phận version nguồn cũ**: `DeleteOldVersionProcessor` (xóa file cũ) hay giữ lịch sử? → *Khuyến nghị theo SignPdf: giữ (DeleteVersion đang comment), tránh mất dữ liệu.*
- **D5. JSON/XML**: hỗ trợ ký JSON/XML ngay hay chỉ PDF ở bước 1?
- **D6. Offline (isWait)**: port luôn hay chặn (chỉ cho ký khi HSM online) ở luồng BN?
```
