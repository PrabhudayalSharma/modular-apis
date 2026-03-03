using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("MasterDiagnosisStatus", Schema = "prog")]
    public class MasterDiagnosisStatus : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DiagnosisStatusId { get; set; }

        [MaxLength(50)]
        [Required]
        public string DiagnosisStatusName { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
