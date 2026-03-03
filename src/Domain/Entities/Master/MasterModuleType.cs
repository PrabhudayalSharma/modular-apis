using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterModuleType", Schema = "mst")]
    public class MasterModuleType : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ModuleId { get; set; }

        [MaxLength(50)]
        [Required]
        public string ModuleName { get; set; } = string.Empty;

        [Required]
        public int RoleId { get; set; }

        [Required]
        public int DisplayOrder { get; set; }

        [Required]
        public string ModuleIcon { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string NavigationLink { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
        public bool? isMenu { get; set; }
    }
}
