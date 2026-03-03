using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("CognitiveEnhancers", Schema = "pat")]
    public class CognitiveEnhancers : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CognitiveEnhancersId { get; set; }

        [ForeignKey("PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId")]
        [Required]
        public int PreviousPsychotropicMedicationMasterId { get; set; }

        [Required]
        public bool Aricept { get; set; }

        [Required]
        public bool Axona { get; set; }

        [Required]
        public bool Exelon { get; set; }

        [Required]
        public bool Namenda { get; set; }

        [Required]
        public bool Razadyne { get; set; }

        public PreviousPsychotropicMedicationMaster PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId { get; set; }
    }
}
