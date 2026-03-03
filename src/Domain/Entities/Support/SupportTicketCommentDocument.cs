using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Support
{
    [Table("SupportTicketCommentDocument", Schema = "spt")]
    public class SupportTicketCommentDocument : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SupportTicketCommentDocumentId { get; set; }
        public int? SupportTicketId { get; set; }
        public int? SupportTicketCommentsId { get; set; }

        [Required]
        public string DocumentName { get; set; } = string.Empty;

        [Required]
        public string TicketCommentDocumentUrl { get; set; } = string.Empty;
    }
}
