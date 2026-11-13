# Tài liệu API — EmrDocumentType / GetAll

## Lấy toàn bộ danh mục loại tài liệu (đầu vào rỗng, đầu ra PascalCase)

---

## 1. Mục đích

Trả về **toàn bộ danh mục loại tài liệu đang hoạt động** (`EMR_DOCUMENT_TYPE`) dưới dạng
DTO với tên trường **PascalCase** (`Id`, `DocumentTypeCode`, `DocumentTypeName`...), phục vụ
việc đổ danh mục ra combobox / dropdown ở phía client mà không cần truyền tham số lọc.

Khác với API `Get` (trả `List<EMR_DOCUMENT_TYPE>` nguyên bản UPPER_SNAKE_CASE, có filter/phân trang),
API `GetAll`:

- **Đầu vào rỗng** — không cần query string, không cần body.
- **Đầu ra** — `List<DocumentTypeTDO>`, tên trường đã chuyển sang PascalCase.
- **Phạm vi dữ liệu** — chỉ bản ghi **đang hoạt động**: `IS_DELETE != 1` **và** `IS_ACTIVE = 1`.

---

## 2. Thông tin endpoint

| Thuộc tính | Giá trị |
|---|---|
| HTTP Method | **GET** |
| URI | `api/EmrDocumentType/GetAll` |
| Tham số đầu vào | **Không** |
| Kiểu trả về | `ApiResultObject<List<DocumentTypeTDO>>` |

---

## 3. Request

```
GET api/EmrDocumentType/GetAll
```
param:
{"ApiData": ""} -> base64 eyJBcGlEYXRhIjogIiJ9
VD:
curl --location 'https://emrtest.onelink.vn:8443/api/EmrDocumentType/GetAll?param=eyJBcGlEYXRhIjogIiJ9'

---

## 4. Response

### 4.1. Cấu trúc `DocumentTypeTDO`

(`DocumentTypeTDO`) | Kiểu |
`Id` | `long` | ID
`CreateTime` | `long?` |
`ModifyTime` | `long?` |
`Creator` | `string` |
`Modifier` | `string` |
`AppCreator` | `string` |
`AppModifier` | `string` |
`IsActive` | `short?` |
`IsDelete` | `short?` |
`GroupCode` | `string` |
`DocumentTypeCode` | `string` | Mã loại văn bản
`DocumentTypeName` | `string` | Tên loại văn bản
`IsMultiSign` | `short?` |1-Van ban (1 nguoi) ky nhieu lan
`IsHasOne` | `short?` |
`NumOrder` | `long?` |STT
`IsSignParallel` | `short?` |1 - Van ban ky song song
`IsSystem` | `short?` |
`IsMandatory` | `short?` |
`IsAllowDuplicateHisCode` | `short?` |
`IsAllowPatientIssue` | `short?` |
`SignerExceptionLoginname` | `string` |
`IsMedicalPaymentEvidence` | `short?` |
`MustCancelBeforeDelete` | `short?` |
`IsRequiredToComplete` | `short?` |
`PatientSignatureDisplayType` | `long?` |
`PatientMustSign` | `short?` |Thong tin Benh nhan/nguoi nha phai ky.
`ViewZoomPercent` | `long?` |
`IsWarningChangeDepartment` | `short?` |
`DocRoleTag` | `string` | order: phieu chi dinh, result: phieu ket qua, other: cac loai con lai
`SortMode` | `string` |
`IsAllowEditWhenStored` | `short?` |

### 4.2. Ví dụ response

```json
{
  "Success": true,
  "Param": {
    "HasException": false,
    "Messages": [],
    "BugCodes": []
  },
  "Data": [
    {
      "Id": 3,
      "CreateTime": 20240101080000,
      "ModifyTime": null,
      "Creator": "admin",
      "Modifier": null,
      "AppCreator": "EMR",
      "AppModifier": null,
      "IsActive": 1,
      "IsDelete": 0,
      "GroupCode": null,
      "DocumentTypeCode": "PRESCRIPTION",
      "DocumentTypeName": "Toa thuốc",
      "IsMultiSign": 1,
      "IsHasOne": null,
      "NumOrder": 1,
      "IsSignParallel": null,
      "IsSystem": 1,
      "IsMandatory": 1,
      "IsAllowDuplicateHisCode": null,
      "IsAllowPatientIssue": null,
      "SignerExceptionLoginname": null,
      "IsMedicalPaymentEvidence": null,
      "MustCancelBeforeDelete": null,
      "IsRequiredToComplete": null,
      "PatientSignatureDisplayType": null,
      "PatientMustSign": null,
      "ViewZoomPercent": 100,
      "IsWarningChangeDepartment": null,
      "DocRoleTag": null,
      "SortMode": null,
      "IsAllowEditWhenStored": null
    }
  ]
}
```