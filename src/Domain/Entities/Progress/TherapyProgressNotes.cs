using Domain.Common;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("TherapyProgressNotes", Schema = "prog")]
    public class TherapyProgressNotes : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TherapyProgressNotesId { get; set; }
        public int? OrganizationId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }
        public int? StaffId { get; set; }
        public int? AppointmentId { get; set; }

        [Required]
        public string Opportunities { get; set; } = string.Empty;

        [Required]
        public string Homework { get; set; } = string.Empty;

        [MaxLength(500)]
        [Required]
        public string Signature { get; set; } = string.Empty;

        [Required]
        public bool IsInformedConsent { get; set; }

        [Required]
        public bool IsPatientInfromedToCall { get; set; }

        [Required]
        public bool IsPatientInfromedToPsychiatric { get; set; }

        [ForeignKey("ProgressNotes_ProgressNotesId")]
        public int? ProgressNotesId { get; set; }
        public string Note { get; set; }
        public string CoSignature { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
        public ProgressNotes ProgressNotes_ProgressNotesId { get; set; }
    }
}
