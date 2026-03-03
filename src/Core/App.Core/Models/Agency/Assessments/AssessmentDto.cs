namespace App.Core.Models.Agency.Assessments
{
    public class AssessmentDto
    {
        public int ClientId { get; set; }
        public string? DiagnosisNarative { get; set; } = "";
        public bool? IsknownAllergies { get; set; } = false;
        public bool? IsPsychotropicMedication { get; set; }
        public string? MdNarrativeSummary { get; set; } = "";
        public bool? isFromMedecation { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
    }
}
