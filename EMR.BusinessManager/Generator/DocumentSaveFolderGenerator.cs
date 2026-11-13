using EMR.ConfigManager;
using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.Generator
{
    class DocumentSaveFolderGenerator
    {
        internal static string GetFolderName(EMR_TREATMENT treatment, EMR_DOCUMENT document, bool isUpdateStorageFolder)
        {
            string result = document.TREATMENT_CODE;
            try
            {
                if (treatment != null && !String.IsNullOrWhiteSpace(treatment.STORAGE_FOLDER_NAME) && !isUpdateStorageFolder)
                    return treatment.STORAGE_FOLDER_NAME;

                string saveFolderFomat = CommonCFG.SAVE_FOLDER_FORMAT;
                if (String.IsNullOrEmpty(saveFolderFomat)) return result;

                string treatmentCode = "";
                string patientCode = "";
                string patientName = "";
                long patientDob = 0;
                long inTime = Inventec.Common.DateTime.Get.Now() ?? 0;

                if (treatment != null)
                {
                    treatmentCode = treatment.TREATMENT_CODE;
                    patientCode = treatment.PATIENT_CODE;
                    string fullName = !string.IsNullOrEmpty(treatment.VIR_PATIENT_NAME) ? treatment.VIR_PATIENT_NAME : (string.IsNullOrEmpty(treatment.LAST_NAME) ? "" : treatment.LAST_NAME + " ") + treatment.FIRST_NAME;
                    patientName = fullName;
                    patientDob = treatment.DOB;
                    inTime = treatment.IN_TIME;
                }
                else
                {
                    treatmentCode = document.TREATMENT_CODE;
                    inTime = document.CREATE_TIME ?? inTime;
                }

                string saveFolder = saveFolderFomat.Replace("<#TREATMENT_CODE;>", treatmentCode)
                                        .Replace("<#PATIENT_CODE;>", patientCode)
                                        .Replace("<#PATIENT_NAME;>", patientName)
                                        .Replace("<#PATIENT_DOB_SHORT;>", TimeNumberTo_ddMMyyyy(patientDob.ToString()))
                                        .Replace("<#IN_DATE;>", inTime.ToString().Substring(0, 8))
                                        .Replace("<#IN_MONTH;>", inTime.ToString().Substring(0, 6));

                result = ReplaceInvalidChars(Inventec.Common.String.Convert.UnSignVNese(saveFolder));
                Inventec.Common.Logging.LogSystem.Debug("fileStoreLocation:" + result);
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        internal static string GetFolderName(EMR_TREATMENT treatment, EMR_DOCUMENT document)
        {
            string result = document.TREATMENT_CODE;
            try
            {
                if (treatment != null && !String.IsNullOrWhiteSpace(treatment.STORAGE_FOLDER_NAME))
                    return treatment.STORAGE_FOLDER_NAME;

                string saveFolderFomat = CommonCFG.SAVE_FOLDER_FORMAT;
                if (String.IsNullOrEmpty(saveFolderFomat)) return result;

                string treatmentCode = "";
                string patientCode = "";
                string patientName = "";
                long patientDob = 0;
                long inTime = Inventec.Common.DateTime.Get.Now() ?? 0;

                if (treatment != null)
                {
                    treatmentCode = treatment.TREATMENT_CODE;
                    patientCode = treatment.PATIENT_CODE;
                    string fullName = !string.IsNullOrEmpty(treatment.VIR_PATIENT_NAME) ? treatment.VIR_PATIENT_NAME : (string.IsNullOrEmpty(treatment.LAST_NAME) ? "" : treatment.LAST_NAME + " ") + treatment.FIRST_NAME;
                    patientName = fullName;
                    patientDob = treatment.DOB;
                    inTime = treatment.IN_TIME;
                }
                else
                {
                    treatmentCode = document.TREATMENT_CODE;
                    inTime = document.CREATE_TIME ?? inTime;
                }

                string saveFolder = saveFolderFomat.Replace("<#TREATMENT_CODE;>", treatmentCode)
                                        .Replace("<#PATIENT_CODE;>", patientCode)
                                        .Replace("<#PATIENT_NAME;>", patientName)
                                        .Replace("<#PATIENT_DOB_SHORT;>", TimeNumberTo_ddMMyyyy(patientDob.ToString()))
                                        .Replace("<#IN_DATE;>", inTime.ToString().Substring(0, 8))
                                        .Replace("<#IN_MONTH;>", inTime.ToString().Substring(0, 6));

                result = ReplaceInvalidChars(Inventec.Common.String.Convert.UnSignVNese(saveFolder));
                Inventec.Common.Logging.LogSystem.Debug("fileStoreLocation:" + result);
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        public static string ReplaceInvalidChars(string filename)
        {
            return string.Join("", filename.Split(Path.GetInvalidFileNameChars().Where(o => !o.Equals('\\') && !o.Equals('/')).ToArray()));
        }

        internal static string TimeNumberTo_ddMMyyyy(string time)
        {
            string result = null;
            try
            {
                if (time != null && time.Length >= 8)
                {
                    result = new StringBuilder().Append(time.Substring(6, 2)).Append(time.Substring(4, 2)).Append(time.Substring(0, 4)).ToString();
                }
            }
            catch (Exception ex)
            {
                result = null;
            }
            return result;
        }
    }
}
