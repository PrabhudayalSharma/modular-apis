using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("MoodStabilizersOrAnticonvulsants", Schema = "pat")]
    public class MoodStabilizersOrAnticonvulsants : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MoodStabilizersOrAnticonvulsantsId { get; set; }

        [ForeignKey("PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId")]
        [Required]
        public int PreviousPsychotropicMedicationMasterId { get; set; }

        [Required]
        public bool Depakote { get; set; }

        [Required]
        public bool Lamictal { get; set; }

        [Required]
        public bool Lithium { get; set; }

        [Required]
        public bool Neurontin { get; set; }

        [Required]
        public bool Topamax { get; set; }

        [Required]
        public bool Trileptal { get; set; }

        public PreviousPsychotropicMedicationMaster PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId { get; set; }
    }
}
