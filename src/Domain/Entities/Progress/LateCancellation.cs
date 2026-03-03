using Domain.Common;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("LateCancellation", Schema = "prog")]
    public class LateCancellation : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LateCancellationId { get; set; }
        public int? OrganizationId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        [Required]
        public int StaffId { get; set; }

        [Required]
        public int AppointmentId { get; set; }

        [Required]
        public int ReasonId { get; set; }

        [MaxLength(200)]
        [Required]
        public string Notice { get; set; } = string.Empty;

        [Required]
        public string Narrative { get; set; } = string.Empty;
        public int? AssesmentId { get; set; }

        [Required]
        public int AssessmentId { get; set; }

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
