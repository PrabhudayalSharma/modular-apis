namespace App.Core.Models.Patient.SubtanceAbuseHistory
{
    public class SubtanceAbuseHistoryResponseDto
    {
        public SubtanceAbuseHistoryDto subtanceAbuseHistoryDto { get; set; }
        public OtherSubtanceAbuseHistoryDto otherSubtanceAbuseHistoryDto { get; set; }
    }

    public class SubtanceAbuseHistoryDto
    {
        public int SubstanceAbuseHistoryId { get; set; }
        public int ClientId { get; set; }
        public int? ProgressNoteId { get; set; } = 0;
        public string? AlcoholYearUsed { get; set; } = string.Empty;
        public string? AlcoholHighestUsed { get; set; } = string.Empty;
        public string? AlcoholCurrentUsed { get; set; } = string.Empty;
        public string? TobaccoYearUsed { get; set; } = string.Empty;
        public string? TobaccoHighestUsed { get; set; } = string.Empty;
        public string? TobaccoCurrentUsed { get; set; } = string.Empty;
        public string? OpioidsYearUsed { get; set; } = string.Empty;
        public string? OpioidsHighestUsed { get; set; } = string.Empty;
        public string? OpioidsCurrentUsed { get; set; } = string.Empty;
        public string? BenzodiazepinesYearUsed { get; set; } = string.Empty;
        public string? BenzodiazepinesHighestUsed { get; set; } = string.Empty;
        public string? BenzodiazepinesCurrentUsed { get; set; } = string.Empty;
        public string? CocaineYearUsed { get; set; } = string.Empty;
        public string? CocaineHighestUsed { get; set; } = string.Empty;
        public string? CocaineCurrentUsed { get; set; } = string.Empty;
        public string? MethamphetamineYearUsed { get; set; } = string.Empty;
        public string? MethamphetamineHighestUsed { get; set; } = string.Empty;
        public string? MethamphetamineCurrentUsed { get; set; } = string.Empty;
        public string? MarijuanaYearUsed { get; set; } = string.Empty;
        public string? MarijuanaHighestUsed { get; set; } = string.Empty;
        public string? MarijuanaCurrentUsed { get; set; } = string.Empty;
        public bool? NoSubstanceAbuseConcerns { get; set; } = false;
        public string SubstanceHx { get; set; } = string.Empty;
        public string InfectiousDiseaseHx { get; set; } = string.Empty;
        public string BlackoutsHx { get; set; } = string.Empty;
        public string? NarrativeSummary { get; set; } = string.Empty;
    }

    public class OtherSubtanceAbuseHistoryDto
    {
        public int OtherSubstancesAbuseHistoryId { get; set; }
        public int? SubstanceAbuseHistoryId { get; set; }
        public string? YearUsed { get; set; } = string.Empty;
        public string? HighestUsed { get; set; } = string.Empty;
        public string? CurrentUsed { get; set; } = string.Empty;
        public string? HistoryOfDetox { get; set; } = string.Empty;
        public string? LegalConsequences { get; set; } = string.Empty;
    }
}