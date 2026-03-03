using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("Interventions", Schema = "prog")]
    public class Interventions : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int InterventionsId { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Required]
        public string InterventionData { get; set; } = string.Empty;

        [Required]
        public string NarrativeSummary { get; set; } = string.Empty;

        [Required]
        public int ProgressNotesId { get; set; }
    }
}
