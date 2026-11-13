# Thiết kế API mới — EmrSign / PatientAddAndSignPdf

## Bệnh nhân/người nhà ký + đóng dấu lên OriginalVersion (server-side), tạo version mới

> **Trạng thái**: Thiết kế + triển khai. Behavior mới, **không sửa** luồng PatientSign/SignPdf hiện tại.
> Liên quan: [EmrSign_PatientSign_IntegrateSignPdf_AnalysisFlow.md](EmrSign_PatientSign_IntegrateSignPdf_AnalysisFlow.md)

---

## 1. Quyết định thiết kế (đã chốt)

| Mã | Quyết định |
|---|---|
| **D1** | Input: **SDO mới** `EmrSignPatientPdfSDO` **kế thừa `EmrSignHsmSDO`** + 3 field base64 OriginalVersion |
| **D2** | Nguồn file để đóng dấu: **`OriginalVersion` base64** do client gửi (không tải FSS) |
| **D3** | Endpoint mới: **`api/EmrSign/PatientAddAndSignPdf`** |
| **D4** | Số phận version cũ: **giữ** (không `DeleteVersion`) — như CreateAndSign/SignPdf |
| **D5** | Hỗ trợ **PDF + JSON + XML** — như CreateAndSign |
| **D6** | Ký offline (`isWait`): **có port** — như CreateAndSign/SignPdf |

**Nguyên tắc:** behavior mới **cô lập hoàn toàn**; `EmrSignByPatientBehaviorSDO` (PatientAddAndSign cũ) và `EmrSignHsmPdfBehaviorSDO` (SignPdfHsm) **không đổi**.

---

## 2. Thông tin endpoint

| Thuộc tính | Giá trị |
|---|---|
| HTTP Method | **POST** |
| URI | `api/EmrSign/PatientAddAndSignPdf` |
| Hằng URI | `EMR.URI.EmrSign.PATIENT_ADD_AND_SIGN_PDF` |
| Controller | `EmrSignController.PatientAddAndSignPdf` |
| Manager | `EmrSignManager.PatientSign` (dùng lại) |
| Input | `ApiParam<EmrSignPatientPdfSDO>` |
| Output | `ApiResultObject<EmrSignResultSDO>` |

---

## 3. Input — `EmrSignPatientPdfSDO : EmrSignHsmSDO`

Kế thừa toàn bộ field của `EmrSignHsmSDO` (`EmrDocumentId, EmrSignId, Description, CardCode, CmndNumber, ServiceCode, RelationName, RelationPeopleName, RelationId, RoomCode, RoomTypeCode, LinkCode, WorkingDepartmentName, PointSign, IsSignElectronic, IsSigning, IsFinishSign, SignedImageData...`) + bổ sung:

| Trường | Kiểu | Bắt buộc | Mô tả |
|---|---|---|---|
| `OriginalBase64Data` | `string` | **Có** | File gốc (PDF) base64 để đóng dấu |
| `OriginalBase64DataJson` | `string` | Không | File gốc JSON base64 (D5) |
| `OriginalBase64DataXml` | `string` | Không | File gốc XML base64 (D5) |

> Kế thừa `EmrSignHsmSDO` để: (1) tái dùng `EmrSignCheckVerifyPatient.Verify(..., EmrSignHsmSDO, ...)`; (2) port code từ SignPdf gần như verbatim vì mọi `entity.*` giữ nguyên; (3) factory dispatch theo `GetType()` (subclass ≠ base).

**Output** `EmrSignResultSDO { EMR_SIGN EmrSign; EMR_VERSION EmrVersion; }` (version = bản **mới** đã ký).

---

## 4. Luồng xử lý

```
POST api/EmrSign/PatientAddAndSignPdf  ApiParam<EmrSignPatientPdfSDO>
  → EmrSignController.PatientAddAndSignPdf
  → ManagerContainer(EmrSignManager, "PatientSign")
  → DocumentBusinessObject.PatientSign<EMR_SIGN>(data, ref result)
  → PatientSign.Execute<EMR_SIGN>()
  → EmrPatientSignBehaviorFactory.MakeIExecute(data)
        ├── data is EmrSignHsmSDO          → EmrSignByPatientBehaviorSDO         (CŨ, giữ nguyên)
        └── data is EmrSignPatientPdfSDO   → EmrSignByPatientPdfBehaviorSDO      (MỚI)   ← thêm
```

**`EmrSignByPatientPdfBehaviorSDO.Run()`:**
```
1. ValidData(entity)                 # EmrDocumentId>0, OriginalBase64Data không rỗng
2. Document: CheckVerifyId, OutSideTreatment.VerifyPatientSign, IsUnlock, IsNotFailed
3. Treatment: Id, IsUnlock, HasStore, ApprovalSign, ApprovalStore
4. GetListSign → listSign, oldSigned (người ký trước)
5. Xác định lượt ký (raw):
     - EmrSignId>0 → CheckVerifyId + CheckVerifyPatient
     - ValidSign: chưa có → tự tạo EMR_SIGN mới cho BN (raw.ID==0)   ← đặc trưng PatientSign
     - CheckVerify Loginname/IsUnlock/IsUnSigned/IsNoReject / (raw.ID>0 → NumOrderSign) / PatientAllowSign
     - LicenseCheck
6. BuildSourceStreams: Base64ToStream(OriginalBase64Data / Json / Xml)   ← D2
7. if (!IsSignElectronic || SignedImageData != null)
        ProcessHsmSign(...)   # nhánh BN: tra chứng thư → CKS/điện tử; offline→isWait   (port SignPdf)
        ProcessVersion(..., isWait)     # tạo EMR_VERSION mới (đã ký / chờ)
   else
        ProcessVersion(..., true)       # ký điện tử thuần: lưu bản gốc
8. ProcessSign(raw): VERSION_ID = version MỚI; raw.ID==0 → Create, else Update   ← C1/C3
9. ProcessOfflineSign (nếu isWait)      # D6
10. UpdateDocument (NEXT_SIGNER/SIGNERS/...)
11. ProcessContent (nếu MERGE_CODE)     # D5
12. SendEmail / SendNotification / SyncIntegrate / Sync EmrCloud
13. resultData = EmrSignResultSDO { EmrSign=raw, EmrVersion=version mới }
     # KHÔNG DeleteVersion  (D4)
```

---

## 5. Xử lý xung đột với luồng cũ (đã áp dụng)

| # | Vấn đề | Cách xử lý |
|---|---|---|
| C1 | `VERSION_ID` | Gắn vào version **mới tạo** (sau `ProcessVersion`) |
| C2 | Xóa version | **Không** gọi `DeleteVersion` (D4) → không mất dữ liệu |
| C3 | Create/Update `EMR_SIGN` | `raw.ID==0` → Create; ngược lại Update |
| C4 | `SignedImageData` | Không bắt buộc (cho phép ký bằng chứng thư) |
| C5 | Nguồn file | `OriginalVersion` base64 (D2), không tải FSS |

---

## 6. Danh sách file

| File | Loại |
|---|---|
| `EMR.SDO/EmrSignPatientPdfSDO.cs` | **Mới** (+ csproj) |
| `EMR.BusinessManager/DocumentBO/EmrSign/PatientSign/EmrSignByPatientPdfBehaviorSDO.cs` | **Mới** (+ csproj) |
| `EMR.BusinessManager/DocumentBO/EmrSign/PatientSign/EmrPatientSignBehaviorFactory.cs` | Sửa (thêm nhánh) |
| `EMR.API/Controllers/EmrSignController.cs` | Thêm action `PatientAddAndSignPdf` |
| `EMR.URI/EmrSign.cs` | Thêm hằng `PATIENT_ADD_AND_SIGN_PDF` |

---

## 7. Error/Message codes chính

| Code | Khi nào |
|---|---|
| `Common__ThieuThongTinBatBuoc` | Thiếu `EmrDocumentId` / `OriginalBase64Data` |
| `EmrSign__KySoThatBai` | Lỗi đóng dấu file |
| `EmrDocument__LuuFileThatBai` | Upload FSS thất bại |
| `EmrSign__KhongKetNoiDuocServerKyTuDongThucHienKyOffline` | HSM offline → ký chờ (isWait) |
| `EmrSign__NguoiKyDaKyVanBan` / `...DaTuChoiKyVanBan` / `...ChuaDenLuotKy` | Trạng thái lượt ký |

---

## 8. Test cases

- (a) Có `OriginalBase64Data`, BN có chứng thư → ký CKS, tạo version mới, `VERSION_ID` = version mới.
- (b) Không chứng thư + có `SignedImageData` → ký điện tử bằng ảnh.
- (c) `EmrSignId=0` (chưa có lượt) → tự tạo lượt ký rồi ký.
- (d) `IsSignElectronic=true` + không ảnh → nhánh else, lưu bản gốc.
- (e) HSM offline → `isWait`, tạo `EMR_OFFLINE_SIGN`, message offline.
- (f) Upload FSS lỗi → rollback toàn bộ.
- (g) Gọi `PatientAddAndSign` cũ (EmrSignHsmSDO) → hành vi **không đổi**.
