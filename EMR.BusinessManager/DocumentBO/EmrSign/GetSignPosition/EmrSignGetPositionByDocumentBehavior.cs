using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrDocument.V;
using EMR.GetManager.GetDocumentBO.EmrSign.V;
using EMR.GetManager.GetDocumentBO.EmrVersion.Ev;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace EMR.BusinessManager.DocumentBO.EmrSign.GetSignPosition
{
    class EmrSignGetPositionByDocumentBehavior : BusinessBase
    {
        private SignPositionByDocumentSDO entity;

        internal EmrSignGetPositionByDocumentBehavior(CommonParam param, SignPositionByDocumentSDO data)
            : base(param)
        {
            this.entity = data;
        }

        internal List<SignPositionResultSDO> Run()
        {
            List<SignPositionResultSDO> results = new List<SignPositionResultSDO>();
            try
            {
                if (this.entity == null || !IsNotNullOrEmpty(this.entity.DocumentCodes))
                    return results;

                foreach (string documentCode in this.entity.DocumentCodes)
                {
                    try
                    {
                        SignPositionResultSDO resultItem = ProcessDocument(documentCode);
                        if (resultItem != null)
                            results.Add(resultItem);
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error("GetSignPosition error for DocumentCode: " + documentCode, ex);
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return results;
        }

        private SignPositionResultSDO ProcessDocument(string documentCode)
        {
            // 1. Query document
            EmrDocumentViewFilterQuery docFilter = new EmrDocumentViewFilterQuery();
            docFilter.DOCUMENT_CODE__EXACT = documentCode;
            List<V_EMR_DOCUMENT> documents = new GetDocumentBusiness().GetView<List<V_EMR_DOCUMENT>>(docFilter);
            if (!IsNotNullOrEmpty(documents))
                return null;

            V_EMR_DOCUMENT document = documents.First();

            // 2. Query signs
            EmrSignViewFilterQuery signFilter = new EmrSignViewFilterQuery();
            signFilter.DOCUMENT_ID = document.ID;
            List<V_EMR_SIGN> signs = new GetDocumentBusiness().GetView<List<V_EMR_SIGN>>(signFilter);

            // 3. Query latest version
            EmrVersionFilterQuery versionFilter = new EmrVersionFilterQuery();
            versionFilter.DOCUMENT_ID = document.ID;
            versionFilter.ORDER_FIELD = "ID";
            versionFilter.ORDER_DIRECTION = "DESC";
            List<EMR_VERSION> versions = new GetDocumentBusiness().Get<List<EMR_VERSION>>(versionFilter);
            EMR_VERSION latestVersion = IsNotNullOrEmpty(versions) ? versions.First() : null;

            // 4. Download PDF (lay bytes 1 lan, moi consumer dung MemoryStream rieng vi Aspose/iTextSharp close stream khi xong)
            byte[] pdfBytes = null;
            if (latestVersion != null && !String.IsNullOrWhiteSpace(latestVersion.URL))
            {
                try
                {
                    using (MemoryStream downloaded = Inventec.Fss.Client.FileDownload.GetFile(latestVersion.URL))
                    {
                        if (downloaded != null && downloaded.Length > 0)
                            pdfBytes = downloaded.ToArray();
                    }
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Warn("GetSignPosition: Download PDF failed for " + documentCode, ex);
                }
            }

            // 5. Tim LabelKey truyen vao (tu RepX, Excel...)
            LabelSearchResult labelResult = null;
            if (pdfBytes != null && pdfBytes.Length > 0 && !String.IsNullOrWhiteSpace(this.entity.LabelKey))
            {
                using (MemoryStream ms = new MemoryStream(pdfBytes))
                    labelResult = FindLabelInPdf(ms, this.entity.LabelKey);
            }

            // 6. Tim SINGLE_KEY__COMMENT_SIGN__ trong PDF
            List<PointConfigSDO> signKeyPoints = new List<PointConfigSDO>();
            if (pdfBytes != null && pdfBytes.Length > 0)
            {
                signKeyPoints = FindSignKeysInPdf(pdfBytes);
            }

            // 7. Build result
            SignPositionResultSDO result = new SignPositionResultSDO();
            result.DocumentCode = document.DOCUMENT_CODE;
            result.DocumentName = document.DOCUMENT_NAME;
            result.IsLabelFound = labelResult != null;
            if (labelResult != null)
            {
                result.LabelX = labelResult.X;
                result.LabelY = labelResult.Y;
                result.LabelWidth = labelResult.Width;
                result.LabelHeight = labelResult.Height;
                result.LabelPageNumber = labelResult.PageNumber;
            }
            result.Signs = new List<SignPositionDetailSDO>();

            if (IsNotNullOrEmpty(signs))
            {
                foreach (V_EMR_SIGN sign in signs.OrderBy(o => o.NUM_ORDER))
                {
                    SignPositionDetailSDO detail = new SignPositionDetailSDO();
                    detail.SignId = sign.ID;
                    detail.NumOrder = sign.NUM_ORDER;
                    detail.Loginname = sign.LOGINNAME;
                    detail.Username = sign.USERNAME;
                    detail.Title = sign.TITLE;
                    detail.DepartmentName = sign.DEPARTMENT_NAME;
                    detail.FlowName = sign.FLOW_NAME;
                    detail.FlowCode = sign.FLOW_CODE;
                    detail.IsSigned = sign.SIGN_TIME.HasValue;

                    // Uu tien 1: LabelKey truyen vao + tim thay
                    if (labelResult != null)
                    {
                        detail.CoorXRectangle = labelResult.X;
                        detail.CoorYRectangle = labelResult.Y;
                        detail.PageNumber = labelResult.PageNumber;
                        detail.MaxPageNumber = labelResult.MaxPageNumber;
                        detail.PositionSource = "LABEL";
                    }
                    else
                    {
                        // Uu tien 2: SINGLE_KEY__COMMENT_SIGN__ match theo NumOrder/Loginname
                        PointConfigSDO matchedSignKey = FindMatchingSignKey(signKeyPoints, sign);
                        if (matchedSignKey != null)
                        {
                            detail.IsSignKeyFound = true;
                            detail.CoorXRectangle = matchedSignKey.CoorXRectangle;
                            detail.CoorYRectangle = matchedSignKey.CoorYRectangle;
                            detail.PageNumber = matchedSignKey.PageNumber;
                            detail.MaxPageNumber = matchedSignKey.MaxPageNumber;
                            detail.SignKeySigner = matchedSignKey.Signer;
                            detail.SignKeyTypeDisplay = matchedSignKey.TypeDisplay;
                            detail.SignKeyTextPosition = matchedSignKey.TextPosition;
                            detail.SignKeyFontSize = matchedSignKey.SizeFont;
                            detail.SignKeyWidth = matchedSignKey.WidthRectangle;
                            detail.SignKeyHeight = matchedSignKey.HeightRectangle;
                            detail.PositionSource = "SIGN_KEY";
                        }
                        else
                        {
                            // Uu tien 3: Fallback EMR_SIGN
                            detail.CoorXRectangle = sign.COOR_X_RECTANGLE.HasValue ? (float)sign.COOR_X_RECTANGLE.Value : 0;
                            detail.CoorYRectangle = sign.COOR_Y_RECTANGLE.HasValue ? (float)sign.COOR_Y_RECTANGLE.Value : 0;
                            detail.PageNumber = sign.PAGE_NUMBER.HasValue ? (int)sign.PAGE_NUMBER.Value : 0;
                            detail.MaxPageNumber = sign.MAX_PAGE_NUMBER.HasValue ? (int)sign.MAX_PAGE_NUMBER.Value : 0;
                            detail.PositionSource = "SIGN";
                        }
                    }

                    result.Signs.Add(detail);
                }
            }

            return result;
        }

        #region Tim LabelKey truyen vao (RepX, Excel...)
        private LabelSearchResult FindLabelInPdf(MemoryStream pdfStream, string labelKey)
        {
            try
            {
                pdfStream.Position = 0;
                Aspose.Pdf.Document pdfDocument = new Aspose.Pdf.Document(pdfStream);
                Aspose.Pdf.Text.TextFragmentAbsorber absorber = new Aspose.Pdf.Text.TextFragmentAbsorber(labelKey);
                pdfDocument.Pages.Accept(absorber);

                foreach (Aspose.Pdf.Text.TextFragment fragment in absorber.TextFragments)
                {
                    return new LabelSearchResult
                    {
                        X = (float)fragment.Rectangle.LLX,
                        Y = (float)fragment.Rectangle.LLY,
                        Width = (float)(fragment.Rectangle.URX - fragment.Rectangle.LLX),
                        Height = (float)(fragment.Rectangle.URY - fragment.Rectangle.LLY),
                        PageNumber = fragment.Page.Number,
                        MaxPageNumber = pdfDocument.Pages.Count
                    };
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn("FindLabelInPdf failed for key: " + labelKey, ex);
            }
            return null;
        }

        private class LabelSearchResult
        {
            public float X { get; set; }
            public float Y { get; set; }
            public float Width { get; set; }
            public float Height { get; set; }
            public int PageNumber { get; set; }
            public int MaxPageNumber { get; set; }
        }
        #endregion

        #region Tim SINGLE_KEY__COMMENT_SIGN__ trong PDF
        private List<PointConfigSDO> FindSignKeysInPdf(byte[] pdfBytes)
        {
            List<PointConfigSDO> rs = new List<PointConfigSDO>();
            PdfReader readerWorking = null;
            try
            {
                const string keyPrefix = "<SINGLE_KEY__COMMENT_SIGN__";
                const string keySuffix = ">";

                readerWorking = new PdfReader(pdfBytes);

                // Tim annotation (Sticky Note, FreeText)
                for (int numbPage = 1; numbPage <= readerWorking.NumberOfPages; numbPage++)
                {
                    PdfDictionary pageDict = readerWorking.GetPageN(numbPage);
                    PdfArray annots = pageDict.GetAsArray(PdfName.ANNOTS);
                    if (annots == null) continue;

                    foreach (PdfObject annot in annots.ArrayList)
                    {
                        PdfDictionary sticky = (PdfDictionary)PdfReader.GetPdfObject(annot);
                        PdfName name = sticky.GetAsName(PdfName.SUBTYPE);
                        PdfString s = sticky.GetAsString(PdfName.CONTENTS);
                        string textString = s != null ? s.ToUnicodeString() : "";

                        if (name != null && (name.Equals(PdfName.TEXT) || name.Equals(PdfName.FREETEXT)))
                        {
                            PdfArray stickyRect = sticky.GetAsArray(PdfName.RECT);
                            rs.Add(new PointConfigSDO
                            {
                                PageNumber = numbPage,
                                CoorXRectangle = stickyRect.GetAsNumber(0).FloatValue,
                                CoorYRectangle = stickyRect.GetAsNumber(1).FloatValue,
                                TextString = textString,
                                MaxPageNumber = readerWorking.NumberOfPages
                            });
                        }
                    }
                }

                // Tim text an <SINGLE_KEY__COMMENT_SIGN__...>
                List<string> listKeys = ReadPdfFile.GetCommentSignKey(readerWorking, keyPrefix);
                if (listKeys != null && listKeys.Count > 0)
                {
                    using (MemoryStream msAspose = new MemoryStream(pdfBytes))
                    {
                        Aspose.Pdf.Document pdfDocument = new Aspose.Pdf.Document(msAspose);
                        foreach (var itemKey in listKeys)
                        {
                            Aspose.Pdf.Text.TextFragmentAbsorber absorber = new Aspose.Pdf.Text.TextFragmentAbsorber(itemKey);
                            pdfDocument.Pages.Accept(absorber);
                            foreach (Aspose.Pdf.Text.TextFragment fragment in absorber.TextFragments)
                            {
                                rs.Add(new PointConfigSDO
                                {
                                    PageNumber = fragment.Page.Number,
                                    CoorXRectangle = (float)fragment.Position.XIndent,
                                    CoorYRectangle = (float)fragment.Position.YIndent,
                                    TextString = fragment.Text,
                                    MaxPageNumber = pdfDocument.Pages.Count
                                });
                            }
                        }
                    }
                }

                // Loc + parse config
                rs = rs.Where(o => o.TextString.StartsWith("$") || o.TextString.Contains(keyPrefix)).ToList();
                foreach (var sp in rs)
                {
                    string textString = sp.TextString;
                    if (textString.Contains(keyPrefix))
                    {
                        int idx = textString.IndexOf(keyPrefix);
                        textString = textString.Remove(idx, keyPrefix.Length);
                        int suffIdx = textString.IndexOf(keySuffix, idx);
                        if (suffIdx >= 0) textString = textString.Remove(suffIdx, keySuffix.Length);
                        sp.TextString = textString;
                    }
                    var parts = textString.Split(new[] { "__" }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length > 1)
                    {
                        foreach (var item in parts[1].Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            var kv = item.Split(new[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
                            if (kv.Length > 1)
                            {
                                if (kv[0] == "u") sp.Signer = kv[1];
                                else if (kv[0] == "d") sp.TypeDisplay = Inventec.Common.TypeConvert.Parse.ToInt32(kv[1]);
                                else if (kv[0] == "p") sp.TextPosition = Inventec.Common.TypeConvert.Parse.ToInt32(kv[1]);
                                else if (kv[0] == "f") sp.SizeFont = Inventec.Common.TypeConvert.Parse.ToInt32(kv[1]);
                                else if (kv[0] == "w") sp.WidthRectangle = Inventec.Common.TypeConvert.Parse.ToInt32(kv[1]);
                                else if (kv[0] == "h") sp.HeightRectangle = Inventec.Common.TypeConvert.Parse.ToInt32(kv[1]);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            finally
            {
                if (readerWorking != null) readerWorking.Close();
            }
            return rs;
        }
        #endregion

        #region Match sign key voi sign
        private PointConfigSDO FindMatchingSignKey(List<PointConfigSDO> signKeyPoints, V_EMR_SIGN sign)
        {
            if (!IsNotNullOrEmpty(signKeyPoints)) return null;

            // Match theo NumOrder
            string numOrderKey = "$" + sign.NUM_ORDER;
            PointConfigSDO match = signKeyPoints.FirstOrDefault(o =>
                o.TextString != null && o.TextString.StartsWith(numOrderKey));
            if (match != null) return match;

            // Match theo Loginname
            if (!String.IsNullOrWhiteSpace(sign.LOGINNAME))
            {
                match = signKeyPoints.FirstOrDefault(o =>
                    !String.IsNullOrWhiteSpace(o.Signer) &&
                    o.Signer.Equals(sign.LOGINNAME, StringComparison.OrdinalIgnoreCase));
            }
            return match;
        }
        #endregion
    }
}
