# Ke hoach: Chot duyet ho so (ApprovalStore)

## 1. Muc tieu

HIS quan ly viec chot duyet ho so benh an. Khi HIS thay doi trang thai chot duyet,
can dong bo sang EMR de EMR chan/cho phep tao/sua/xoa van ban.

## 2. Tong quan luong xu ly

```
HIS (he thong ngoai)                    EMR (backend nay)
---------------------                    ------------------
Bac si chot duyet
  -> HIS cap nhat DB cua HIS
  -> HIS goi POST /api/EmrTreatment/ApprovalStore
                                         -> EMR cap nhat EMR_TREATMENT
                                            APPROVAL_STORE_STT_ID = 1
                                            APPROVAL_TIME = thoi gian tu HIS
                                         -> Sync len Cloud

Bac si huy chot duyet
  -> HIS goi POST /api/EmrTreatment/UnapprovalStore
                                         -> EMR cap nhat EMR_TREATMENT
                                            APPROVAL_STORE_STT_ID = null
                                            APPROVAL_TIME = null

Ho so khong dat
  -> HIS goi POST /api/EmrTreatment/RejectStore
                                         -> EMR cap nhat EMR_TREATMENT
                                            APPROVAL_STORE_STT_ID = 2
                                            APPROVAL_TIME = thoi gian tu HIS
```

## 3. Danh sach API moi

| API                                    | Hanh dong     | APPROVAL_STORE_STT_ID | APPROVAL_TIME     |
|----------------------------------------|---------------|-----------------------|-------------------|
| POST /api/EmrTreatment/ApprovalStore   | Chot duyet    | 1                     | Tu HIS            |
| POST /api/EmrTreatment/UnapprovalStore | Huy chot      | null                  | null              |
| POST /api/EmrTreatment/RejectStore     | Khong dat     | 2                     | Tu HIS            |

### Request mau

```json
{
  "ApiData": {
    "TREATMENT_CODE": "000026000184",
    "APPROVAL_STORE_STT_ID": 1,
    "APPROVAL_TIME": 20260324113800
  }
}
```

### Response thanh cong

```json
{
  "Success": true,
  "Data": {
    "ID": 123,
    "TREATMENT_CODE": "000026000184",
    "APPROVAL_STORE_STT_ID": 1,
    "APPROVAL_TIME": 20260324113800
  }
}
```

## 4. Check class - EmrTreatmentCheckVerifyApprovalStore

Logic chan tao/sua/xoa van ban khi ho so da chot duyet:

- Doc config: EMR.EMR_TREATMENT.BLOCK_WHEN_APPROVAL_STORE
- Neu config != 1 thi RETURN (khong chan)
- Neu APPROVAL_STORE_STT_ID == 1 VA APPROVAL_TIME != null thi CHAN
  - Error: "EmrTreatment__HoSoDaChotDuyetTrenHIS"
  - Message: "Ho so benh an da duoc chot duyet."
- Cac truong hop con lai (null, 2): CHO PHEP

### Gan vao validation pipeline

| API              | File                                    | Dong |
|------------------|-----------------------------------------|------|
| CreateByTdo      | EmrDocumentCreateBehaviorTDO.cs         | 105  |
| UpdateByTdo      | EmrDocumentUpdateBehaviorTDO.cs         | 81   |
| Delete           | EmrDocumentDeleteBehaviorEv.cs          | 100  |

## 5. Cac file da tao/sua

### File moi tao

| File                                                                              | Mo ta                    |
|-----------------------------------------------------------------------------------|--------------------------|
| TreatmentBO/UpdateApprovalStore.cs                                                | Dispatcher               |
| TreatmentBO/EmrTreatment/ApprovalStore/EmrTreatmentApprovalStoreFactory.cs        | Factory                  |
| TreatmentBO/EmrTreatment/ApprovalStore/EmrTreatmentApprovalStoreBehaviorEv.cs     | Logic chinh              |

### File da sua

| File                                          | Noi dung sua                                              |
|-----------------------------------------------|-----------------------------------------------------------|
| EMR.API/Controllers/EmrTreatmentController.cs | Them 3 action: ApprovalStore, UnapprovalStore, RejectStore|
| EMR.BusinessManager/Manager/EmrTreatmentManagerPlus.cs | Them method UpdateApprovalStore              |
| EMR.BusinessManager/TreatmentBO/TreatmentBusinessObjectPlus.cs | Them method UpdateApprovalStore    |
| EMR.CheckBusiness/EMR.CheckBusiness.csproj    | Them EmrTreatmentCheckVerifyApprovalStore.cs vao Compile  |
| EMR.BusinessManager/EMR.BusinessManager.csproj| Them 3 file moi vao Compile                              |

## 6. Vi du kiem thu

### Truong hop 1: Tao van ban tren ho so da chot -> BI CHAN

EMR_TREATMENT hien tai:
- TREATMENT_CODE = '000026000184'
- APPROVAL_STORE_STT_ID = 1
- APPROVAL_TIME = 20260324113800

Goi CreateByTdo -> Response:
```json
{
  "Success": false,
  "BugCode": "EmrTreatment__HoSoDaChotDuyetTrenHIS",
  "Message": "Ho so benh an da duoc chot duyet."
}
```

### Truong hop 2: Huy chot -> cho phep thao tac lai

HIS goi UnapprovalStore:
```json
{ "ApiData": { "TREATMENT_CODE": "000026000184" } }
```

EMR_TREATMENT sau sync: APPROVAL_STORE_STT_ID = NULL

Goi CreateByTdo -> THANH CONG

### Truong hop 3: Ho so khong dat (STT_ID = 2) -> thao tac binh thuong

Goi CreateByTdo / UpdateByTdo / Delete -> THANH CONG (khong bi chan)

## 7. Luu y

- Behavior chi cap nhat 2 truong APPROVAL_STORE_STT_ID va APPROVAL_TIME,
  khong ghi de cac truong khac cua EMR_TREATMENT.
- Sau khi cap nhat thanh cong, tu dong sync len Cloud qua CreateOrUpdateTreatment.
- Config BLOCK_WHEN_APPROVAL_STORE phai bat (= 1) de check hoat dong.
