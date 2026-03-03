using Domain.Common;
using Domain.Entities.Patient;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("TelephoneEncounterNote", Schema = "prog")]
    public class TelephoneEncounterNote : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TelephoneEncounterNoteId { get; set; }
        public int? OrganizationId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }
        public int? StaffId { get; set; }
        public int? AppointmentId { get; set; }
        public DateTime? Date { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        [Required]
        public string PatientDetails { get; set; } = string.Empty;
        public int? AssessmentId { get; set; }

        [Required]
        public bool InformedConcent { get; set; }

        [Required]
        public bool ClientAdvisedToCall { get; set; }

        [Required]
        public bool ClientAdvisedToAdhere { get; set; }

        [MaxLength(500)]
        [Required]
        public string Signature { get; set; } = string.Empty;

        [ForeignKey("ProgressNotes_ProgressNotesId")]
        public int? ProgressNotesId { get; set; }
        public string Note { get; set; }
        public string CoSignature { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
        public ProgressNotes ProgressNotes_ProgressNotesId { get; set; }
    }
}
