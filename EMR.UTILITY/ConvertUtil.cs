using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.UTILITY
{
    public class ConvertUtil
    {
        public static MemoryStream Base64ToStream(string base64Data)
        {
            MemoryStream result = new MemoryStream();
            byte[] byteData = Convert.FromBase64String(base64Data);
            result.Write(byteData, 0, byteData.Length);
            return result;
        }

        public static string StreamToBase64(MemoryStream stream)
        {
            string rs = null;
            using (var newStream = new MemoryStream())
            {
                stream.CopyTo(newStream);
                newStream.Position = 0;

                byte[] byteData = new byte[newStream.Length];
                newStream.Read(byteData, 0, byteData.Length);
                rs = Convert.ToBase64String(byteData);
            }
            return rs;
        }

        public static string StreamToBase64Plus(MemoryStream stream)
        {
            string rs = null;
            using (var newStream = new MemoryStream())
            {
                stream.CopyTo(newStream);
                newStream.Position = 0;
                rs = Convert.ToBase64String(newStream.ToArray());
            }
            return rs;
        }

        public static string ByteToBase64(byte[] byteData)
        {
            string rs = null;
            rs = Convert.ToBase64String(byteData);
            return rs;
        }

        public static string cryptPcode(string strPassCode)
        {
            try
            {
                UInt32 k1 = (int)68633251;
                UInt32 k2 = (int)10392103;
                UInt32 k3 = (int)15112001;

                UInt32 k0 = UInt32.Parse(strPassCode);

                UInt32 cipher = k0 ^ k1 ^ k2 ^ k3;
                string result = cipher.ToString();
                if (result.Length > 7)
                    return result;
                else
                    return result.PadLeft(8, '0');
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        public static System.Drawing.Image LoadImage(string base64Data )
        {
            byte[] bytes = Convert.FromBase64String(base64Data);

            // GDI+ yeu cau stream phai song suot doi cua Image (Image.FromStream giu tham chieu
            // toi stream de doc du lieu khi can). Vi vay KHONG dispose MemoryStream o day -
            // Image se so huu stream nay; caller co trach nhiem Dispose() Image (keo theo stream).
            MemoryStream ms = new MemoryStream(bytes);
            return System.Drawing.Image.FromStream(ms);
        }

        public static string GeneratePdfFileFromImages(List<System.Drawing.Image> imageDatas)
        {
            string output = Path.GetTempFileName();
            try
            {

                using (FileStream fs = new FileStream(output, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    using (iTextSharp.text.Document doc = new iTextSharp.text.Document())
                    {
                        try
                        {
                            iTextSharp.text.pdf.PdfWriter.GetInstance(doc, fs);

                            doc.Open();
                            foreach (var item in imageDatas)
                            {
                                // Dispose tung Image GDI+ nguon sau khi da add vao PDF de giai phong
                                // handle GDI + bitmap ngay, tranh giu tren bo nho toi khi GC.
                                using (item)
                                {
                                    iTextSharp.text.Image image;
                                    image = iTextSharp.text.Image.GetInstance(item, iTextSharp.text.BaseColor.BLACK);
                                    if (image.Height > image.Width)
                                    {
                                        float percentage = 0.0f;
                                        percentage = doc.PageSize.Height / image.Height;
                                        image.ScalePercent(percentage * 90);
                                    }
                                    else
                                    {
                                        float percentage = 0.0f;
                                        percentage = doc.PageSize.Width / image.Width;
                                        image.ScalePercent(percentage * 90);
                                    }
                                    doc.NewPage();
                                    doc.Add(image);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Inventec.Common.Logging.LogSystem.Error(ex);
                        }
                        finally
                        {
                            doc.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return output;
        }

        public static string GeneratePdfFileFromImageByte(byte[] dataImage)
        {
            string output = Path.GetTempFileName();
            try
            {

                using (FileStream fs = new FileStream(output, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    using (iTextSharp.text.Document doc = new iTextSharp.text.Document())
                    {
                        try
                        {
                            iTextSharp.text.pdf.PdfWriter.GetInstance(doc, fs);

                            doc.Open();
                            iTextSharp.text.Image image;
                            image = iTextSharp.text.Image.GetInstance(dataImage);
                            if (image.Height > image.Width)
                            {
                                float percentage = 0.0f;
                                percentage = doc.PageSize.Height / image.Height;
                                image.ScalePercent(percentage * 90);
                            }
                            else
                            {
                                float percentage = 0.0f;
                                percentage = doc.PageSize.Width / image.Width;
                                image.ScalePercent(percentage * 90);
                            }
                            doc.NewPage();
                            doc.Add(image);
                        }
                        catch (Exception ex)
                        {
                            Inventec.Common.Logging.LogSystem.Error(ex);
                        }
                        finally
                        {
                            doc.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return output;
        }

        public static string ImageToPdfBase64String(System.Drawing.Image imageData) 
        {
            var filePath = GeneratePdfFileFromImages(new List<System.Drawing.Image>() { imageData });
            Byte[] bytes = File.ReadAllBytes(filePath);
            String base64String = Convert.ToBase64String(bytes);
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch { }
            return base64String;
        }

        public static string ImageToPdfBase64String(byte[] dataImage)
        {
            var filePath = GeneratePdfFileFromImageByte(dataImage);
            Byte[] bytes = File.ReadAllBytes(filePath);
            String base64String = Convert.ToBase64String(bytes);
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch { }
            return base64String;
        }

        public static string ByteArrayToHexString(byte[] ba)
        {
            StringBuilder hex = new StringBuilder(ba.Length * 2);
            foreach (byte b in ba)
                hex.AppendFormat("{0:x2}", b);
            return hex.ToString();
        }

        public static byte[] StringToByteArray(string hex)
        {
            return Enumerable.Range(0, hex.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                             .ToArray();
        }
    }
}
