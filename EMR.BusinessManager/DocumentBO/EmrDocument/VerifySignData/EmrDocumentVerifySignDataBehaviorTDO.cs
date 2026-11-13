using EMR.BusinessManager.Processor;
using EMR.CheckBusiness.EmrDocument;
using EMR.ConfigManager;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using EMR.GetManager.GetSignerBO;
using EMR.GetManager.GetSignerBO.EmrSigner.Ev;
using EMR.HSMServer;
using EMR.TDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Common.SignFile;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.VerifySignData
{
    class EmrDocumentVerifySignDataBehaviorTDO : BusinessBase, IExecute
    {
        VerifySignDataTDO entity;
        private SignerAuthProcessor signerAuthProcessor;

        internal EmrDocumentVerifySignDataBehaviorTDO(VerifySignDataTDO data)
            : base()
        {
            this.entity = data;
            this.signerAuthProcessor = new SignerAuthProcessor(param);
        }

        internal EmrDocumentVerifySignDataBehaviorTDO(CommonParam param, VerifySignDataTDO data)
            : base(param)
        {
            this.entity = data;
            this.signerAuthProcessor = new SignerAuthProcessor(param);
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
                    result = true;
                    this.entity.VerifyResult = true;
                    resultData = this.entity;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                resultData = null;
            }
            return result;
        }

        bool Run()
        {
            bool result = false;
            try
            {
                LogSystem.Info("Begin check sign data json/xml");
                bool valid = true;
                EMR_DOCUMENT document = null;

                string cmnd = "";
                string HsmUserCode = "";
                string cardCodeOrSerial = "";
                string password = "";
                string secretKey = "";

                valid = valid && this.ChecData(this.entity);
                valid = valid && EmrDocumentCheckVerifyCode.Verify(param, this.entity.DocumentCode, ref document);

                if (valid)
                {
                    EmrSignFilterQuery emrSignFilter = new EmrSignFilterQuery();
                    emrSignFilter.DOCUMENT_ID = document.ID;
                    List<EMR_SIGN> lstSignData = new GetDocumentBusiness().Get<List<EMR_SIGN>>(emrSignFilter);
                    if (IsNotNullOrEmpty(lstSignData))
                    {
                        EMR_SIGN sign = lstSignData.OrderByDescending(o => o.NUM_ORDER).FirstOrDefault(o => o.SIGN_TIME.HasValue);
                        if (IsNotNull(sign))
                        {
                            if (!String.IsNullOrWhiteSpace(sign.LOGINNAME))
                            {
                                //bác sĩ ký
                                EmrSignerFilterQuery emrSignerFilter = new EmrSignerFilterQuery();
                                emrSignerFilter.LOGINNAME__EXACT = sign.LOGINNAME;
                                List<EMR_SIGNER> listSignerData = new GetSignerBusiness().Get<List<EMR_SIGNER>>(emrSignerFilter);
                                if (IsNotNullOrEmpty(listSignerData))
                                {
                                    EMR_SIGNER emrSigners = listSignerData.FirstOrDefault();

                                    cmnd = emrSigners.CMND_NUMBER;
                                    HsmUserCode = emrSigners.HSM_USER_CODE;
                                    cardCodeOrSerial = emrSigners.PCA_SERIAL;
                                    password = emrSigners.PASSWORD;
                                    secretKey = emrSigners.SECRET_KEY;
                                }
                                else
                                {
                                    valid = false;
                                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument_KhongCoThongTinNguoiKy);
                                }
                            }
                            else
                            {
                                //bệnh nhân ký
                                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument_KhongCoThongTinNguoiKy);
                            }
                        }
                        else
                        {
                            valid = false;
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument_KhongCoThongTinNguoiKy);
                        }
                    }
                    else
                    {
                        valid = false;
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument_KhongCoThongTinNguoiKy);
                    }
                }

                if (valid)
                {
                    X509Certificate2 certificate = null;

                    HSMData dataProcess = new HSMData { Key = cardCodeOrSerial, Cmnd = cmnd, Id = HsmUserCode, Password = password, SecretKey = secretKey, HsmUserCode = HsmUserCode };
                    dataProcess.UpdateAuthen = signerAuthProcessor.UpdateAuthen;
                    dataProcess.GetAuthenJson = signerAuthProcessor.GetAuthenJson;
                    IHSMServer hsmServer = HSMServer.HSMFactory.GetProcessor(param, dataProcess, EmrSignCFG.HSM_INTEGRATE_OPTION);
                    if (hsmServer == null)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__KetNoiServerKyHSMThatBaiVuiLongLienHQuanTri);
                        throw new Exception("IsReadySign is false");
                    }

                    LogSystem.Info("end hsmServer");

                    string certBase64 = null;
                    try
                    {
                        object[] datacer = new object[] { cardCodeOrSerial, cmnd };

                        certBase64 = hsmServer.GetCertificate();
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error(ex);
                    }

                    if (String.IsNullOrWhiteSpace(certBase64))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongLayDuocChuKySo);
                        throw new Exception("Khong lay duoc chu ky so: Cmnd, LinkCodeOrSerial: " + cmnd + "," + cardCodeOrSerial);
                    }

                    try
                    {
                        certificate = new X509Certificate2(Convert.FromBase64String(certBase64));
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error(ex);
                        LogSystem.Error("certBase64: " + certBase64 + "; Cmnd, LinkCodeOrSerial: " + cmnd + "," + cardCodeOrSerial);
                    }

                    if (certificate == null)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__ChuKySoKhongChinhXac);
                        throw new Exception("Chu Ky So Khong Chinh Xac. Cmnd, LinkCodeOrSerial: " + cmnd + "," + cardCodeOrSerial);
                    }
                    else
                    {
                        LogSystem.Debug("certBase64: " + certBase64);
                    }

                    string signedInfoData = "";
                    string errMessage = "";
                    SignPdfFile signPdf = new SignPdfFile();
                    switch (document.DOCUMENT_FILE_TYPE)
                    {
                        case Constant.DOCUMENT_FILE_TYPE_JSON:
                            this.entity.VerifyResult = signPdf.VerifySignedJson(certificate, this.entity.VerifyData, ref signedInfoData, ref errMessage);
                            break;
                        case Constant.DOCUMENT_FILE_TYPE_XML:
                            this.entity.VerifyResult = signPdf.VerifySignedXml(this.entity.VerifyData, ref signedInfoData, ref errMessage);
                            break;
                        case Constant.DOCUMENT_FILE_TYPE_PDF:
                        default:
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument_LoaiFileVanBanKhongDung);
                            break;
                    }

                    this.entity.SignedInfoData = signedInfoData;
                    this.entity.ErrMessage = errMessage;
                }
                LogSystem.Info("End check sign data json/xml");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private bool ChecData(VerifySignDataTDO data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (String.IsNullOrWhiteSpace(data.DocumentCode)) throw new ArgumentNullException("data.DocumentCode");
                if (String.IsNullOrWhiteSpace(data.VerifyData)) throw new ArgumentNullException("data.SignData");
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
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

        void IExecute.Rollback()
        {

        }
    }
}
