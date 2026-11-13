using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.UTILITY;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using EMR.TDO;
using EMR.CheckBusiness.EmrRelation;
using EMR.SDO;
using EMR.ConfigManager;

namespace EMR.CheckBusiness.EmrSign
{
    public class EmrSignCheckVerifyPatient
    {
        public static bool Verify(CommonParam param, EMR_TREATMENT treatment, EMR_SIGN data, SignTDO tdo, EMR_SIGN previousSign, bool IsSignElectronic, ref EMR_RELATION relation)
        {
            bool result = true;
            try
            {
                if (!String.IsNullOrWhiteSpace(data.PATIENT_CODE))
                {
                    if (previousSign != null && previousSign.SIGN_STT_ID.HasValue
                        && previousSign.SIGN_STT_ID.Value == IMSys.DbConfig.EMR_RS.EMR_SIGN_STT.ID__WAITING)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__NguoiKyDangChoKyNgoaiTuyenKhongChoPhepThucHienKyBenhNhan, previousSign.LOGINNAME, previousSign.USERNAME);
                        return false;
                    }

                    if ((int)EmrSignCFG.SIGN_CERTIFICATE_OPTION != (int)EmrSignCFG.SignCertificateOption.ALLOW)
                    {
                        //truyen len ky dien tu thi khong can kiem tra thong tin so them, cmnd nua
                        //IsSignElectronic true hoac SignedImageData khac null la ky dien tu
                        if (!IsSignElectronic && tdo.SignedImageData == null && (String.IsNullOrWhiteSpace(tdo.CardCode) || String.IsNullOrWhiteSpace(tdo.LinkCode) || String.IsNullOrWhiteSpace(tdo.CmndNumber)))
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongCoSoTheHoacSoCmnd);
                            return false;
                        }

                        //khong phai benh nhan ky can kiem tra thong tin quan he voi benh nhan va lay thong tin
                        //khong co anh chu ky thi kiem tra
                        if (tdo.SignedImageData == null && (String.IsNullOrWhiteSpace(treatment.CARD_CODE) || treatment.CARD_CODE != tdo.CardCode))
                        {
                            if (!tdo.RelationId.HasValue && String.IsNullOrEmpty(tdo.RelationName))
                            {
                                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongPhaiBenhNhanKyCanCoThongTinQuanHe);
                                throw new Exception("So the cua BN khac so the ky nhung khong co thong tin quan he");
                            }

                            if (tdo.RelationId.HasValue)
                            {
                                result = result && EmrRelationCheckVerifyId.Verify(param, tdo.RelationId.Value, ref relation);
                                result = result && EmrRelationCheckVerifyIsUnlock.Verify(param, relation);
                            }
                        }
                        else if (tdo.SignedImageData != null && tdo.RelationId.HasValue)//co anh chu ky va thong tin nguoi nha thi kiem tra
                        {
                            result = result && EmrRelationCheckVerifyId.Verify(param, tdo.RelationId.Value, ref relation);
                            result = result && EmrRelationCheckVerifyIsUnlock.Verify(param, relation);
                        }
                    }
                    else
                    {
                        if (tdo.SignedImageData == null && !tdo.RelationId.HasValue && String.IsNullOrWhiteSpace(tdo.CmndNumber))
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongCoSoTheHoacSoCmnd);
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public static bool Verify(CommonParam param, EMR_TREATMENT treatment, EMR_SIGN data, EmrSignHsmSDO tdo, EMR_SIGN previousSign, ref EMR_RELATION relation)
        {
            bool result = true;
            try
            {
                if (!String.IsNullOrWhiteSpace(data.PATIENT_CODE))
                {
                    if (previousSign != null && previousSign.SIGN_STT_ID.HasValue
                        && previousSign.SIGN_STT_ID.Value == IMSys.DbConfig.EMR_RS.EMR_SIGN_STT.ID__WAITING)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__NguoiKyDangChoKyNgoaiTuyenKhongChoPhepThucHienKyBenhNhan, previousSign.LOGINNAME, previousSign.USERNAME);
                        return false;
                    }
                    //truyen len ky dien tu thi khong can kiem tra thong tin so them, cmnd nua
                    if ((int)EmrSignCFG.SIGN_CERTIFICATE_OPTION != (int)EmrSignCFG.SignCertificateOption.ALLOW)
                    {
                        //IsSignElectronic true hoac SignedImageData khac null la ky dien tu
                        if (!tdo.IsSignElectronic && tdo.SignedImageData == null && (String.IsNullOrWhiteSpace(tdo.CardCode) || String.IsNullOrWhiteSpace(tdo.LinkCode) || String.IsNullOrWhiteSpace(tdo.CmndNumber)))
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongCoSoTheHoacSoCmnd);
                            return false;
                        }

                        //khong phai benh nhan ky can kiem tra thong tin quan he voi benh nhan va lay thong tin
                        //khong co anh chu ky thi kiem tra
                        if (tdo.SignedImageData == null && (String.IsNullOrWhiteSpace(treatment.CARD_CODE) || treatment.CARD_CODE != tdo.CardCode))
                        {
                            if (!tdo.RelationId.HasValue && String.IsNullOrEmpty(tdo.RelationName))
                            {
                                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongPhaiBenhNhanKyCanCoThongTinQuanHe);
                                throw new Exception("So the cua BN khac so the ky nhung khong co thong tin quan he");
                            }

                            if (tdo.RelationId.HasValue)
                            {
                                result = result && EmrRelationCheckVerifyId.Verify(param, tdo.RelationId.Value, ref relation);
                                result = result && EmrRelationCheckVerifyIsUnlock.Verify(param, relation);
                            }
                        }
                        else if (tdo.SignedImageData != null && tdo.RelationId.HasValue)//co anh chu ky va thong tin nguoi nha thi kiem tra
                        {
                            result = result && EmrRelationCheckVerifyId.Verify(param, tdo.RelationId.Value, ref relation);
                            result = result && EmrRelationCheckVerifyIsUnlock.Verify(param, relation);
                        }
                    }
                    else
                    {
                        //IsSignElectronic true hoac SignedImageData khac null la ky dien tu
                        if (!tdo.IsSignElectronic && tdo.SignedImageData == null && String.IsNullOrWhiteSpace(tdo.CmndNumber))
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongCoSoTheHoacSoCmnd);
                            return false;
                        }

                        //khong phai benh nhan ky can kiem tra thong tin quan he voi benh nhan va lay thong tin
                        //khong co anh chu ky thi kiem tra
                        if (tdo.SignedImageData == null)
                        {
                            if (tdo.RelationId.HasValue)
                            {
                                result = result && EmrRelationCheckVerifyId.Verify(param, tdo.RelationId.Value, ref relation);
                                result = result && EmrRelationCheckVerifyIsUnlock.Verify(param, relation);
                            }
                        }
                        else if (tdo.SignedImageData != null && tdo.RelationId.HasValue)//co anh chu ky va thong tin nguoi nha thi kiem tra
                        {
                            result = result && EmrRelationCheckVerifyId.Verify(param, tdo.RelationId.Value, ref relation);
                            result = result && EmrRelationCheckVerifyIsUnlock.Verify(param, relation);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public static bool Verify(CommonParam param, EMR_TREATMENT treatment, EMR_SIGN data, EmrSignSimCaSDO tdo, EMR_SIGN previousSign, ref EMR_RELATION relation)
        {
            bool result = true;
            try
            {
                if (!String.IsNullOrWhiteSpace(data.PATIENT_CODE))
                {
                    if (previousSign != null && previousSign.SIGN_STT_ID.HasValue
                        && previousSign.SIGN_STT_ID.Value == IMSys.DbConfig.EMR_RS.EMR_SIGN_STT.ID__WAITING)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__NguoiKyDangChoKyNgoaiTuyenKhongChoPhepThucHienKyBenhNhan, previousSign.LOGINNAME, previousSign.USERNAME);
                        return false;
                    }

                    if (String.IsNullOrWhiteSpace(tdo.CardCode) || String.IsNullOrWhiteSpace(tdo.LinkCode) || (String.IsNullOrWhiteSpace(tdo.CmndNumber)))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongCoSoTheHoacSoCmnd);
                        return false;
                    }

                    if (String.IsNullOrWhiteSpace(treatment.CARD_CODE) || treatment.CARD_CODE != tdo.CardCode)
                    {
                        if (!tdo.RelationId.HasValue && String.IsNullOrEmpty(tdo.RelationName))
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongPhaiBenhNhanKyCanCoThongTinQuanHe);
                            throw new Exception("So the cua BN khac so the ky nhung khong co thong tin quan he");
                        }

                        if (tdo.RelationId.HasValue)
                        {
                            result = result && EmrRelationCheckVerifyId.Verify(param, tdo.RelationId.Value, ref relation);
                            result = result && EmrRelationCheckVerifyIsUnlock.Verify(param, relation);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }
    }
}
