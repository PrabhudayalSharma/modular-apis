namespace App.Core.Models.Patient.MedicalHistory
{
    public class MedicalHistoryDto
    {
        public int MedicalHistoryId { get; set; }
        public int ClientId { get; set; }
        public int? ProgressNoteId { get; set; }
        public string? MedicalCondition { get; set; } = string.Empty;
        public string? PastSurgeries { get; set; } = string.Empty;
        public string? CurrentMedication { get; set; } = string.Empty;
        public string? MediciationAllergies { get; set; } = string.Empty;
        public string? PrimaryCareProvider { get; set; } = string.Empty;
        public bool IsContactThem { get; set; }
        public string? PCPPhoneNumber { get; set; } = string.Empty;
        public int? Pregnant { get; set; }
        public int? Breastfeeding { get; set; }

        public string ResolvedDiagnosis { get; set; } = string.Empty;
        public string OTCsSupplemets { get; set; } = string.Empty;
        public string OtherTreatingSpecialities { get; set; } = string.Empty;
        public string? NarrativeSummary { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
    }
}
