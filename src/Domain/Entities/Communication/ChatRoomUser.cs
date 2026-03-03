using Domain.Common;
using Domain.Entities.Organization;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Communication
{
    [Table("ChatRoomUser", Schema = "cms")]
    public class ChatRoomUser : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ChatRoomUserId { get; set; }

        [ForeignKey("ChatRoom_RoomId")]
        [Required]
        public int RoomId { get; set; }

        [ForeignKey("User_ChatUserId")]
        [Required]
        public int ChatUserId { get; set; }
        public int? OrganizationId { get; set; }

        public User User_ChatUserId { get; set; }
        public ChatRoom ChatRoom_RoomId { get; set; }
    }
}
