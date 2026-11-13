using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.UTILITY
{
    public class ReadPdfFile
    {
        public static List<string> GetCommentSignKey(string fileName, String searthText)
        {
            List<string> pagesContent = new List<string>();
            if (File.Exists(fileName))
            {
                iTextSharp.text.pdf.PdfReader pdfReader = new iTextSharp.text.pdf.PdfReader(fileName);
                for (int page = 1; page <= pdfReader.NumberOfPages; page++)
                {
                    iTextSharp.text.pdf.parser.ITextExtractionStrategy strategy = new iTextSharp.text.pdf.parser.SimpleTextExtractionStrategy();

                    string currentPageText = iTextSharp.text.pdf.parser.PdfTextExtractor.GetTextFromPage(pdfReader, page, strategy);
                    string expSearchText = "< S I N G L E _ K E Y _ _ C O M M E N T _ S I G N _ _";
                    if (currentPageText.Contains(searthText))
                    {
                        var theLines = currentPageText.Split(' ');

                        if (theLines != null && theLines.Length > 0)
                        {
                            foreach (var item in theLines)
                            {
                                if (item.Contains("<SINGLE_KEY__COMMENT_SIGN__"))
                                {
                                    try
                                    {
                                        string key = item.Substring(item.IndexOf("<SINGLE_KEY__COMMENT_SIGN__"), (item.IndexOf(">") - item.IndexOf("<SINGLE_KEY__COMMENT_SIGN__") + 1));
                                        if (!String.IsNullOrEmpty(key))
                                            pagesContent.Add(key);
                                    }
                                    catch (Exception exx)
                                    {
                                        Inventec.Common.Logging.LogSystem.Warn("Doc file pdf lay danh sach comment key xac dinh toa do vi tri ky tu dong that bai____" + item, exx);
                                    }
                                }
                            }
                        }
                    }
                    else if (currentPageText.Replace(" ", "").Contains(searthText))
                    {
                        var theLines = currentPageText.Replace(" ", "").Split('\n');

                        if (theLines != null && theLines.Length > 0)
                        {
                            foreach (var item in theLines)
                            {
                                if (item.Contains(searthText))
                                {
                                    try
                                    {
                                        string key = item.Replace(searthText, "").Replace(" ", "").Replace(">", "").Trim();
                                        if (!String.IsNullOrEmpty(key) && key.StartsWith("$"))
                                        {
                                            pagesContent.Add("<SINGLE_KEY__COMMENT_SIGN__" + key + ">");
                                        }
                                    }
                                    catch (Exception exx)
                                    {
                                        Inventec.Common.Logging.LogSystem.Warn("Doc file pdf lay danh sach comment key xac dinh toa do vi tri ky tu dong that bai____" + item, exx);
                                    }
                                }
                            }
                        }
                    }
                }
                pdfReader.Close();
            }
            return pagesContent;
        }

        public static List<string> GetCommentSignKey(PdfReader pdfReader, String searthText)
        {
            List<string> pagesContent = new List<string>();
            if (pdfReader != null)
            {
                for (int page = 1; page <= pdfReader.NumberOfPages; page++)
                {
                    iTextSharp.text.pdf.parser.ITextExtractionStrategy strategy = new iTextSharp.text.pdf.parser.SimpleTextExtractionStrategy();

                    string currentPageText = iTextSharp.text.pdf.parser.PdfTextExtractor.GetTextFromPage(pdfReader, page, strategy);
                    string expSearchText = "< S I N G L E _ K E Y _ _ C O M M E N T _ S I G N _ _";
                    if (currentPageText.Contains(searthText))
                    {
                        var theLines = currentPageText.Split(' ');

                        if (theLines != null && theLines.Length > 0)
                        {
                            foreach (var item in theLines)
                            {
                                if (item.Contains("<SINGLE_KEY__COMMENT_SIGN__"))
                                {
                                    try
                                    {
                                        string key = item.Substring(item.IndexOf("<SINGLE_KEY__COMMENT_SIGN__"), (item.IndexOf(">") - item.IndexOf("<SINGLE_KEY__COMMENT_SIGN__") + 1));
                                        if (!String.IsNullOrEmpty(key))
                                            pagesContent.Add(key);
                                    }
                                    catch (Exception exx)
                                    {
                                        Inventec.Common.Logging.LogSystem.Warn("Doc file pdf lay danh sach comment key xac dinh toa do vi tri ky tu dong that bai____" + item, exx);
                                    }
                                }
                            }
                        }
                    }
                    else if (currentPageText.Replace(" ", "").Contains(searthText))
                    {
                        var theLines = currentPageText.Replace(" ", "").Split('\n');

                        if (theLines != null && theLines.Length > 0)
                        {
                            foreach (var item in theLines)
                            {
                                if (item.Contains(searthText))
                                {
                                    try
                                    {
                                        string key = item.Replace(searthText, "").Replace(" ", "").Replace(">", "").Trim();
                                        if (!String.IsNullOrEmpty(key) && key.StartsWith("$"))
                                        {
                                            pagesContent.Add("<SINGLE_KEY__COMMENT_SIGN__" + key + ">");
                                        }
                                    }
                                    catch (Exception exx)
                                    {
                                        Inventec.Common.Logging.LogSystem.Warn("Doc file pdf lay danh sach comment key xac dinh toa do vi tri ky tu dong that bai____" + item, exx);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return pagesContent;
        }
    }
}
