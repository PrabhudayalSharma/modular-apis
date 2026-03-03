namespace App.Core.Models.Patient.PsychiatricHistory
{
    public class AddUpdatePsychiatricHistoryDto
    {
        public int PsychiatricHistoryId { get; set; }
        public int ClientId { get; set; }
        public int? ProgressNoteId { get; set; } = 0;
        public string? ReasonForAppointment { get; set; } = string.Empty;
        public string? PreviousPsychiatricProvider { get; set; } = string.Empty;
        public string? NameCurrentTherapist { get; set; } = string.Empty;
        public bool IsPreviousPsychiatric { get; set; }
        public string? DatesOfPreviousPsychiatric { get; set; } = string.Empty;
        public bool IsAttemptSuicide { get; set; }
        public string? ReasonAttemptSuicide { get; set; } = string.Empty;
        public string? EatingDisorder { get; set; } = string.Empty;
        public bool IsSelfMutilation { get; set; }
        public string? IssuesCuttingSelfMutilation { get; set; } = string.Empty;
        public string PsychiatricInpatientTreatment { get; set; } = string.Empty;
        public string SubAbuseInpatientTreatment { get; set; } = string.Empty;
        public string PreviousOutputTreatment { get; set; } = string.Empty;
        public string CurrentPsychotropicUse { get; set; } = string.Empty;
        public string PreviousPsychotropicUse { get; set; } = string.Empty;
        public string? NarrativeSummary { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }
}
