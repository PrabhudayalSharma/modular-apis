using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Common
{
    [Table("MessageDocuments", Schema = "dbo")]
    public class MessageDocuments : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [ForeignKey("Message_MessageID")]
        [Required]
        public int MessageID { get; set; }

        [MaxLength(200)]
        [Required]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        [Required]
        public string DocUrl { get; set; } = string.Empty;

        public Message Message_MessageID { get; set; }
    }
}
