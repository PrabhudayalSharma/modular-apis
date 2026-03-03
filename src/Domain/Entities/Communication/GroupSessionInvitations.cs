using Domain.Common;
using Domain.Entities.Organization;
using Domain.Entities.Patient;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Communication
{
    [Table("GroupSessionInvitations", Schema = "cms")]
    public class GroupSessionInvitations : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SessionInvitationId { get; set; }

        [ForeignKey("GroupSessions_SessionId")]
        [Required]
        public int SessionId { get; set; }

        [ForeignKey("ClientAppointments_AppointmentId")]
        public int? AppointmentId { get; set; }

        [ForeignKey("User_UserId")]
        public int? UserId { get; set; }
        public Guid? InvitaionId { get; set; }
        public int? OrganizationId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        public int? ClientId { get; set; }

        public ClientAppointments ClientAppointments_AppointmentId { get; set; }
        public ClientInfo ClientInfo_ClientId { get; set; }
        public GroupSessions GroupSessions_SessionId { get; set; }
        public User User_UserId { get; set; }
    }
}
