using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("MoodStabilizersAntipsychotics", Schema = "pat")]
    public class MoodStabilizersAntipsychotics : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MoodStabilizersAntipsychoticsId { get; set; }

        [ForeignKey("PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId")]
        [Required]
        public int PreviousPsychotropicMedicationMasterId { get; set; }

        [Required]
        public bool Abilify { get; set; }

        [Required]
        public bool Caplyta { get; set; }

        [Required]
        public bool Clozaril { get; set; }

        [Required]
        public bool Fanapt { get; set; }

        [Required]
        public bool Geodon { get; set; }

        [Required]
        public bool Haldol { get; set; }

        [Required]
        public bool Invega { get; set; }

        [Required]
        public bool Latuda { get; set; }

        [Required]
        public bool Loxitane { get; set; }

        [Required]
        public bool Mellaril { get; set; }

        [Required]
        public bool Moban { get; set; }

        [Required]
        public bool Navane { get; set; }

        [Required]
        public bool Prolixin { get; set; }

        [Required]
        public bool Rexulti { get; set; }

        [Required]
        public bool Risperdal { get; set; }

        [Required]
        public bool Saphris { get; set; }

        [Required]
        public bool Seroquel { get; set; }

        [Required]
        public bool Stelazine { get; set; }

        [Required]
        public bool Thorazine { get; set; }

        [Required]
        public bool Trilafon { get; set; }

        [Required]
        public bool Vraylar { get; set; }

        [Required]
        public bool Zyprexa { get; set; }

        public PreviousPsychotropicMedicationMaster PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId { get; set; }
    }
}
