using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.Filter;
using EMR.TDO;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.GetManager.GetDocumentBO.EmrDocument.Tdo.Patient
{
    class EmrDocumentGetPatient : BusinessBase, IGet
    {
        private EmrDocumentPatientFilter data;
        internal EmrDocumentGetPatient(EmrDocumentPatientFilter filter)
            : base()
        {
            this.data = filter;
        }

        internal EmrDocumentGetPatient(CommonParam param, EmrDocumentPatientFilter filter)
            : base(param)
        {
            this.data = filter;
        }

        object IGet.Get()
        {
            List<DocumentPatientTDO> result = null;
            try
            {
                if (this.data != null && IsNotNullOrEmpty(this.data.CARD_CODEs) && this.data.CARD_CODEs.Any(a => !String.IsNullOrWhiteSpace(a)))
                {
                    StringBuilder sb = new StringBuilder().Append("SELECT T.TREATMENT_CODE AS TreatmentCode,D.DOCUMENT_CODE AS DocumentCode,D.DOCUMENT_NAME As DocumentName,T.IN_TIME AS TreatmentInTime,T.OUT_TIME AS TreatmentOutTime,DT.DOCUMENT_TYPE_CODE AS DocumentTypeCode,DT.DOCUMENT_TYPE_NAME AS DocumentTypeName,D.CREATE_TIME AS CreateTime")
                        .Append(",(SELECT A.SIGN_TIME FROM EMR_SIGN A WHERE A.DOCUMENT_ID = D.ID AND A.PATIENT_CODE IS NOT NULL FETCH FIRST ROWS ONLY) AS SignTime")
                        .Append(",(SELECT B.URL FROM EMR_VERSION B WHERE B.DOCUMENT_ID = D.ID ORDER BY ID DESC FETCH FIRST ROWS ONLY) AS FileUrl")
                        .Append(" FROM EMR_DOCUMENT D")
                        .Append(" JOIN EMR_TREATMENT T ON D.TREATMENT_ID = T.ID")
                        .Append(" LEFT JOIN EMR_DOCUMENT_TYPE DT ON D.DOCUMENT_TYPE_ID = DT.ID")
                        .Append(" WHERE D.IS_DELETE = 0")
                        .Append(" AND (D.COUNT_RESIGN_FAILED IS NULL OR D.COUNT_RESIGN_FAILED <= 0)")
                        .Append(" AND EXISTS (SELECT 1 FROM EMR_SIGN S WHERE S.DOCUMENT_ID = D.ID AND S.PATIENT_CODE IS NOT NULL)")
                        .Append(" AND D.REJECTER IS NULL AND (1 <> 1");
                    foreach (string code in this.data.CARD_CODEs)
                    {
                        if (!String.IsNullOrWhiteSpace(code))
                        {
                            sb.Append(String.Format(" OR T.CARD_CODE = '{0}'", code));
                        }
                    }
                    sb.Append(")");

                    string sql = sb.ToString();
                    result = DAOWorker.SqlDAO.GetSql<DocumentPatientTDO>(sql);
                    if (result == null)
                    {
                        LogSystem.Info("sql: " + sql);
                    }
                }
                else
                {
                    LogSystem.Info("EmrDocumentGetPatient. CARD_CODEs is null or empty");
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
    }
}
