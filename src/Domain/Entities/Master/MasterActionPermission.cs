using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterActionPermission", Schema = "mst")]
    public class MasterActionPermission : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ActionId { get; set; }
        public int? ModuleId { get; set; }

        [Required]
        public int RoleId { get; set; }
        public int? ScreenId { get; set; }

        [MaxLength(50)]
        [Required]
        public string ActionName { get; set; } = string.Empty;

        [Required]
        public int DisplayOrder { get; set; }
        public int? OrganizationId { get; set; }
    }
}
