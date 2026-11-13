using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.UTILITY
{
    public class Constant
    {
        public const string APPLICATION_CODE = "EMR";
        public const string VERSION_ORIGINAL = "VER_ORIGINAL";
        public const string VERSION_ORIGINAL_XML = "VER_ORIGINAL_XML";
        public const string VERSION_ORIGINAL_JSON = "VER_ORIGINAL_JSON";
        public const string VERSION_SIGN = "VER_SIGN";
        public const string VERSION_SIGN_XML = "VER_SIGN_XML";
        public const string VERSION_SIGN_JSON = "VER_SIGN_JSON";
        public const string DOCUMENT_HEADER = "DOC_HEADER";
        public const short IS_TRUE = (short)1;

        public const string NOTIFY_TYPE__TRINH_KY = "1";
        public const string NOTIFY_TYPE__KY_DUYET = "2";
        public const string NOTIFY_TYPE__TU_CHOI_KY = "3";

        public static string keyWordSql { get { return "(LOWER({1}) LIKE '%{0}%' ESCAPE '\\')"; } }

        public const long SIGNATURE_DISPLAY_TYPE__KHONG_HIEN_THI = 0;
        public const long SIGNATURE_DISPLAY_TYPE__CHI_TT_KY = 1;
        public const long SIGNATURE_DISPLAY_TYPE__CHI_ANH_KY = 2;
        public const long SIGNATURE_DISPLAY_TYPE__ANH_VA_TT_KY = 3;

        public const string DOCUMENT_FILE_TYPE_PDF = "PDF";
        public const string DOCUMENT_FILE_TYPE_XML = "XML";
        public const string DOCUMENT_FILE_TYPE_JSON = "JSON";
        public static readonly List<string> DOCUMENT_FILE_TYPE_IMAGES = new List<string> { "JPG", "JPEG", "PNG" };

        public const string FormatAttachmentName = "{0}_đính kèm_{1}";
        public const string FormatPatientSigned = "{0} đã ký";

        public const string SIGN_LICENSE_CODE = "00002";

        public const string STORAGE_OPTION__MONGODB = "MONGODB";
    }
}
