using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("Roles", Schema = "org")]
    public class Roles : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RoleId { get; set; }

        [MaxLength(100)]
        [Required]
        public string RoleName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string CodeKey { get; set; }
        public bool? IsSystem { get; set; }
    }
}
