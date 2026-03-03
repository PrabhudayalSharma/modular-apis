namespace App.Core.Models.Patient.SocialHistory
{
    public class SocialHistoryDto
    {
        public DevelopmentalHistoryDto developmentalHistoryDto { get; set; }
        public EducationalWorkHistoryDto educationalWorkHistoryDto { get; set; }
        public HistoryOfAbuseDto historyOfAbuseDto { get; set; }
        public OtherSocialHistoryDto otherSocialHistoryDto { get; set; }
        public RelationShipHistoryDto relationShipHistoryDto { get; set; }
    }
    public class DevelopmentalHistoryDto
    {
        public int DevelopmentalHistoryId { get; set; }
        public int ClientId { get; set; }
        public int? ProgressNoteId { get; set; } = 0;
        public string? BoarnAndRaised { get; set; } = string.Empty;
        public string Birthplace { get; set; } = string.Empty;
        public string? WhoRaised { get; set; } = string.Empty;
        public string? ComplicationAtBirth { get; set; } = string.Empty;
        public string? MilestoneDelays { get; set; } = string.Empty;
        public string? NumberOfSibling { get; set; } = string.Empty;
    }

    public class EducationalWorkHistoryDto
    {
        public int EducationalWorkHistoryId { get; set; }
        public int ClientId { get; set; }
        public int? ProgressNoteId { get; set; } = 0;
        public string? HighestEducation { get; set; } = string.Empty;
        public string? CurrentEmployment { get; set; } = string.Empty;
        public string? PreviousEmployment { get; set; } = string.Empty;
        public string? MilitaryExperience { get; set; } = string.Empty;
        public string AcademicPerformance { get; set; } = string.Empty;
        public string SchoolSocialExperience { get; set; } = string.Empty;
    }
    public class HistoryOfAbuseDto
    {
        public int HistoryOfAbuseId { get; set; }
        public int ClientId { get; set; }
        public int? ProgressNoteId { get; set; } = 0;
        public string? PhysicalAbuse { get; set; } = string.Empty;
        public string? EmotionalAbuseWhoRaised { get; set; } = string.Empty;
        public string? SexualAbuse { get; set; } = string.Empty;
        public string? OtherAbuse { get; set; } = string.Empty;
    }
    public class OtherSocialHistoryDto
    {
        public int OtherSocialHistoryId { get; set; }
        public int ClientId { get; set; }
        public int? ProgressNoteId { get; set; } = 0;
        public string? ReligiousPrefrence { get; set; } = string.Empty;
        public string? LegalProblems { get; set; } = string.Empty;
        public string? SignificantChange { get; set; } = string.Empty;
        public string? OtherPatientInformaion { get; set; } = string.Empty;
        public string? AccessToFirearms { get; set; } = string.Empty;
        public string Hobbies { get; set; } = string.Empty;
        public string? NarrativeSummary { get; set; } = string.Empty;
    }
    public class RelationShipHistoryDto
    {
        public int RelationShipHistoryId { get; set; }
        public int ClientId { get; set; }
        public int? ProgressNoteId { get; set; } = 0;
        public string? MaterialStatus { get; set; } = string.Empty;
        public string? NumberOfChildren { get; set; } = string.Empty;
        public string? CurrentLiving { get; set; } = string.Empty;
    }
}
