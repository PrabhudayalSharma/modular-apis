using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("Sedatives", Schema = "pat")]
    public class Sedatives : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SedativesId { get; set; }

        [ForeignKey("PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId")]
        [Required]
        public int PreviousPsychotropicMedicationMasterId { get; set; }

        [Required]
        public bool Ambien { get; set; }

        [Required]
        public bool Belsomra { get; set; }

        [Required]
        public bool Dayvigo { get; set; }

        [Required]
        public bool Desyrel { get; set; }

        [Required]
        public bool Lunesta { get; set; }

        [Required]
        public bool Quviviq { get; set; }

        [Required]
        public bool Restoril { get; set; }

        [Required]
        public bool Rozerem { get; set; }

        [Required]
        public bool Sonata { get; set; }

        public PreviousPsychotropicMedicationMaster PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId { get; set; }
    }
}
