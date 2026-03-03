using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterScreenPermission", Schema = "mst")]
    public class MasterScreenPermission : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ScreenId { get; set; }

        [Required]
        public int ModuleId { get; set; }

        [Required]
        public int RoleId { get; set; }

        [MaxLength(50)]
        [Required]
        public string ScreenName { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string ScreenIcon { get; set; } = string.Empty;

        [Required]
        public int DisplayOrder { get; set; }

        [MaxLength(50)]
        [Required]
        public string NavigationLink { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
