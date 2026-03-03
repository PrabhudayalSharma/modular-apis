using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("SuicidePreventionSection", Schema = "prog")]
    public class SuicidePreventionSection : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SuicidePreventionSectionId { get; set; }

        [MaxLength(50)]
        [Required]
        public string SectionCode { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string SectionName { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string SectionFields { get; set; } = string.Empty;
    }
}
