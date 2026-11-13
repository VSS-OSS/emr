using EMR.CheckBusiness.EmrDocument;
using EMR.CheckBusiness.EmrSign;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO.EmrAttachment.Ev;
using EMR.GetManager.Manager;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using EMR.ConfigManager;
using EMR.BusinessManager.TreatmentBO.EmrTreatment.CheckViewer;
using EMR.BusinessManager.TreatmentBO;
using System.IO;
using iTextSharp.text.pdf;
using iTextSharp.text;
using Inventec.Common.SignFile;
using EMR.GetManager.GetDocumentBO.EmrDocument.V;
using EMR.Filter;
using EMR.BusinessManager.SplitPdf;
using System.Security.Cryptography.X509Certificates;
using EMR.BusinessManager.DocumentBO.EmrDocument.CreateAndSign;
using EMR.TDO;
using EMR.GetManager.GetPatientBO.EmrPatientCertificate.Ev;
using EMR.GetManager.GetPatientBO;
using Newtonsoft.Json;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.DownloadFile
{
    class EmrDocumentDownloadFileBehaviorSDO : BusinessBase, IExecute
    {
        private List<EmrDocumentFileSDO> recentDocumentFileSdos = new List<EmrDocumentFileSDO>();
        private EmrDocumentDownloadFileSDO data;
        private HsmSignCreateTDO entity;
        private bool isSignElectronic = false;
        EmrSignCFG.HSMIntegrateOption signType;
        private bool isRun = false;

        private string cmnd = "";
        private string HsmUserCode = "";
        private string cardCodeOrSerial = "";
        private string password = "";
        private string secretKey = "";

        internal EmrDocumentDownloadFileBehaviorSDO(EmrDocumentDownloadFileSDO inData)
            : base()
        {
            this.Init(inData);
        }

        internal EmrDocumentDownloadFileBehaviorSDO(CommonParam param, EmrDocumentDownloadFileSDO inData)
            : base(param)
        {
            this.Init(inData);
        }

        private void Init(EmrDocumentDownloadFileSDO inData)
        {
            this.data = inData;
        }

        bool IExecute.Run()
        {
            return this.Run();
        }

        bool IExecute.Run(ref object resultData)
        {
            bool result = false;
            try
            {
                if (this.Run())
                {
                    resultData = this.recentDocumentFileSdos;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
                resultData = null;
            }
            return result;
        }

        private bool Run()
        {
            bool result = false;
            try
            {
                if (this.isRun)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__NghiepVuDaDuocXuLy);
                    LogSystem.Error("Nghiep vu da duoc xu ly, khong cho phep xu ly lai");
                    return false;
                }
                this.isRun = true;
                bool valid = true;

                Dictionary<long, List<EMR_ATTACHMENT>> dicAttachments = new Dictionary<long, List<EMR_ATTACHMENT>>();
                Dictionary<long, List<EMR_SIGN>> dicSigns = new Dictionary<long, List<EMR_SIGN>>();

                recentDocumentFileSdos = new List<EmrDocumentFileSDO>();
                valid = valid && IsNotNull(this.data);
                if (this.data.EmrDocumentViewFilter == null)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    LogSystem.Error("EmrDocumentViewFilter trong EmrDocumentDownloadFileSDO null");
                    return false;
                }
                if (valid)
                {
                    bool isNullFilter = true;
                    EmrDocumentViewFilterQuery filterDocument = new EmrDocumentViewFilterQuery();
                    System.Reflection.PropertyInfo[] pi = typeof(EmrDocumentViewFilterQuery).GetProperties();
                    foreach (var item in pi)
                    {
                        //không có trong filter
                        if (item.Name.Contains("CURRENT_FLOW_IDS"))
                            continue;
                        try
                        {
                            object value = item.GetValue(this.data.EmrDocumentViewFilter);
                            item.SetValue(filterDocument, value);
                            isNullFilter = isNullFilter && !IsNotNull(value);
                        }
                        catch (Exception ex)
                        {
                        }
                    }

                    //nếu filter null thì sẽ truyền vào rỗng để không lấy toàn bộ văn bản
                    if (isNullFilter)
                    {
                        filterDocument.IDs = new List<long>();
                    }

                    List<V_EMR_DOCUMENT> documents = new EmrDocumentGetManager(param).GetView<List<V_EMR_DOCUMENT>>(filterDocument);
                    // GetView trả null khi filter chỉ có cờ (IS_DELETE, HAS_*...) mà không có điều kiện lọc (đã set
                    // bug code/message) hoặc khi lỗi -> dừng luôn, tránh NullReferenceException ở OrderBy bên dưới.
                    if (documents == null)
                        return false;

                    // Bước 1: Tạo dictionary để truy xuất STT theo ID nhanh chóng
                    var orderMap = IsNotNullOrEmpty(this.data.NumOrderDocuments) ? this.data.NumOrderDocuments
                        .Where(x => x.IdDocument.HasValue)
                        .ToDictionary(x => x.IdDocument.Value, x => x.STT ?? long.MaxValue) : new List<NumOrderDocumentSDO>().ToDictionary(x => x.IdDocument.Value, x => x.STT ?? long.MaxValue);

                    // Bước 2: Sắp xếp danh sách documents
                    documents = documents
                        .OrderBy(doc => orderMap.ContainsKey(doc.ID) ? 0 : 1) // Ưu tiên các tài liệu có trong NumOrderDocuments
                        .ThenBy(doc => orderMap.ContainsKey(doc.ID) ? orderMap[doc.ID] : long.MaxValue) // Sắp xếp theo STT tăng dần nếu có
                        // Các văn bản không có trong danh sách NumOrderDocuments
    .ThenByDescending(doc => orderMap.ContainsKey(doc.ID) ? (long?)null : doc.NUM_ORDER ?? long.MaxValue) // Sắp theo NUM_ORDER giảm dần (null là lớn nhất nên dùng MinValue cho giảm dần)
    .ThenByDescending(doc => orderMap.ContainsKey(doc.ID) ? null : doc.DOCUMENT_TYPE_ID)           // Nếu bằng nhau thì theo DOCUMENT_TYPE_ID giảm dần

    .ThenBy(doc => orderMap.ContainsKey(doc.ID) ? long.MaxValue : doc.DOCUMENT_GROUP_NUM_ORDER ?? long.MaxValue) // DOCUMENT_GROUP_NUM_ORDER tăng dần (null là lớn nhất)
    .ThenBy(doc => orderMap.ContainsKey(doc.ID) ? long.MaxValue : doc.DOCUMENT_GROUP_ID)                         // Sau đó theo DOCUMENT_GROUP_ID tăng dần

    .ThenBy(doc => orderMap.ContainsKey(doc.ID) ? long.MaxValue : doc.DOCUMENT_TIME ?? long.MinValue)   // DOCUMENT_TIME tăng dần (null là nhỏ nhất)
    .ThenBy(doc => doc.CREATE_TIME) // CREATE_TIME tăng dần
    .ToList();

                    if (IsNotNullOrEmpty(documents))
                    {
                        if (!string.IsNullOrWhiteSpace(this.data.HisCode))
                        {
                            documents = documents.Where(o => o.HIS_CODE != null && o.HIS_CODE.Contains(this.data.HisCode)).ToList();
                        }

                        List<long> documentIds = documents.Select(o => o.ID).ToList();
                        if (IsNotNullOrEmpty(documentIds))
                        {
                            EmrAttachmentFilterQuery filter = new EmrAttachmentFilterQuery();
                            filter.DOCUMENT_IDs = documentIds;
                            filter.ORDER_DIRECTION = "DESC";
                            filter.ORDER_FIELD = "ID";
                            List<EMR_ATTACHMENT> attachmentAlls = new EmrAttachmentGetManager(param).Get<List<EMR_ATTACHMENT>>(filter);
                            if (IsNotNullOrEmpty(attachmentAlls))
                            {
                                foreach (var item in attachmentAlls)
                                {
                                    if (!dicAttachments.ContainsKey(item.DOCUMENT_ID))
                                    {
                                        dicAttachments[item.DOCUMENT_ID] = new List<EMR_ATTACHMENT>();
                                    }
                                    dicAttachments[item.DOCUMENT_ID].Add(item);
                                }
                            }

                            if (this.data.IsShowPatientSign == true)
                            {
                                EmrSignFilterQuery sFilter = new EmrSignFilterQuery();
                                sFilter.DOCUMENT_IDs = documentIds;
                                sFilter.ORDER_DIRECTION = "ASC";
                                sFilter.ORDER_FIELD = "NUM_ORDER";
                                List<EMR_SIGN> listSignAll = new GetManager.GetDocumentBO.GetDocumentBusiness().Get<List<EMR_SIGN>>(sFilter);
                                if (IsNotNullOrEmpty(listSignAll))
                                {
                                    List<EMR_SIGN> emrPatientSigns = listSignAll.Where(o => !string.IsNullOrEmpty(o.PATIENT_CODE) && o.SIGN_IMAGE != null && o.IS_SIGN_ELECTRONIC == 1 && o.COOR_X_RECTANGLE > 0 && o.COOR_Y_RECTANGLE > 0).ToList();

                                    foreach (var item in emrPatientSigns)
                                    {
                                        if (!dicSigns.ContainsKey(item.DOCUMENT_ID))
                                        {
                                            dicSigns[item.DOCUMENT_ID] = new List<EMR_SIGN>();
                                        }
                                        dicSigns[item.DOCUMENT_ID].Add(item);
                                    }
                                }
                            }
                        }
                    }

                    // Gom nhóm văn bản theo hồ sơ(TREATMENT_CODE)
                    var groupedDocuments = documents.GroupBy(o => o.TREATMENT_CODE).ToList();
                    // Duyệt từng nhóm văn bản xử lý
                    foreach (var group in groupedDocuments)
                    {
                        ProcessGroupByTreatment(group.Key, group.ToList(), dicAttachments, dicSigns, this.data.IsRoomLT);
                    }

                    if (IsNotNullOrEmpty(recentDocumentFileSdos))
                        result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private void ProcessGroupByTreatment(string treatmentCode, List<V_EMR_DOCUMENT> listDocuments, Dictionary<long, List<EMR_ATTACHMENT>> dicAttachments, Dictionary<long, List<EMR_SIGN>> dicSigns, bool IsRoomLT)
        {
            if (EmrTreatmentCFG.STORED_MUST_REQ_TO_VIEW && !listDocuments.Any(o => o.IS_OUTSIDE_TREATMENT.HasValue && o.IS_OUTSIDE_TREATMENT.Value == Constant.IS_TRUE))
            {
                CommonParam paramTreatment = new CommonParam();
                // Kiểm tra quyền truy cập
                TreatmentCheckViewerSDO viewerSDO = new TreatmentCheckViewerSDO();
                viewerSDO.TreatmentCode = treatmentCode;
                viewerSDO.RoomCode = this.data.RoomCode;
                viewerSDO.DepartmentCode = this.data.DepartmentCode;
                viewerSDO.IsRoomLT = IsRoomLT;
                bool checkViewer = new TreatmentBusinessObject(paramTreatment).CheckViewer<EMR_TREATMENT>(viewerSDO);
                if (checkViewer == false)
                {
                    // Trả ra thông báo khi kiểm tra quyền truy cập không thành công
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.BanKhongCoQuyenTruyCap, treatmentCode, paramTreatment.GetMessage());
                    return;
                }
            }
            // Nếu có thông tin ghép văn bản thành 1 file
            if (this.data.IsMerge == true)
            {
                #region IsMerge
                List<MemoryStream> temporaryListA = new List<MemoryStream>();
                List<MemoryStream> temporaryListB = new List<MemoryStream>();
                List<MemoryStream> temporaryListC = new List<MemoryStream>();
                List<EmrDocumentFileSDO> temporaryListD = new List<EmrDocumentFileSDO>();
                // Giai phong toan bo MemoryStream (PDF/XML/JSON) cua ca benh an sau khi merge xong,
                // khong de tich luy cho toi khi GC - day la nguyen nhan chinh giu RAM cao tren LOH.
                try
                {
                foreach (var emrDocument in listDocuments)
                {
                    List<EMR_ATTACHMENT> emrAttachment = dicAttachments.ContainsKey(emrDocument.ID) ? dicAttachments[emrDocument.ID] : null;
                    List<EMR_SIGN> patientSigns = dicSigns.ContainsKey(emrDocument.ID) ? dicSigns[emrDocument.ID] : null;

                    MemoryStream pdfData = null;
                    if (!String.IsNullOrWhiteSpace(emrDocument.LAST_VERSION_URL))
                    {
                        MemoryStream documentData = DownloadData(emrDocument.LAST_VERSION_URL, emrDocument, patientSigns);
                        // Nếu có dữ liệu văn bản, thêm vào danh sách tạm
                        if (documentData != null)
                        {
                            temporaryListA.Add(documentData);
                            // Khong tao them ban copy pdfData nua (truoc day nhan doi RAM cho moi document).
                            // ConvertToPdf chi doc pdfData de lay kich thuoc trang lam khuon va tu tao ban copy
                            // noi bo, nen dung truc tiep documentData. InsertPages reset Position=0 truoc khi doc lai.
                            pdfData = documentData;
                        }
                    }
                    if (this.data.IsView != true && !String.IsNullOrWhiteSpace(emrDocument.LAST_XML_VERSION_URL))
                    {
                        MemoryStream documentData = DownloadData(emrDocument.LAST_XML_VERSION_URL, emrDocument, null);
                        // Nếu có dữ liệu văn bản, thêm vào danh sách tạm
                        if (documentData != null)
                        {
                            temporaryListB.Add(documentData);
                        }
                    }
                    if (this.data.IsView != true && !String.IsNullOrWhiteSpace(emrDocument.LAST_JSON_VERSION_URL))
                    {
                        MemoryStream documentData = DownloadData(emrDocument.LAST_JSON_VERSION_URL, emrDocument, null);
                        // Nếu có dữ liệu văn bản, thêm vào danh sách tạm
                        if (documentData != null)
                        {
                            temporaryListC.Add(documentData);
                        }
                    }

                    // Nếu có dữ liệu đính kèm, thực hiện kiểm tra loại file và thêm vào danh sách tạm
                    if (IsNotNullOrEmpty(emrAttachment))
                    {
                        foreach (var itemAttachment in emrAttachment)
                        {
                            // Thực hiện tải file đính kèm
                            if (!string.IsNullOrEmpty(itemAttachment.URL) && !string.IsNullOrEmpty(itemAttachment.EXTENSION))
                            {
                                if (IsPdf(itemAttachment.EXTENSION))
                                {
                                    MemoryStream attachmentData = DownloadData(itemAttachment.URL, emrDocument, null);
                                    // Thêm vào danh sách A
                                    if (attachmentData != null)
                                        temporaryListA.Add(attachmentData);
                                }
                                else if (this.data.IsView != true && IsXml(itemAttachment.EXTENSION))
                                {
                                    MemoryStream attachmentData = DownloadData(itemAttachment.URL, emrDocument, null);
                                    // Thêm vào danh sách B
                                    if (attachmentData != null)
                                        temporaryListB.Add(attachmentData);
                                }
                                else if (this.data.IsView != true && IsJson(itemAttachment.EXTENSION))
                                {
                                    MemoryStream attachmentData = DownloadData(itemAttachment.URL, emrDocument, null);
                                    // Thêm vào danh sách C
                                    if (attachmentData != null)
                                        temporaryListC.Add(attachmentData);
                                }
                                else if (IsImage(itemAttachment.EXTENSION))
                                {
                                    // attachmentData chi dung lam nguon anh cho ConvertToPdf, khong add vao list
                                    // -> bao using de giai phong ngay sau khi convert (truoc day giu toi khi GC).
                                    using (MemoryStream attachmentData = DownloadData(itemAttachment.URL, emrDocument, null))
                                    {
                                        // Ảnh cần chuyển sang dạng PDF để chèn vào
                                        if (attachmentData != null)
                                        {
                                            MemoryStream imageToPdf = ConvertToPdf(pdfData, attachmentData);
                                            if (imageToPdf != null)
                                            {
                                                temporaryListA.Add(imageToPdf);
                                            }
                                        }
                                    }
                                }
                                else if (this.data.IsView != true)
                                {
                                    // attachmentData chi dung de base64 hoa ngay tai cho, khong add vao list stream
                                    // -> bao using de giai phong ngay.
                                    using (MemoryStream attachmentData = DownloadData(itemAttachment.URL, emrDocument, null))
                                    {
                                        if (attachmentData != null)
                                        {
                                            // Thêm vào danh sách D
                                            EmrDocumentFileSDO fileSDO = new EmrDocumentFileSDO();
                                            string fileName = string.Format("{0}({1})", emrDocument.DOCUMENT_NAME, emrDocument.DOCUMENT_CODE);
                                            int countSameName = recentDocumentFileSdos.Count(o => o.DocumentName.StartsWith(fileName)) + 1;
                                            fileSDO.DocumentName = string.Format(Constant.FormatAttachmentName, fileName, countSameName);
                                            fileSDO.TreatmentCode = treatmentCode;
                                            fileSDO.Base64Data = Convert.ToBase64String(attachmentData.ToArray());
                                            fileSDO.Extension = itemAttachment.EXTENSION;

                                            temporaryListD.Add(fileSDO);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                // Tạo EmrDocumentFileSDO để lưu thông tin
                if (IsNotNullOrEmpty(temporaryListA))
                {
                    EmrDocumentFileSDO fileSDO = new EmrDocumentFileSDO();
                    fileSDO.DocumentName = treatmentCode + "_" + listDocuments.First().PATIENT_NAME_UNSIGN;
                    fileSDO.TreatmentCode = treatmentCode;
                    fileSDO.Base64Data = CreateDocumentMergeFiles(temporaryListA, Constant.DOCUMENT_FILE_TYPE_PDF);
                    fileSDO.Extension = Constant.DOCUMENT_FILE_TYPE_PDF.ToLower();

                    recentDocumentFileSdos.Add(fileSDO);
                }
                if (IsNotNullOrEmpty(temporaryListB))
                {
                    EmrDocumentFileSDO fileSDO = new EmrDocumentFileSDO();
                    fileSDO.DocumentName = treatmentCode + "_" + listDocuments.First().PATIENT_NAME_UNSIGN;
                    fileSDO.TreatmentCode = treatmentCode;
                    fileSDO.Base64Data = CreateDocumentMergeFiles(temporaryListB, Constant.DOCUMENT_FILE_TYPE_XML);
                    fileSDO.Extension = Constant.DOCUMENT_FILE_TYPE_XML.ToLower();

                    recentDocumentFileSdos.Add(fileSDO);
                }
                if (IsNotNullOrEmpty(temporaryListC))
                {
                    EmrDocumentFileSDO fileSDO = new EmrDocumentFileSDO();
                    fileSDO.DocumentName = treatmentCode + "_" + listDocuments.First().PATIENT_NAME_UNSIGN;
                    fileSDO.TreatmentCode = treatmentCode;
                    fileSDO.Base64Data = CreateDocumentMergeFiles(temporaryListC, Constant.DOCUMENT_FILE_TYPE_JSON);
                    fileSDO.Extension = Constant.DOCUMENT_FILE_TYPE_JSON.ToLower();

                    recentDocumentFileSdos.Add(fileSDO);
                }
                if (temporaryListD.Count > 0)
                {
                    recentDocumentFileSdos.AddRange(temporaryListD);
                }
                }
                finally
                {
                    foreach (var s in temporaryListA) { if (s != null) s.Dispose(); }
                    foreach (var s in temporaryListB) { if (s != null) s.Dispose(); }
                    foreach (var s in temporaryListC) { if (s != null) s.Dispose(); }
                }
                #endregion
            }
            else
            {
                #region split
                //không ghép sẽ tạo file riêng
                foreach (var emrDocument in listDocuments)
                {
                    List<EMR_ATTACHMENT> emrAttachment = dicAttachments.ContainsKey(emrDocument.ID) ? dicAttachments[emrDocument.ID] : null;
                    List<EMR_SIGN> patientSigns = dicSigns.ContainsKey(emrDocument.ID) ? dicSigns[emrDocument.ID] : null;

                    if (!String.IsNullOrWhiteSpace(emrDocument.LAST_VERSION_URL))
                    {
                        if (this.data.IsView == true)
                        {
                            List<MemoryStream> temporaryListA = new List<MemoryStream>();
                            // Giai phong toan bo stream trong temporaryListA sau khi merge xong (truoc day giu toi GC).
                            try
                            {
                            MemoryStream documentData = DownloadData(emrDocument.LAST_VERSION_URL, emrDocument, patientSigns);

                            if (documentData != null)
                            {
                                temporaryListA.Add(documentData);
                            }

                            List<EMR_ATTACHMENT> emrAttachmentView = emrAttachment != null ? emrAttachment.Where(o => IsPdf(o.EXTENSION) || IsImage(o.EXTENSION)).ToList() : null;
                            if (IsNotNullOrEmpty(emrAttachmentView))
                            {
                                foreach (var itemAttachment in emrAttachmentView)
                                {
                                    MemoryStream attachmentData = DownloadData(itemAttachment.URL, emrDocument, null);
                                    if (IsPdf(itemAttachment.EXTENSION))
                                    {
                                        // Thêm vào danh sách A
                                        temporaryListA.Add(attachmentData);
                                    }
                                    else if (IsImage(itemAttachment.EXTENSION))
                                    {
                                        // Anh chi la nguon cho ConvertToPdf, khong add vao list -> dispose ngay.
                                        using (attachmentData)
                                        {
                                            // Ảnh cần chuyển sang dạng PDF để chèn vào
                                            if (attachmentData != null)
                                            {
                                                MemoryStream imageToPdf = ConvertToPdf(documentData, attachmentData);
                                                if (imageToPdf != null)
                                                {
                                                    temporaryListA.Add(imageToPdf);
                                                }
                                            }
                                        }
                                    }
                                    else if (attachmentData != null)
                                    {
                                        attachmentData.Dispose();
                                    }
                                }
                            }

                            //chi de xem thi khong hien thi file dinh kem khac
                            emrAttachment = null;

                            if (temporaryListA.Count > 0)
                            {
                                EmrDocumentFileSDO fileSDO = new EmrDocumentFileSDO();
                                fileSDO.DocumentId = emrDocument.ID;
                                fileSDO.DocumentCode = emrDocument.DOCUMENT_CODE;
                                fileSDO.DocumentName = emrDocument.DOCUMENT_NAME;
                                fileSDO.TreatmentCode = emrDocument.TREATMENT_CODE;
                                fileSDO.Base64Data = CreateDocumentMergeFiles(temporaryListA, Constant.DOCUMENT_FILE_TYPE_PDF);
                                fileSDO.Extension = Constant.DOCUMENT_FILE_TYPE_PDF.ToLower();

                                recentDocumentFileSdos.Add(fileSDO);
                            }
                            }
                            finally
                            {
                                foreach (var s in temporaryListA) { if (s != null) s.Dispose(); }
                            }
                        }
                        else
                        {
                            // documentData chi dung de base64 hoa roi bo -> using de giai phong ngay.
                            using (MemoryStream documentData = DownloadData(emrDocument.LAST_VERSION_URL, emrDocument, patientSigns))
                            if (documentData != null)
                            {
                                EmrDocumentFileSDO fileSDO = new EmrDocumentFileSDO();
                                fileSDO.DocumentId = emrDocument.ID;
                                fileSDO.DocumentCode = emrDocument.DOCUMENT_CODE;
                                fileSDO.DocumentName = emrDocument.DOCUMENT_NAME;
                                fileSDO.TreatmentCode = emrDocument.TREATMENT_CODE;
                                fileSDO.Base64Data = Convert.ToBase64String(documentData.ToArray());
                                fileSDO.Extension = Constant.DOCUMENT_FILE_TYPE_PDF.ToLower();

                                recentDocumentFileSdos.Add(fileSDO);
                            }
                        }
                    }
                    if (this.data.IsView != true && !String.IsNullOrWhiteSpace(emrDocument.LAST_XML_VERSION_URL))
                    {
                        using (MemoryStream documentData = DownloadData(emrDocument.LAST_XML_VERSION_URL, emrDocument, null))
                        if (documentData != null)
                        {
                            EmrDocumentFileSDO fileSDO = new EmrDocumentFileSDO();
                            fileSDO.DocumentId = emrDocument.ID;
                            fileSDO.DocumentCode = emrDocument.DOCUMENT_CODE;
                            fileSDO.DocumentName = emrDocument.DOCUMENT_NAME;
                            fileSDO.TreatmentCode = emrDocument.TREATMENT_CODE;
                            fileSDO.Base64Data = Convert.ToBase64String(documentData.ToArray());
                            fileSDO.Extension = Constant.DOCUMENT_FILE_TYPE_XML.ToLower();

                            recentDocumentFileSdos.Add(fileSDO);
                        }
                    }
                    if (this.data.IsView != true && !String.IsNullOrWhiteSpace(emrDocument.LAST_JSON_VERSION_URL))
                    {
                        using (MemoryStream documentData = DownloadData(emrDocument.LAST_JSON_VERSION_URL, emrDocument, null))
                        if (documentData != null)
                        {
                            EmrDocumentFileSDO fileSDO = new EmrDocumentFileSDO();
                            fileSDO.DocumentId = emrDocument.ID;
                            fileSDO.DocumentCode = emrDocument.DOCUMENT_CODE;
                            fileSDO.DocumentName = emrDocument.DOCUMENT_NAME;
                            fileSDO.TreatmentCode = emrDocument.TREATMENT_CODE;
                            fileSDO.Base64Data = Convert.ToBase64String(documentData.ToArray());
                            fileSDO.Extension = Constant.DOCUMENT_FILE_TYPE_JSON.ToLower();

                            recentDocumentFileSdos.Add(fileSDO);
                        }
                    }

                    // Nếu có dữ liệu đính kèm, thực hiện kiểm tra loại file và thêm vào danh sách tạm
                    if (IsNotNullOrEmpty(emrAttachment))
                    {
                        foreach (var itemAttachment in emrAttachment)
                        {
                            if (!string.IsNullOrEmpty(itemAttachment.URL) && !string.IsNullOrEmpty(itemAttachment.EXTENSION))
                            {
                                using (MemoryStream attachmentData = DownloadData(itemAttachment.URL, emrDocument, null))
                                if (attachmentData != null)
                                {
                                    EmrDocumentFileSDO fileSDO = new EmrDocumentFileSDO();
                                    string fileName = string.Format("{0}({1})", emrDocument.DOCUMENT_NAME, emrDocument.DOCUMENT_CODE);
                                    int countSameName = recentDocumentFileSdos.Count(o => o.DocumentName.StartsWith(fileName)) + 1;
                                    fileSDO.DocumentName = string.Format(Constant.FormatAttachmentName, fileName, countSameName);
                                    fileSDO.TreatmentCode = emrDocument.TREATMENT_CODE;
                                    fileSDO.Base64Data = Convert.ToBase64String(attachmentData.ToArray());
                                    fileSDO.Extension = itemAttachment.EXTENSION;

                                    recentDocumentFileSdos.Add(fileSDO);
                                }
                            }
                        }
                    }
                }
                #endregion
            }
        }

        private MemoryStream ConvertToPdf(MemoryStream pdfData, MemoryStream stream)
        {
            MemoryStream result = null;
            string convertTpPdf = FileUtil.GenerateTempFileWithin();
            try
            {
                // Lay kich thuoc trang tu pdfData (chi doc) - bao using de dispose ban copy va PdfReader.
                iTextSharp.text.Rectangle pageSize;
                using (MemoryStream pdfDataCopy = new MemoryStream())
                {
                    pdfData.Position = 0;
                    pdfData.CopyTo(pdfDataCopy);
                    pdfDataCopy.Position = 0;
                    using (iTextSharp.text.pdf.PdfReader reader1 = new iTextSharp.text.pdf.PdfReader(pdfDataCopy))
                    {
                        pageSize = reader1.GetPageSizeWithRotation(reader1.NumberOfPages);
                    }
                }
                iTextSharp.text.Rectangle pageSize1 = new iTextSharp.text.Rectangle(pageSize.Left, pageSize.Bottom, pageSize.Right, (pageSize.Bottom + pageSize.Height), pageSize.Rotation);

                stream.Position = 0;
                // streamConvert + Document dispose tu dong (truoc day chi Close o nhanh thanh cong,
                // loi se ro ri file handle + buffer iText).
                using (Stream streamConvert = new FileStream(convertTpPdf, FileMode.Create, FileAccess.Write))
                using (iTextSharp.text.Document iTextdocument = new iTextSharp.text.Document(pageSize1, 0, 0, 0, 0))
                {
                    iTextSharp.text.pdf.PdfWriter writer = iTextSharp.text.pdf.PdfWriter.GetInstance(iTextdocument, streamConvert);
                    iTextdocument.Open();
                    writer.Open();

                    iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(stream);
                    if (img.Height > img.Width)
                    {
                        float percentage = 0.0f;
                        percentage = pageSize.Height / img.Height;
                        img.ScalePercent(percentage * 100);
                    }
                    else
                    {
                        float percentage = 0.0f;
                        percentage = pageSize.Width / img.Width;
                        img.ScalePercent(percentage * 100);
                    }
                    iTextdocument.Add(img);
                }

                if (File.Exists(convertTpPdf))
                {
                    result = new MemoryStream();
                    using (FileStream fileStream = new FileStream(convertTpPdf, FileMode.OpenOrCreate))
                    {
                        fileStream.Position = 0;
                        fileStream.CopyTo(result);
                    }
                    result.Position = 0;
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            finally
            {
                DeleteFile(convertTpPdf);
            }
            return result;
        }

        void IExecute.Rollback()
        {
            //this.RollbackData();
        }

        private bool ProcessInsertPatientSign(string sourceFile, V_EMR_DOCUMENT document, List<EMR_SIGN> signElectronics, ref  string outPathFile)
        {
            bool result = false;
            iTextSharp.text.pdf.PdfReader readerWorking = null;
            try
            {
                if (File.Exists(sourceFile))
                {
                    readerWorking = new PdfReader(sourceFile);

                    using (FileStream fs_ = File.Open(outPathFile, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite))
                    {
                        using (PdfStamper stam = new PdfStamper(readerWorking, fs_))
                        {
                            foreach (var itemsignElectronic in signElectronics)
                            {
                                int pageNum = (int)(itemsignElectronic.PAGE_NUMBER ?? 1);
                                PdfContentByte cbo = stam.GetOverContent(pageNum);
                                cbo.SetColorFill(iTextSharp.text.BaseColor.BLACK);
                                cbo.SetFontAndSize(GetBaseFont(), 12);
                                cbo.BeginText();

                                var signStr = !string.IsNullOrEmpty(itemsignElectronic.RELATION_PEOPLE_NAME) ? string.Format("{0}({1})", itemsignElectronic.RELATION_PEOPLE_NAME, itemsignElectronic.RELATION_NAME) : itemsignElectronic.VIR_PATIENT_NAME;
                                if (itemsignElectronic.SIGN_IMAGE != null)
                                {
                                    iTextSharp.text.Image image = iTextSharp.text.Image.GetInstance(itemsignElectronic.SIGN_IMAGE);
                                    image.SetAbsolutePosition((float)itemsignElectronic.COOR_X_RECTANGLE, (float)itemsignElectronic.COOR_Y_RECTANGLE);
                                    var configImage = GetConfigImage();
                                    if (configImage != null && configImage.Count() == 2)
                                    {
                                        float SignaltureImageWidth = 0;
                                        image.WidthPercentage = SharedUtils.CalculateWidthPercent(configImage[0], configImage[1], image, SignaltureImageWidth, 100, SignPdfAsynchronous.ProcessHeightPlus(100, configImage[0]));
                                    }

                                    switch (document != null ? document.PATIENT_SIGNATURE_DISPLAY_TYPE : -1)
                                    {
                                        case 0:
                                            break;
                                        case 1:
                                            cbo.ShowTextAligned(PdfContentByte.ALIGN_CENTER, String.Format(Constant.FormatPatientSigned, signStr), (float)itemsignElectronic.COOR_X_RECTANGLE + (image.Width / 4), (float)itemsignElectronic.COOR_Y_RECTANGLE - (image.Height / 2), 0f);
                                            break;
                                        case 2:
                                            cbo.AddImage(image);
                                            break;
                                        default:
                                            cbo.AddImage(image);
                                            cbo.ShowTextAligned(PdfContentByte.ALIGN_CENTER, String.Format(Constant.FormatPatientSigned, signStr), (float)itemsignElectronic.COOR_X_RECTANGLE + (image.Width / 4), (float)itemsignElectronic.COOR_Y_RECTANGLE - (image.Height / 2), 0f);
                                            break;
                                    }
                                }
                                else if (itemsignElectronic != null && itemsignElectronic.COOR_X_RECTANGLE.HasValue && itemsignElectronic.COOR_Y_RECTANGLE.HasValue)
                                {
                                    cbo.ShowTextAligned(PdfContentByte.ALIGN_CENTER, String.Format(Constant.FormatPatientSigned, signStr), (float)itemsignElectronic.COOR_X_RECTANGLE, (float)itemsignElectronic.COOR_Y_RECTANGLE, 0f);
                                }

                                cbo.EndText();
                            }
                        }
                    }

                    result = true;
                }
            }
            catch (Exception ex)
            {
                result = false;
                LogSystem.Error(ex);
            }
            finally
            {
                if (readerWorking != null)
                    readerWorking.Close();
            }
            return result;
        }

        private static List<int> GetConfigImage()
        {
            List<int> rs = new List<int>();
            try
            {
                string vlAppearanceOption = EmrDocumentCFG.SIGNATURE_APPEARANCE__OPTION;
                if (vlAppearanceOption != null)
                {
                    try
                    {
                        //vd: p:0|f:11|w:320|h:140
                        var arrOT = vlAppearanceOption.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
                        if (arrOT != null && arrOT.Count() > 0)
                        {
                            foreach (string vop in arrOT)
                            {
                                if (!String.IsNullOrEmpty(vop))
                                {
                                    var arrOTDetail = vop.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
                                    if (arrOTDetail != null && arrOTDetail.Count() > 1)
                                    {
                                        if (!String.IsNullOrEmpty(arrOTDetail[1]))
                                        {
                                            string k = arrOTDetail[0].ToLower();
                                            switch (k)
                                            {
                                                case "w":
                                                    int w = Inventec.Common.TypeConvert.Parse.ToInt32(arrOTDetail[1]);
                                                    rs.Add(w);
                                                    break;
                                                case "h":
                                                    int h = Inventec.Common.TypeConvert.Parse.ToInt32(arrOTDetail[1]);
                                                    rs.Add(h);
                                                    break;
                                                default:
                                                    break;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex1)
                    {
                        Inventec.Common.Logging.LogSystem.Warn(ex1);
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return rs;
        }

        private MemoryStream DownloadData(string documentUrl, V_EMR_DOCUMENT document, List<EMR_SIGN> patientSigns)
        {
            //lấy phần đuôi mở rộng của file
            string extend = documentUrl.Split('.').Last();
            //tạo file tạm
            string tempProcessFile = FileUtil.GenerateTempFileWithExtension(extend);
            try
            {
                using (Stream streamFss = Inventec.Fss.Client.FileDownload.GetFile(documentUrl))
                {
                    //ghi dữ liệu ra file tạm
                    using (FileStream fileStream = new FileStream(tempProcessFile, FileMode.OpenOrCreate))
                    {
                        streamFss.Position = 0;
                        streamFss.CopyTo(fileStream);
                    }

                    if (File.Exists(tempProcessFile))
                    {
                        if (IsPdf(extend))
                        {
                            //có bệnh nhân ký
                            if (patientSigns != null && patientSigns.Count > 0 && this.data.IsShowPatientSign == true)
                            {
                                var emrSign = patientSigns.FirstOrDefault();
                                SignTDO signBkavTDO = null;
                                EMR_SIGNER signerHsm = null;
                                EMR_RELATION relation = null;
                                MemoryStream signStream = null;
                                DisplayConfig display = null;
                                bool isWait = false;
                                MemoryStream signStreamJson = null;
                                MemoryStream signStreamXml = null;
                                DisplayConfig displayConfig = CreatePatientSignDisplayConfig(emrSign, signBkavTDO, signerHsm, relation, ref signStream, ref display, ref isWait, ref signStreamJson, ref signStreamXml);
                                // Buffer PDF nguon + ket qua ky: bao using de giai phong ngay sau khi ghi ra file.
                                using (MemoryStream fileStream = new MemoryStream(File.ReadAllBytes(tempProcessFile)))
                                using (MemoryStream resultStream = new MemoryStream())
                                {
                                    SignPdfFile signPdf = new SignPdfFile();
                                    string message = null;
                                    bool success = signPdf.SignPDF(null, fileStream, resultStream, null, null, null, displayConfig, null, ref message, false, true);

                                    if (success && resultStream != null && resultStream.Length > 0)
                                    {
                                        resultStream.Position = 0;
                                        using (FileStream fs = new FileStream(tempProcessFile, FileMode.Create, FileAccess.Write))
                                        {
                                            resultStream.CopyTo(fs);
                                        }
                                    }
                                    else
                                    {
                                        LogSystem.Error("Ký điện tử thất bại: " + message);
                                    }
                                }
                            }
                            //do thư viện cũng hiển thị watermark theo cấu hình nên tạm thời chỉ xử lý chèn khi có truyền vào thông tin
                            else if (this.data.IsShowWatermark == true)
                            {
                                ProcessWatermark(document, tempProcessFile);
                            }
                        }
                    }
                }

                MemoryStream StreamOut = new MemoryStream();

                if (File.Exists(tempProcessFile))
                {
                    using (FileStream fileStream = new FileStream(tempProcessFile, FileMode.OpenOrCreate))
                    {
                        fileStream.Position = 0;
                        fileStream.CopyTo(StreamOut);
                    }
                }

                return StreamOut;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                // Bao cho nguoi dung van ban nao khong tai duoc file (vd FSS tra 404), truoc day loi bi nuot
                // nen client chi nhan "Xu ly that bai" voi Messages rong. MessageUtil tu bo trung message.
                if (document != null)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrTreatment__KhongTaiDuocVanBan, document.TREATMENT_CODE, document.DOCUMENT_CODE);
                }
                return null;
            }
            finally
            {
                // Xóa tệp tin
                this.DeleteFile(tempProcessFile);
            }
        }

        private DisplayConfig CreatePatientSignDisplayConfig(EMR_SIGN emrSignBka, SignTDO signBkavTDO, EMR_SIGNER signerHsm, EMR_RELATION relation, ref MemoryStream signStream, ref DisplayConfig display, ref bool isWait, ref MemoryStream signStreamJson, ref MemoryStream signStreamXml)
        {
            DisplayConfig displayConfig = new DisplayConfig();
            displayConfig.CoorXRectangle = emrSignBka.COOR_X_RECTANGLE.HasValue ? (float)emrSignBka.COOR_X_RECTANGLE.Value : 0;
            displayConfig.CoorYRectangle = emrSignBka.COOR_Y_RECTANGLE.HasValue ? (float)emrSignBka.COOR_Y_RECTANGLE.Value : 0;
            displayConfig.NumberPageSign = emrSignBka.PAGE_NUMBER.HasValue ? (int)emrSignBka.PAGE_NUMBER.Value : 1;
            displayConfig.TotalPageSign = emrSignBka.MAX_PAGE_NUMBER.HasValue ? (int)emrSignBka.MAX_PAGE_NUMBER.Value : 1;

            if (emrSignBka != null && emrSignBka.SIGN_IMAGE != null && emrSignBka.SIGN_IMAGE.Length > 10)
            {
                displayConfig.BImage = emrSignBka.SIGN_IMAGE;
            }
            else
            {
                displayConfig.BImage = null;
            }
            if (EmrSignCFG.APPEARANCE_OPTION.WidthRectangle.HasValue)
            {
                displayConfig.WidthRectangle = EmrSignCFG.APPEARANCE_OPTION.WidthRectangle.Value;
            }
            if (EmrSignCFG.APPEARANCE_OPTION.HeightRectangle.HasValue)
            {
                displayConfig.HeightRectangle = EmrSignCFG.APPEARANCE_OPTION.HeightRectangle.Value;
            }
            if (EmrSignCFG.APPEARANCE_OPTION.SizeFont.HasValue)
            {
                displayConfig.SizeFont = EmrSignCFG.APPEARANCE_OPTION.SizeFont.Value;
            }
            displayConfig.TextFormat = new FontConfig
            {
                FontName = EmrSignCFG.APPEARANCE_OPTION.FontName,
                Alignment = EmrSignCFG.APPEARANCE_OPTION.Alignment.HasValue ? (Inventec.Common.SignFile.ALIGNMENT_OPTION)EmrSignCFG.APPEARANCE_OPTION.Alignment.Value : Inventec.Common.SignFile.ALIGNMENT_OPTION.Center,
                IsBold = EmrSignCFG.APPEARANCE_OPTION.IsBold ?? false,
                IsItalic = EmrSignCFG.APPEARANCE_OPTION.IsItalic ?? false,
                IsUnderlined = EmrSignCFG.APPEARANCE_OPTION.IsUnderlined ?? false
            };
            displayConfig.TypeDisplay = Inventec.Common.SignFile.Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT;
            if (EmrSignCFG.SIGN_DISPLAY_OPTION == 3)
            {
                displayConfig.IsDisplaySignature = false;
                displayConfig.TypeDisplay = Inventec.Common.SignFile.Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT;
            }
            else
            {
                displayConfig.IsDisplaySignature = true;
            }
            displayConfig.FormatRectangleText = EmrSignCFG.SIGN_INFO_DISPLAY_OPTION == 1 ? Inventec.Common.SignFile.Constans.SIGN_TEXT_FORMAT_3_1 : EmrSignCFG.SIGN_INFO_DISPLAY_OPTION == 2 ? Inventec.Common.SignFile.Constans.SIGN_TEXT_FORMAT_3__NO_DATE : EmrSignCFG.SIGN_INFO_DISPLAY_OPTION == 3 ? Inventec.Common.SignFile.Constans.SIGN_TEXT_FORMAT_3__NO_TITLE : EmrSignCFG.SIGN_INFO_DISPLAY_OPTION > 0 ? EmrSignCFG.SIGN_INFO_DISPLAY_OPTION + "" : "";

            return displayConfig;
        }


        private void ProcessWatermark(V_EMR_DOCUMENT document, string tempProcessFile)
        {
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();

                string vlWM = String.Format("{0} - {1} - {2}", loginname, username, Inventec.Common.DateTime.Get.NowAsTimeString());

                string watermarkValue = EmrDocumentCFG.WARTERMARK__VALUE_OPTION;
                if (document != null && !String.IsNullOrWhiteSpace(watermarkValue))
                {
                    vlWM = watermarkValue.Replace("<#DOCUMENT_CODE;>", document.DOCUMENT_CODE)
                    .Replace("<#DOCUMENT_NAME;>", document.DOCUMENT_NAME)
                    .Replace("<#TREATMENT_CODE;>", document.TREATMENT_CODE)
                    .Replace("<#LOGINNAME;>", loginname)
                    .Replace("<#USER_NAME;>", username)
                    .Replace("<#TIME_NOW;>", Inventec.Common.DateTime.Get.NowAsTimeString())
                    .Replace("<#CREATE_TIME_STR;>", document.CREATE_TIME.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToTimeString(document.CREATE_TIME.Value) : "");
                }

                ProcessFile.AddWatermark(tempProcessFile, vlWM);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        //xóa file 
        private void DeleteFile(string filePath)
        {
            try
            {
                //ktra nếu tồn tại filePath thì xóa 
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception ex)
            {
                // Ghi log hoặc xử lý lỗi khi không thể xóa tệp tin
                Inventec.Common.Logging.LogSystem.Error(string.Format("Error deleting file {0}: {1}", filePath, ex));
            }
        }

        private BaseFont GetBaseFont()
        {
            string TAHOMA_TFF = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "tahoma.ttf");

            //Create a base font object making sure to specify IDENTITY-H
            return BaseFont.CreateFont(TAHOMA_TFF, BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
        }

        private string CreateDocumentMergeFiles(List<MemoryStream> data, string extension)
        {
            string result = "";
            string desFileJoined = EMR.UTILITY.FileUtil.GenerateTempFileWithin();
            try
            {
                if (IsNotNullOrEmpty(data))
                {
                    if (IsPdf(extension))
                    {
                        InsertPages(data, desFileJoined);
                    }
                    else
                    {
                        foreach (var streamSource in data)
                        {
                            streamSource.Position = 0;
                            using (Stream saveFile = File.Open(desFileJoined, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite))
                                streamSource.CopyTo(saveFile);
                        }
                    }

                    if (File.Exists(desFileJoined))
                    {
                        result = Convert.ToBase64String(File.ReadAllBytes(desFileJoined));
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            finally
            {
                this.DeleteFile(desFileJoined);
            }
            return result;
        }

        private void InsertPages(List<MemoryStream> streamListJoin, string desFileJoined)
        {
            using (Stream currentStream = File.Open(desFileJoined, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite))
            {
                var pdfConcat = new iTextSharp.text.pdf.PdfConcatenate(currentStream);
                if (IsNotNullOrEmpty(streamListJoin))
                {
                    foreach (var file in streamListJoin)
                    {
                        List<int> pages = new List<int>();
                        file.Position = 0;
                        using (var pdfReader = new iTextSharp.text.pdf.PdfReader(file))
                        {
                            for (int i = 0; i <= pdfReader.NumberOfPages; i++)
                            {
                                pages.Add(i);
                            }
                            pdfReader.SelectPages(pages);
                            pdfConcat.AddPages(pdfReader);
                        }
                    }
                }
                try
                {
                    pdfConcat.Close();
                }
                catch { }
            }
        }

        private bool IsPdf(string extension)
        {
            return extension != null && extension.ToUpper() == Constant.DOCUMENT_FILE_TYPE_PDF;
        }

        private bool IsXml(string extension)
        {
            return extension != null && extension.ToUpper() == Constant.DOCUMENT_FILE_TYPE_XML;
        }

        private bool IsJson(string extension)
        {
            return extension != null && extension.ToUpper() == Constant.DOCUMENT_FILE_TYPE_JSON;
        }

        private bool IsImage(string extension)
        {
            return extension != null && Constant.DOCUMENT_FILE_TYPE_IMAGES.Contains(extension.ToUpper());
        }
    }
}
