using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("MedicationOrAssistedTreatments", Schema = "pat")]
    public class MedicationOrAssistedTreatments : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MedicationOrAssistedTreatmentsId { get; set; }

        [ForeignKey("PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId")]
        [Required]
        public int PreviousPsychotropicMedicationMasterId { get; set; }

        [Required]
        public bool Antabuse { get; set; }

        [Required]
        public bool Campral { get; set; }

        [Required]
        public bool Chantix { get; set; }

        [Required]
        public bool SuboxoneOrSubutex { get; set; }

        [Required]
        public bool Methadose { get; set; }

        [Required]
        public bool VivitrolOrRevia { get; set; }

        public PreviousPsychotropicMedicationMaster PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId { get; set; }
    }
}
