using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Support
{
    [Table("SupportTicketDocument", Schema = "spt")]
    public class SupportTicketDocument : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SupportTicketDocumentId { get; set; }
        public int? SupportTicketId { get; set; }

        [Required]
        public string DocumentName { get; set; } = string.Empty;

        [Required]
        public string TicketDocumentUrl { get; set; } = string.Empty;
    }
}
