using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("PsychiatricHistory", Schema = "pat")]
    public class PsychiatricHistory : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PsychiatricHistoryId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }
        public string ReasonForAppointment { get; set; }
        public string PreviousPsychiatricProvider { get; set; }
        public string NameCurrentTherapist { get; set; }

        [Required]
        public bool IsPreviousPsychiatric { get; set; }
        public string ReasonAttemptSuicide { get; set; }

        [Required]
        public bool IsAttemptSuicide { get; set; }
        public string EatingDisorder { get; set; }

        [Required]
        public bool IsSelfMutilation { get; set; }
        public string IssuesCuttingSelfMutilation { get; set; }
        public string DatesOfPreviousPsychiatric { get; set; }
        public string NarrativeSummary { get; set; }

        [Required]
        public string CurrentPsychotropicUse { get; set; } = string.Empty;

        [Required]
        public string PreviousOutputTreatment { get; set; } = string.Empty;

        [Required]
        public string PreviousPsychotropicUse { get; set; } = string.Empty;

        [Required]
        public string PsychiatricInpatientTreatment { get; set; } = string.Empty;

        [Required]
        public string SubAbuseInpatientTreatment { get; set; } = string.Empty;
        public int? ProgressNoteId { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
