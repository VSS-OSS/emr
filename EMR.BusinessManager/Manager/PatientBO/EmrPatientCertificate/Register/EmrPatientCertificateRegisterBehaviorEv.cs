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
                bool valid = true;
                valid = valid && IsNotNull(this.entity);
                valid = valid && this.Verify(param, this.entity);
                if (valid)
                {
                    EMR.HSMServer.CertificateData hsmData = new HSMServer.CertificateData();
                    hsmData.Cmnd = this.entity.citizenIdentify;
                    hsmData.Key = this.entity.citizenIdentify;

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
        /// 
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        private long? StringToLongTime(string time)
        {
            long? result = null;
            if (!String.IsNullOrWhiteSpace(time))
            {
                result = long.Parse(new StringBuilder().Append(time.Substring(6, 4)).Append(time.Substring(3, 2)).Append(time.Substring(0, 2)).Append("000000").ToString()); ;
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
