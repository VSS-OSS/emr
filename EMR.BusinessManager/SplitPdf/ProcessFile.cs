using EMR.EFMODEL.DataModels;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace EMR.BusinessManager.SplitPdf
{
    class ProcessFile
    {
        private const string SplitPdfHeaderKey = "{SignLibrary.SplitPdfHeaderKey}";
        private const string SplitPdfContentKey = "{SignLibrary.SplitPdfContentKey}";

        /// <summary>
        /// Tao JpegDevice theo cau hinh DPI/quality trong web.config.
        /// Khong khai bao => 300 DPI / quality 100 (hanh vi cu).
        /// </summary>
        private static Aspose.Pdf.Devices.JpegDevice CreateJpegDevice()
        {
            int dpi = EMR.ConfigManager.WebConfig.MERGE_IMAGE_DPI;
            int quality = EMR.ConfigManager.WebConfig.MERGE_IMAGE_QUALITY;
            return new Aspose.Pdf.Devices.JpegDevice(new Aspose.Pdf.Devices.Resolution(dpi), quality);
        }

        public static void SplitOnePageToImageAndJoinToNewOnePdf(Stream sourceTempFilePath, float oginalHeight, ref string joinPdfFilePath, List<ImageOfPageDTO> imageFiles = null)
        {
            try
            {
                Inventec.Common.Logging.LogSystem.Debug("SplitOnePageToImageAndJoinToNewOnePdf.1");

                if (imageFiles == null || imageFiles.Count == 0)
                    imageFiles = ConvertPdfPageToListImage(sourceTempFilePath);
                Inventec.Common.Logging.LogSystem.Debug("SplitOnePageToImageAndJoinToNewOnePdf.2");

                Inventec.Common.Logging.LogSystem.Debug("stream sourceTempFilePath " + Inventec.Common.Logging.LogUtil.TraceData("oginalHeight", oginalHeight));
                sourceTempFilePath.Position = 0;
                iTextSharp.text.pdf.PdfReader readerWorking = new iTextSharp.text.pdf.PdfReader(sourceTempFilePath);
                Inventec.Common.Logging.LogSystem.Debug("SplitOnePageToImageAndJoinToNewOnePdf.3");
                int pageCount = readerWorking.NumberOfPages;
                Inventec.Common.Logging.LogSystem.Debug("SplitOnePageToImageAndJoinToNewOnePdf.4");
                iTextSharp.text.Rectangle pageSize = readerWorking.GetPageSizeWithRotation(readerWorking.NumberOfPages);
                Inventec.Common.Logging.LogSystem.Debug("SplitOnePageToImageAndJoinToNewOnePdf.5");
                iTextSharp.text.Rectangle pageSize1 = new iTextSharp.text.Rectangle(pageSize.Left, pageSize.Bottom, pageSize.Right, (pageSize.Bottom + oginalHeight), pageSize.Rotation);
                Inventec.Common.Logging.LogSystem.Debug("SplitOnePageToImageAndJoinToNewOnePdf.6");
                pageSize1.BorderColor = pageSize.BorderColor;
                pageSize1.BackgroundColor = pageSize.BackgroundColor;
                pageSize1.Rotation = pageSize.Rotation;
                pageSize1.Border = pageSize.Border;
                pageSize1.BorderWidth = pageSize.BorderWidth;
                pageSize1.BorderColor = pageSize.BorderColor;
                pageSize1.BackgroundColor = pageSize.BackgroundColor;
                pageSize1.BorderColorLeft = pageSize.BorderColorLeft;
                pageSize1.BorderColorRight = pageSize.BorderColorRight;
                pageSize1.BorderColorTop = pageSize.BorderColorTop;
                pageSize1.BorderColorBottom = pageSize.BorderColorBottom;
                pageSize1.BorderWidthLeft = pageSize.BorderWidthLeft;
                pageSize1.BorderWidthRight = pageSize.BorderWidthRight;
                pageSize1.BorderWidthTop = pageSize.BorderWidthTop;
                pageSize1.BorderWidthBottom = pageSize.BorderWidthBottom;
                pageSize1.UseVariableBorders = pageSize.UseVariableBorders;
                Inventec.Common.Logging.LogSystem.Debug("SplitOnePageToImageAndJoinToNewOnePdf.7");

                if (imageFiles != null && imageFiles.Count > 0)
                {
                    joinPdfFilePath = GenerateTempFileWithin();
                    PdfReader readerWorkingSource = GetTempReader(pageSize1);
                    using (FileStream fs_ = File.Open(joinPdfFilePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite))
                    {
                        using (PdfStamper stam = new PdfStamper(readerWorkingSource, fs_))
                        {
                            int pageIndex = 1;
                            float currentPageHeight = 0;

                            foreach (var item in imageFiles)
                            {
                                float pageXPosition = 0, pageYPosition = 0;
                                if (currentPageHeight + item.Height > oginalHeight)
                                {
                                    pageIndex += 1;
                                    stam.InsertPage(
                                        pageIndex,
                                        pageSize1
                                    );
                                    currentPageHeight = item.Height;
                                    pageXPosition = 0;
                                    pageYPosition = oginalHeight - currentPageHeight;
                                }
                                else
                                {
                                    currentPageHeight += item.Height;
                                    pageXPosition = 0;
                                    pageYPosition = oginalHeight - currentPageHeight;
                                }

                                Inventec.Common.Logging.LogSystem.Debug(
                                    Inventec.Common.Logging.LogUtil.TraceData("PageNumber", item.PageNumber)
                                    + Inventec.Common.Logging.LogUtil.TraceData("Path", item.Path)
                                    + Inventec.Common.Logging.LogUtil.TraceData("Height", item.Height)
                                    + Inventec.Common.Logging.LogUtil.TraceData("Width", item.Width)
                                    + Inventec.Common.Logging.LogUtil.TraceData("currentPageHeight", currentPageHeight)
                                    + Inventec.Common.Logging.LogUtil.TraceData("pageXPosition", pageXPosition)
                                    + Inventec.Common.Logging.LogUtil.TraceData("pageYPosition", pageYPosition)
                                    + Inventec.Common.Logging.LogUtil.TraceData("oginalHeight", oginalHeight)
                                    );

                                float percentage = 0.0f;
                                Inventec.Common.Logging.LogSystem.Debug("PageNUm=" + item.PageNumber + "__Path=" + item.Path);
                                iTextSharp.text.Image img = !String.IsNullOrEmpty(item.Path) ? iTextSharp.text.Image.GetInstance(item.Path) : iTextSharp.text.Image.GetInstance(item.ImageContent);
                                img.SetAbsolutePosition(pageXPosition, pageYPosition);

                                percentage = pageSize.Width / img.Width;
                                img.ScalePercent(percentage * 100);

                                stam.GetOverContent(pageIndex)
                                   .AddImage(img);
                            }
                        }
                    }
                }
                Inventec.Common.Logging.LogSystem.Debug("SplitOnePageToImageAndJoinToNewOnePdf.8");
                readerWorking.Close();

                try
                {
                    if (imageFiles != null && imageFiles.Count > 0)
                    {
                        int imgCount = imageFiles.Count;
                        for (int i = imgCount - 1; i >= 0; i--)
                        {
                            try
                            {
                                if (!String.IsNullOrEmpty(imageFiles[i].Path))
                                    File.Delete(imageFiles[i].Path);
                            }
                            catch { }
                        }
                    }
                }
                catch { }
                Inventec.Common.Logging.LogSystem.Debug("SplitOnePageToImageAndJoinToNewOnePdf.9");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Render tung trang PDF thanh anh JPEG va yield ngay, KHONG giu toan bo anh trong RAM.
        /// Nguoi goi nen tieu thu roi bo tham chieu tung phan tu de GC thu hoi som,
        /// tranh don byte[] lon (>85KB) vao Large Object Heap.
        /// Luu y: chi duyet duoc MOT lan; stream dau vao phai con song trong suot qua trinh duyet.
        /// </summary>
        public static IEnumerable<ImageOfPageDTO> EnumeratePdfPageImages(Stream output_file)
        {
            Inventec.Common.Logging.LogSystem.Debug("EnumeratePdfPageImages.1");
            output_file.Position = 0;

            using (Aspose.Pdf.Document pdfDocument = new Aspose.Pdf.Document(output_file))
            {
                int pageTotal = pdfDocument.Pages.Count;
                Inventec.Common.Logging.LogSystem.Debug("EnumeratePdfPageImages.2 => pageTotal=" + pageTotal);

                // Tao mot lan, dung lai cho moi trang - jpegDevice khong giu state giua cac lan Process.
                Aspose.Pdf.Devices.JpegDevice jpegDevice = CreateJpegDevice();

                for (int pageCount = 1; pageCount <= pageTotal; pageCount++)
                {
                    ImageOfPageDTO page;
                    Aspose.Pdf.Page pdfPage = pdfDocument.Pages[pageCount];

                    using (MemoryStream imageStream = new MemoryStream())
                    {
                        jpegDevice.Process(pdfPage, imageStream);

                        page = new ImageOfPageDTO()
                        {
                            ImageContent = imageStream.ToArray(),
                            PageNumber = pdfPage.Number,
                            Width = (float)pdfPage.Rect.Width,
                            Height = (float)pdfPage.Rect.Height
                        };
                    }

                    Inventec.Common.Logging.LogSystem.Debug("EnumeratePdfPageImages.3 => pageCount=" + pageCount + "/" + pageTotal);

                    yield return page;

                    // KHONG xoa page.ImageContent o day: nguoi goi co the con giu tham chieu
                    // (vi du ConvertPdfPageToListImage gom vao List) - xoa se lam mat du lieu anh.
                    page = null;

                    // Aspose cache noi dung trang da render; xoa de bo nho khong phinh theo so trang.
                    pdfPage.FreeMemory();
                }
            }
        }

        /// <summary>
        /// Render rieng trang dau tien. Duyet lazy nen dung ngay sau trang 1.
        /// Tra ve null neu khong render duoc - giu dung hanh vi chiu loi truoc day
        /// (loi render header khong lam vo ca ban ghep).
        /// </summary>
        internal static ImageOfPageDTO GetFirstPageImage(Stream source)
        {
            try
            {
                return EnumeratePdfPageImages(source).FirstOrDefault();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return null;
            }
        }

        /// <summary>
        /// Giu nguyen chu ky cu cho cac loi goi can toan bo danh sach.
        /// Uu tien dung EnumeratePdfPageImages de tranh giu tat ca anh trong RAM.
        /// </summary>
        public static List<ImageOfPageDTO> ConvertPdfPageToListImage(Stream output_file)
        {
            List<ImageOfPageDTO> imageOfPages = new List<ImageOfPageDTO>();
            try
            {
                foreach (var page in EnumeratePdfPageImages(output_file))
                {
                    imageOfPages.Add(page);
                }
            }
            catch (Exception ex)
            {
                imageOfPages = new List<ImageOfPageDTO>();
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }

            return imageOfPages;
        }

        /// <summary>
        /// Render tung trang va day thang vao PdfStamper, khong tich luy anh trong RAM.
        /// Dung cho luong ghep van ban - day la duong di tiet kiem bo nho nhat.
        /// </summary>
        internal static void AppendPdfPagesAsImages(Stream source, PdfStamper stam, ref int pageIndex, ref float currentPageHeight, float oginalHeight, iTextSharp.text.Rectangle pageSize)
        {
            try
            {
                foreach (var page in EnumeratePdfPageImages(source))
                {
                    AddImageToPdf(stam, page, ref pageIndex, ref currentPageHeight, oginalHeight, pageSize);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        public static void AddWatermark(MemoryStream stream, ref MemoryStream resultStream, string text)
        {
            string pdfFilePath = GenerateTempFileWithin();
            PdfReader readerWorking = null;
            try
            {
                readerWorking = new PdfReader(stream);
                int pageCount = readerWorking.NumberOfPages;
                using (FileStream fs_ = File.Open(pdfFilePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite))
                {
                    using (PdfStamper stam = new PdfStamper(readerWorking, fs_))
                    {
                        PdfLayer layer = new PdfLayer("PdfWatermarkLayer", stam.Writer);
                        for (int i = 1; i <= pageCount; i++)
                        {
                            iTextSharp.text.Rectangle rec = readerWorking.GetPageSize(i);
                            PdfContentByte cbOverContent = stam.GetOverContent(i);
                            PdfContentByte cbUnderContent = stam.GetUnderContent(i);
                            AddToPdfContent(cbOverContent, i, layer, rec, text, readerWorking);
                            AddToPdfContent(cbUnderContent, i, layer, rec, text, readerWorking);
                        }
                    }
                }

                using (Aspose.Pdf.Document pdfDocument = new Aspose.Pdf.Document(pdfFilePath))
                {
                    pdfDocument.Save(resultStream);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            finally
            {
                // Close PdfReader o finally - truoc day chi Close o nhanh thanh cong, loi se ro buffer PDF.
                if (readerWorking != null) readerWorking.Close();
                if (File.Exists(pdfFilePath))
                {
                    File.Delete(pdfFilePath);
                }
            }
        }

        public static void AddWatermark(string fileName, string textWatermark)
        {
            string pdfFilePath = GenerateTempFileWithin();
            try
            {
                PdfReader readerWorking = new PdfReader(fileName);
                int pageCount = readerWorking.NumberOfPages;
                using (FileStream fs_ = File.Open(pdfFilePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite))
                {
                    using (PdfStamper stam = new PdfStamper(readerWorking, fs_))
                    {
                        PdfLayer layer = new PdfLayer("PdfWatermarkLayer", stam.Writer);
                        for (int i = 1; i <= pageCount; i++)
                        {
                            iTextSharp.text.Rectangle rec = readerWorking.GetPageSize(i);
                            PdfContentByte cbOverContent = stam.GetOverContent(i);
                            PdfContentByte cbUnderContent = stam.GetUnderContent(i);
                            AddToPdfContent(cbOverContent, i, layer, rec, textWatermark, readerWorking);
                            AddToPdfContent(cbUnderContent, i, layer, rec, textWatermark, readerWorking);
                        }
                    }
                }

                readerWorking.Close();
                //ghi de thong tin watermark vao file goc
                using (Aspose.Pdf.Document pdfDocument = new Aspose.Pdf.Document(pdfFilePath))
                {
                    pdfDocument.Save(fileName);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            finally
            {
                if (File.Exists(pdfFilePath))
                {
                    File.Delete(pdfFilePath);
                }
            }
        }

        private static void AddToPdfContent(PdfContentByte cb, int pageNum, PdfLayer layer, Rectangle rec, string text, PdfReader readerWorking)
        {
            cb.BeginLayer(layer);
            cb.SetFontAndSize(Inventec.Common.SignFile.SharedUtils.GetBaseFont(), 20);
            //add watermark                       
            var gstate = new PdfGState { FillOpacity = 0.3f, StrokeOpacity = 0.3f };
            cb.SetGState(gstate);

            iTextSharp.text.Rectangle realPageSize = readerWorking.GetPageSizeWithRotation(pageNum);

            var ps = rec ?? realPageSize; /*dc.PdfDocument.PageSize is not always correct*/
            var x = (ps.Right + ps.Left) / 2;
            var y = (ps.Bottom + ps.Top) / 2;
            var rh = ((ps.Bottom + ps.Top) / 8) + 10;

            string formatWM = "{0}       {1}       {2}       {3}       {4}       {5}       {6}";
            float stepvm = 40;
            int demvm = 1;
            cb.SetColorFill(iTextSharp.text.BaseColor.RED);
            cb.BeginText();

            demvm = 1;

            string wmt2 = String.Format(formatWM, text, text, text, text, text, text, text);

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

        private static List<ImageOfPageADO> ConvertPdfToImage(Stream pdf_Stream)
        {
            List<ImageOfPageADO> imageFiles = new List<ImageOfPageADO>();
            List<string> ImageFilePaths = new List<string>();
            try
            {
                using (Aspose.Pdf.Document pdfDocument = new Aspose.Pdf.Document(pdf_Stream))
                for (int pageCount = 1; pageCount <= pdfDocument.Pages.Count; pageCount++)
                {
                    string output_filename = string.Format("splitimage{0:d}{1}.jpg", pageCount, DateTime.Now.ToString("yyyyMMddHHmmssfff"));
                    string output_filePath = GetFullPathFile(output_filename);

                    using (FileStream imageStream = new FileStream(output_filePath, FileMode.Create))
                    {
                        // DPI/quality lay tu web.config, mac dinh 300/100.
                        Aspose.Pdf.Devices.JpegDevice jpegDevice = CreateJpegDevice();

                        // Convert a particular page and save the image to stream
                        jpegDevice.Process(pdfDocument.Pages[pageCount], imageStream);

                        // Close stream
                        imageStream.Close();
                    }

                    if (File.Exists(output_filePath))
                    {
                        imageFiles.Add(new ImageOfPageADO()
                        {
                            ImageContent = File.ReadAllBytes(output_filePath),
                            PageNumber = pdfDocument.Pages[pageCount].Number,
                            Width = (float)pdfDocument.Pages[pageCount].Rect.Width,
                            Height = (float)pdfDocument.Pages[pageCount].Rect.Height,
                        });

                        ImageFilePaths.Add(output_filePath);
                    }
                }
            }
            catch (Exception ex)
            {
                imageFiles = new List<ImageOfPageADO>();
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            finally
            {
                foreach (var item in ImageFilePaths)
                {
                    if (File.Exists(item))
                        File.Delete(item);
                }
            }
            return imageFiles;
        }

        internal static List<SignPositionADO> GetPositionBySearchKey(Stream sourceStream, string keySearch)
        {
            List<SignPositionADO> signPositionAutos = new List<SignPositionADO>();
            try
            {
                using (Aspose.Pdf.Document pdfDocument = new Aspose.Pdf.Document(sourceStream))
                {
                // Create TextAbsorber object to find all instances of the input search phrase
                Aspose.Pdf.Text.TextFragmentAbsorber textFragmentAbsorber = new Aspose.Pdf.Text.TextFragmentAbsorber(keySearch);
                // Accept the absorber for all the pages
                pdfDocument.Pages.Accept(textFragmentAbsorber);
                // Get the extracted text fragments
                Aspose.Pdf.Text.TextFragmentCollection textFragmentCollection = textFragmentAbsorber.TextFragments;
                // Loop through the fragments
                foreach (Aspose.Pdf.Text.TextFragment textFragment in textFragmentCollection)
                {
                    iTextSharp.text.Rectangle stickyRectangle = new iTextSharp.text.Rectangle(
                                               (float)textFragment.Rectangle.LLX,
                                               (float)textFragment.Rectangle.LLY,
                                               (float)textFragment.Rectangle.URX,
                                               (float)textFragment.Rectangle.URY
                                           );
                    Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData("textFragment.Position", textFragment.Position));
                    Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData("textFragment.Rectangle", textFragment.Rectangle));
                    signPositionAutos.Add(new SignPositionADO()
                    {
                        PageNUm = textFragment.Page.Number,
                        Text = textFragment.Text,
                        Reactanle = stickyRectangle
                    });
                }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return signPositionAutos;
        }

        public static string GenerateTempFileWithin()
        {
            try
            {
                string pathFolderTemp = GenerateTempFolderWithin();
                return Path.Combine(pathFolderTemp, Guid.NewGuid().ToString() + ".pdf");
            }
            catch (IOException exception)
            {
                Inventec.Common.Logging.LogSystem.Warn("Error create temp file: " + exception.Message);
                return "";
            }
        }

        private static string GenerateTempFolderWithin()
        {
            try
            {
                string pathFolderTemp = GenerateTempFolderWithinByDate();
                if (!Directory.Exists(pathFolderTemp))
                {
                    Directory.CreateDirectory(pathFolderTemp);
                }
                return pathFolderTemp;
            }
            catch (IOException exception)
            {
                Inventec.Common.Logging.LogSystem.Warn("Error create temp file: " + exception.Message);
                return "";
            }
        }

        private static string GenerateTempFolderWithinByDate()
        {
            try
            {
                string pathFolderTemp = Path.Combine(ParentTempFolder(), DateTime.Now.ToString("ddMMyyyy"));
                if (!Directory.Exists(pathFolderTemp))
                {
                    Directory.CreateDirectory(pathFolderTemp);
                }
                return pathFolderTemp;
            }
            catch (IOException exception)
            {
                Inventec.Common.Logging.LogSystem.Warn("Error create temp file: " + exception.Message);
                return "";
            }
        }

        private static string ParentTempFolder()
        {
            try
            {
                string pathFolderTemp = Path.Combine(HttpRuntime.AppDomainAppPath, "temp");
                return pathFolderTemp;
            }
            catch (IOException exception)
            {
                Inventec.Common.Logging.LogSystem.Warn("Error create temp file: " + exception.Message);
                return HttpRuntime.AppDomainAppPath;
            }
        }

        private static string GetFullPathFile(string filename)
        {
            return Path.Combine(GenerateTempFolderWithin(), filename);
        }

        internal static PdfReader GetTempReader(iTextSharp.text.Rectangle pageSize = null)
        {
            using (var stream = new MemoryStream())
            {
                if (pageSize != null)
                {
                    using (Document document = new Document(pageSize))
                    {
                        PdfWriter.GetInstance(document, stream);
                        document.Open();
                        document.Add(new Phrase("123"));
                    }
                }
                else
                {
                    using (Document document = new Document())
                    {
                        PdfWriter.GetInstance(document, stream);
                        document.Open();
                        document.Add(new Phrase("123"));
                    }
                }
                return new PdfReader(stream.ToArray());
            }
        }

        public static void SplitPdfFileWithKey(MemoryStream stream, ref double oginalHeight, ref double oginalWidth, ref List<ImageOfPageADO> imageOfPageADOs)
        {
            try
            {
                Inventec.Common.Logging.LogSystem.Debug("SplitPdfFileWithKey.1");
                var positionHeaders = GetPositionBySearchKey(stream, SplitPdfHeaderKey);
                stream.Position = 0;
                Inventec.Common.Logging.LogSystem.Debug("SplitPdfFileWithKey.2");
                var positionContents = GetPositionBySearchKey(stream, SplitPdfContentKey);
                stream.Position = 0;
                Inventec.Common.Logging.LogSystem.Debug("SplitPdfFileWithKey.3");

                Stream splitTempFileContentStream = null;
                if ((positionHeaders != null && positionHeaders.Count > 0) || (positionContents != null && positionContents.Count > 0))
                {
                    double h1, w1 = 0;
                    Inventec.Common.Logging.LogSystem.Debug("SplitPdfFileWithKey.4");
                    using (Aspose.Pdf.Document pdfDocument = new Aspose.Pdf.Document(stream))
                    {
                        Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData("positionContents", positionContents));

                        Aspose.Pdf.Page pageDoc = pdfDocument.Pages[1];
                        h1 = pageDoc.GetPageRect(false).Height;
                        w1 = pageDoc.GetPageRect(false).Width;
                        oginalHeight = pageDoc.GetPageRect(false).Height;

                        Aspose.Pdf.Page[] pageForAdds;

                        double llx, lly, urx, ury = 0;
                        if (positionContents != null && positionContents.Count > 0)
                        {
                            llx = 0;
                            lly = positionContents[0].Reactanle.Top;
                            urx = w1;
                            if (positionHeaders != null && positionHeaders.Count > 0)
                            {
                                ury = positionHeaders[0].Reactanle.Top;
                            }

                            var pnums = pdfDocument.Pages.Cast<Aspose.Pdf.Page>().Select(o => o.Number).ToList();
                            Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData("pnums", pnums)
                                + Inventec.Common.Logging.LogUtil.TraceData("positionContents[0].PageNUm", positionContents[0].PageNUm));
                            pageForAdds = pdfDocument.Pages.Cast<Aspose.Pdf.Page>().Where(o => o.Number <= positionContents[0].PageNUm).ToArray();
                        }
                        else
                        {
                            llx = 0;
                            lly = 0;
                            urx = w1;
                            ury = positionHeaders[0].Reactanle.Top;

                            pageForAdds = pdfDocument.Pages.Cast<Aspose.Pdf.Page>().Where(o => o.Number >= positionHeaders[0].PageNUm).ToArray();
                        }
                        Inventec.Common.Logging.LogSystem.Debug("SplitPdfFileWithKey.6");
                        // Add toan bo trang mot lan roi Save mot lan.
                        // Truoc day vong while add 3 trang/luot va Save de len chinh tempPdfFile,
                        // moi luot phai parse + serialize lai ca file => I/O va CPU tang theo O(n^2).
                        using (Aspose.Pdf.Document document = new Aspose.Pdf.Document())
                        {
                            document.Pages.Add(pageForAdds);

                            if (positionHeaders != null && positionHeaders.Count > 0 && positionHeaders[0].PageNUm < positionContents[0].PageNUm)
                            {
                                // Crop page header
                                Aspose.Pdf.Page pageHeader = document.Pages[positionHeaders[0].PageNUm];
                                pageHeader.CropBox = new Aspose.Pdf.Rectangle(0, 0, w1, positionHeaders[0].Reactanle.Top);

                                //Crop page content
                                Aspose.Pdf.Page page = document.Pages[positionContents[0].PageNUm];
                                page.CropBox = new Aspose.Pdf.Rectangle(0, positionContents[0].Reactanle.Top, w1, h1);
                            }
                            else
                            {
                                //Crop page content
                                Aspose.Pdf.Page page = document.Pages[positionContents[0].PageNUm];
                                page.CropBox = new Aspose.Pdf.Rectangle(llx, lly, urx, ury);
                            }

                            Inventec.Common.Logging.LogSystem.Debug("SplitPdfFileWithKey.7");
                            // Save truc tiep ra MemoryStream, khong con vong qua file tam tren dia.
                            splitTempFileContentStream = new MemoryStream();
                            document.Save(splitTempFileContentStream);
                        }
                        Inventec.Common.Logging.LogSystem.Debug("SplitPdfFileWithKey.8");
                    }
                }
                else
                {
                    using (Aspose.Pdf.Document pdfDocument = new Aspose.Pdf.Document(stream))
                    {
                        Aspose.Pdf.Page page = pdfDocument.Pages[1];
                        oginalHeight = page.GetPageRect(false).Height;
                        oginalWidth = page.GetPageRect(false).Width;

                        splitTempFileContentStream = new MemoryStream();
                        pdfDocument.Save(splitTempFileContentStream);
                    }
                }

                if (splitTempFileContentStream != null && splitTempFileContentStream.Length > 0)
                {
                    imageOfPageADOs = ConvertPdfToImage(splitTempFileContentStream);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        public static void SplitPdfFileWithKey(MemoryStream stream, ref MemoryStream splitFileHeaderStream, ref MemoryStream splitFileContentStream, ref double oginalHeight, bool? isSplitHeaderKey = true, bool? isSplitContentKey = true)
        {
            try
            {
                Inventec.Common.Logging.LogSystem.Debug("SplitPdfFileWithKey.1");
                var positionHeaders = (isSplitHeaderKey == null || isSplitHeaderKey == true) ? GetPositionBySearchKey(stream, SplitPdfHeaderKey) : null;
                stream.Position = 0;
                Inventec.Common.Logging.LogSystem.Debug("SplitPdfFileWithKey.2");
                var positionContents = (isSplitContentKey == null || isSplitContentKey == true) ? GetPositionBySearchKey(stream, SplitPdfContentKey) : null;
                stream.Position = 0;
                Inventec.Common.Logging.LogSystem.Debug("SplitPdfFileWithKey.3");
                if ((positionHeaders != null && positionHeaders.Count > 0) || (positionContents != null && positionContents.Count > 0))
                {
                    double h1, w1 = 0;
                    Inventec.Common.Logging.LogSystem.Debug("SplitPdfFileWithKey.4");
                    using (Aspose.Pdf.Document pdfDocument = new Aspose.Pdf.Document(stream))
                    {
                        if ((isSplitHeaderKey == null || isSplitHeaderKey == true) && positionHeaders != null && positionHeaders.Count > 0)
                        {
                            Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData("positionHeaders.count=", (positionHeaders != null ? positionHeaders.Count : 0).ToString()));
                            using (Aspose.Pdf.Document document = new Aspose.Pdf.Document())
                            {
                                document.Pages.Add(pdfDocument.Pages.Cast<Aspose.Pdf.Page>().Where(o => o.Number <= positionHeaders[0].PageNUm).ToArray());

                                // Add page
                                Aspose.Pdf.Page page = document.Pages[positionHeaders[0].PageNUm];

                                h1 = page.GetPageRect(false).Height;
                                w1 = page.GetPageRect(false).Width;
                                oginalHeight = page.GetPageRect(false).Height;

                                page.CropBox = new Aspose.Pdf.Rectangle(0, positionHeaders[0].Reactanle.Top, w1, h1);

                                // Save updated PDF
                                document.Save(splitFileHeaderStream);
                                splitFileHeaderStream.Position = 0;
                            }
                        }
                        Inventec.Common.Logging.LogSystem.Debug("SplitPdfFileWithKey.5");

                        if (isSplitContentKey == null || isSplitContentKey == true)
                        {
                            Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData("positionContents", positionContents));

                            Aspose.Pdf.Page pageDoc = pdfDocument.Pages[1];
                            h1 = pageDoc.GetPageRect(false).Height;
                            w1 = pageDoc.GetPageRect(false).Width;
                            oginalHeight = pageDoc.GetPageRect(false).Height;

                            Aspose.Pdf.Page[] pageForAdds;

                            double llx, lly, urx, ury = 0;
                            if (positionContents != null && positionContents.Count > 0)
                            {
                                llx = 0;
                                lly = positionContents[0].Reactanle.Top;
                                urx = w1;
                                if (positionHeaders != null && positionHeaders.Count > 0)
                                {
                                    ury = positionHeaders[0].Reactanle.Top;
                                }

                                var pnums = pdfDocument.Pages.Cast<Aspose.Pdf.Page>().Select(o => o.Number).ToList();
                                Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData("pnums", pnums)
                                    + Inventec.Common.Logging.LogUtil.TraceData("positionContents[0].PageNUm", positionContents[0].PageNUm));
                                pageForAdds = pdfDocument.Pages.Cast<Aspose.Pdf.Page>().Where(o => o.Number <= positionContents[0].PageNUm).ToArray();
                            }
                            else
                            {
                                llx = 0;
                                lly = 0;
                                urx = w1;
                                ury = positionHeaders[0].Reactanle.Top;

                                pageForAdds = pdfDocument.Pages.Cast<Aspose.Pdf.Page>().Where(o => o.Number >= positionHeaders[0].PageNUm).ToArray();
                            }
                            Inventec.Common.Logging.LogSystem.Debug("SplitPdfFileWithKey.6");
                            // Add toan bo trang mot lan roi Save mot lan.
                            // Vong while cu add 3 trang/luot va Save de len chinh tempPdfFile => O(n^2) I/O va CPU.
                            // Dong thoi dieu kien crop cu la (!isCropBoxed && !isPageCountThan4): voi tai lieu > 3 trang,
                            // luot dau bi bo qua crop va luot cuoi lai crop tren file da ghep - chi so trang khong con
                            // khop tai lieu goc nen crop sai trang. Lam mot luot thi chi so trang luon dung.
                            using (Aspose.Pdf.Document document = new Aspose.Pdf.Document())
                            {
                                document.Pages.Add(pageForAdds);

                                if (positionHeaders != null && positionHeaders.Count > 0 && positionHeaders[0].PageNUm < positionContents[0].PageNUm)
                                {
                                    // Crop page header
                                    Aspose.Pdf.Page pageHeader = document.Pages[positionHeaders[0].PageNUm];
                                    pageHeader.CropBox = new Aspose.Pdf.Rectangle(0, 0, w1, positionHeaders[0].Reactanle.Top);

                                    //Crop page content
                                    Aspose.Pdf.Page page = document.Pages[positionContents[0].PageNUm];
                                    page.CropBox = new Aspose.Pdf.Rectangle(0, positionContents[0].Reactanle.Top, w1, h1);
                                }
                                else
                                {
                                    //Crop page content
                                    Aspose.Pdf.Page page = document.Pages[positionContents[0].PageNUm];
                                    page.CropBox = new Aspose.Pdf.Rectangle(llx, lly, urx, ury);
                                }

                                Inventec.Common.Logging.LogSystem.Debug("SplitPdfFileWithKey.7");
                                // Save truc tiep ra stream ket qua, khong con vong qua file tam tren dia.
                                document.Save(splitFileContentStream);
                                splitFileContentStream.Position = 0;
                            }
                            Inventec.Common.Logging.LogSystem.Debug("SplitPdfFileWithKey.8");
                        }
                        Inventec.Common.Logging.LogSystem.Debug("SplitPdfFileWithKey.9");
                    }
                }
                else
                {
                    using (Aspose.Pdf.Document pdfDocument = new Aspose.Pdf.Document(stream))
                    {
                        Aspose.Pdf.Page page = pdfDocument.Pages[1];
                        oginalHeight = page.GetPageRect(false).Height;
                        pdfDocument.Save(splitFileContentStream);
                        splitFileContentStream.Position = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        internal static void AddImageToPdf(PdfStamper stam, ImageOfPageDTO item, ref int pageIndex, ref float currentPageHeight, float oginalHeight, iTextSharp.text.Rectangle pageSize)
        {
            float pageXPosition = 0;
            float pageYPosition;

            if (currentPageHeight + item.Height > oginalHeight)
            {
                pageIndex++;
                stam.InsertPage(pageIndex, pageSize);
                currentPageHeight = item.Height;
            }
            else
            {
                currentPageHeight += item.Height;
            }

            pageYPosition = oginalHeight - currentPageHeight;

            if (string.IsNullOrEmpty(item.Path) && (item.ImageContent == null || item.ImageContent.Length == 0))
            {
                return;
            }
            iTextSharp.text.Image img;

            if (!string.IsNullOrEmpty(item.Path))
                img = iTextSharp.text.Image.GetInstance(item.Path);
            else
                img = iTextSharp.text.Image.GetInstance(item.ImageContent);

            img.SetAbsolutePosition(pageXPosition, pageYPosition);

            float scale = pageSize.Width / img.Width;
            img.ScalePercent(scale * 100);

            stam.GetOverContent(pageIndex).AddImage(img);

            img = null;

            if (!string.IsNullOrEmpty(item.Path))
            {
                try { File.Delete(item.Path); }
                catch { }
            }
        }

        internal static iTextSharp.text.Rectangle GetRectangleFromRectangle(Rectangle pageSize, float _oginalHeight)
        {
            return new iTextSharp.text.Rectangle(pageSize.Left, pageSize.Bottom, pageSize.Right, pageSize.Bottom + _oginalHeight, pageSize.Rotation)
            {
                BorderColor = pageSize.BorderColor,
                BackgroundColor = pageSize.BackgroundColor,
                Rotation = pageSize.Rotation,
                Border = pageSize.Border,
                BorderWidth = pageSize.BorderWidth,
                BorderColorLeft = pageSize.BorderColorLeft,
                BorderColorRight = pageSize.BorderColorRight,
                BorderColorTop = pageSize.BorderColorTop,
                BorderColorBottom = pageSize.BorderColorBottom,
                BorderWidthLeft = pageSize.BorderWidthLeft,
                BorderWidthRight = pageSize.BorderWidthRight,
                BorderWidthTop = pageSize.BorderWidthTop,
                BorderWidthBottom = pageSize.BorderWidthBottom,
                UseVariableBorders = pageSize.UseVariableBorders
            };
        }
    }
}
