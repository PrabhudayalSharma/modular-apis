using Domain.Common;
using Domain.Entities.Patient;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("TreatmentPlan", Schema = "prog")]
    public class TreatmentPlan : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TreatmentPlanId { get; set; }
        public int? OrganizationId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }
        public int? StaffId { get; set; }

        [Required]
        public int AppointmentId { get; set; }
        public DateTime? DateInitated { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? NextReview { get; set; }
        public DateTime? DateClosed { get; set; }
        public int? ReasonClosed { get; set; }

        [Required]
        public string Comments { get; set; } = string.Empty;

        [MaxLength(500)]
        [Required]
        public string Signature { get; set; } = string.Empty;

        [Required]
        public int ProgressNotesId { get; set; }
        public int? Months { get; set; }
        public string CoSignature { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
