using EMR.CheckBusiness.EmrPatientCertificate;
using EMR.ConfigManager;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetPatientBO;
using EMR.GetManager.GetPatientBO.EmrPatientCertificate.Ev;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EMR.BusinessManager.PatientBO.EmrPatientCertificate.Check
{
    class EmrPatientCertificateCheckBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_PATIENT_CERTIFICATE> recentPatientCertificate = new List<EMR_PATIENT_CERTIFICATE>();
        private EmrPatientCertificateCheckSDO entity;
        private EMR_PATIENT_CERTIFICATE ResultData;
        private EMR_PATIENT_CERTIFICATE before;
        private bool isRun = false;

        internal EmrPatientCertificateCheckBehaviorEv(EmrPatientCertificateCheckSDO data)
            : base()
        {
            this.entity = data;
        }

        internal EmrPatientCertificateCheckBehaviorEv(CommonParam param, EmrPatientCertificateCheckSDO data)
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
                    resultData = this.ResultData;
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
                bool valid = true;
                valid = valid && IsNotNull(this.entity);
                valid = valid && IsNotNull(this.entity.CccdNumber);
                if (valid)
                {
                    EMR.HSMServer.CertificateData hsmData = new HSMServer.CertificateData();
                    hsmData.Cmnd = this.entity.CccdNumber;
                    hsmData.Key = this.entity.CccdNumber;

                    EmrPatientCertificateFilterQuery filter = new EmrPatientCertificateFilterQuery();
                    filter.CCCD_NUMBER__EXACT = this.entity.CccdNumber;
                    List<EMR_PATIENT_CERTIFICATE> listData = new GetPatientBusiness().Get<List<EMR_PATIENT_CERTIFICATE>>(filter);
                    if (listData != null && listData.Count > 0)
                    {
                        //CCCD là UK nên lấy giá trị đầu tiên
                        ResultData = listData.FirstOrDefault();

                        AutoMapper.Mapper.CreateMap<EMR_PATIENT_CERTIFICATE, EMR_PATIENT_CERTIFICATE>();
                        before = AutoMapper.Mapper.Map<EMR_PATIENT_CERTIFICATE>(ResultData);
                        if (!String.IsNullOrWhiteSpace(ResultData.SERIAL_NUMBER))
                        {
                            //Trường hợp hết hạn sử dụng(EXPIRED_DATE nhỏ hơn ngày hiện tại) thực hiện gọi hàm cập nhật trạng thái chứng thư
                            if (ResultData.EXPIRED_DATE.HasValue && ResultData.EXPIRED_DATE < (Inventec.Common.DateTime.Get.Now() ?? 0))
                            {
                                var hsmServer = HSMServer.CertificateFactory.GetProcessor(param, hsmData, EmrSignCFG.HSMIntegrateOption.HSM_CMC);
                                if (hsmServer != null && hsmServer.ChangeActive())
                                {
                                    var cert = hsmServer.GetCertificate();
                                    if (cert != null)
                                    {
                                        ResultData.EXPIRED_DATE = cert.validTo;
                                        if (!DAOWorker.EmrPatientCertificateDAO.Update(ResultData))
                                        {
                                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrSigner__SuaThatBai);
                                            throw new Exception("Sua EMR_PATIENT_CERTIFICATE that bai");
                                        }
                                    }
                                }
                            }
                        }
                    }

                    //Trường hợp không có hoặc serial null thực hiện gọi sang hệ thống tích hợp.
                    //CMC: chỉ dùng bản ghi của mình (certAlias lưu khi phát hành). Theo CMC, xóa bản ghi bên mình thì phát hành lại
                    //(CMC vẫn giữ chứng thư cũ) nên không lấy lại chứng thư cũ trên HubCA theo số CCCD.
                    if (!EmrSignCFG.IS_CMC_PLATFORM && (ResultData == null || String.IsNullOrWhiteSpace(ResultData.SERIAL_NUMBER)))
                    {
                        var hsmServer = HSMServer.CertificateFactory.GetProcessor(param, hsmData, EmrSignCFG.HSMIntegrateOption.HSM_CMC);
                        var cert = hsmServer != null ? hsmServer.GetCertificate() : null;
                        if (cert != null)
                        {
                            if (ResultData == null)
                                ResultData = new EMR_PATIENT_CERTIFICATE();
                            ResultData.EXPIRED_DATE = cert.validTo;
                            ResultData.CCCD_NUMBER = this.entity.CccdNumber;
                            ResultData.SERIAL_NUMBER = cert.certAlias;
                            var dict = ParseDistinguishedName(cert.subjectDn);
                            if (dict != null)
                            {
                                if (String.IsNullOrWhiteSpace(ResultData.FULL_NAME) && dict.ContainsKey("CN"))
                                {
                                    ResultData.FULL_NAME = dict["CN"];
                                }

                                if (String.IsNullOrWhiteSpace(ResultData.PLACE_ORIGIN) && dict.ContainsKey("L"))
                                {
                                    ResultData.PLACE_ORIGIN = dict["L"];
                                }

                                if (String.IsNullOrWhiteSpace(ResultData.PLACE_OF_PROVIDE) && dict.ContainsKey("ST"))
                                {
                                    ResultData.PLACE_OF_PROVIDE = dict["ST"];
                                }
                            }

                            if (ResultData.ID > 0)
                            {
                                if (!DAOWorker.EmrPatientCertificateDAO.Update(ResultData))
                                {
                                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrPatientCertificate__SuaThatBai);
                                    throw new Exception("Sua EMR_PATIENT_CERTIFICATE that bai");
                                }
                            }
                            else
                            {
                                if (!DAOWorker.EmrPatientCertificateDAO.Create(ResultData))
                                {
                                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrPatientCertificate__TaoThatBai);
                                    throw new Exception("tao EMR_PATIENT_CERTIFICATE that bai");
                                }
                            }
                        }
                    }

                    if (IsNotNull(before))
                    {
                        this.recentPatientCertificate.Add(before);
                    }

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

        static Dictionary<string, string> ParseDistinguishedName(string dn)
        {
            var pairs = SplitTopLevel(dn, ','); // tách các cặp key=value
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in pairs)
            {
                var trimmed = p.Trim();
                if (trimmed.Length == 0) continue;

                // tìm dấu '=' đầu tiên
                int idx = trimmed.IndexOf('=');
                if (idx <= 0) continue;
                string key = trimmed.Substring(0, idx).Trim();
                string value = trimmed.Substring(idx + 1).Trim();

                // bỏ quote nếu có
                if (value.Length >= 2 && ((value.StartsWith("\"") && value.EndsWith("\"")) || (value.StartsWith("'") && value.EndsWith("'"))))
                {
                    value = value.Substring(1, value.Length - 2);
                }

                // xử lý escape sequences: thay "\," -> "," và "\\" -> "\"
                value = value.Replace("\\,", ",").Replace("\\\\", "\\");

                // nếu đã có key, giữ giá trị đầu hoặc nối tùy cần
                if (!result.ContainsKey(key))
                    result[key] = value;
            }
            return result;
        }

        // tách chuỗi theo dấu phân cách nhưng bảo toàn các phân đoạn được quote hoặc escape
        static List<string> SplitTopLevel(string s, char separator)
        {
            var parts = new List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;
            char quoteChar = '\0';
            bool escape = false;

            foreach (char c in s)
            {
                if (escape)
                {
                    sb.Append(c);
                    escape = false;
                    continue;
                }

                if (c == '\\')
                {
                    // bắt đầu escape
                    escape = true;
                    // không append '\' bây giờ; append phần escaped phía trên
                    continue;
                }

                if (inQuotes)
                {
                    if (c == quoteChar)
                    {
                        inQuotes = false;
                        sb.Append(c);
                    }
                    else
                    {
                        sb.Append(c);
                    }
                    continue;
                }
                else
                {
                    if (c == '"' || c == '\'')
                    {
                        inQuotes = true;
                        quoteChar = c;
                        sb.Append(c);
                        continue;
                    }

                    if (c == separator)
                    {
                        parts.Add(sb.ToString());
                        sb.Clear();
                        continue;
                    }

                    sb.Append(c);
                }
            }

            if (sb.Length > 0)
                parts.Add(sb.ToString());

            return parts;
        }

        void IExecute.Rollback()
        {
            try
            {
                if (IsNotNullOrEmpty(this.recentPatientCertificate))
                {
                    if (!DAOWorker.EmrPatientCertificateDAO.UpdateList(this.recentPatientCertificate))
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
