using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("AuditlogInfo", Schema = "org")]
    public class AuditlogInfo : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AuditLogId { get; set; }

        [Required]
        public int OrganizationId { get; set; }

        [MaxLength(100)]
        [Required]
        public string Screen { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public string AccessToken { get; set; } = string.Empty;

        [MaxLength(500)]
        [Required]
        public string ErrorMessage { get; set; } = string.Empty;
    }
}
