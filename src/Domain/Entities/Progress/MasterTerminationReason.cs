using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("MasterTerminationReason", Schema = "prog")]
    public class MasterTerminationReason : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TerminationReasonId { get; set; }

        [MaxLength(50)]
        [Required]
        public string TerminationReasonName { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
