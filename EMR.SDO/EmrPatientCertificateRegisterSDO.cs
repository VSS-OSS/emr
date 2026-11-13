using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class EmrPatientCertificateRegisterSDO
    {
        public string citizenIdentify { get; set; }//Bắt buộc - Thông tin CCCD của người sở hữu         chứng thư số
        public string oldCitizenIdentify { get; set; }//Thông tin CMT cũ của người sở hữu         chứng thư s
        public string fullName { get; set; }// Bắt buộc - Họ và tên
        public string dateOfBirth { get; set; }//Bắt buọc - Ngày sinh (Định dạng:         dd/MM/yyyy
        public string dateOfExpired { get; set; }//Bắt buộc - Ngày hết hạn CCCD (Định dạng:         dd/MM/yyyy)
        public string gender { get; set; }//Bắt buộc - Giới tính
        public string nationality { get; set; }//Bắt buộc - Quốc tịch
        public string ethnic { get; set; }//Dân tộc
        public string religion { get; set; }//Tôn giáo
        public string placeOfOrigin { get; set; }//Bắt buộc - Quê quán
        public string placeOfResidence { get; set; }//Bắt buộc - Địa chỉ thường trú
        public string placeOfProvide { get; set; }//Bắt buộc - Nơi cấp CCCD
        public string personalIdentification { get; set; }//Đặc điểm nhận dạng
        public string dateOfProvide { get; set; }//Bắt buộc Ngày cấp CCCD (Định dạng:         dd/MM/yyyy)
        public string fatherName { get; set; }//Họ tên bố
        public string motherName { get; set; }//Họ tên Mẹ
        public string coupleName { get; set; }//Thông tin vợ/chồng
        public string otherName { get; set; }//Thông tin tên khác
        public string faceImage { get; set; }//Bắt buộc - Thông tin ảnh chân dùng trên CCCD         theo định dạng Base64
        public string signatureImage { get; set; }//Bắt buộc - Thông tin ảnh chữ ký tay điện tử của         người sở hữu chứng thư(định dạng        Bas64)
        public string email { get; set; }//Email của người sở hữu chứng thư         số(Thông tin hiển thị trên phiếu        đăng ký chứng thư số)
        public string phone { get; set; }//
        public string PatientCode { get; set; }
        public string sodData { get; set; }
        public string dg1DataB64 { get; set; }
        public string dg2DataB64 { get; set; }
        public string dg13DataB64 { get; set; }
        public string dg14DataB64 { get; set; }

        // ----- Nha cung cap CMC HubCA/CSign (EMR.EMR_PATIENT.CERTIFICATE.PROVIDER = 13) -----
        public string cccdFrontImage { get; set; }//Ảnh CCCD mặt trước (Base64 JPEG/PNG) - server ghép thành PDF và ký bằng CKS Viện
        public string cccdBackImage { get; set; }//Ảnh CCCD mặt sau (Base64 JPEG/PNG)
        public string citizenIdentifyFile { get; set; }//PDF ảnh 2 mặt CCCD đã ký số (Base64); để trống thì server tự tạo từ cccdFrontImage/cccdBackImage
    }
}
