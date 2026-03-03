using Domain.Common;
using Domain.Entities.Patient;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Communication
{
    [Table("MeetingDetails", Schema = "cms")]
    public class MeetingDetails : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MeetingId { get; set; }

        [ForeignKey("ClientAppointments_AppointmentId")]
        [Required]
        public int AppointmentId { get; set; }

        [MaxLength(450)]
        [Required]
        public string MeetingName { get; set; } = string.Empty;
        public TimeSpan? MeetingDuration { get; set; }
        public DateTime? MeetingStartTime { get; set; }
        public int? MeetingStatus { get; set; }
        public string email { get; set; }

        public ClientAppointments ClientAppointments_AppointmentId { get; set; }
    }
}
