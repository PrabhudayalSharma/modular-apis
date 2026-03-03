using Domain.Common;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("TherapyIntakeNotes", Schema = "prog")]
    public class TherapyIntakeNotes : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TherapyIntakeNotesId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }
        public int? OrganizationId { get; set; }

        [Required]
        public string HistoryIllness { get; set; } = string.Empty;

        [Required]
        public string Opportunities { get; set; } = string.Empty;
        public int? AppointmentId { get; set; }

        [MaxLength(500)]
        [Required]
        public string Signature { get; set; } = string.Empty;
        public int? StaffId { get; set; }

        [Required]
        public string SuicideRiskPreventionId { get; set; } = string.Empty;
        public int? isInformedConsent { get; set; }
        public int? isPatientInfromedToPsychiatric { get; set; }
        public int? isPatientInfromedTocall { get; set; }

        [ForeignKey("ProgressNotes_ProgressNotesId")]
        public int? ProgressNotesId { get; set; }
        public string Note { get; set; }
        public string CoSignature { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
        public ProgressNotes ProgressNotes_ProgressNotesId { get; set; }
    }
}
