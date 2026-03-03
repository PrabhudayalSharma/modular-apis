namespace App.Core.Models.Patient.FamilyPsychiatricHistory
{
    public class FamilyPsychiatricHistoryDto
    {
        public int FamilyPsychiatricHistoryId { get; set; }
        public int? ProgressNoteId { get; set; } = 0;
        public int ClientId { get; set; }
        public bool CheckMentalHealthConcerns { get; set; }
        public string? DepressionFamilyMember { get; set; }
        public string? DepressionComments { get; set; }
        public string? BipolarFamilyMember { get; set; }
        public string? BipolarComments { get; set; }
        public string? PosttraumaticFamilyMember { get; set; }
        public string? PosttraumaticComments { get; set; }
        public string? PanicAttacksFamilyMember { get; set; }
        public string? PanicAttacksComments { get; set; }
        public string? SchizophreniaFamilyMember { get; set; }
        public string? SchizophreniaComments { get; set; }
        public string? SubstanceAbuseFamilyMember { get; set; }
        public string? SubstanceAbuseComments { get; set; }
        public string? EatingDisorderFamilyMember { get; set; }
        public string? EatingDisorderComments { get; set; }
        public string? AutismFamilyMember { get; set; }
        public string? AutismComments { get; set; }
        public string? SuicideFamilyMember { get; set; }
        public string? SuicideComments { get; set; }
        public string? OtherFamilyMember { get; set; }
        public string? OtherComments { get; set; }
        public string ImmediateBiologicalRelatives { get; set; } = string.Empty;
        public string ExtendedBiologicalRelatives { get; set; } = string.Empty;
        public string? NarrativeSummary { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = true;
    }
}
