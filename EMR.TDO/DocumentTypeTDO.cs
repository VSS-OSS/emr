using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.TDO
{
    public class DocumentTypeTDO
    {
        public long Id { get; set; }
        public Nullable<long> CreateTime { get; set; }
        public Nullable<long> ModifyTime { get; set; }
        public string Creator { get; set; }
        public string Modifier { get; set; }
        public string AppCreator { get; set; }
        public string AppModifier { get; set; }
        public Nullable<short> IsActive { get; set; }
        public Nullable<short> IsDelete { get; set; }
        public string GroupCode { get; set; }
        public string DocumentTypeCode { get; set; }
        public string DocumentTypeName { get; set; }
        public Nullable<short> IsMultiSign { get; set; }
        public Nullable<short> IsHasOne { get; set; }
        public Nullable<long> NumOrder { get; set; }
        public Nullable<short> IsSignParallel { get; set; }
        public Nullable<short> IsSystem { get; set; }
        public Nullable<short> IsMandatory { get; set; }
        public Nullable<short> IsAllowDuplicateHisCode { get; set; }
        public Nullable<short> IsAllowPatientIssue { get; set; }
        public string SignerExceptionLoginname { get; set; }
        public Nullable<short> IsMedicalPaymentEvidence { get; set; }
        public Nullable<short> MustCancelBeforeDelete { get; set; }
        public Nullable<short> IsRequiredToComplete { get; set; }
        public Nullable<long> PatientSignatureDisplayType { get; set; }
        public Nullable<short> PatientMustSign { get; set; }
        public Nullable<long> ViewZoomPercent { get; set; }
        public Nullable<short> IsWarningChangeDepartment { get; set; }
        public string DocRoleTag { get; set; }
        public string SortMode { get; set; }
        public Nullable<short> IsAllowEditWhenStored { get; set; }
    }
}
