using Domain.Common;
using Domain.Entities.Organization;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Communication
{
    [Table("ChatRoomMessage", Schema = "cms")]
    public class ChatRoomMessage : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MessageId { get; set; }

        [ForeignKey("ChatRoom_RoomId")]
        [Required]
        public int RoomId { get; set; }

        [ForeignKey("User_FromUserId")]
        [Required]
        public int FromUserId { get; set; }

        [Required]
        public string RoomMessage { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
        public bool? IsMessage { get; set; }
        public bool? IsRecording { get; set; }
        public bool? IsFile { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }

        [Required]
        public DateTime MessageDate { get; set; }

        [MaxLength(100)]
        public string Guid { get; set; }

        public User User_FromUserId { get; set; }
        public ChatRoom ChatRoom_RoomId { get; set; }
    }
}
