using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using EMR.UTILITY;
using EMR.SDO;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;

namespace EMR.CheckBusiness.EmrSign
{
    public class EmrSignCheckVerifyValidData
    {
        public static bool Verify(CommonParam param, EMR_SIGN data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (data.DOCUMENT_ID <= 0) throw new ArgumentNullException("data.DOCUMENT_ID");
                if (data.NUM_ORDER < 0) throw new ArgumentNullException("data.NUM_ORDER");
                if (String.IsNullOrWhiteSpace(data.LOGINNAME) && String.IsNullOrWhiteSpace(data.PATIENT_CODE) && !data.FLOW_ID.HasValue) throw new ArgumentNullException("data.LOGINNAME && data.PATIENT_CODE && data.FLOW_ID");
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

        public static bool Verify(CommonParam param, List<EMR_SIGN> datas)
        {
            bool result = true;
            try
            {
                if (datas == null) throw new ArgumentNullException("datas");
                foreach (var data in datas)
                {
                    result = result && Verify(param, data);
                }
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

        public static bool Verify(CommonParam param, EmrSignRejectSDO data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (data.EmrSignId <= 0) throw new ArgumentNullException("data.EmrSignId");
                if (String.IsNullOrWhiteSpace(data.RejectReason)) throw new ArgumentNullException("data.RejectReason");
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

        public static bool Verify(CommonParam param, SignCancelSDO data, ref EMR_SIGN raw, ref bool isBenhNhanKy, string loginname)
        {
            bool result = true;
            try
            {
                
                if (data == null) throw new ArgumentNullException("data");
                if (data.SignId <= 0) throw new ArgumentNullException("data.SignId");
                raw = new GetDocumentBusiness().Get<EMR_SIGN>(data.SignId);
                if (raw == null)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    return false;
                }
                else if (String.IsNullOrEmpty(raw.LOGINNAME) && !String.IsNullOrEmpty(raw.PATIENT_CODE))
                {
                    isBenhNhanKy = true;
                    if (String.IsNullOrWhiteSpace(data.CancelReason))
                    {
                        result = false;
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__BenhNhanHuyKyCanNhapLyDo);
                    }
                }
                else if (!String.IsNullOrEmpty(raw.LOGINNAME) && String.IsNullOrEmpty(raw.PATIENT_CODE))
                {
                    if (raw.LOGINNAME != loginname)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__BanKhongDuocHuyKyCuaTaiKhoanKhac);
                        return false;
                    }
                }
                if (raw != null)
                {
                    EmrSignFilterQuery filter = new EmrSignFilterQuery();
                    filter.DOCUMENT_ID = raw.DOCUMENT_ID;
                    filter.HAS_SIGN_TIME = true;
                    var currentNumOrder = raw.NUM_ORDER;
                    List<EMR_SIGN> listSignBefore = new GetDocumentBusiness().Get<List<EMR_SIGN>>(filter) ?? new List<EMR_SIGN>();
                    listSignBefore = listSignBefore.Where(o => o.NUM_ORDER > currentNumOrder).ToList() ?? new List<EMR_SIGN>();

                    long? minNumOrder = listSignBefore.Count > 0 ? (long?)(listSignBefore.Min(o => o.NUM_ORDER)) : null;
                    EMR_SIGN signBefore = listSignBefore.Where(o => o.NUM_ORDER == minNumOrder).FirstOrDefault();
                    if (signBefore != null && signBefore.CANCEL_TIME == null)
                    {
                        result = false;
                        if (String.IsNullOrEmpty(signBefore.LOGINNAME) && !String.IsNullOrEmpty(signBefore.PATIENT_CODE))
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__CanBenhNhan_HuyKyTruoc, signBefore.VIR_PATIENT_NAME);
                        else
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__CanTaiKhoan_HuyKyTruoc, String.Format("{0} - {1}",signBefore.LOGINNAME,signBefore.USERNAME));
                    }
                }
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
    }
}
