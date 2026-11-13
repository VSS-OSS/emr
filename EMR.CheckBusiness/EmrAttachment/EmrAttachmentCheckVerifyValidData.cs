using EMR.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;
using EMR.UTILITY;
using EMR.SDO;

namespace EMR.CheckBusiness.EmrAttachment
{
    public class EmrAttachmentCheckVerifyValidData
    {
        public static bool Verify(CommonParam param, EMR_ATTACHMENT data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (data.DOCUMENT_ID <= 0) throw new ArgumentNullException("data.DOCUMENT_ID");
                if (String.IsNullOrWhiteSpace(data.URL)) throw new ArgumentNullException("data.URL");
                if (String.IsNullOrWhiteSpace(data.EXTENSION)) throw new ArgumentNullException("data.EXTENSION");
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

        public static bool Verify(CommonParam param, List<EMR_ATTACHMENT> datas)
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

        public static bool Verify(CommonParam param, EmrAttachmentSDO data)
        {
            bool result = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (data.DocumentId <= 0) throw new ArgumentNullException("data.DocumentId");
                if (String.IsNullOrWhiteSpace(data.Base64Data)) throw new ArgumentNullException("data.Base64Data");
                if (String.IsNullOrWhiteSpace(data.Extension)) throw new ArgumentNullException("data.Extension");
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
