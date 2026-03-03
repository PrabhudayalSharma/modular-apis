using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("OtherSubstancesAbuseHistory", Schema = "pat")]
    public class OtherSubstancesAbuseHistory : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OtherSubstancesAbuseHistoryId { get; set; }

        [ForeignKey("SubstanceAbuseHistory_SubstanceAbuseHistoryId")]
        [Required]
        public int SubstanceAbuseHistoryId { get; set; }

        [Required]
        public string YearUsed { get; set; } = string.Empty;

        [Required]
        public string HighestUsed { get; set; } = string.Empty;

        [Required]
        public string CurrentUsed { get; set; } = string.Empty;

        [Required]
        public string HistoryOfDetox { get; set; } = string.Empty;

        [Required]
        public string LegalConsequences { get; set; } = string.Empty;

        public SubstanceAbuseHistory SubstanceAbuseHistory_SubstanceAbuseHistoryId { get; set; }
    }
}
