using EMR.EFMODEL.DataModels;
using Inventec.Common.Logging;
using System;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.Util
{
    /// <summary>
    /// Tach thong tin phieu kho tu EMR_DOCUMENT.HIS_CODE ra 5 cot thuc de loc duoc bang index.
    ///
    /// Dinh dang chuoi (do tang in MPS ghep vao, xem AbstractProcessor.ProcessEmrStockData):
    ///     [chuoi legacy cua MPS]|EXP_MEST_CODE:xxx|EXP_STOCK:yyy|IMP_STOCK:zzz|REQ_DEPT:www
    /// Bo toan bo phan truoc dau '|' dau tien. Cap thieu gia tri hoac key la thi bo qua.
    ///
    /// Dat o day de MOI duong ghi EMR_DOCUMENT dung chung 1 noi tach chuoi:
    ///   - EmrDocumentCreateBehaviorEv      (diem hoi tu cua CreateByTdo / CreateWithFile /
    ///                                       CreateAndSignHsm / CreateAndSignUsb)
    ///   - EmrDocumentCreateBehaviorListEv  (CreateList - di duong rieng)
    ///   - EmrDocumentUpdateBehaviorTDO     (UpdateByTdo)
    /// </summary>
    public static class HisCodeStockParser
    {
        private const char BLOCK_SEPARATOR = '|';
        private const char KEY_VALUE_SEPARATOR = ':';

        /// <summary>Do dai toi da cua 5 cot tren EMR_DOCUMENT</summary>
        private const int MAX_LENGTH = 20;

        private const string KEY_EXP_MEST_CODE = "EXP_MEST_CODE";
        private const string KEY_IMP_MEST_CODE = "IMP_MEST_CODE";
        private const string KEY_EXP_STOCK = "EXP_STOCK";
        private const string KEY_IMP_STOCK = "IMP_STOCK";
        private const string KEY_REQ_DEPT = "REQ_DEPT";

        /// <summary>
        /// Tach HIS_CODE cua document roi gan vao 5 cot. Luon reset 5 cot truoc khi gan
        /// de duong Update khong giu lai gia tri cu khi HIS_CODE da doi.
        /// Khong throw: loi thi de 5 cot null va ghi log, khong chan nghiep vu tao/sua van ban.
        /// </summary>
        public static void Apply(EMR_DOCUMENT document)
        {
            if (document == null) return;

            try
            {
                document.EXP_MEST_CODE = null;
                document.IMP_MEST_CODE = null;
                document.EXP_MEDI_STOCK_CODE = null;
                document.IMP_MEDI_STOCK_CODE = null;
                document.REQ_DEPARTMENT_CODE = null;

                string hisCode = document.HIS_CODE;
                if (String.IsNullOrWhiteSpace(hisCode)) return;

                int firstSeparator = hisCode.IndexOf(BLOCK_SEPARATOR);
                if (firstSeparator < 0) return;

                // Bo phan tu dau tien = chuoi legacy cua MPS (ProcessUniqueCodeData)
                string[] blocks = hisCode.Substring(firstSeparator + 1).Split(BLOCK_SEPARATOR);

                foreach (string block in blocks)
                {
                    if (String.IsNullOrWhiteSpace(block)) continue;

                    int index = block.IndexOf(KEY_VALUE_SEPARATOR);
                    if (index <= 0 || index >= block.Length - 1) continue;

                    string key = block.Substring(0, index).Trim().ToUpper();
                    string value = Truncate(block.Substring(index + 1).Trim());
                    if (String.IsNullOrEmpty(value)) continue;

                    switch (key)
                    {
                        case KEY_EXP_MEST_CODE:
                            document.EXP_MEST_CODE = value;
                            break;
                        case KEY_IMP_MEST_CODE:
                            document.IMP_MEST_CODE = value;
                            break;
                        case KEY_EXP_STOCK:
                            document.EXP_MEDI_STOCK_CODE = value;
                            break;
                        case KEY_IMP_STOCK:
                            document.IMP_MEDI_STOCK_CODE = value;
                            break;
                        case KEY_REQ_DEPT:
                            document.REQ_DEPARTMENT_CODE = value;
                            break;
                        default:
                            // Key la: bo qua de ve sau them key moi khong pha ban cu
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                // Khong de loi tach chuoi lam vo nghiep vu tao/sua van ban
                LogSystem.Warn("HisCodeStockParser.Apply loi voi HIS_CODE = "
                    + (document.HIS_CODE ?? "<null>"), ex);
            }
        }

        private static string Truncate(string value)
        {
            if (String.IsNullOrEmpty(value)) return value;
            return value.Length > MAX_LENGTH ? value.Substring(0, MAX_LENGTH) : value;
        }
    }
}
