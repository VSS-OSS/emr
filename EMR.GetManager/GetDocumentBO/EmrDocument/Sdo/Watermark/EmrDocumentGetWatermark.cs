using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using EMR.SDO;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetDocumentBO.EmrDocument.Sdo.Watermark
{
    class EmrDocumentGetWatermark : BusinessBase, IGet
    {
        private EmrDocumentWatermarkFilter data;
        internal EmrDocumentGetWatermark(EmrDocumentWatermarkFilter filter)
            : base()
        {
            this.data = filter;
        }

        internal EmrDocumentGetWatermark(CommonParam param, EmrDocumentWatermarkFilter filter)
            : base(param)
        {
            this.data = filter;
        }

        object IGet.Get()
        {
            EmrDocumentWatermarkSDO result = null;
            try
            {
                if (this.data != null && (this.data.DOCUMENT_ID.HasValue || !String.IsNullOrWhiteSpace(this.data.DOCUMENT_CODE__EXACT)))
                {
                    EMR_DOCUMENT document = null;
                    EMR_VERSION version = null;
                    if (this.data.DOCUMENT_ID.HasValue)
                    {
                        document = DAOWorker.SqlDAO.GetSqlSingle<EMR_DOCUMENT>("SELECT * FROM EMR_DOCUMENT WHERE ID = :param1", this.data.DOCUMENT_ID.Value);
                        version = DAOWorker.SqlDAO.GetSqlSingle<EMR_VERSION>("SELECT * FROM EMR_VERSION WHERE DOCUMENT_ID = :param1 ORDER BY ID DESC FETCH FIRST ROWS ONLY", this.data.DOCUMENT_ID.Value);
                    }
                    else
                    {
                        document = DAOWorker.SqlDAO.GetSqlSingle<EMR_DOCUMENT>("SELECT * FROM EMR_DOCUMENT WHERE DOCUMENT_CODE = :param1", this.data.DOCUMENT_CODE__EXACT);
                        version = DAOWorker.SqlDAO.GetSqlSingle<EMR_VERSION>("SELECT V.* FROM EMR_VERSION V JOIN EMR_DOCUMENT D ON V.DOCUMENT_ID = D.ID WHERE D.DOCUMENT_CODE = :param1  ORDER BY V.ID DESC FETCH FIRST ROWS ONLY", this.data.DOCUMENT_CODE__EXACT);
                    }
                    if (version != null && document != null)
                    {
                        if (!String.IsNullOrWhiteSpace(version.URL))
                        {
                            MemoryStream stream = Inventec.Fss.Client.FileDownload.GetFile(version.URL);
                            this.ProcessStreamAndCopyToTempFile(version, ref result, document, stream);//tạo và xóa file tạm
                        }
                        else
                        {
                            LogSystem.Info("EmrDocumentGetWatermark. URL is null");
                        }
                    }
                    else
                    {
                        LogSystem.Info(String.Format("EmrDocumentGetWatermark. DOCUMENT_ID or DOCUMENT_CODE__EXACT invalid: {0} _ {1} ", this.data.DOCUMENT_ID, this.data.DOCUMENT_CODE__EXACT));
                    }
                }
                else
                {
                    LogSystem.Info("EmrDocumentGetWatermark. DOCUMENT_ID and DOCUMENT_CODE__EXACT is null");
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
                param.HasException = true;
            }
            return result;
        }

        private byte[] AddWatermark(EMR_DOCUMENT document, string loginname, string username, PdfReader readerWorking, ref float? width, ref float? height)
        {
            using (MemoryStream fStream = new MemoryStream())
            {
                using (PdfStamper stam = new PdfStamper(readerWorking, fStream))
                {
                    PdfLayer layer = new PdfLayer("watermarkPdfLayer", stam.Writer);
                    for (int i = 1; i <= readerWorking.NumberOfPages; i++)
                    {
                        iTextSharp.text.Rectangle rec = readerWorking.GetPageSize(i);
                        width = rec.Width;
                        height = rec.Height;

                        PdfContentByte cbOverContent = stam.GetOverContent(i);
                        PdfContentByte cbUnderContent = stam.GetUnderContent(i);
                        AddToPdfContent(cbOverContent, i, layer, rec, document, loginname, username, readerWorking);
                        AddToPdfContent(cbUnderContent, i, layer, rec, document, loginname, username, readerWorking);
                    }
                }

                return fStream.ToArray();
            }
        }

        private void AddToPdfContent(PdfContentByte cb, int pageNum, PdfLayer layer, Rectangle rec, EMR_DOCUMENT document, string loginname, string username, PdfReader readerWorking)
        {
            cb.BeginLayer(layer);
            cb.SetFontAndSize(GetBaseFont(), 18);
            //add watermark                       
            var gstate = new PdfGState { FillOpacity = 0.1f, StrokeOpacity = 0.3f };
            cb.SetGState(gstate);

            iTextSharp.text.Rectangle realPageSize = readerWorking.GetPageSizeWithRotation(pageNum);

            var ps = rec ?? realPageSize; /*dc.PdfDocument.PageSize is not always correct*/
            var x = (ps.Right + ps.Left) / 2;
            var y = (ps.Bottom + ps.Top) / 2;
            var rh = ((ps.Bottom + ps.Top) / 8) + 10;

            string formatWM = "{0}       {1}       {2}       {3}       {4}       {5}       {6}";
            float stepvm = 40;
            float stepvm1 = 30;
            int demvm = 1;
            cb.SetColorFill(BaseColor.RED);
            cb.BeginText();


            string vlWM = String.Format("{0} - {1} - {2}", loginname, username, Inventec.Common.DateTime.Get.NowAsTimeString());
            EMR_CONFIG cfgWatermarkValueOption = new EMR.GetManager.GetConfigBO.GetConfigBusiness().Get<EMR_CONFIG>("EMR.EMR_DOCUMENT.WARTERMARK.VALUE_OPTION");
            if (cfgWatermarkValueOption != null)
            {
                string watermarkValue = !String.IsNullOrEmpty(cfgWatermarkValueOption.VALUE) ? cfgWatermarkValueOption.VALUE : (!String.IsNullOrEmpty(cfgWatermarkValueOption.DEFAULT_VALUE) ? cfgWatermarkValueOption.DEFAULT_VALUE : "");
                if (document != null && !String.IsNullOrWhiteSpace(watermarkValue))
                {
                    vlWM = watermarkValue.Replace("<#DOCUMENT_CODE;>", document.DOCUMENT_CODE)
                    .Replace("<#DOCUMENT_NAME;>", document.DOCUMENT_NAME)
                    .Replace("<#TREATMENT_CODE;>", document.TREATMENT_CODE)
                    .Replace("<#LOGINNAME;>", loginname)
                    .Replace("<#USER_NAME;>", username)
                    .Replace("<#TIME_NOW;>", Inventec.Common.DateTime.Get.NowAsTimeString())
                    .Replace("<#CREATE_TIME_STR;>", document.CREATE_TIME.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToTimeString(document.CREATE_TIME.Value) : "");
                }
            }

            string wmt2 = String.Format(formatWM, vlWM, vlWM, vlWM, vlWM, vlWM, vlWM, vlWM);

            cb.ShowTextAligned(PdfContentByte.ALIGN_CENTER, wmt2, (stepvm * (1 - demvm)) + x, -2 * rh, 45f);
            cb.ShowTextAligned(PdfContentByte.ALIGN_CENTER, wmt2, (stepvm * (1 - demvm)) + x, -rh, 45f);
            cb.ShowTextAligned(PdfContentByte.ALIGN_CENTER, wmt2, (stepvm * (1 - demvm)) + x, 0, 45f);
            cb.ShowTextAligned(PdfContentByte.ALIGN_CENTER, wmt2, (stepvm * (1 - demvm)) + x, rh, 45f);
            cb.ShowTextAligned(PdfContentByte.ALIGN_CENTER, wmt2, (stepvm * (1 - demvm)) + x, 2 * rh, 45f);
            cb.ShowTextAligned(PdfContentByte.ALIGN_CENTER, wmt2, (stepvm * (1 - demvm)) + x, 3 * rh, 45f);
            cb.ShowTextAligned(PdfContentByte.ALIGN_CENTER, wmt2, (stepvm * (1 - demvm)) + x, 4 * rh, 45f);
            cb.ShowTextAligned(PdfContentByte.ALIGN_CENTER, wmt2, (stepvm * (1 - demvm)) + x, 5 * rh, 45f);
            cb.ShowTextAligned(PdfContentByte.ALIGN_CENTER, wmt2, (stepvm * (1 - demvm)) + x, 6 * rh, 45f);
            cb.ShowTextAligned(PdfContentByte.ALIGN_CENTER, wmt2, (stepvm * (1 - demvm)) + x, 7 * rh, 45f);
            cb.ShowTextAligned(PdfContentByte.ALIGN_CENTER, wmt2, (stepvm * (1 - demvm)) + x, 8 * rh, 45f);
            cb.ShowTextAligned(PdfContentByte.ALIGN_CENTER, wmt2, (stepvm * (1 - demvm)) + x, 9 * rh, 45f);
            cb.ShowTextAligned(PdfContentByte.ALIGN_CENTER, wmt2, (stepvm * (1 - demvm)) + x, 10 * rh, 45f);
            demvm += 1;

            cb.EndText();
            cb.EndLayer();
        }

        private List<PointConfigSDO> GetPointSigns(PdfReader readerWorking, string sourceFile)
        {
            List<PointConfigSDO> rs = null;
            try
            {
                rs = new List<PointConfigSDO>();
                for (int numbPage = 1; numbPage <= readerWorking.NumberOfPages; numbPage++)
                {
                    PdfDictionary pageDict = readerWorking.GetPageN(numbPage);
                    PdfArray annots = pageDict.GetAsArray(PdfName.ANNOTS);
                    Inventec.Common.Logging.LogSystem.Debug("annots.Size=" + (annots != null ? annots.Size : 0));
                    if (annots == null || annots.Size == 0)
                    {
                        continue;
                    }
                    for (int i = 0; i < annots.Size; i++)
                    {
                        PdfDictionary sticky = annots.GetAsDict(i);
                        PdfName name = sticky != null ? sticky.GetAsName(PdfName.SUBTYPE) : null;
                        if (name != null && name.Equals(PdfName.TEXT))// Khi tao stick note tu file pdf -> loai note trong file se la TEXT
                        {
                            //Text String
                            String textString =
                               sticky.GetAsString(PdfName.CONTENTS).ToString();
                            Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => textString), textString));
                            //Layas toa do
                            PdfArray stickyRect = sticky.GetAsArray(PdfName.RECT);
                            Rectangle stickyRectangle = new Rectangle(
                                stickyRect.GetAsNumber(0).FloatValue, stickyRect.GetAsNumber(1).FloatValue,
                                stickyRect.GetAsNumber(2).FloatValue, stickyRect.GetAsNumber(3).FloatValue
                            );
                            PointConfigSDO signPosition = new PointConfigSDO
                            {
                                PageNumber = numbPage,
                                CoorXRectangle = stickyRectangle.Left,
                                CoorYRectangle = stickyRectangle.Bottom,
                                TextString = textString,
                                MaxPageNumber = readerWorking.NumberOfPages
                            };

                            rs.Add(signPosition);
                        }
                        else if (name != null && name.Equals(PdfName.SQUARE))//Khi tao note tu file excel sau do convert sang file pdf -> trong file pdf phan note do se la loai SQUARE
                        {
                            String textString =
                              sticky.GetAsString(PdfName.CONTENTS).ToString();
                            Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => textString), textString));
                            //Layas toa do
                            PdfArray stickyRect = sticky.GetAsArray(PdfName.RECT);
                            Rectangle stickyRectangle = new Rectangle(
                                stickyRect.GetAsNumber(0).FloatValue, stickyRect.GetAsNumber(1).FloatValue,
                                stickyRect.GetAsNumber(2).FloatValue, stickyRect.GetAsNumber(3).FloatValue
                            );
                            var arr = textString.Split(new string[] { "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                            string txt = "";
                            if (arr.Length == 1)
                            {
                                txt = arr[0];
                            }
                            else if (arr.Length > 1)
                            {
                                txt = arr[arr.Length - 1];
                            }

                            PointConfigSDO signPosition = new PointConfigSDO
                            {
                                PageNumber = numbPage,
                                CoorXRectangle = stickyRectangle.Left,
                                CoorYRectangle = stickyRectangle.Bottom,
                                TextString = textString,
                                MaxPageNumber = readerWorking.NumberOfPages
                            };

                            rs.Add(signPosition);
                        }
                        else if (name != null && name.Equals(PdfName.FREETEXT))
                        {
                            PdfString s2 = sticky.GetAsString(PdfName.CONTENTS);
                            String textString =
                                s2 != null ? s2.ToUnicodeString() : "";
                            String textString1 =
                                s2 != null ? s2.ToString() : "";

                            Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => textString), textString) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => textString1), textString1));
                            //Layas toa do
                            PdfArray stickyRect = sticky.GetAsArray(PdfName.RECT);
                            Rectangle stickyRectangle = new Rectangle(
                                stickyRect.GetAsNumber(0).FloatValue, stickyRect.GetAsNumber(1).FloatValue,
                                stickyRect.GetAsNumber(2).FloatValue, stickyRect.GetAsNumber(3).FloatValue
                            );
                            PointConfigSDO signPosition = new PointConfigSDO
                            {

                                PageNumber = numbPage,
                                CoorXRectangle = stickyRectangle.Left,
                                CoorYRectangle = stickyRectangle.Bottom,
                                TextString = !String.IsNullOrEmpty(textString) ? textString : textString1,
                                MaxPageNumber = readerWorking.NumberOfPages
                            };

                            rs.Add(signPosition);
                        }
                    }
                }
                Inventec.Common.Logging.LogSystem.Debug("GetPointSigns(<SINGLE_KEY__COMMENT_SIGN__): Start");
                const string keyPrefix = "<SINGLE_KEY__COMMENT_SIGN__";
                const string keySuffix = ">";
                List<string> listKeys = UTILITY.ReadPdfFile.GetCommentSignKey(readerWorking, keyPrefix);
                if (listKeys != null && listKeys.Count > 0)
                {
                    using (Aspose.Pdf.Document pdfDocument = new Aspose.Pdf.Document(sourceFile))
                    foreach (var itemKey in listKeys)
                    {
                        // Create TextAbsorber object to find all instances of the input search phrase
                        Aspose.Pdf.Text.TextFragmentAbsorber textFragmentAbsorber = new Aspose.Pdf.Text.TextFragmentAbsorber(itemKey);
                        // Accept the absorber for all the pages
                        pdfDocument.Pages.Accept(textFragmentAbsorber);
                        // Get the extracted text fragments
                        Aspose.Pdf.Text.TextFragmentCollection textFragmentCollection = textFragmentAbsorber.TextFragments;
                        // Loop through the fragments
                        foreach (Aspose.Pdf.Text.TextFragment textFragment in textFragmentCollection)
                        {
                            Rectangle stickyRectangle = new Rectangle(
                                                       (float)textFragment.Position.XIndent,
                                                       (float)textFragment.Position.YIndent,
                                                       (float)textFragment.Position.XIndent + 2,
                                                       (float)textFragment.Position.YIndent + 2
                                                   );
                            PointConfigSDO signPosition = new PointConfigSDO
                            {
                                PageNumber = textFragment.Page.Number,
                                CoorXRectangle = stickyRectangle.Left,
                                CoorYRectangle = stickyRectangle.Bottom,
                                TextString = textFragment.Text,
                                MaxPageNumber = readerWorking.NumberOfPages
                            };
                            Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(itemKey+"signPosition", signPosition));
                            rs.Add(signPosition);
                        }
                    }
                }
                rs = rs.Where(o => o.TextString.StartsWith("$") || o.TextString.Contains(keyPrefix)).OrderBy(o => o.TextString).ToList();
                foreach (var sp in rs)
                {
                    string textString = sp.TextString;
                    if (textString.Contains(keyPrefix))
                    {
                        int keyPrefixIndex = textString.IndexOf(keyPrefix);
                        textString = textString.Remove(keyPrefixIndex, keyPrefix.Count());
                        int keySuffixIndex = textString.IndexOf(keySuffix, keyPrefixIndex);
                        if (keySuffixIndex >= 0)
                            textString = textString.Remove(keySuffixIndex, keySuffix.Count());
                        sp.TextString = textString;
                    }
                    var arrSps = textString.Split(new string[] { "__" }, StringSplitOptions.RemoveEmptyEntries);
                    if (arrSps != null && arrSps.Count() > 1)
                    {
                        //$1__u:phuongdt|d:4|p:5|f:7|w:100|h:40
                        var arrSp1s = arrSps[1].Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
                        if (arrSp1s != null && arrSp1s.Count() > 0)
                        {
                            foreach (var itemDT in arrSp1s)
                            {
                                var arrSp2s = itemDT.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
                                if (arrSp2s != null && arrSp2s.Count() > 1)
                                {
                                    if (arrSp2s[0] == "u")
                                    {
                                        sp.Signer = arrSp2s[1];
                                    }
                                    else if (arrSp2s[0] == "d")
                                    {
                                        sp.TypeDisplay = Inventec.Common.TypeConvert.Parse.ToInt32(arrSp2s[1]);
                                    }
                                    else if (arrSp2s[0] == "p")
                                    {
                                        sp.TextPosition = Inventec.Common.TypeConvert.Parse.ToInt32(arrSp2s[1]);
                                    }
                                    else if (arrSp2s[0] == "f")
                                    {
                                        sp.SizeFont = Inventec.Common.TypeConvert.Parse.ToInt32(arrSp2s[1]);
                                    }
                                    else if (arrSp2s[0] == "w")
                                    {
                                        sp.WidthRectangle = Inventec.Common.TypeConvert.Parse.ToInt32(arrSp2s[1]);
                                    }
                                    else if (arrSp2s[0] == "h")
                                    {
                                        sp.HeightRectangle = Inventec.Common.TypeConvert.Parse.ToInt32(arrSp2s[1]);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                rs = null;
            }
            return rs;
        }

        public static BaseFont GetBaseFont()
        {
            string TAHOMA_TFF = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "tahoma.ttf");

            //Create a base font object making sure to specify IDENTITY-H
            return BaseFont.CreateFont(TAHOMA_TFF, BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
        }

        public void ProcessStreamAndCopyToTempFile(EMR_VERSION version, ref EmrDocumentWatermarkSDO result, EMR_DOCUMENT document, MemoryStream stream)
        {
            string outFile = "";
            PdfReader readerWorking = null;
            try
            {
                float? width = null;
                float? height = null;
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                
                if (stream != null && stream.Length > 0)
                {
                    outFile = EMR.UTILITY.FileUtil.GenerateTempFileWithin();
                    using (FileStream fileStream = new FileStream(outFile, FileMode.Create))
                    {
                        stream.Position = 0;
                        stream.CopyTo(fileStream);
                    }
                    result = new EmrDocumentWatermarkSDO();
                    readerWorking = new PdfReader(outFile);
                    if (data.IS_INCLUDE_POINT.HasValue && data.IS_INCLUDE_POINT.Value)
                    {
                        result.PointSigns = this.GetPointSigns(readerWorking, outFile);
                    }
                    byte[] bytes = AddWatermark(document, loginname, username, readerWorking, ref width, ref height);

                    result.DocumentId = version.DOCUMENT_ID;
                    result.DocumentWidth = width;
                    result.DocumentHeight = height;
                    if (bytes != null && bytes.Length > 0)
                    {
                        result.Base64Data = UTILITY.ConvertUtil.ByteToBase64(bytes);
                    }
                }
            }
            catch (Exception ex)
            {
                // Ghi log hoặc xử lý lỗi
                Inventec.Common.Logging.LogSystem.Error(string.Format("Error processing and copying stream: {0}", ex));
            }
            finally
            {
                // Close PdfReader o finally - truoc day chi Close o nhanh thanh cong, loi se ro buffer PDF.
                if (readerWorking != null) readerWorking.Close();
                // Giải phóng tài nguyên
                stream.Dispose();
                // Xóa tệp tin
                if (!string.IsNullOrEmpty(outFile))
                {
                    this.DeleteFile(outFile);
                }
            }
        }

        //xóa file 
        public void DeleteFile(string filePath)
        {
            try
            {
                //ktra nếu tồn tại filePath thì xóa 
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
                else
                {
                    //Tập tin không tồn tại
                    Inventec.Common.Logging.LogSystem.Error(string.Format("File does not exist: {0}", filePath));
                }
            }
            catch (Exception ex)
            {
                // Ghi log hoặc xử lý lỗi khi không thể xóa tệp tin
                Inventec.Common.Logging.LogSystem.Error(string.Format("Error deleting file {0}: {1}", filePath, ex));
            }
        }
    }
}
