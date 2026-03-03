using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("ProgressNotesLog", Schema = "prog")]
    public class ProgressNotesLog : AuditableEntity
    {

        [Required]
        public int ProgressNotesLogId { get; set; }

        [Required]
        public int ProgressNotesId { get; set; }

        [MaxLength(100)]
        [Required]
        public string ProgressNotesTitle { get; set; } = string.Empty;

        [MaxLength(100)]
        [Required]
        public string ProgressNotesDescription { get; set; } = string.Empty;

        [Required]
        public int ProgressNoteTypeId { get; set; }

        [Required]
        public int ClientId { get; set; }
        public int? ProviderId { get; set; }

        [MaxLength(50)]
        public string CPTCode { get; set; }

        [MaxLength(50)]
        [Required]
        public string Status { get; set; } = string.Empty;
        public int? AppointmentId { get; set; }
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
    }
}
