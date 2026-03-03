using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("TreatmentGoal", Schema = "prog")]
    public class TreatmentGoal : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TreatmentId { get; set; }

        [MaxLength(50)]
        [Required]
        public string TreatmentGoalSet { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string Interventions { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string progressEvaluation { get; set; } = string.Empty;
        public int? ClientId { get; set; }
        public int? OrgMemberId { get; set; }

        [ForeignKey("ProgressNotes_ProgressNoteId")]
        public int? ProgressNoteId { get; set; }

        public ProgressNotes ProgressNotes_ProgressNoteId { get; set; }
    }
}
