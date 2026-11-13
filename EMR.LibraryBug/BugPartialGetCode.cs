using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.LibraryBug
{
    public partial class Bug
    {
        private string GetCode(Enum enumBC)
        {
            string code = "";
            switch (enumBC)
            {
                case Enum.Common__KXDDDuLieuCanXuLy: code = CodeResource.Common__KXDDDuLieuCanXuLy; break;
                case Enum.Common__ThieuThongTinBatBuoc: code = CodeResource.Common__ThieuThongTinBatBuoc; break;
                case Enum.Common__LoiCauHinhHeThong: code = CodeResource.Common__LoiCauHinhHeThong; break;
                case Enum.Common__FactoryKhoiTaoDoiTuongThatBai: code = CodeResource.Common__FactoryKhoiTaoDoiTuongThatBai; break;
                case Enum.Common__IdDuLieuKhongChinhXac: code = CodeResource.Common__IdDuLieuKhongChinhXac; break;
                case Enum.Common__DuLieuKhongChinhXac: code = CodeResource.Common__DuLieuKhongChinhXac; break;
                case Enum.Common__NghiepVuDaDuocXuLy: code = CodeResource.Common__NghiepVuDaDuocXuLy; break;
                case Enum.EmrDocument__TaoThatBai: code = CodeResource.EmrDocument__TaoThatBai; break;
                case Enum.EmrDocument__SuaThatBai: code = CodeResource.EmrDocument__SuaThatBai; break;
                case Enum.EmrDocumentType__TaoThatBai: code = CodeResource.EmrDocumentType__TaoThatBai; break;
                case Enum.EmrDocumentType__SuaThatBai: code = CodeResource.EmrDocumentType__SuaThatBai; break;
                case Enum.EmrSign__TaoThatBai: code = CodeResource.EmrSign__TaoThatBai; break;
                case Enum.EmrSign__SuaThatBai: code = CodeResource.EmrSign__SuaThatBai; break;
                case Enum.EmrVersion__TaoThatBai: code = CodeResource.EmrVersion__TaoThatBai; break;
                case Enum.EmrVersion__SuaThatBai: code = CodeResource.EmrVersion__SuaThatBai; break;
                case Enum.EmrSigner__TaoThatBai: code = CodeResource.EmrSigner__TaoThatBai; break;
                case Enum.EmrSigner__SuaThatBai: code = CodeResource.EmrSigner__SuaThatBai; break;
                case Enum.EmrTreatment__TaoThatBai: code = CodeResource.EmrTreatment__TaoThatBai; break;
                case Enum.EmrTreatment__SuaThatBai: code = CodeResource.EmrTreatment__SuaThatBai; break;
                case Enum.EmrViewer__TaoThatBai: code = CodeResource.EmrViewer__TaoThatBai; break;
                case Enum.EmrViewer__SuaThatBai: code = CodeResource.EmrViewer__SuaThatBai; break;
                case Enum.Common__DuLieuDauVaoKhongHopLe: code = CodeResource.Common__DuLieuDauVaoKhongHopLe; break;
                case Enum.EmrBusiness__TaoThatBai: code = CodeResource.EmrBusiness__TaoThatBai; break;
                case Enum.EmrBusiness__SuaThatBai: code = CodeResource.EmrBusiness__SuaThatBai; break;
                case Enum.EmrFlow__TaoThatBai: code = CodeResource.EmrFlow__TaoThatBai; break;
                case Enum.EmrFlow__SuaThatBai: code = CodeResource.EmrFlow__SuaThatBai; break;
                case Enum.EmrSignerFlow__TaoThatBai: code = CodeResource.EmrSignerFlow__TaoThatBai; break;
                case Enum.EmrSignerFlow__SuaThatBai: code = CodeResource.EmrSignerFlow__SuaThatBai; break;
                case Enum.EmrRecord__TaoThatBai: code = CodeResource.EmrRecord__TaoThatBai; break;
                case Enum.EmrRecord__SuaThatBai: code = CodeResource.EmrRecord__SuaThatBai; break;
                case Enum.EmrRecordData__TaoThatBai: code = CodeResource.EmrRecordData__TaoThatBai; break;
                case Enum.EmrRecordData__SuaThatBai: code = CodeResource.EmrRecordData__SuaThatBai; break;
                case Enum.EmrRecordType__TaoThatBai: code = CodeResource.EmrRecordType__TaoThatBai; break;
                case Enum.EmrRecordType__SuaThatBai: code = CodeResource.EmrRecordType__SuaThatBai; break;
                case Enum.EmrRelation__TaoThatBai: code = CodeResource.EmrRelation__TaoThatBai; break;
                case Enum.EmrRelation__SuaThatBai: code = CodeResource.EmrRelation__SuaThatBai; break;
                case Enum.EmrConfig__TaoThatBai: code = CodeResource.EmrConfig__TaoThatBai; break;
                case Enum.EmrConfig__SuaThatBai: code = CodeResource.EmrConfig__SuaThatBai; break;
                case Enum.EmrOfflineSign__TaoThatBai: code = CodeResource.EmrOfflineSign__TaoThatBai; break;
                case Enum.EmrOfflineSign__SuaThatBai: code = CodeResource.EmrOfflineSign__SuaThatBai; break;
                case Enum.EmrDevice__TaoThatBai: code = CodeResource.EmrDevice__TaoThatBai; break;
                case Enum.EmrDevice__SuaThatBai: code = CodeResource.EmrDevice__SuaThatBai; break;
                case Enum.EmrDocumentGroup__TaoThatBai: code = CodeResource.EmrDocumentGroup__TaoThatBai; break;
                case Enum.EmrDocumentGroup__SuaThatBai: code = CodeResource.EmrDocumentGroup__SuaThatBai; break;
                case Enum.EmrAttachment__TaoThatBai: code = CodeResource.EmrAttachment__TaoThatBai; break;
                case Enum.EmrAttachment__SuaThatBai: code = CodeResource.EmrAttachment__SuaThatBai; break;
                case Enum.EmrDocumentContent__TaoThatBai: code = CodeResource.EmrDocumentContent__TaoThatBai; break;
                case Enum.EmrDocumentContent__SuaThatBai: code = CodeResource.EmrDocumentContent__SuaThatBai; break;
                case Enum.EmrSignOrder__TaoThatBai: code = CodeResource.EmrSignOrder__TaoThatBai; break;
                case Enum.EmrSignOrder__SuaThatBai: code = CodeResource.EmrSignOrder__SuaThatBai; break;
                case Enum.EmrSignTemp__TaoThatBai: code = CodeResource.EmrSignTemp__TaoThatBai; break;
                case Enum.EmrSignTemp__SuaThatBai: code = CodeResource.EmrSignTemp__SuaThatBai; break;
                case Enum.EmrSign__LoiXacThucThongTinMaChuKy: code = CodeResource.EmrSign__LoiXacThucThongTinMaChuKy; break;
                case Enum.EmrMediaDocType__TaoThatBai: code = CodeResource.EmrMediaDocType__TaoThatBai; break;
                case Enum.EmrMediaDocType__SuaThatBai: code = CodeResource.EmrMediaDocType__SuaThatBai; break;
                case Enum.EmrDocumentScaned_ThemMoiThatBai: code = CodeResource.EmrDocumentScaned_ThemMoiThatBai; break;
                case Enum.EmrDocumentScaned_CapNhatThatBai: code = CodeResource.EmrDocumentScaned_CapNhatThatBai; break;

                default: code = defaultViMessage; break;
            }
            return code;
        }
    }
}
