using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("MasterDiagnosisPlan", Schema = "prog")]
    public class MasterDiagnosisPlan : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DiagnosisPlanId { get; set; }

        [MaxLength(50)]
        [Required]
        public string DiagnosisPlanName { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
