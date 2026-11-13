using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.Util
{
    class EmrDocumentUtil
    {
        internal static void UpdateTDL(EMR_DOCUMENT document, List<EMR_SIGN> emrSigns)
        {
            if (document != null)
            {
                SetTDL(document, emrSigns);
                if (!DAOWorker.SqlDAO.Execute("UPDATE EMR_DOCUMENT SET REJECTER = :param1, NEXT_SIGNER = :param2, NEXT_FLOW_ID = :param3, NEXT_ROOM = :param4, SIGNERS = :param5, UN_SIGNERS = :param6 WHERE ID = :param7", document.REJECTER, document.NEXT_SIGNER, document.NEXT_FLOW_ID, document.NEXT_ROOM, document.SIGNERS, document.UN_SIGNERS, document.ID))
                {
                    throw new Exception("UPDATE TDL EMR_DOCUMENT that bai");
                }
            }
        }

        internal static void SetTDL(EMR_DOCUMENT document, List<EMR_SIGN> emrSigns)
        {
            if (document != null)
            {
                List<EMR_SIGN> signs = null;
                if (emrSigns == null)
                {
                    signs = DAOWorker.SqlDAO.GetSql<EMR_SIGN>("SELECT * FROM EMR_SIGN WHERE DOCUMENT_ID = :param1 ORDER BY NUM_ORDER", document.ID);
                }
                else
                {
                    signs = emrSigns;
                }

                if (signs == null || signs.Count <= 0)
                {
                    LogSystem.Info("EmrDocumentUtil SetTDL: signs == null || signs.Count <= 0. DOCUMENT_ID: " + document.ID);
                }
                signs = signs != null ? signs.OrderBy(o => o.NUM_ORDER).ThenBy(t => t.ID).ToList() : null;
                EMR_SIGN rejecter = signs != null ? signs.FirstOrDefault(o => o.REJECT_TIME.HasValue) : null;
                if (rejecter != null)
                {
                    if (!String.IsNullOrWhiteSpace(rejecter.LOGINNAME))
                        document.REJECTER = rejecter.LOGINNAME;
                    else if (!String.IsNullOrWhiteSpace(rejecter.PATIENT_CODE))
                        document.REJECTER = "#@!@#" + rejecter.PATIENT_CODE;
                    else
                        LogSystem.Warn("EmrDocumentUtil SetTDL. Document has rejecter but loginname and patient_code is null: \n" + LogUtil.TraceData("EmrRejecter", rejecter));
                }
                else
                {
                    document.REJECTER = null;
                }

                EMR_SIGN nextSigner = signs != null ? signs.FirstOrDefault(o => !o.SIGN_TIME.HasValue || (o.SIGN_TIME.HasValue && o.IS_SIGNING == Constant.IS_TRUE)) : null;
                if (nextSigner != null)
                {
                    if (!String.IsNullOrWhiteSpace(nextSigner.LOGINNAME))
                    {
                        document.NEXT_SIGNER = nextSigner.LOGINNAME;
                        document.NEXT_FLOW_ID = null;
                    }
                    else if (!String.IsNullOrWhiteSpace(nextSigner.PATIENT_CODE))
                    {
                        document.NEXT_SIGNER = "#@!@#" + nextSigner.PATIENT_CODE;
                        document.NEXT_FLOW_ID = null;
                    }
                    else if (nextSigner.ID > 0)
                    {
                        document.NEXT_FLOW_ID = nextSigner.ID;
                        document.NEXT_SIGNER = null;
                        if (!String.IsNullOrWhiteSpace(nextSigner.ROOM_CODE))
                        {
                            document.NEXT_ROOM = String.Format("{0}___{1}", nextSigner.ROOM_TYPE_CODE, nextSigner.ROOM_CODE);
                        }
                        else
                        {
                            document.NEXT_ROOM = null;
                        }
                    }
                }
                else
                {
                    document.NEXT_SIGNER = null;
                    document.NEXT_FLOW_ID = null;
                }

                List<EMR_SIGN> signers = signs != null ? signs.Where(o => o.SIGN_TIME.HasValue).ToList() : null;
                if (signers != null && signers.Count > 0)
                {
                    List<string> loginnames = signers.Select(s => (!String.IsNullOrWhiteSpace(s.LOGINNAME) ? s.LOGINNAME : ("#@!@#" + s.PATIENT_CODE))).ToList();
                    document.SIGNERS = String.Join(",", loginnames);
                }
                else
                {
                    document.SIGNERS = null;
                }
                List<EMR_SIGN> unSigners = signs != null ? signs.Where(o => !o.SIGN_TIME.HasValue || (o.SIGN_TIME.HasValue && o.IS_SIGNING == Constant.IS_TRUE)).ToList() : null;
                if (unSigners != null && unSigners.Count > 0)
                {
                    List<string> loginnames = unSigners.Select(s => s.FLOW_ID.HasValue ? s.ID + "" : ((!String.IsNullOrWhiteSpace(s.LOGINNAME) ? s.LOGINNAME : ("#@!@#" + s.PATIENT_CODE)))).ToList();
                    document.UN_SIGNERS = String.Join(",", loginnames);
                }
                else
                {
                    document.UN_SIGNERS = null;
                }
            }
        }
    }
}
