using Domain.Common;
using Domain.Entities.Patient;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("DischargeNote", Schema = "prog")]
    public class DischargeNote : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DischargeNoteId { get; set; }
        public int? OrganizationId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }
        public int? StaffId { get; set; }
        public int? AppointmentId { get; set; }

        [Required]
        public string ChiefComplaint { get; set; } = string.Empty;
        public DateTime? DischargeDate { get; set; }
        public int? TerminationReasonId { get; set; }

        [Required]
        public string TreatmentSummary { get; set; } = string.Empty;
        public int? AssessmentId { get; set; }

        [Required]
        public string Opportunities { get; set; } = string.Empty;

        [MaxLength(500)]
        [Required]
        public string Signature { get; set; } = string.Empty;

        [ForeignKey("ProgressNotes_ProgressNotesId")]
        public int? ProgressNotesId { get; set; }
        public string CoSignature { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
        public ProgressNotes ProgressNotes_ProgressNotesId { get; set; }
    }
}
