using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("SubstanceAbuseHistory", Schema = "pat")]
    public class SubstanceAbuseHistory : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SubstanceAbuseHistoryId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        [Required]
        public string AlcoholYearUsed { get; set; } = string.Empty;

        [Required]
        public string AlcoholHighestUsed { get; set; } = string.Empty;

        [Required]
        public string AlcoholCurrentUsed { get; set; } = string.Empty;

        [Required]
        public string TobaccoYearUsed { get; set; } = string.Empty;

        [Required]
        public string TobaccoHighestUsed { get; set; } = string.Empty;

        [Required]
        public string TobaccoCurrentUsed { get; set; } = string.Empty;

        [Required]
        public string OpioidsYearUsed { get; set; } = string.Empty;

        [Required]
        public string OpioidsHighestUsed { get; set; } = string.Empty;

        [Required]
        public string OpioidsCurrentUsed { get; set; } = string.Empty;

        [Required]
        public string BenzodiazepinesYearUsed { get; set; } = string.Empty;

        [Required]
        public string BenzodiazepinesHighestUsed { get; set; } = string.Empty;

        [Required]
        public string BenzodiazepinesCurrentUsed { get; set; } = string.Empty;

        [Required]
        public string CocaineYearUsed { get; set; } = string.Empty;

        [Required]
        public string CocaineHighestUsed { get; set; } = string.Empty;

        [Required]
        public string CocaineCurrentUsed { get; set; } = string.Empty;

        [Required]
        public string MethamphetamineYearUsed { get; set; } = string.Empty;

        [Required]
        public string MethamphetamineHighestUsed { get; set; } = string.Empty;

        [Required]
        public string MethamphetamineCurrentUsed { get; set; } = string.Empty;

        [Required]
        public string MarijuanaYearUsed { get; set; } = string.Empty;

        [Required]
        public string MarijuanaHighestUsed { get; set; } = string.Empty;

        [Required]
        public string MarijuanaCurrentUsed { get; set; } = string.Empty;
        public bool? NoSubstanceAbuseConcerns { get; set; }

        [Required]
        public string NarrativeSummary { get; set; } = string.Empty;

        [Required]
        public string BlackoutsHx { get; set; } = string.Empty;

        [Required]
        public string InfectiousDiseaseHx { get; set; } = string.Empty;

        [Required]
        public string SubstanceHx { get; set; } = string.Empty;
        public int? ProgressNoteId { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
