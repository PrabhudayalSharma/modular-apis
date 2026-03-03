using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Support
{
    [Table("SupportTicketActivity", Schema = "spt")]
    public class SupportTicketActivity : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SupportTicketActivityId { get; set; }
        public int? SupportTicketId { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;
    }
}
