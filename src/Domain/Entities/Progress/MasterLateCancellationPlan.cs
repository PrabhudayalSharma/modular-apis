using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("MasterLateCancellationPlan", Schema = "prog")]
    public class MasterLateCancellationPlan : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PlanId { get; set; }

        [MaxLength(50)]
        [Required]
        public string PlanName { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
