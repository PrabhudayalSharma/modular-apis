using System;

namespace App.Core.Models.Agency.Diagnosis
{
    public class DiagnosisDto
    {
        public int ProgressNoteDiagnosisId { get; set; }
        public int ClientId { get; set; }
        public int AssessmentId { get; set; }
        public DateTime DiagnosisDate { get; set; }
        public string? DiagnosisCode { get; set; }
        public string? Diagnosis { get; set; }
        public int BillingOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
    }
}
