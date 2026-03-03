using Domain.Common;
using Domain.Entities.Organization;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("ClientAppointmentHistory", Schema = "pat")]
    public class ClientAppointmentHistory : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AppointmentHistoryId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        [ForeignKey("OrgMemberInfo_OrgMemberId")]
        [Required]
        public int OrgMemberId { get; set; }

        [ForeignKey("ClientAppointments_AppointmentId")]
        public int? AppointmentId { get; set; }
        public int? StatusId { get; set; }

        [Required]
        public string StatusName { get; set; } = string.Empty;

        [Required]
        public string Reason { get; set; } = string.Empty;
        public decimal? RescheduleCharge { get; set; }

        [Required]
        public string EndTime { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }

        [Required]
        public string StartTime { get; set; } = string.Empty;

        public ClientAppointments ClientAppointments_AppointmentId { get; set; }
        public ClientInfo ClientInfo_ClientId { get; set; }
        public OrgMemberInfo OrgMemberInfo_OrgMemberId { get; set; }
    }
}
