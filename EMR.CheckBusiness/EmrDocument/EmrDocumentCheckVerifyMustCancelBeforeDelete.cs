using EMR.EFMODEL.DataModels;
using Inventec.Core;
using EMR.UTILITY;
using EMR.TDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;

namespace EMR.CheckBusiness.EmrDocument
{
    public class EmrDocumentCheckVerifyMustCancelBeforeDelete
    {
        public static bool Verify(CommonParam param, List<EMR_DOCUMENT> datas, string loginName)
        {
            bool result = true;
            try
            {
                if (datas == null) throw new ArgumentNullException("datas");
                List<EMR_DOCUMENT_TYPE> documentTypes = new GetDocumentBusiness().Get<List<EMR_DOCUMENT_TYPE>>(datas.Select(o => o.DOCUMENT_TYPE_ID ?? 0).ToList());
                if (documentTypes == null) return result;
                List<EMR_DOCUMENT> listDocumentCheck = new List<EMR_DOCUMENT>();
                foreach (var data in datas)
                {
                    EMR_DOCUMENT_TYPE documentType = documentTypes.Where(o => o.ID == data.DOCUMENT_TYPE_ID).FirstOrDefault();
                    if (documentType != null && documentType.MUST_CANCEL_BEFORE_DELETE == 1)
                    {
                        listDocumentCheck.Add(data);
                    }
                }
                if (listDocumentCheck.Count == 0) return result;
                EmrSignFilterQuery signFilter = new EmrSignFilterQuery();
                signFilter.DOCUMENT_IDs = listDocumentCheck.Select(o => o.ID).ToList();
                List<EMR_SIGN> signs = new GetDocumentBusiness().Get<List<EMR_SIGN>>(signFilter) ?? new List<EMR_SIGN>();
                List<EMR_SIGN> invalidSigns = new List<EMR_SIGN>();
                foreach (var item in listDocumentCheck)
                {
                    List<EMR_SIGN> daKy_ChuaHuy = signs.Where(o => o.DOCUMENT_ID == item.ID && o.SIGN_TIME != null && o.CANCEL_TIME == null).ToList() ?? new List<EMR_SIGN>();
                    if (daKy_ChuaHuy.Count == 0)
                        continue;
                    else if (daKy_ChuaHuy.Count == 1 && daKy_ChuaHuy.First().LOGINNAME == loginName)
                        continue;
                    else
                        invalidSigns.AddRange(daKy_ChuaHuy);
                }
                if (invalidSigns.Count > 0)
                {
                    List<string> tenBenhNhan = invalidSigns.Where(o => String.IsNullOrEmpty(o.LOGINNAME) && !String.IsNullOrEmpty(o.PATIENT_CODE)).Select(o => o.VIR_PATIENT_NAME).ToList() ?? new List<string>();
                    tenBenhNhan = tenBenhNhan.Select(s => String.Format("<bệnh nhân {0}>", s)).ToList() ?? new List<string>();
                    List<string> tenTaiKhoan = invalidSigns.Where(o => !String.IsNullOrEmpty(o.LOGINNAME) && String.IsNullOrEmpty(o.PATIENT_CODE)).Select(o => o.LOGINNAME).ToList() ?? new List<string>();
                    List<string> ten = new List<string>();
                    ten.AddRange(tenTaiKhoan);
                    ten.AddRange(tenBenhNhan);
                    string str = String.Join(",", ten);
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__CanTaiKhoan_HuyKyTruocKhiHuyVanBan, str);
                    result = false;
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
