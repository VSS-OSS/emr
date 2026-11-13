using EMR.BusinessManager.DocumentBO;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrSignerAuthToken.Ev;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.Processor
{
    class SignerAuthProcessor : BusinessBase
    {
        public SignerAuthProcessor()
        {
        }

        public SignerAuthProcessor(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// Thực hiện lấy thông tin phiên(EMR_SIGNER_AUTH_TOKEN) thỏa mãn điều kiện
        /// Tài khoản(LOGINNAME) ứng với tài khoản ký
        /// Hệ thống ký số(HSM_TYPE) ứng với hệ thống chuẩn bị ký
        /// Thời gian hiện tại nhỏ hơn hạn lưu phiên(thời gian hiện tại nhỏ hơn EXPIRED_TIME)
        /// </summary>
        /// <returns></returns>
        public List<EMR_SIGNER_AUTH_TOKEN> GetAuthenJson(long hsmType)
        {
            return GetAuthenJson(hsmType, Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName());
        }

        /// <summary>
        /// Lấy phiên đã lưu theo tài khoản chỉ định (dùng khi ký hộ: lấy phiên của người ký thật,
        /// không phải của tài khoản gọi API).
        /// </summary>
        public List<EMR_SIGNER_AUTH_TOKEN> GetAuthenJson(long hsmType, string loginname)
        {
            EmrSignerAuthTokenFilterQuery filter = new EmrSignerAuthTokenFilterQuery();
            filter.HSM_TYPE = hsmType;
            filter.LOGINNAME = loginname;
            List<EMR_SIGNER_AUTH_TOKEN> tokens = new GetDocumentBusiness().Get<List<EMR_SIGNER_AUTH_TOKEN>>(filter);
            return tokens;
        }

        /// <summary>
        /// lưu string vào DB. Tạo thông tin phiên(nếu có) với các giá trị tương ứng
        /// LOGINNAME: Tài khoản người ký
        /// HSM_TYPE: Loại Hệ thống ký số. Giá trị bằng giá trị truyền vào EMR.HSMServer
        /// AUTHORIZE_INFO: Json thông tin phiên.
        /// EXPIRED_TIME: Thời gian hết hạn phiên
        /// </summary>
        /// <param name="arg"></param>
        /// <returns></returns>
        public void UpdateAuthen(string jsonAuthen, long? expiredTime, long? hsmType, bool isDelete)
        {
            UpdateAuthen(jsonAuthen, expiredTime, hsmType, isDelete, Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName());
        }

        /// <summary>
        /// Lưu phiên theo tài khoản chỉ định (dùng khi ký hộ: ghi SAD mới về đúng phiên của người ký thật
        /// để lần ký sau của người ký nối tiếp được chuỗi phiên).
        /// </summary>
        public void UpdateAuthen(string jsonAuthen, long? expiredTime, long? hsmType, bool isDelete, string loginname)
        {
            try
            {
                if (isDelete)
                {
                    EmrSignerAuthTokenFilterQuery filter = new EmrSignerAuthTokenFilterQuery();
                    filter.HSM_TYPE = hsmType;
                    filter.LOGINNAME = loginname;
                    List<EMR_SIGNER_AUTH_TOKEN> tokens = new GetDocumentBusiness().Get<List<EMR_SIGNER_AUTH_TOKEN>>(filter);
                    if (IsNotNullOrEmpty(tokens))
                    {
                        bool delete = new DocumentBusinessObject().Delete<List<EMR_SIGNER_AUTH_TOKEN>>(tokens);
                        if (!delete)
                        {
                            Inventec.Common.Logging.LogSystem.Error("Xoa EMR_SIGNER_AUTH_TOKEN thất bại." + Inventec.Common.Logging.LogUtil.TraceData("__toDelete__", tokens) + Inventec.Common.Logging.LogUtil.TraceData("__param__", param));
                        }
                    }
                }

                if (!String.IsNullOrEmpty(jsonAuthen) || expiredTime.HasValue || hsmType.HasValue)
                {
                    EMR_SIGNER_AUTH_TOKEN token = new EMR_SIGNER_AUTH_TOKEN();
                    token.LOGINNAME = loginname;
                    token.HSM_TYPE = hsmType;
                    token.AUTHORIZE_INFO = jsonAuthen;
                    token.EXPIRED_TIME = expiredTime;

                    CommonParam param = new CommonParam();
                    if (!new DocumentBusinessObject(param).Create<EMR_SIGNER_AUTH_TOKEN>(token))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Tạo EMR_SIGNER_AUTH_TOKEN thất bại." + Inventec.Common.Logging.LogUtil.TraceData("__toCreate__", token) + Inventec.Common.Logging.LogUtil.TraceData("__param__", param));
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
