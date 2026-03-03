using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Common
{
    [Table("Message", Schema = "dbo")]
    public class Message : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public DateTime MessageDate { get; set; }

        [MaxLength(1500)]
        [Required]
        public string Subject { get; set; } = string.Empty;

        [Required]
        public string Text { get; set; } = string.Empty;

        [Required]
        public int FromUserID { get; set; }

        [Required]
        public int FromUserType { get; set; }

        [Required]
        public int UserType { get; set; }

        [Required]
        public bool IsFavourite { get; set; }

        [Required]
        public int OrganizationId { get; set; }
        public int? ParentMessageId { get; set; }

        [ForeignKey("Message_MessageID1")]
        public int? MessageID1 { get; set; }
        [MaxLength(100)]
        public string Guid { get; set; }

        public Message Message_MessageID1 { get; set; }
    }
}
