using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("Permissions", Schema = "org")]
    public class Permissions : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PermissionId { get; set; }

        [Required]
        public int OrganizationId { get; set; }

        [Required]
        public int RoleId { get; set; }
        public int? ModuleId { get; set; }
        public int? ScreenId { get; set; }
        public int? ActionId { get; set; }

        [Required]
        public bool Permission { get; set; }
        public bool? IsModuleAccess { get; set; }
        public bool? IsScreenAccess { get; set; }
    }
}
