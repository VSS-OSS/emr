using Inventec.Common.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.DAO.Base
{
    public class DAOWorker
    {
        public static EMR.DAO.EmrDocument.EmrDocumentDAO EmrDocumentDAO { get { return (EMR.DAO.EmrDocument.EmrDocumentDAO)Worker.Get<EMR.DAO.EmrDocument.EmrDocumentDAO>(); } }
        public static EMR.DAO.EmrDocumentType.EmrDocumentTypeDAO EmrDocumentTypeDAO { get { return (EMR.DAO.EmrDocumentType.EmrDocumentTypeDAO)Worker.Get<EMR.DAO.EmrDocumentType.EmrDocumentTypeDAO>(); } }
        public static EMR.DAO.EmrSign.EmrSignDAO EmrSignDAO { get { return (EMR.DAO.EmrSign.EmrSignDAO)Worker.Get<EMR.DAO.EmrSign.EmrSignDAO>(); } }
        public static EMR.DAO.EmrSigner.EmrSignerDAO EmrSignerDAO { get { return (EMR.DAO.EmrSigner.EmrSignerDAO)Worker.Get<EMR.DAO.EmrSigner.EmrSignerDAO>(); } }
        public static EMR.DAO.EmrTreatment.EmrTreatmentDAO EmrTreatmentDAO { get { return (EMR.DAO.EmrTreatment.EmrTreatmentDAO)Worker.Get<EMR.DAO.EmrTreatment.EmrTreatmentDAO>(); } }
        public static EMR.DAO.EmrVersion.EmrVersionDAO EmrVersionDAO { get { return (EMR.DAO.EmrVersion.EmrVersionDAO)Worker.Get<EMR.DAO.EmrVersion.EmrVersionDAO>(); } }
        public static EMR.DAO.EmrViewer.EmrViewerDAO EmrViewerDAO { get { return (EMR.DAO.EmrViewer.EmrViewerDAO)Worker.Get<EMR.DAO.EmrViewer.EmrViewerDAO>(); } }
        public static EMR.DAO.EmrBusiness.EmrBusinessDAO EmrBusinessDAO { get { return (EMR.DAO.EmrBusiness.EmrBusinessDAO)Worker.Get<EMR.DAO.EmrBusiness.EmrBusinessDAO>(); } }
        public static EMR.DAO.EmrFlow.EmrFlowDAO EmrFlowDAO { get { return (EMR.DAO.EmrFlow.EmrFlowDAO)Worker.Get<EMR.DAO.EmrFlow.EmrFlowDAO>(); } }
        public static EMR.DAO.EmrRecord.EmrRecordDAO EmrRecordDAO { get { return (EMR.DAO.EmrRecord.EmrRecordDAO)Worker.Get<EMR.DAO.EmrRecord.EmrRecordDAO>(); } }
        public static EMR.DAO.EmrRecordData.EmrRecordDataDAO EmrRecordDataDAO { get { return (EMR.DAO.EmrRecordData.EmrRecordDataDAO)Worker.Get<EMR.DAO.EmrRecordData.EmrRecordDataDAO>(); } }
        public static EMR.DAO.EmrRecordType.EmrRecordTypeDAO EmrRecordTypeDAO { get { return (EMR.DAO.EmrRecordType.EmrRecordTypeDAO)Worker.Get<EMR.DAO.EmrRecordType.EmrRecordTypeDAO>(); } }
        public static EMR.DAO.EmrSignerFlow.EmrSignerFlowDAO EmrSignerFlowDAO { get { return (EMR.DAO.EmrSignerFlow.EmrSignerFlowDAO)Worker.Get<EMR.DAO.EmrSignerFlow.EmrSignerFlowDAO>(); } }
        public static EMR.DAO.EmrRelation.EmrRelationDAO EmrRelationDAO { get { return (EMR.DAO.EmrRelation.EmrRelationDAO)Worker.Get<EMR.DAO.EmrRelation.EmrRelationDAO>(); } }
        public static EMR.DAO.EmrConfig.EmrConfigDAO EmrConfigDAO { get { return (EMR.DAO.EmrConfig.EmrConfigDAO)Worker.Get<EMR.DAO.EmrConfig.EmrConfigDAO>(); } }
        public static EMR.DAO.EmrOfflineSign.EmrOfflineSignDAO EmrOfflineSignDAO { get { return (EMR.DAO.EmrOfflineSign.EmrOfflineSignDAO)Worker.Get<EMR.DAO.EmrOfflineSign.EmrOfflineSignDAO>(); } }
        public static EMR.DAO.EmrDevice.EmrDeviceDAO EmrDeviceDAO { get { return (EMR.DAO.EmrDevice.EmrDeviceDAO)Worker.Get<EMR.DAO.EmrDevice.EmrDeviceDAO>(); } }
        public static EMR.DAO.EmrDocumentGroup.EmrDocumentGroupDAO EmrDocumentGroupDAO { get { return (EMR.DAO.EmrDocumentGroup.EmrDocumentGroupDAO)Worker.Get<EMR.DAO.EmrDocumentGroup.EmrDocumentGroupDAO>(); } }
        public static EMR.DAO.EmrAttachment.EmrAttachmentDAO EmrAttachmentDAO { get { return (EMR.DAO.EmrAttachment.EmrAttachmentDAO)Worker.Get<EMR.DAO.EmrAttachment.EmrAttachmentDAO>(); } }

        public static EMR.DAO.Sql.SqlDAO SqlDAO { get { return (EMR.DAO.Sql.SqlDAO)Worker.Get<EMR.DAO.Sql.SqlDAO>(); } }
        public static EMR.DAO.EmrDocumentContent.EmrDocumentContentDAO EmrDocumentContentDAO { get { return (EMR.DAO.EmrDocumentContent.EmrDocumentContentDAO)Worker.Get<EMR.DAO.EmrDocumentContent.EmrDocumentContentDAO>(); } }
        public static EMR.DAO.EmrSignTemp.EmrSignTempDAO EmrSignTempDAO { get { return (EMR.DAO.EmrSignTemp.EmrSignTempDAO)Worker.Get<EMR.DAO.EmrSignTemp.EmrSignTempDAO>(); } }
        public static EMR.DAO.EmrSignOrder.EmrSignOrderDAO EmrSignOrderDAO { get { return (EMR.DAO.EmrSignOrder.EmrSignOrderDAO)Worker.Get<EMR.DAO.EmrSignOrder.EmrSignOrderDAO>(); } }
        public static EMR.DAO.EmrPatientCertificate.EmrPatientCertificateDAO EmrPatientCertificateDAO { get { return (EMR.DAO.EmrPatientCertificate.EmrPatientCertificateDAO)Worker.Get<EMR.DAO.EmrPatientCertificate.EmrPatientCertificateDAO>(); } }
        public static EMR.DAO.EmrPatientSignAuth.EmrPatientSignAuthDAO EmrPatientSignAuthDAO { get { return (EMR.DAO.EmrPatientSignAuth.EmrPatientSignAuthDAO)Worker.Get<EMR.DAO.EmrPatientSignAuth.EmrPatientSignAuthDAO>(); } }
        public static EMR.DAO.EmrMediaDocType.EmrMediaDocTypeDAO EmrMediaDocTypeDAO { get { return (EMR.DAO.EmrMediaDocType.EmrMediaDocTypeDAO)Worker.Get<EMR.DAO.EmrMediaDocType.EmrMediaDocTypeDAO>(); } }
        public static EMR.DAO.EmrSignerAuthToken.EmrSignerAuthTokenDAO EmrSignerAuthTokenDAO { get { return (EMR.DAO.EmrSignerAuthToken.EmrSignerAuthTokenDAO)Worker.Get<EMR.DAO.EmrSignerAuthToken.EmrSignerAuthTokenDAO>(); } }
        public static EMR.DAO.EmrDocumentScaned.EmrDocumentScanedDAO EmrDocumentScanedDAO { get { return (EMR.DAO.EmrDocumentScaned.EmrDocumentScanedDAO)Worker.Get<EMR.DAO.EmrDocumentScaned.EmrDocumentScanedDAO>(); } }
        public static EMR.DAO.EmrSignFlowUser.EmrSignFlowUserDAO EmrSignFlowUserDAO { get { return (EMR.DAO.EmrSignFlowUser.EmrSignFlowUserDAO)Worker.Get<EMR.DAO.EmrSignFlowUser.EmrSignFlowUserDAO>(); } }
        public static EMR.DAO.EmrDocumentPairRule.EmrDocumentPairRuleDAO EmrDocumentPairRuleDAO { get { return (EMR.DAO.EmrDocumentPairRule.EmrDocumentPairRuleDAO)Worker.Get<EMR.DAO.EmrDocumentPairRule.EmrDocumentPairRuleDAO>(); } }
        public static EMR.DAO.EmrExamCategory.EmrExamCategoryDAO EmrExamCategoryDAO { get { return (EMR.DAO.EmrExamCategory.EmrExamCategoryDAO)Worker.Get<EMR.DAO.EmrExamCategory.EmrExamCategoryDAO>(); } }
        public static EMR.DAO.EmrExamCategorySaveAll.EmrExamCategorySaveAllDAO EmrExamCategorySaveAllDAO { get { return (EMR.DAO.EmrExamCategorySaveAll.EmrExamCategorySaveAllDAO)Worker.Get<EMR.DAO.EmrExamCategorySaveAll.EmrExamCategorySaveAllDAO>(); } }
    }
}
