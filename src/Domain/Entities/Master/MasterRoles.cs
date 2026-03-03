using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterRoles", Schema = "mst")]
    public class MasterRoles : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RoleId { get; set; }

        [MaxLength(50)]
        public string RoleName { get; set; }

        [Required]
        public int TypeId { get; set; }
        public int? OrganizationId { get; set; }
    }
}
