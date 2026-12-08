using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using Inventec.Sign.ViettelCa;
using Inventec.Sign.ViettelCa.Model;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace EMR.HSMServer.Vietel
{
    class HsmVietelSignProcessor : BusinessBase, IHSMServer
    {
        private static readonly ConcurrentDictionary<string, object> _accountLocks = new ConcurrentDictionary<string, object>();

        private SignProcessor signProcessor;
        public HSMData hSMData;
        public List<Document> documents;
        private int stt = 0;
        EMR_SIGNER_AUTH_TOKEN CertificateAuthenData = null;

        internal HsmVietelSignProcessor(CommonParam param, HSMData data)
            : base(param)
        {
            this.signProcessor = new SignProcessor();

            if (data == null)
            {
                throw new Exception("Sai thong tin cau nguoi ky");
            }

            this.hSMData = data;
            if (IsNotNullOrEmpty(this.hSMData.signHashData.documents))
            {
                documents = new List<Document>();
                foreach (var item in this.hSMData.signHashData.documents)
                {
                    Document doc = new Document(item.document_id, item.document_name);
                    documents.Add(doc);
                }
            }
        }

        public bool CheckSignOffline(object[] data)
        {
            return false;
        }

        public string SignXml(string xmlData)
        {
            return xmlData;
        }

        string IHSMServer.GetCertificate()
        {
            string jsonAuthen = "";
            if (hSMData.GetAuthenJson != null)
            {
                var authen = hSMData.GetAuthenJson((long)EMR.ConfigManager.EmrSignCFG.HSMIntegrateOption.HSM_VIETELCA);
                if (IsNotNullOrEmpty(authen))
                {
                    //lấy chứng thư vẫn lấy phiên có dữ liệu, nhưng phải đúng người ký hiện tại (UserID trong SAD = HsmUserCode)
                    Logging("Vietel GetCertificate: " + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => authen), authen) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => authen), authen), LogType.Info);

                    CertificateAuthenData = authen.OrderByDescending(o => o.EXPIRED_TIME ?? 0).ThenByDescending(o => o.ID).FirstOrDefault(o => !String.IsNullOrWhiteSpace(o.AUTHORIZE_INFO) && IsAuthenOfCurrentSigner(o.AUTHORIZE_INFO));
                    if (IsNotNull(CertificateAuthenData))
                    {
                        jsonAuthen = CertificateAuthenData.AUTHORIZE_INFO;
                    }
                    else if (authen.Any(o => !String.IsNullOrWhiteSpace(o.AUTHORIZE_INFO)))
                    {
                        //có phiên đã lưu nhưng không khớp người ký hiện tại -> log để đối chiếu credentialID với Key/HsmUserCode
                        Inventec.Common.Logging.LogSystem.Info("GetCertificate: khong tim thay phien khop nguoi ky. Key=" + hSMData.Key
                            + ", HsmUserCode=" + hSMData.HsmUserCode
                            + ", AUTHORIZE_INFO_list=[" + String.Join(" | ", authen.Where(o => !String.IsNullOrWhiteSpace(o.AUTHORIZE_INFO)).Select(o => o.AUTHORIZE_INFO)) + "]");
                    }
                }
            }

            Inventec.Common.Logging.LogSystem.Info("jsonAuthen: " + jsonAuthen);
            string cert = this.signProcessor.GetCertificate(hSMData.HsmUserCode, hSMData.Key, jsonAuthen);
            return cert;
        }

        string IHSMServer.SignHash(string hashData)
        {
            if (hSMData.IsUseSavedSessionOnly)
            {
                return SignHashBySavedSession(hashData);
            }

            string rs = null;
            var lockObj = GetLock(hSMData.HsmUserCode);
            lock (lockObj)
            {
                string jsonAuthen = "";
                if (hSMData.GetAuthenJson != null)
                {
                    EMR_SIGNER_AUTH_TOKEN data = null;
                    var authen = hSMData.GetAuthenJson((long)EMR.ConfigManager.EmrSignCFG.HSMIntegrateOption.HSM_VIETELCA);
                    if (IsNotNullOrEmpty(authen))
                    {
                        Logging("Vietel SignHash: " + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => authen), authen), LogType.Info);
                        //giữ nguyên chọn phiên mới nhất để logic phiên ảo/hết hạn chạy đúng
                        data = authen.OrderByDescending(o => o.EXPIRED_TIME ?? 0).ThenByDescending(o => o.ID).FirstOrDefault();
                    }

                    if (data != null)
                    {
                        //phiên mới nhất hết hạn
                        if (data.EXPIRED_TIME.HasValue && data.EXPIRED_TIME < Inventec.Common.DateTime.Get.Now())
                        {
                            //tạo phiên ảo với hạn 1 ngày 
                            //xóa phiên trước đó
                            if (hSMData.UpdateAuthen != null)
                            {
                                long? expireDate = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now.AddDays(1));
                                hSMData.UpdateAuthen("", expireDate, (long)EMR.ConfigManager.EmrSignCFG.HSMIntegrateOption.HSM_VIETELCA, false);
                            }
                            // trả ra thông báo
                            param.Messages.Add("Phiên xác nhận ký hết hiệu lực vui lòng thao tác lại và xác nhận trên app điện thoại");
                            return null;
                        }
                        else if (String.IsNullOrWhiteSpace(data.AUTHORIZE_INFO) && CertificateAuthenData != null &&
                            CertificateAuthenData.EXPIRED_TIME.HasValue && CertificateAuthenData.EXPIRED_TIME > Inventec.Common.DateTime.Get.Now())
                        {
                            //phiên mới nhất là phiên ảo nên lấy lại thông tin của phiên trước đó.
                            jsonAuthen = CertificateAuthenData.AUTHORIZE_INFO;
                        }
                        else if (!String.IsNullOrWhiteSpace(data.AUTHORIZE_INFO) && IsAuthenOfCurrentSigner(data.AUTHORIZE_INFO))
                        {
                            //phiên mới nhất hợp lệ và đúng người ký hiện tại
                            jsonAuthen = data.AUTHORIZE_INFO;
                        }
                        //nếu phiên mới nhất là của người ký khác -> giữ jsonAuthen = "" để tự authorize mới cho đúng người ký
                    }
                }

                Inventec.Common.Logging.LogSystem.Info("jsonAuthen: " + jsonAuthen);

                this.hSMData.signHashData.hashData = new List<string> { hashData };
                this.hSMData.signHashData.userID = hSMData.HsmUserCode;
                this.hSMData.signHashData.documents = new List<Document> { GetCurrentDocument() };
                try
                {
                    rs = this.signProcessor.SignHash(hSMData.signHashData, jsonAuthen, UpdateAuthen);
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Error("Lỗi ký HSM: " + ex.Message);
                    param.Messages.Add(ex.Message);
                    return null;
                }
                stt++;
            }
            return rs;
        }

        /// <summary>
        /// Ký hộ: chỉ dùng phiên đã lưu còn hạn của người ký (GetAuthenJson/UpdateAuthen đã trỏ về người ký).
        /// Không có phiên thì báo lỗi ngay, KHÔNG authorize (sẽ đẩy xác nhận lên app người ký và làm phiên
        /// người ký đang dùng mất hiệu lực), KHÔNG tạo phiên ảo, KHÔNG xóa phiên khi ký lỗi.
        /// Dùng chung khóa theo HsmUserCode với luồng người ký tự ký để hai bên không giẫm chuỗi SAD.
        /// </summary>
        private string SignHashBySavedSession(string hashData)
        {
            string rs = null;
            if (String.IsNullOrWhiteSpace(hSMData.HsmUserCode))
            {
                param.Messages.Add("Thiếu mã người ký (HsmUserCode) nên không ký hộ được");
                return null;
            }

            var lockObj = GetLock(hSMData.HsmUserCode);
            lock (lockObj)
            {
                EMR_SIGNER_AUTH_TOKEN session = null;
                if (hSMData.GetAuthenJson != null)
                {
                    var authen = hSMData.GetAuthenJson((long)EMR.ConfigManager.EmrSignCFG.HSMIntegrateOption.HSM_VIETELCA);
                    if (IsNotNullOrEmpty(authen))
                    {
                        long? now = Inventec.Common.DateTime.Get.Now();
                        session = authen
                            .Where(o => !String.IsNullOrWhiteSpace(o.AUTHORIZE_INFO)
                                && o.EXPIRED_TIME.HasValue && o.EXPIRED_TIME > now
                                && IsAuthenOfCurrentSigner(o.AUTHORIZE_INFO))
                            .OrderByDescending(o => o.EXPIRED_TIME ?? 0)
                            .ThenByDescending(o => o.ID)
                            .FirstOrDefault();
                    }
                }

                if (session == null)
                {
                    Inventec.Common.Logging.LogSystem.Info("Vietel ky ho: khong co phien con han cua nguoi ky. HsmUserCode=" + hSMData.HsmUserCode);
                    param.Messages.Add("Người ký chưa có phiên ký số Viettel còn hiệu lực. Người ký cần ký một văn bản trên EMR và xác nhận trên app điện thoại, sau đó đồng bộ lại");
                    return null;
                }

                this.hSMData.signHashData.hashData = new List<string> { hashData };
                this.hSMData.signHashData.userID = hSMData.HsmUserCode;
                this.hSMData.signHashData.documents = new List<Document> { GetCurrentDocument() };
                try
                {
                    rs = this.signProcessor.SignHashBySavedSession(hSMData.signHashData, session.AUTHORIZE_INFO, UpdateAuthen);
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Error("Lỗi ký HSM (ký hộ bằng phiên đã lưu): " + ex.Message);
                    param.Messages.Add(ex.Message);
                    return null;
                }
                stt++;
            }
            return rs;
        }

        /// <summary>
        /// Văn bản gửi kèm yêu cầu ký sang Viettel.
        /// Ưu tiên văn bản người gọi đang ký (HSMData.CurrentDocument). Không có thì lấy theo thứ tự ký,
        /// nhưng KHÔNG vượt quá danh sách: ký duyệt hồ sơ ký tất cả các trang nên SignHash được gọi
        /// 1 lần/trang, số lần ký có thể lớn hơn số văn bản (trước đây ném ArgumentOutOfRangeException).
        /// </summary>
        private Document GetCurrentDocument()
        {
            if (hSMData.CurrentDocument != null)
            {
                return hSMData.CurrentDocument;
            }

            if (documents == null || documents.Count == 0)
            {
                return null;
            }

            return documents[Math.Min(stt, documents.Count - 1)];
        }

        private void UpdateAuthen(string jsonData, long? expireDate, bool isDelete)
        {
            if (hSMData.UpdateAuthen != null)
            {
                hSMData.UpdateAuthen(jsonData, expireDate, (long)EMR.ConfigManager.EmrSignCFG.HSMIntegrateOption.HSM_VIETELCA, isDelete);
            }
        }

        private object GetLock(string account)
        {
            return _accountLocks.GetOrAdd(account, _ => new object());
        }

        /// <summary>
        /// Kiểm tra AUTHORIZE_INFO có đúng là phiên của người ký hiện tại không.
        /// Một tài khoản đăng nhập (LOGINNAME) có thể có phiên của nhiều người ký khác nhau,
        /// nên phải lọc theo HsmUserCode để không lấy nhầm chứng thư của người khác.
        /// Cách khớp chính: đọc UserID trong SAD (base64 của XML) vì UserID luôn đúng bằng
        /// HsmUserCode với cả tài khoản cá nhân (mã là số CCCD) lẫn tài khoản tổ chức (dạng {MST}_TKn).
        /// KHÔNG khớp theo tiền tố credentialID: với tài khoản tổ chức credentialID chỉ chứa MST
        /// (vd HsmUserCode = 5200148838_TK2 nhưng credentialID = 5200148838_8509201_...) nên luôn trượt,
        /// làm hệ thống coi như chưa có phiên và bắt xác nhận lại trên app ở mọi lần ký.
        /// Cũng KHÔNG được cắt bỏ hậu tố _TKn rồi so theo MST: nhiều người ký cùng MST (_TK1, _TK2...)
        /// sẽ có chung tiền tố nên có thể lấy nhầm phiên của người khác.
        /// Chỉ khi không đọc được UserID trong SAD mới quay về cách cũ theo tiền tố credentialID.
        /// CHỈ khớp theo HsmUserCode, KHÔNG dùng hSMData.Key: khi cấu hình bằng số seri thì
        /// Key = serial (vd 5404fffe...) không hề có trong AUTHORIZE_INFO nên khớp theo Key sẽ luôn trượt.
        /// </summary>
        private bool IsAuthenOfCurrentSigner(string authorizeInfo)
        {
            if (String.IsNullOrWhiteSpace(authorizeInfo))
            {
                return false;
            }
            //không có mã người ký để đối chiếu -> giữ hành vi cũ, không lọc
            if (String.IsNullOrWhiteSpace(hSMData.HsmUserCode))
            {
                return true;
            }

            string userId = GetUserIdFromSad(authorizeInfo);
            if (!String.IsNullOrWhiteSpace(userId))
            {
                return String.Equals(userId, hSMData.HsmUserCode.Trim(), StringComparison.OrdinalIgnoreCase);
            }

            //không đọc được SAD -> dự phòng theo tiền tố credentialID (đúng với tài khoản cá nhân)
            return authorizeInfo.Contains("\"credentialID\":\"" + hSMData.HsmUserCode);
        }

        /// <summary>
        /// Đọc UserID trong SAD của AUTHORIZE_INFO. SAD là base64 của một chuỗi XML có thẻ &lt;UserID&gt;,
        /// giá trị UserID chính là mã người ký (HsmUserCode).
        /// Trả về null nếu AUTHORIZE_INFO không có SAD hoặc không giải mã được.
        /// </summary>
        private string GetUserIdFromSad(string authorizeInfo)
        {
            try
            {
                var matchSad = Regex.Match(authorizeInfo, @"""SAD""[^""]*""([^""]+)""", RegexOptions.IgnoreCase);
                if (!matchSad.Success)
                {
                    return null;
                }

                //bỏ ký tự escape của json rồi chuẩn hóa base64url -> base64 và bù ký tự đệm
                string sad = matchSad.Groups[1].Value.Replace("\\", "").Replace('-', '+').Replace('_', '/');
                if (sad.Length % 4 != 0)
                {
                    sad = sad.PadRight(sad.Length + (4 - sad.Length % 4), '=');
                }

                string xml = Encoding.UTF8.GetString(Convert.FromBase64String(sad));
                var matchUserId = Regex.Match(xml, "<UserID>(.*?)</UserID>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
                return matchUserId.Success ? matchUserId.Groups[1].Value.Trim() : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn("GetUserIdFromSad: khong doc duoc UserID trong SAD. " + ex.Message);
                return null;
            }
        }
    }
}
