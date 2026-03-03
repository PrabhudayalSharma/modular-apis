using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("EmergencyContactNotification", Schema = "pat")]
    public class EmergencyContactNotification : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EmargencyContactNotificationId { get; set; }

        [Required]
        public int ClientEmergencyContactsId { get; set; }

        [Required]
        public bool EmailNotification { get; set; }

        [Required]
        public bool TextNotification { get; set; }

        [Required]
        public bool VoiceCallNotification { get; set; }
    }
}
