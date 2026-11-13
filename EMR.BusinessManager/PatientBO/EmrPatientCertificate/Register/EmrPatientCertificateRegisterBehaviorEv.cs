using EMR.ConfigManager;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetPatientBO;
using EMR.GetManager.GetPatientBO.EmrPatientCertificate.Ev;
using EMR.GetManager.GetTreatmentBO;
using EMR.GetManager.GetTreatmentBO.EmrTreatment.Ev;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;

namespace EMR.BusinessManager.PatientBO.EmrPatientCertificate.Register
{
    class EmrPatientCertificateRegisterBehaviorEv : BusinessBase, IExecute
    {
        private EmrPatientCertificateRegisterSDO entity;
        private EMR_PATIENT_CERTIFICATE recentData;
        private bool isRun = false;

        internal EmrPatientCertificateRegisterBehaviorEv(EmrPatientCertificateRegisterSDO data)
            : base()
        {
            this.entity = data;
        }

        internal EmrPatientCertificateRegisterBehaviorEv(CommonParam param, EmrPatientCertificateRegisterSDO data)
            : base(param)
        {
            this.entity = data;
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
                    resultData = this.recentData;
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
                // EMR.HSM.CMC.INTEGRATE_OPTION khac 0: nen tang CMC (HubCA, CSign), nguoc lai 2ID nhu cu
                bool isCmcHubCa = EmrSignCFG.IS_CMC_PLATFORM;

                bool valid = true;
                valid = valid && IsNotNull(this.entity);
                // CMC: tu dien cac truong con trong tu ho so da luu (CTS dang ky truoc, ho so dieu tri)
                valid = valid && (!isCmcHubCa || this.FillFromPatientRecords(this.entity));
                valid = valid && (isCmcHubCa ? this.VerifyCmcHubCa(param, this.entity) : this.Verify(param, this.entity));
                // CMC: file anh 2 mat CCCD phai duoc Vien ky so truoc khi gui cap CTS
                // valid = valid && (!isCmcHubCa || this.ProcessCitizenIdentifyFile(this.entity));
                if (valid)
                {
                    EMR.HSMServer.CertificateData hsmData = new HSMServer.CertificateData();
                    hsmData.Cmnd = this.entity.citizenIdentify;
                    hsmData.Key = this.entity.citizenIdentify;

                    // CMC: cert.certAlias la certAlias do CMC sinh khi tao CTS, luu vao SERIAL_NUMBER de ky ve sau
                    var hsmServer = HSMServer.CertificateFactory.GetProcessor(param, hsmData, EmrSignCFG.HSMIntegrateOption.HSM_CMC);
                    var cert = hsmServer != null ? hsmServer.Register(this.entity) : null;
                    if (cert != null)
                    {

                        EmrPatientCertificateFilterQuery filter = new EmrPatientCertificateFilterQuery();
                        filter.CCCD_NUMBER__EXACT = this.entity.citizenIdentify;
                        List<EMR_PATIENT_CERTIFICATE> listData = new GetPatientBusiness().Get<List<EMR_PATIENT_CERTIFICATE>>(filter);

                        if (listData != null && listData.Count > 0)
                        {
                            this.recentData = listData.FirstOrDefault();
                            recentData.EXPIRED_DATE = cert.validTo;
                            recentData.CCCD_NUMBER = this.entity.citizenIdentify;
                            recentData.SERIAL_NUMBER = cert.certAlias;
                            recentData.DATE_OF_EXPIRY = StringToLongTime(this.entity.dateOfExpired);
                            recentData.DATE_OF_PROVIDE = StringToLongTime(this.entity.dateOfProvide);
                            recentData.DOB = StringToLongTime(this.entity.dateOfBirth);
                            recentData.FULL_NAME = this.entity.fullName;
                            recentData.GENDER_NAME = this.entity.gender;
                            recentData.NATIONALITY = this.entity.nationality;
                            recentData.PATIENT_CODE = this.entity.PatientCode;
                            recentData.PLACE_OF_PROVIDE = this.entity.placeOfProvide;
                            recentData.PLACE_OF_RESIDENCE = this.entity.placeOfResidence;
                            recentData.PLACE_ORIGIN = this.entity.placeOfOrigin;
                            recentData.SIGN_IMAGE = Convert.FromBase64String(this.entity.signatureImage);

                            if (!DAOWorker.EmrPatientCertificateDAO.Update(recentData))
                            {
                                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrPatientCertificate__TaoThatBai);
                                throw new Exception("tao EMR_PATIENT_CERTIFICATE that bai");
                            }
                        }
                        else
                        {
                            this.recentData = new EMR_PATIENT_CERTIFICATE();
                            recentData.EXPIRED_DATE = cert.validTo;
                            recentData.CCCD_NUMBER = this.entity.citizenIdentify;
                            recentData.SERIAL_NUMBER = cert.certAlias;
                            recentData.DATE_OF_EXPIRY = StringToLongTime(this.entity.dateOfExpired);
                            recentData.DATE_OF_PROVIDE = StringToLongTime(this.entity.dateOfProvide);
                            recentData.DOB = StringToLongTime(this.entity.dateOfBirth);
                            recentData.FULL_NAME = this.entity.fullName;
                            recentData.GENDER_NAME = this.entity.gender;
                            recentData.NATIONALITY = this.entity.nationality;
                            recentData.PATIENT_CODE = this.entity.PatientCode;
                            recentData.PLACE_OF_PROVIDE = this.entity.placeOfProvide;
                            recentData.PLACE_OF_RESIDENCE = this.entity.placeOfResidence;
                            recentData.PLACE_ORIGIN = this.entity.placeOfOrigin;
                            recentData.SIGN_IMAGE = Convert.FromBase64String(this.entity.signatureImage);

                            if (!DAOWorker.EmrPatientCertificateDAO.Create(recentData))
                            {
                                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrPatientCertificate__TaoThatBai);
                                throw new Exception("tao EMR_PATIENT_CERTIFICATE that bai");
                            }
                        }

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrPatientCertificate_PhatHanhChungThuThatBai, ex.Message);
            }
            return result;
        }

        /// <summary>
        /// 14/01/2003 -> 20030114000000
        /// Truong hop khong phai ngay (vd "Khong thoi han") -> tra ve null, khong throw
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        private long? StringToLongTime(string time)
        {
            long? result = null;
            if (!String.IsNullOrWhiteSpace(time))
            {
                DateTime dt;
                if (DateTime.TryParseExact(time.Trim(), "dd/MM/yyyy",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out dt))
                {
                    result = long.Parse(dt.ToString("yyyyMMdd") + "000000");
                }
            }

            return result;
        }

        private bool Verify(CommonParam param, EmrPatientCertificateRegisterSDO data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (data.citizenIdentify == null) throw new ArgumentNullException("số CCCD");
                if (data.fullName == null) throw new ArgumentNullException("họ và tên");
                if (data.dateOfBirth == null) throw new ArgumentNullException("ngày sinh");
                if (data.dateOfExpired == null) throw new ArgumentNullException("hạn thẻ");
                if (data.gender == null) throw new ArgumentNullException("giới tính");
                if (data.nationality == null) throw new ArgumentNullException("quốc tịch    ");
                if (data.placeOfOrigin == null) throw new ArgumentNullException("quê quán");
                //if (data.placeOfResidence == null) throw new ArgumentNullException("địa chỉ thường trú");
                //if (data.placeOfProvide == null) throw new ArgumentNullException("nơi cấp");
                //if (data.dateOfProvide == null) throw new ArgumentNullException("ngày cấp");
                if (data.faceImage == null) throw new ArgumentNullException("ảnh chân dung");
                if (data.signatureImage == null) throw new ArgumentNullException("chữ ký");
                if (data.sodData == null) throw new ArgumentNullException("thông tin bảo mật của CCCD");
                if (data.dg13DataB64 == null) throw new ArgumentNullException("thông tin bảo mật của CCCD");
                if (data.dg14DataB64 == null) throw new ArgumentNullException("thông tin bảo mật của CCCD");
                if (data.dg1DataB64 == null) throw new ArgumentNullException("thông tin bảo mật của CCCD");
                if (data.dg2DataB64 == null) throw new ArgumentNullException("thông tin bảo mật của CCCD");
            }         
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__ThieuThongTinBatBuoc_Col, ex.ParamName);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                result = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// Tu dien thong tin con thieu tu ho so da luu, gia tri client gui len luon duoc uu tien:
        /// 1. EMR_TREATMENT moi nhat theo PatientCode: lay CCCD neu client chua gui; CCCD client gui khac CCCD ho so thi chan.
        /// 2. EMR_PATIENT_CERTIFICATE theo CCCD (lan dang ky truoc, du lieu doc tu chip): ho ten, ngay sinh, gioi tinh,
        ///    quoc tich, que quan, thuong tru, noi cap, ngay cap, ngay het han.
        /// 3. EMR_TREATMENT: ho ten, ngay sinh, gioi tinh, noi cap, ngay cap.
        /// Anh CCCD, anh khuon mat, chu ky van lay tu client (chup tai thoi diem dang ky).
        /// </summary>
        private bool FillFromPatientRecords(EmrPatientCertificateRegisterSDO data)
        {
            try
            {
                // Ngay doc tu chip (man doc CCCD gui nguyen chuoi cua thiet bi) => dd/MM/yyyy theo dinh dang CMC
                data.dateOfBirth = NormalizeCardDate(data.dateOfBirth);
                data.dateOfProvide = NormalizeCardDate(data.dateOfProvide);
                data.dateOfExpired = NormalizeCardDate(data.dateOfExpired);

                EMR_TREATMENT treatment = null;
                if (!String.IsNullOrWhiteSpace(data.PatientCode))
                {
                    EmrTreatmentFilterQuery treatmentFilter = new EmrTreatmentFilterQuery();
                    treatmentFilter.PATIENT_CODE__EXACT = data.PatientCode.Trim();
                    List<EMR_TREATMENT> treatments = new GetTreatmentBusiness().Get<List<EMR_TREATMENT>>(treatmentFilter);
                    if (treatments != null && treatments.Count > 0)
                    {
                        treatment = treatments.OrderByDescending(o => o.IN_TIME).FirstOrDefault();
                    }
                }

                if (treatment != null && !String.IsNullOrWhiteSpace(treatment.CCCD_NUMBER))
                {
                    if (String.IsNullOrWhiteSpace(data.citizenIdentify))
                    {
                        data.citizenIdentify = treatment.CCCD_NUMBER.Trim();
                    }
                    else if (!String.Equals(data.citizenIdentify.Trim(), treatment.CCCD_NUMBER.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        param.Messages.Add(String.Format("Số CCCD {0} không khớp với hồ sơ của bệnh nhân {1} (CCCD trong hồ sơ: {2}).", data.citizenIdentify, data.PatientCode, treatment.CCCD_NUMBER));
                        return false;
                    }
                }

                if (!String.IsNullOrWhiteSpace(data.citizenIdentify))
                {
                    EmrPatientCertificateFilterQuery certificateFilter = new EmrPatientCertificateFilterQuery();
                    certificateFilter.CCCD_NUMBER__EXACT = data.citizenIdentify.Trim();
                    List<EMR_PATIENT_CERTIFICATE> certificates = new GetPatientBusiness().Get<List<EMR_PATIENT_CERTIFICATE>>(certificateFilter);
                    EMR_PATIENT_CERTIFICATE certificate = certificates != null ? certificates.FirstOrDefault() : null;
                    if (certificate != null)
                    {
                        data.fullName = FirstNotEmpty(data.fullName, certificate.FULL_NAME);
                        data.dateOfBirth = FirstNotEmpty(data.dateOfBirth, TimeNumberToDate(certificate.DOB));
                        data.gender = FirstNotEmpty(data.gender, certificate.GENDER_NAME);
                        data.nationality = FirstNotEmpty(data.nationality, certificate.NATIONALITY);
                        data.placeOfOrigin = FirstNotEmpty(data.placeOfOrigin, certificate.PLACE_ORIGIN);
                        data.placeOfResidence = FirstNotEmpty(data.placeOfResidence, certificate.PLACE_OF_RESIDENCE);
                        data.placeOfProvide = FirstNotEmpty(data.placeOfProvide, certificate.PLACE_OF_PROVIDE);
                        data.dateOfProvide = FirstNotEmpty(data.dateOfProvide, TimeNumberToDate(certificate.DATE_OF_PROVIDE));
                        data.dateOfExpired = FirstNotEmpty(data.dateOfExpired, TimeNumberToDate(certificate.DATE_OF_EXPIRY));
                        data.PatientCode = FirstNotEmpty(data.PatientCode, certificate.PATIENT_CODE);
                    }
                }

                if (treatment != null)
                {
                    data.fullName = FirstNotEmpty(data.fullName, treatment.VIR_PATIENT_NAME);
                    if (treatment.IS_HAS_NOT_DAY_DOB != 1)
                    {
                        data.dateOfBirth = FirstNotEmpty(data.dateOfBirth, TimeNumberToDate(treatment.DOB));
                    }
                    data.gender = FirstNotEmpty(data.gender, treatment.GENDER_NAME);
                    data.placeOfProvide = FirstNotEmpty(data.placeOfProvide, treatment.CCCD_PLACE);
                    data.dateOfProvide = FirstNotEmpty(data.dateOfProvide, TimeNumberToDate(treatment.CCCD_DATE));
                }

                // CCCD chi cap cho cong dan Viet Nam
                data.nationality = FirstNotEmpty(data.nationality, "Việt Nam");
                // Chip CCCD khong chua noi cap: con trong thi suy theo ngay cap
                data.placeOfProvide = FirstNotEmpty(data.placeOfProvide, DefaultPlaceOfProvide(data.dateOfProvide));
                return true;
            }
            catch (Exception ex)
            {
                // Khong chan dang ky: truong nao con thieu se duoc VerifyCmcHubCa bao loi
                LogSystem.Error(ex);
                return true;
            }
        }

        private static readonly string[] CARD_DATE_FORMATS = new string[] { "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "yyyy-MM-dd", "yyyyMMdd", "ddMMyyyy" };

        /// <summary>Ngay tren the o cac dinh dang thuong gap => dd/MM/yyyy; chuoi khong phai ngay (vd "Khong thoi han") giu nguyen</summary>
        private static string NormalizeCardDate(string value)
        {
            if (String.IsNullOrWhiteSpace(value)) return value;
            foreach (string format in CARD_DATE_FORMATS)
            {
                DateTime date;
                if (DateTime.TryParseExact(value.Trim(), format, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out date)
                    && date.Year >= 1900 && date.Year <= 2100)
                {
                    return date.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                }
            }
            return value;
        }

        /// <summary>
        /// Noi cap theo ngay cap (dd/MM/yyyy) cua the co chip: the Can cuoc tu 01/07/2024 (Luat Can cuoc 2023) do Bo Cong an cap;
        /// CCCD gan chip cap truoc do do Cuc Canh sat quan ly hanh chinh ve trat tu xa hoi cap. Khong doc duoc ngay thi tra ve null.
        /// </summary>
        private static string DefaultPlaceOfProvide(string dateOfProvide)
        {
            DateTime date;
            if (String.IsNullOrWhiteSpace(dateOfProvide)
                || !DateTime.TryParseExact(dateOfProvide.Trim(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out date))
            {
                return null;
            }
            return date >= new DateTime(2024, 7, 1) ? "Bộ Công an" : "Cục Cảnh sát quản lý hành chính về trật tự xã hội";
        }

        private static string FirstNotEmpty(string value, string fallback)
        {
            return !String.IsNullOrWhiteSpace(value) ? value : (!String.IsNullOrWhiteSpace(fallback) ? fallback.Trim() : value);
        }

        /// <summary>yyyyMMddHHmmss -> dd/MM/yyyy (dinh dang ngay cua CMC)</summary>
        private static string TimeNumberToDate(long? timeNumber)
        {
            if (!timeNumber.HasValue || timeNumber.Value <= 0) return null;
            string s = timeNumber.Value.ToString();
            if (s.Length < 8) return null;
            return s.Substring(6, 2) + "/" + s.Substring(4, 2) + "/" + s.Substring(0, 4);
        }

        /// <summary>
        /// Kiem tra du lieu dang ky CTS qua CMC (truong bat buoc theo tai lieu HubCA RA). Kiem tra C06 bang du lieu chip CCCD
        /// doc qua thiet bi (sodData, dg1/dg2/dg13DataB64; HubCA tu goi C06), khong can anh 2 mat CCCD; client gui san
        /// citizenIdentifyFile thi van nhan. Moi du lieu phai hop le TRUOC khi goi CMC de khong xay ra truong hop CMC da cap CTS roi EMR moi loi.
        /// </summary>
        private bool VerifyCmcHubCa(CommonParam param, EmrPatientCertificateRegisterSDO data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (String.IsNullOrWhiteSpace(data.citizenIdentify)) throw new ArgumentNullException("số CCCD");
                if (String.IsNullOrWhiteSpace(data.fullName)) throw new ArgumentNullException("họ và tên");
                if (String.IsNullOrWhiteSpace(data.dateOfBirth)) throw new ArgumentNullException("ngày sinh");
                if (String.IsNullOrWhiteSpace(data.dateOfExpired)) throw new ArgumentNullException("hạn thẻ");
                if (String.IsNullOrWhiteSpace(data.gender)) throw new ArgumentNullException("giới tính");
                if (String.IsNullOrWhiteSpace(data.nationality)) throw new ArgumentNullException("quốc tịch");
                if (String.IsNullOrWhiteSpace(data.placeOfOrigin)) throw new ArgumentNullException("quê quán");
                if (String.IsNullOrWhiteSpace(data.placeOfResidence)) throw new ArgumentNullException("nơi thường trú");
                if (String.IsNullOrWhiteSpace(data.placeOfProvide)) throw new ArgumentNullException("nơi cấp");
                if (String.IsNullOrWhiteSpace(data.dateOfProvide)) throw new ArgumentNullException("ngày cấp");
                if (String.IsNullOrWhiteSpace(data.phone) && String.IsNullOrWhiteSpace(data.email)) throw new ArgumentNullException("số điện thoại hoặc email");
                if (String.IsNullOrWhiteSpace(data.faceImage)) throw new ArgumentNullException("ảnh khuôn mặt");
                if (String.IsNullOrWhiteSpace(data.signatureImage)) throw new ArgumentNullException("chữ ký");
                bool hasChipData = !String.IsNullOrWhiteSpace(data.sodData) && !String.IsNullOrWhiteSpace(data.dg1DataB64)
                    && !String.IsNullOrWhiteSpace(data.dg2DataB64) && !String.IsNullOrWhiteSpace(data.dg13DataB64);
                if (!hasChipData && String.IsNullOrWhiteSpace(data.citizenIdentifyFile))
                    throw new ArgumentNullException("dữ liệu chip CCCD (đọc CCCD bằng thiết bị đọc thẻ)");

                data.citizenIdentify = data.citizenIdentify.Trim();
                if (!Regex.IsMatch(data.citizenIdentify, "^[0-9]{12}$"))
                {
                    param.Messages.Add("Số CCCD phải gồm đúng 12 chữ số.");
                    return false;
                }

                data.faceImage = NormalizeBase64(data.faceImage);
                data.signatureImage = NormalizeBase64(data.signatureImage);
                data.citizenIdentifyFile = NormalizeBase64(data.citizenIdentifyFile);
                data.sodData = NormalizeBase64(data.sodData);
                data.dg1DataB64 = NormalizeBase64(data.dg1DataB64);
                data.dg2DataB64 = NormalizeBase64(data.dg2DataB64);
                data.dg13DataB64 = NormalizeBase64(data.dg13DataB64);
                result = result && IsValidBase64(param, data.faceImage, "ảnh khuôn mặt");
                result = result && IsValidBase64(param, data.signatureImage, "ảnh chữ ký");
                result = result && IsValidBase64(param, data.citizenIdentifyFile, "file PDF ảnh CCCD");
                if (hasChipData)
                {
                    result = result && IsValidBase64(param, data.sodData, "chip CCCD (SOD)");
                    result = result && IsValidBase64(param, data.dg1DataB64, "chip CCCD (DG1)");
                    result = result && IsValidBase64(param, data.dg2DataB64, "chip CCCD (DG2)");
                    result = result && IsValidBase64(param, data.dg13DataB64, "chip CCCD (DG13)");
                    result = result && IsChipOfCccd(param, data.dg13DataB64, data.citizenIdentify);
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__ThieuThongTinBatBuoc_Col, ex.ParamName);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                result = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// Chuan bi citizenIdentifyFile: PDF anh 2 mat CCCD, ky bang CKS Vien (certAlias Inventec.Sign.Cmcca.CmcOrgCertAlias tren HubCA).
        /// Neu client da gui san citizenIdentifyFile thi dung nguyen file do.
        /// </summary>
        private bool ProcessCitizenIdentifyFile(EmrPatientCertificateRegisterSDO data)
        {
            try
            {
                if (!String.IsNullOrWhiteSpace(data.citizenIdentifyFile))
                {
                    LogSystem.Info("CMC: dung citizenIdentifyFile do client gui, CCCD=" + data.citizenIdentify);
                    return true;
                }

                byte[] pdf = BuildCitizenIdentifyPdf(data.cccdFrontImage, data.cccdBackImage);
                byte[] signedPdf = this.SignByOrgCertificate(pdf);
                if (signedPdf == null || signedPdf.Length == 0)
                {
                    return false;
                }
                data.citizenIdentifyFile = Convert.ToBase64String(signedPdf);
                LogSystem.Info(String.Format("CMC: da ky citizenIdentifyFile bang CKS Vien, CCCD={0}, kich thuoc={1} byte", data.citizenIdentify, signedPdf.Length));
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.Messages.Add("Tạo file PDF ảnh CCCD thất bại: " + ex.Message);
                return false;
            }
        }

        /// <summary>PDF 1 trang A4: anh CCCD mat truoc (tren) va mat sau (duoi)</summary>
        private static byte[] BuildCitizenIdentifyPdf(string frontBase64, string backBase64)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                iTextSharp.text.Document doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 36f, 36f, 36f, 36f);
                iTextSharp.text.pdf.PdfWriter writer = iTextSharp.text.pdf.PdfWriter.GetInstance(doc, ms);
                writer.CloseStream = false;
                doc.Open();
                float maxWidth = doc.PageSize.Width - doc.LeftMargin - doc.RightMargin;
                float maxHeight = (doc.PageSize.Height - doc.TopMargin - doc.BottomMargin - 24f) / 2f;
                foreach (string imageBase64 in new string[] { frontBase64, backBase64 })
                {
                    iTextSharp.text.Image image = iTextSharp.text.Image.GetInstance(Convert.FromBase64String(imageBase64));
                    image.ScaleToFit(maxWidth, maxHeight);
                    image.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                    doc.Add(image);
                    doc.Add(new iTextSharp.text.Paragraph(" "));
                }
                doc.Close();
                return ms.ToArray();
            }
        }

        private HSMServer.IHSMServer orgHsmServer;

        /// <summary>Ky PDF bang CKS to chuc (CKS Vien) qua CMC HubCA</summary>
        private byte[] SignByOrgCertificate(byte[] pdf)
        {
            string orgCertAlias = HSMServer.CMC.CmcPlatformConfig.OrgCertAlias;
            if (String.IsNullOrWhiteSpace(orgCertAlias))
            {
                param.Messages.Add("Chưa cấu hình chứng thư số của Viện (Inventec.Sign.Cmcca.CmcOrgCertAlias) để ký file ảnh CCCD.");
                return null;
            }

            HSMServer.HSMData hsmData = new HSMServer.HSMData();
            hsmData.Key = orgCertAlias;
            hsmData.IsPatientSign = false;
            this.orgHsmServer = HSMServer.HSMFactory.GetProcessor(param, hsmData, EmrSignCFG.HSMIntegrateOption.HSM_CMC);
            string certBase64 = this.orgHsmServer != null ? this.orgHsmServer.GetCertificate() : null;
            if (String.IsNullOrWhiteSpace(certBase64))
            {
                param.Messages.Add("Không lấy được chứng thư số của Viện (certAlias = " + orgCertAlias + ") trên CMC HubCA.");
                return null;
            }
            X509Certificate2 certificate = new X509Certificate2(Convert.FromBase64String(certBase64));

            Inventec.Common.SignFile.DisplayConfig displayConfig = new Inventec.Common.SignFile.DisplayConfig();
            displayConfig.IsDisplaySignature = false;
            displayConfig.TypeDisplay = Inventec.Common.SignFile.Constans.DISPLAY_RECTANGLE_TEXT;
            displayConfig.TextFormat = new Inventec.Common.SignFile.FontConfig();
            displayConfig.NumberPageSign = 1;
            displayConfig.SignDate = DateTime.Now;

            Inventec.Common.SignFile.TimestampConfig timestampConfig = new Inventec.Common.SignFile.TimestampConfig();
            timestampConfig.UseTimestamp = false;

            string message = null;
            using (MemoryStream input = new MemoryStream(pdf))
            using (MemoryStream output = new MemoryStream())
            {
                Inventec.Common.SignFile.SignPdfFile signPdf = new Inventec.Common.SignFile.SignPdfFile();
                bool signed = signPdf.SignPDF(certificate, input, output, "Xác nhận ảnh CCCD của người đăng ký chứng thư số", null, timestampConfig, displayConfig, this.GetOrgHsmResponseData, ref message, false);
                if (!signed)
                {
                    LogSystem.Warn("CMC: ky citizenIdentifyFile bang CKS Vien that bai. " + message);
                    param.Messages.Add("Ký số file ảnh CCCD bằng chứng thư số của Viện thất bại" + (String.IsNullOrWhiteSpace(message) ? "." : ": " + message));
                    return null;
                }
                return output.ToArray();
            }
        }

        private string GetOrgHsmResponseData(string hashData, ref string errMessage)
        {
            try
            {
                return this.orgHsmServer.SignHash(hashData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        private static string NormalizeBase64(string value)
        {
            if (String.IsNullOrWhiteSpace(value)) return value;
            string result = value.Trim();
            int comma = result.IndexOf(',');
            if (result.StartsWith("data:", StringComparison.OrdinalIgnoreCase) && comma > 0)
            {
                result = result.Substring(comma + 1);
            }
            return result.Replace("\r", "").Replace("\n", "").Replace(" ", "");
        }

        /// <summary>
        /// DG13 cua CCCD gan chip chua so CCCD (chuoi ky tu). Khong thay so CCCD dang dang ky thi du lieu chip la cua the khac
        /// (doc nham the, sua so CCCD sau khi doc) => tu choi truoc khi goi CMC, tranh cap CTS cho CCCD nay bang chip cua nguoi khac.
        /// </summary>
        private static bool IsChipOfCccd(CommonParam param, string dg13Base64, string cccd)
        {
            byte[] dg13 = Convert.FromBase64String(dg13Base64);
            foreach (Encoding encoding in new Encoding[] { Encoding.ASCII, Encoding.BigEndianUnicode, Encoding.Unicode })
            {
                if (IndexOfBytes(dg13, encoding.GetBytes(cccd)) >= 0)
                {
                    return true;
                }
            }
            LogSystem.Warn("CMC: DG13 khong chua so CCCD dang dang ky " + cccd + ", do dai DG13=" + dg13.Length);
            param.Messages.Add("Dữ liệu chip CCCD không khớp số CCCD " + cccd + ". Vui lòng đọc lại CCCD của người đăng ký.");
            return false;
        }

        private static int IndexOfBytes(byte[] data, byte[] pattern)
        {
            if (data == null || pattern == null || pattern.Length == 0 || data.Length < pattern.Length) return -1;
            for (int i = 0; i <= data.Length - pattern.Length; i++)
            {
                int j = 0;
                while (j < pattern.Length && data[i + j] == pattern[j]) j++;
                if (j == pattern.Length) return i;
            }
            return -1;
        }

        private static bool IsValidBase64(CommonParam param, string value, string fieldName)
        {
            if (String.IsNullOrWhiteSpace(value)) return true;
            try
            {
                Convert.FromBase64String(value);
                return true;
            }
            catch (FormatException)
            {
                param.Messages.Add("Dữ liệu " + fieldName + " không đúng định dạng base64.");
                return false;
            }
        }

        void IExecute.Rollback()
        {
            try
            {
                if (IsNotNull(this.recentData))
                {
                    if (!DAOWorker.EmrPatientCertificateDAO.Truncate(this.recentData))
                    {
                        LogSystem.Warn("Rollback that bai. Kiem tra lai du lieu");
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
