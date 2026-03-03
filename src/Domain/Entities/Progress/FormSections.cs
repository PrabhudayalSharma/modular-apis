using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("FormSections", Schema = "prog")]
    public class FormSections : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FormSectionsId { get; set; }
        public int? ParentSectionID { get; set; }

        [MaxLength(100)]
        [Required]
        public string SectionCode { get; set; } = string.Empty;

        [MaxLength(255)]
        [Required]
        public string SectionName { get; set; } = string.Empty;
        public string SectionField { get; set; }
    }
}
