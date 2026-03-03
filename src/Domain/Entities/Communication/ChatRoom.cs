using Domain.Common;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Communication
{
    [Table("ChatRoom", Schema = "cms")]
    public class ChatRoom : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ChatRoomId { get; set; }

        [Required]
        public string RoomName { get; set; } = string.Empty;

        [ForeignKey("ClientAppointments_AppointmentId")]
        public int? AppointmentId { get; set; }
        public int? OrganizationId { get; set; }

        public ClientAppointments ClientAppointments_AppointmentId { get; set; }
    }
}
