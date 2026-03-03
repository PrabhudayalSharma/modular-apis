using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("ProgressNoteAllergy", Schema = "prog")]
    public class ProgressNoteAllergy : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProgressNoteAllergyId { get; set; }
        public int? AssessmentId { get; set; }

        [MaxLength(200)]
        [Required]
        public string AllergyName { get; set; } = string.Empty;

        [Required]
        public int AllergyReactionId { get; set; }

        [Required]
        public int statusId { get; set; }
        public int? ClientId { get; set; }
    }
}
