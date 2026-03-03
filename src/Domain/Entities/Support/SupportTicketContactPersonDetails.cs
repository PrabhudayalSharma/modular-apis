using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Support
{
    [Table("SupportTicketContactPersonDetails", Schema = "spt")]
    public class SupportTicketContactPersonDetails : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SupportTicketContactPersonDetailsId { get; set; }

        [Required]
        public int SupportTicketId { get; set; }

        [Required]
        public string ContactPersonName { get; set; } = string.Empty;

        [Required]
        public string ContactPersonEmail { get; set; } = string.Empty;

        [Required]
        public string ContactPersonPhone { get; set; } = string.Empty;
    }
}
