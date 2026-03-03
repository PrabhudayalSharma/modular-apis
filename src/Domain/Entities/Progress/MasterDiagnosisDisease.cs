using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("MasterDiagnosisDisease", Schema = "prog")]
    public class MasterDiagnosisDisease : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DiagnosisDiseaseId { get; set; }

        [MaxLength(50)]
        [Required]
        public string DiagnosisDiseaseName { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
