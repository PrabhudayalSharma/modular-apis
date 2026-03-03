using Domain.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Common
{
    [Table("MessageRecepient", Schema = "dbo")]
    public class MessageRecepient : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public DateTime MessageDate { get; set; }

        [Required]
        public bool Unread { get; set; }

        [ForeignKey("Message_MessageId")]
        [Required]
        public int MessageId { get; set; }

        [Required]
        public int ToUserID { get; set; }

        [Required]
        public bool IsFavourite { get; set; }

        [Required]
        public int CreatedByUserType { get; set; }

        [Required]
        public int ToUserType { get; set; }

        public Message Message_MessageId { get; set; }
    }
}
