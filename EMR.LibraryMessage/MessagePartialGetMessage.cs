using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.LibraryMessage
{
    public partial class Message
    {
        private string GetMessage(Enum enumBC)
        {
            string message = "";
            if (Language == LanguageEnum.Vietnamese)
            {
                switch (enumBC)
                {
                    case Enum.Common__ThieuThongTinBatBuoc: message = MessageViResource.Common__ThieuThongTinBatBuoc; break;
                    case Enum.Common__MaDaTonTaiTrenHeThong: message = MessageViResource.Common__MaDaTonTaiTrenHeThong; break;
                    case Enum.Common__LoiCauHinhHeThong: message = MessageViResource.Common__LoiCauHinhHeThong; break;
                    case Enum.Common__DuLieuDangBiKhoa: message = MessageViResource.Common__DuLieuDangBiKhoa; break;
                    case Enum.Common__DuLieuDangMoKhoa: message = MessageViResource.Common__DuLieuDangMoKhoa; break;
                    case Enum.EmrSign__TonTaiSoThuTuKyTrungNhau: message = MessageViResource.EmrSign__TonTaiSoThuTuKyTrungNhau; break;
                    case Enum.EmrSign__MotTaiKhoanDuocThietLapKyHaiLan: message = MessageViResource.EmrSign__MotTaiKhoanDuocThietLapKyHaiLan; break;
                    case Enum.EmrSign__KhongLayDuocChuKySo: message = MessageViResource.EmrSign__KhongLayDuocChuKySo; break;
                    case Enum.EmrSign__ChuKySoKhongChinhXac: message = MessageViResource.EmrSign__ChuKySoKhongChinhXac; break;
                    case Enum.EmrSign__KySoThatBai: message = MessageViResource.EmrSign__KySoThatBai; break;
                    case Enum.EmrSign__ChuaDenLuotKy: message = MessageViResource.EmrSign__ChuaDenLuotKy; break;
                    case Enum.EmrSign__NguoiKyDaKyVanBan: message = MessageViResource.EmrSign__NguoiKyDaKyVanBan; break;
                    case Enum.EmrSign__NguoiKyDaTuChoiKyVanBan: message = MessageViResource.EmrSign__NguoiKyDaTuChoiKyVanBan; break;
                    case Enum.EmrDocument__VanBanDaBiTuChoiKy: message = MessageViResource.EmrDocument__VanBanDaBiTuChoiKy; break;
                    case Enum.EmrSign__TonTaiDuLieu: message = MessageViResource.EmrSign__TonTaiDuLieu; break;
                    case Enum.EmrTreatment__HoSoBenhAnDaDuocLuuTru: message = MessageViResource.EmrTreatment__HoSoBenhAnDaDuocLuuTru; break;
                    case Enum.EmrDocument__VanBanDaCoNguoiKy: message = MessageViResource.EmrDocument__VanBanDaCoNguoiKy; break;
                    case Enum.Common__DuLieuDoNguoiKhacTao: message = MessageViResource.Common__DuLieuDoNguoiKhacTao; break;
                    case Enum.EmrViewer__YeuCauXemDaDuocDuyet: message = MessageViResource.EmrViewer__YeuCauXemDaDuocDuyet; break;
                    case Enum.EmrViewer__YeuCauXemDaBiTuChoiDuyet: message = MessageViResource.EmrViewer__YeuCauXemDaBiTuChoiDuyet; break;
                    case Enum.EmrSign__BenhNhanKhongCoThe: message = MessageViResource.EmrSign__BenhNhanKhongCoThe; break;
                    case Enum.EmrSign__BenhNhanKhongSoCMND: message = MessageViResource.EmrSign__BenhNhanKhongSoCMND; break;
                    case Enum.EmrSign__SoTheCuaBenhNhanKhongChinhXac: message = MessageViResource.EmrSign__SoTheCuaBenhNhanKhongChinhXac; break;
                    case Enum.EmrSign__NguoiKyChuaThucHienKy: message = MessageViResource.EmrSign__NguoiKyChuaThucHienKy; break;
                    case Enum.EmrSign__LuotKyDaKetThuc: message = MessageViResource.EmrSign__LuotKyDaKetThuc; break;
                    case Enum.EmrSign__NguoiKyVaTaiKhoanKyKhacNhau: message = MessageViResource.EmrSign__NguoiKyVaTaiKhoanKyKhacNhau; break;
                    case Enum.EmrSigner__KhongCoThongTinCKSHoacCMNND: message = MessageViResource.EmrSigner__KhongCoThongTinCKSHoacCMNND; break;
                    case Enum.EmrBusiness_NghiepVuKyChuaDuocThietLapThuTuKy: message = MessageViResource.EmrBusiness_NghiepVuKyChuaDuocThietLapThuTuKy; break;
                    case Enum.EmrSign__NguoiDungKhongCoQuyenKy: message = MessageViResource.EmrSign__NguoiDungKhongCoQuyenKy; break;
                    case Enum.Common__TaiKhoanDaTonTai: message = MessageViResource.Common__TaiKhoanDaTonTai; break;
                    case Enum.EmrSignerFlow__TonTaiDuLieu: message = MessageViResource.EmrSignerFlow__TonTaiDuLieu; break;
                    case Enum.EmrFlow__TonTaiThuTuKy: message = MessageViResource.EmrFlow__TonTaiThuTuKy; break;
                    case Enum.EmrSign__KhongCoSoTheHoacSoCmnd: message = MessageViResource.EmrSign__KhongCoSoTheHoacSoCmnd; break;
                    case Enum.SendEmail__TrinhKyVanBan: message = MessageViResource.SendEmail__TrinhKyVanBan; break;
                    case Enum.SendEmail__FromName: message = MessageViResource.SendEmail__FromName; break;
                    case Enum.SendEmail__Subject: message = MessageViResource.SendEmail__Subject; break;
                    case Enum.EmrSign__MotBuocKyDuocThietLapKyHaiLan: message = MessageViResource.EmrSign__MotBuocKyDuocThietLapKyHaiLan; break;
                    case Enum.EmrSign__VanBanDaBiTuChoiKy: message = MessageViResource.EmrSign__VanBanDaBiTuChoiKy; break;
                    case Enum.SendEmail__LinkKy: message = MessageViResource.SendEmail__LinkKy; break;
                    case Enum.EmrDocument_NoiDungThongBaoVanBanChoKy: message = MessageViResource.EmrDocument_NoiDungThongBaoVanBanChoKy; break;
                    case Enum.EmrDocument_TieuDeThongBaoVanBanChoKy: message = MessageViResource.EmrDocument_TieuDeThongBaoVanBanChoKy; break;
                    case Enum.EmrDocument__LuuFileThatBai: message = MessageViResource.EmrDocument__LuuFileThatBai; break;
                    case Enum.EmrSign__NguoiKyDangChoKyNgoaiTuyenKhongChoPhepThucHienKyBenhNhan: message = MessageViResource.EmrSign__NguoiKyDangChoKyNgoaiTuyenKhongChoPhepThucHienKyBenhNhan; break;
                    case Enum.EmrSign__KhongKetNoiDuocServerKyTuDongThucHienKyOffline: message = MessageViResource.EmrSign__KhongKetNoiDuocServerKyTuDongThucHienKyOffline; break;
                    case Enum.EmrSign__NguoiKyDangChoKyNgoaiTuyenKhongChoPhepThucHienKy: message = MessageViResource.EmrSign__NguoiKyDangChoKyNgoaiTuyenKhongChoPhepThucHienKy; break;
                    case Enum.EmrSign__NguoiKyThatBaiKhongChoPhepThucHienKy: message = MessageViResource.EmrSign__NguoiKyThatBaiKhongChoPhepThucHienKy; break;
                    case Enum.EmrDocument__TonTaiNguoiKyThatBai: message = MessageViResource.EmrDocument__TonTaiNguoiKyThatBai; break;
                    case Enum.EmrDocument__TonTaiNguoiKyDangChoKyLai: message = MessageViResource.EmrDocument__TonTaiNguoiKyDangChoKyLai; break;
                    case Enum.EmrDocument__VanBanDaBiXoa: message = MessageViResource.EmrDocument__VanBanDaBiXoa; break;
                    case Enum.Common__KetNoiServerKyHSMThatBaiVuiLongLienHQuanTri: message = MessageViResource.Common__KetNoiServerKyHSMThatBaiVuiLongLienHQuanTri; break;
                    case Enum.Common__TitleBenhAnDienTu: message = MessageViResource.Common__TitleBenhAnDienTu; break;
                    case Enum.Common__BodyVanBanTrinhKy: message = MessageViResource.Common__BodyVanBanTrinhKy; break;
                    case Enum.Common__BodyVanBanTuChoiKy: message = MessageViResource.Common__BodyVanBanTuChoiKy; break;
                    case Enum.Common__BodyVanBanKyDuyet: message = MessageViResource.Common__BodyVanBanKyDuyet; break;
                    case Enum.SendEmail__VanBanTuChoKy: message = MessageViResource.SendEmail__VanBanTuChoKy; break;
                    case Enum.SendEmail__Subject_RejectDocument: message = MessageViResource.SendEmail__Subject_RejectDocument; break;
                    case Enum.EmrDocument__NoiDungThongBaoVanBanBiTuChoiKy: message = MessageViResource.EmrDocument__NoiDungThongBaoVanBanBiTuChoiKy; break;
                    case Enum.EmrDocument__TieuDeThongBaoVanBanBiTuChoiKy: message = MessageViResource.EmrDocument__TieuDeThongBaoVanBanBiTuChoiKy; break;
                    case Enum.EmrDocument__TonTaiDuLieu: message = MessageViResource.EmrDocument__TonTaiDuLieu; break;
                    case Enum.ViettelCa_KhongCoCauHinhDiaChiService: message = MessageViResource.ViettelCa_KhongCoCauHinhDiaChiService; break;
                    case Enum.ViettelCa_KhongCoCauHinhKey: message = MessageViResource.ViettelCa_KhongCoCauHinhKey; break;
                    case Enum.ViettelCa_KhongCoCauHinhAppId: message = MessageViResource.ViettelCa_KhongCoCauHinhAppId; break;
                    case Enum.EmrSigner__KhongCoThongTinSoDt: message = MessageViResource.EmrSigner__KhongCoThongTinSoDt; break;
                    case Enum.EmrDocument__VanBanBiHuy: message = MessageViResource.EmrDocument__VanBanBiHuy; break;
                    case Enum.EmrSignTemp__MaMauDaTonTai: message = MessageViResource.EmrSignTemp__MaMauDaTonTai; break;
                    case Enum.EmrDocument__VanBanChuaIn: message = MessageViResource.EmrDocument__VanBanChuaIn; break;
                    case Enum.EmrDocument__VanBanDaIn: message = MessageViResource.EmrDocument__VanBanDaIn; break;
                    case Enum.EmrDocument__VanBanDoNguoiKhacTao: message = MessageViResource.EmrDocument__VanBanDoNguoiKhacTao; break;
                    case Enum.EmrSign__KhongCoThoiGianKy: message = MessageViResource.EmrSign__KhongCoThoiGianKy; break;
                    case Enum.EmrSign__ThuTuKyKhongHopLe: message = MessageViResource.EmrSign__ThuTuKyKhongHopLe; break;
                    case Enum.EmrSign__KhongPhaiBenhNhanKyCanCoThongTinQuanHe: message = MessageViResource.EmrSign__KhongPhaiBenhNhanKyCanCoThongTinQuanHe; break;
                    case Enum.EmrDocument_KhongCoThongTinNguoiKy: message = MessageViResource.EmrDocument_KhongCoThongTinNguoiKy; break;
                    case Enum.EmrDocument_LoaiFileVanBanKhongDung: message = MessageViResource.EmrDocument_LoaiFileVanBanKhongDung; break;
                    case Enum.EmrTreatment__HoSoBenhAnDaDuocKyDuyet: message = MessageViResource.EmrTreatment__HoSoBenhAnDaDuocKyDuyet; break;
                    case Enum.EmrTreatment__HoSoBenhAnChuaDuocKyDuyet: message = MessageViResource.EmrTreatment__HoSoBenhAnChuaDuocKyDuyet; break;
                    case Enum.EmrSigner_KhongCoThongTinTaiKhoanKyHoacChuKySo: message = MessageViResource.EmrSigner_KhongCoThongTinTaiKhoanKyHoacChuKySo; break;
                    case Enum.EmrTreatment_ChuaThietLapViTriKy: message = MessageViResource.EmrTreatment_ChuaThietLapViTriKy; break;
                    case Enum.EmrTreatment_KhongTonTaiVanBanCanKyDuyet: message = MessageViResource.EmrTreatment_KhongTonTaiVanBanCanKyDuyet; break;
                    case Enum.EmrSigner__KhongCoThongTinDinhDanhNguoiKyHoacMatMaKhoa: message = MessageViResource.EmrSigner__KhongCoThongTinDinhDanhNguoiKyHoacMatMaKhoa; break;
                    case Enum.EmrSign__ThongTinMaChuKyKhongChinhXac: message = MessageViResource.EmrSign__ThongTinMaChuKyKhongChinhXac; break;
                    case Enum.EmrSigner__MaNguoiKyKhongDungDinhDang: message = MessageViResource.EmrSigner__MaNguoiKyKhongDungDinhDang; break;
                    case Enum.Common__ChuaNhapMaKichHoatHoacMaHetHan: message = MessageViResource.Common__ChuaNhapMaKichHoatHoacMaHetHan; break;
                    case Enum.EmrSigner__KhongCoThongTinPasswordHoacOTP: message = MessageViResource.EmrSigner_KhongCoThongTinTaiKhoanKyHoacChuKySo; break;
                    case Enum.Common__TinhNangYeuCauMaKichHoat: message = MessageViResource.Common__TinhNangYeuCauMaKichHoat; break;
                    case Enum.EmrSign__BenhNhanHuyKyCanNhapLyDo: message = MessageViResource.EmrSign__BenhNhanHuyKyCanNhapLyDo; break;
                    case Enum.EmrSign__BanKhongDuocHuyKyCuaTaiKhoanKhac: message = MessageViResource.EmrSign__BanKhongDuocHuyKyCuaTaiKhoanKhac; break;
                    case Enum.EmrSign__CanBenhNhan_HuyKyTruoc: message = MessageViResource.EmrSign__CanBenhNhan_HuyKyTruoc; break;
                    case Enum.EmrSign__CanTaiKhoan_HuyKyTruoc: message = MessageViResource.EmrSign__CanTaiKhoan_HuyKyTruoc; break;
                    case Enum.EmrSign__CanTaiKhoan_HuyKyTruocKhiHuyVanBan: message = MessageViResource.EmrSign__CanTaiKhoan_HuyKyTruocKhiHuyVanBan; break;
                    case Enum.Common__DuLieuKhongHopLe: message = MessageViResource.Common__DuLieuKhongHopLe; break;
                    case Enum.EmrSigner__HeThongHsmHienTaiChuaHoTroLayAnhChuKy: message = MessageViResource.EmrSigner__HeThongHsmHienTaiChuaHoTroLayAnhChuKy; break;
                    case Enum.EmrSign_VanBanDaCoNguoiKyTiepTheoVaBenhNhanDaKy: message = MessageViResource.EmrSign_VanBanDaCoNguoiKyTiepTheoVaBenhNhanDaKy; break;
                    case Enum.EmrTreatment__KhongPhaiFilePdf: message = MessageViResource.EmrTreatment__KhongPhaiFilePdf; break;
                    case Enum.EmrTreatment__KhongCoFileVanBan: message = MessageViResource.EmrTreatment__KhongCoFileVanBan; break;
                    case Enum.EmrTreatment__KhongTaiDuocVanBan: message = MessageViResource.EmrTreatment__KhongTaiDuocVanBan; break;
                    case Enum.BanKhongCoQuyenTruyCap: message = MessageViResource.BanKhongCoQuyenTruyCap; break;
                    case Enum.EmrSign_BanKhongPhaiNguoiKyCuoiCung: message = MessageViResource.EmrSign_BanKhongPhaiNguoiKyCuoiCung; break;
                    case Enum.EmrSign__NguoiKyChuaThucHienKyKhongDuocHuyVb: message = MessageViResource.EmrSign__NguoiKyChuaThucHienKyKhongDuocHuyVb; break;
                    case Enum.EmrDocument_KhongHuyDuocVanBan: message = MessageViResource.EmrDocument_KhongHuyDuocVanBan; break;
                    case Enum.EmrSign__ThuTuKyKhongNhoHonNguoiDaKy: message = MessageViResource.EmrSign__ThuTuKyKhongNhoHonNguoiDaKy; break;
                    case Enum.EmrMediaDocType__TonTaiDuLieu: message = MessageViResource.EmrMediaDocType__TonTaiDuLieu; break;
                    case Enum.EmrDocument__LayThongTinHashThatbai: message = MessageViResource.EmrDocument__LayThongTinHashThatbai; break;
                    case Enum.EmrDocument__BenhNhanKhongDuocKyVanBanNay: message = MessageViResource.EmrDocument__BenhNhanKhongDuocKyVanBanNay; break;
                    case Enum.Common__ThieuThongTinBatBuoc_Col: message = MessageViResource.Common__ThieuThongTinBatBuoc_Col; break;
                    case Enum.EmrPatientCertificate_PhatHanhChungThuThatBai: message = MessageViResource.EmrPatientCertificate_PhatHanhChungThuThatBai; break;
                    case Enum.EmrTreatment__HoSoDaChotDuyetTrenHIS: message = MessageViResource.EmrTreatment__HoSoDaChotDuyetTrenHIS; break;
                    case Enum.Common__YeuCauBoSungNoiDungTimKiem: message = MessageViResource.Common__YeuCauBoSungNoiDungTimKiem; break;
                    case Enum.EmrSign__GhiChuKemChuKyQuaDai: message = MessageViResource.EmrSign__GhiChuKemChuKyQuaDai; break;
                    case Enum.EmrSign__VanBanDaDuocBenhNhanKy: message = MessageViResource.EmrSign__VanBanDaDuocBenhNhanKy; break;
                    case Enum.EmrSign__ThongBaoBenhNhanKy: message = MessageViResource.EmrSign__ThongBaoBenhNhanKy; break;
                    case Enum.EmrSign__ThongBaoBenhNhanKyGhiChu: message = MessageViResource.EmrSign__ThongBaoBenhNhanKyGhiChu; break;

                    default: message = defaultViMessage; break;
                }
            }
            else if (Language == LanguageEnum.English)
            {
                switch (enumBC)
                {
                    case Enum.Common__ThieuThongTinBatBuoc: message = MessageEnResource.Common__ThieuThongTinBatBuoc; break;
                    case Enum.Common__MaDaTonTaiTrenHeThong: message = MessageEnResource.Common__MaDaTonTaiTrenHeThong; break;
                    case Enum.Common__LoiCauHinhHeThong: message = MessageEnResource.Common__LoiCauHinhHeThong; break;
                    case Enum.Common__DuLieuDangBiKhoa: message = MessageEnResource.Common__DuLieuDangBiKhoa; break;

                    default: message = defaultEnMessage; break;
                }
            }

            return message;
        }
    }
}
