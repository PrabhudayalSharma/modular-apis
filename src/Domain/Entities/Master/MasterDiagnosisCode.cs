using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterDiagnosisCode", Schema = "mst")]
    public class MasterDiagnosisCode : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DiagnosisCodeId { get; set; }

        [MaxLength(50)]
        [Required]
        public string DiagnosisCode { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
