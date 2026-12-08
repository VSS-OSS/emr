using AutoMapper;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.BusinessManager.DocumentBO.EmrSign.PatientSign
{
    /// <summary>
    /// Shared rules for patient / relative signatures (EMR_SIGN rows having PATIENT_CODE).
    /// Patient signatures follow the "multi sign" setting of the document (EMR_DOCUMENT.IS_MULTI_SIGN,
    /// copied from EMR_DOCUMENT_TYPE when the document is created) exactly like staff signatures.
    /// </summary>
    internal class PatientSignUtil
    {
        /// <summary>
        /// Pick the sign row of the patient to sign on.
        /// A document may hold several rows of the same patient (history rows created by multi signing),
        /// so prefer: row still signing (IS_SIGNING = 1) -> row not signed yet -> first row.
        /// </summary>
        internal static EMR_SIGN GetPatientSign(List<EMR_SIGN> listSign, string patientCode)
        {
            EMR_SIGN result = null;
            try
            {
                if (listSign != null && listSign.Count > 0 && !String.IsNullOrWhiteSpace(patientCode))
                {
                    result = listSign
                        .Where(o => o.PATIENT_CODE == patientCode)
                        .OrderByDescending(o => o.IS_SIGNING == Constant.IS_TRUE)
                        .ThenBy(o => o.VERSION_ID.HasValue)
                        .ThenBy(o => o.ID)
                        .FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        /// <summary>
        /// IS_SIGNING value of the patient sign row after signing.
        /// - Client sends IsSigning (sign library sends IsSigning = multi sign of document type,
        ///   or true for intermediate positions when one click signs several positions) -> follow it.
        /// - Client does not send it -> follow EMR_DOCUMENT.IS_MULTI_SIGN, same as staff signatures.
        /// </summary>
        internal static short? GetIsSigning(EMR_DOCUMENT document, bool? isSigning, bool isFinishSign)
        {
            if (isSigning.HasValue)
            {
                return isSigning.Value ? (short?)Constant.IS_TRUE : null;
            }
            if (document != null && document.IS_MULTI_SIGN == Constant.IS_TRUE && !isFinishSign)
            {
                return Constant.IS_TRUE;
            }
            return null;
        }

        /// <summary>
        /// Electronic patient signatures (sign board, tablet, finger print, "patient signed" text) are not embedded
        /// into the pdf file: they are drawn when viewing, from SIGN_IMAGE + COOR_X/Y_RECTANGLE of the sign row.
        /// Signing again on the same row would overwrite the previous signature, so the previous one is kept
        /// as a closed history row (same patient, IS_SIGNING = null).
        /// EMR_SIGN_UK1 is unique on (DOCUMENT_ID, NUM_ORDER), so a history row takes the next NUM_ORDER of the document
        /// (max + 1, same rule as a new patient sign row; EmrSignCheckVerifyValidData rejects NUM_ORDER &lt; 0).
        /// The row is signed and closed (IS_SIGNING = null), so it never blocks the sign order.
        /// </summary>
        /// <param name="param">Common param</param>
        /// <param name="before">State of the sign row BEFORE the current signing</param>
        /// <returns>Executed create behavior (for rollback), or null when no history row is needed</returns>
        internal static IExecute CreateHistorySign(CommonParam param, EMR_SIGN before)
        {
            if (!IsElectronicPatientSigned(before))
            {
                return null;
            }

            Mapper.CreateMap<EMR_SIGN, EMR_SIGN>();
            EMR_SIGN history = Mapper.Map<EMR_SIGN>(before);
            history.ID = 0;
            history.NUM_ORDER = GetHistoryNumOrder(before.DOCUMENT_ID);
            history.IS_SIGNING = null;
            history.UN_SIGNERS = null;
            history.FLOW_ID = null;
            history.CREATE_TIME = null;
            history.CREATOR = null;
            history.MODIFY_TIME = null;
            history.MODIFIER = null;
            history.EMR_DOCUMENT = null;
            history.EMR_FLOW = null;
            history.EMR_VERSION = null;
            history.EMR_OFFLINE_SIGN = new List<EMR_OFFLINE_SIGN>();
            history.EMR_SIGN_FLOW_USER = new List<EMR_SIGN_FLOW_USER>();

            IExecute create = new DocumentBusinessObject(param).CreateBehavior<EMR_SIGN>(history);
            if (create == null || !create.Run())
            {
                throw new Exception("Tao EMR_SIGN luu lich su chu ky benh nhan that bai" + LogUtil.TraceData("history", history));
            }
            LogSystem.Info("Ky nhieu lan - luu lich su chu ky benh nhan. SIGN_ID goc=" + before.ID + ", DOCUMENT_ID=" + before.DOCUMENT_ID + ", PATIENT_CODE=" + before.PATIENT_CODE);
            return create;
        }

        /// <summary>
        /// Next NUM_ORDER of the document for a history row: max(NUM_ORDER of the document) + 1
        /// </summary>
        private static long GetHistoryNumOrder(long documentId)
        {
            EMR.GetManager.GetDocumentBO.EmrSign.Ev.EmrSignFilterQuery filter = new EMR.GetManager.GetDocumentBO.EmrSign.Ev.EmrSignFilterQuery();
            filter.DOCUMENT_ID = documentId;
            List<EMR_SIGN> signs = new EMR.GetManager.GetDocumentBO.GetDocumentBusiness().Get<List<EMR_SIGN>>(filter);
            long maxNumOrder = (signs != null && signs.Count > 0) ? signs.Max(o => o.NUM_ORDER) : 0;
            return maxNumOrder + 1;
        }

        /// <summary>
        /// Patient row already signed (re-sign on an IS_SIGNING row) with an electronic signature drawn at view time.
        /// </summary>
        private static bool IsElectronicPatientSigned(EMR_SIGN sign)
        {
            return sign != null
                && sign.ID > 0
                && !String.IsNullOrWhiteSpace(sign.PATIENT_CODE)
                && sign.VERSION_ID.HasValue
                && sign.SIGN_TIME.HasValue
                && sign.IS_SIGN_ELECTRONIC == Constant.IS_TRUE
                && (sign.COOR_X_RECTANGLE ?? 0) > 0
                && (sign.COOR_Y_RECTANGLE ?? 0) > 0;
        }
    }
}
