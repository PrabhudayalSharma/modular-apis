using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterPayRollgroups", Schema = "mst")]
    public class MasterPayRollgroups : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PayRollGroupID { get; set; }

        [MaxLength(50)]
        [Required]
        public string PayRollGroupName { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
