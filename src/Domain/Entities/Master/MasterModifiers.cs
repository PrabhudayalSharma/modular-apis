using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterModifiers", Schema = "mst")]
    public class MasterModifiers : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ModifierId { get; set; }

        [MaxLength(50)]
        [Required]
        public string ModifierName { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
