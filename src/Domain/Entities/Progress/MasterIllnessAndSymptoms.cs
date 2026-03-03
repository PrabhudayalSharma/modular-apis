using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("MasterIllnessAndSymptoms", Schema = "prog")]
    public class MasterIllnessAndSymptoms : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IllnessAndSymptomsId { get; set; }

        [Required]
        public string IllnessType { get; set; } = string.Empty;

        [Required]
        public string Symptoms { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
