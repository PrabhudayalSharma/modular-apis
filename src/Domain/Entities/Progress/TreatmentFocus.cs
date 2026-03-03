using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("TreatmentFocus", Schema = "prog")]
    public class TreatmentFocus : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TreatmentFocusId { get; set; }

        [MaxLength(450)]
        [Required]
        public string Focus { get; set; } = string.Empty;

        [MaxLength(450)]
        [Required]
        public string Goals { get; set; } = string.Empty;

        [MaxLength(450)]
        [Required]
        public string Strengths { get; set; } = string.Empty;

        [MaxLength(450)]
        [Required]
        public string Interventions { get; set; } = string.Empty;

        [MaxLength(450)]
        [Required]
        public string ClientComments { get; set; } = string.Empty;
        public int? ClientId { get; set; }
        public int? OrgMemberId { get; set; }

        [ForeignKey("ProgressNotes_ProgressNoteId")]
        public int? ProgressNoteId { get; set; }

        public ProgressNotes ProgressNotes_ProgressNoteId { get; set; }
    }
}
