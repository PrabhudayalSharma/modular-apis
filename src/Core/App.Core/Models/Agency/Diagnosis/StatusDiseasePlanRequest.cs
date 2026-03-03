namespace App.Core.Models.Agency.Diagnosis
{
    public class StatusDiseasePlanRequest
    {
        public int ProgressNoteDiagnosisId { get; set; }
        public int? Disease { get; set; }
        public int? Status { get; set; }
        public string? Plan { get; set; }
        public string Action { get; set; }
    }
    public class DiagnosisActiveDto
    {
        public int ProgressNoteDiagnosisId { get; set; }
        public bool IsActive { get; set; } = false;
    }
}
