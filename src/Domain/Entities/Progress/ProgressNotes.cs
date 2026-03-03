using Domain.Common;
using Domain.Entities.Organization;
using Domain.Entities.Patient;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("ProgressNotes", Schema = "prog")]
    public class ProgressNotes : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProgressNotesId { get; set; }

        [MaxLength(100)]
        [Required]
        public string ProgressNotesTitle { get; set; } = string.Empty;

        [MaxLength(100)]
        [Required]
        public string ProgressNotesDescription { get; set; } = string.Empty;

        [Required]
        public int ProgressNoteTypeId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        [ForeignKey("OrgMemberInfo_ProviderId")]
        public int? ProviderId { get; set; }

        [MaxLength(50)]
        public string CPTCode { get; set; }

        [MaxLength(50)]
        [Required]
        public string Status { get; set; } = string.Empty;

        [ForeignKey("ClientAppointments_AppointmentId")]
        public int? AppointmentId { get; set; }

        [ForeignKey("RecurringAppointment_RecurringAppointmentId")]
        public int? RecurringAppointmentId { get; set; }
        public DateTime? AppointmentDate { get; set; }
        public string FileUrl { get; set; }
        public int? OrganizationId { get; set; }
        public DateTime? SignOn { get; set; }
        public int? RevisitId { get; set; }
        public int? CoProviderId { get; set; }
        public DateTime? CoSignOn { get; set; }

        [Required]
        public bool IsCoSign { get; set; }
        public string RejectionReason { get; set; }
        public int? SignByType { get; set; }
        public int? VersionId { get; set; }

        public ClientAppointments ClientAppointments_AppointmentId { get; set; }
        public ClientInfo ClientInfo_ClientId { get; set; }
        public OrgMemberInfo OrgMemberInfo_ProviderId { get; set; }
        public RecurringAppointment RecurringAppointment_RecurringAppointmentId { get; set; }
    }
}
