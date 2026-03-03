using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Support
{
    [Table("SupportTicketComments", Schema = "spt")]
    public class SupportTicketComments : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SupportTicketCommentsId { get; set; }
        public int? SupportTicketId { get; set; }

        [Required]
        public int SuperAdminLoginId { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;
    }
}
