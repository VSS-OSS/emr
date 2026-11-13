using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.UTILITY;
using EMR.TDO;
using EMR.SDO;

namespace EMR.CheckBusiness.EmrDocument
{
    public class EmrDocumentCheckVerifyValidData
    {
        public static bool Verify(CommonParam param, EMR_DOCUMENT data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (String.IsNullOrWhiteSpace(data.TREATMENT_CODE)) throw new ArgumentNullException("data.TREATMENT_CODE");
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

        public static bool Verify(CommonParam param, List<EMR_DOCUMENT> datas)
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

        public static bool Verify(CommonParam param, DocumentTDO data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (String.IsNullOrWhiteSpace(data.TreatmentCode)) throw new ArgumentNullException("data.TreatmentCode");
                if (data.OriginalVersion == null || (String.IsNullOrWhiteSpace(data.OriginalVersion.Base64Data) && String.IsNullOrWhiteSpace(data.OriginalVersion.Base64DataJson) && String.IsNullOrWhiteSpace(data.OriginalVersion.Base64DataXml))) throw new ArgumentNullException("data.OriginalVersion || data.OriginalVersion.Base64Data");
                else if (data.FileType == FileType.JPEG)
                {
                    try
                    {
                        var dataImage = Convert.FromBase64String(data.OriginalVersion.Base64Data);
                        data.OriginalVersion.Base64Data = ConvertUtil.ImageToPdfBase64String(dataImage);
                    }
                    catch (Exception exFileType)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuDauVaoKhongHopLe);
                        Inventec.Common.Logging.LogSystem.Warn(exFileType);
                        result = false;
                    }
                }
                if (data.IsCapture && ((data.Signs != null && data.Signs.Count > 0) || !String.IsNullOrWhiteSpace(data.BusinessCode))) throw new ArgumentNullException("data.IsCapture && data.Signs && data.BusinessCode");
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

        public static bool VerifyForUpdateByCode(CommonParam param, DocumentTDO data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (String.IsNullOrWhiteSpace(data.DocumentCode)) throw new ArgumentNullException("data.DocumentCode");
                if (data.OriginalVersion == null || (String.IsNullOrWhiteSpace(data.OriginalVersion.Base64Data) && String.IsNullOrWhiteSpace(data.OriginalVersion.Base64DataJson) && String.IsNullOrWhiteSpace(data.OriginalVersion.Base64DataXml))) throw new ArgumentNullException("data.OriginalVersion || data.OriginalVersion.Base64Data");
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

        public static bool Verify(CommonParam param, HsmSignCreateTDO data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (data.PointSign == null) throw new ArgumentNullException("data.PointSign");
                if (data.PointSign.CoorXRectangle < 0) throw new ArgumentNullException("data.PointSign.CoorXRectangle");
                if (data.PointSign.CoorYRectangle < 0) throw new ArgumentNullException("data.PointSign.CoorYRectangle");
                if (data.PointSign.PageNumber <= 0) throw new ArgumentNullException("data.PointSign.PageNumber");
                if (data.PointSign.MaxPageNumber <= 0) throw new ArgumentNullException("data.PointSign.MaxPageNumber");
                if (!Verify(param, (DocumentTDO)data))
                {
                    return false;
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

        public static bool VerifyForUpdateByCode(CommonParam param, EmrDocumentInfoSDO data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (data.DocumentId <= 0) throw new ArgumentNullException("data.data.DocumentId");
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
