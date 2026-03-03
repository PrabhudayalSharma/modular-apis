using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("MasterPsychotherapy", Schema = "prog")]
    public class MasterPsychotherapy : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MasterPsychotherapyId { get; set; }

        [MaxLength(100)]
        [Required]
        public string Name { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
