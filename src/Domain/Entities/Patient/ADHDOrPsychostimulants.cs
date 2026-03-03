using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("ADHDOrPsychostimulants", Schema = "pat")]
    public class ADHDOrPsychostimulants : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ADHDOrPsychostimulantsId { get; set; }

        [ForeignKey("PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId")]
        [Required]
        public int PreviousPsychotropicMedicationMasterId { get; set; }

        [Required]
        public bool Adderall { get; set; }

        [Required]
        public bool ConcertaOrMetadate { get; set; }

        [Required]
        public bool Dexedrine { get; set; }

        [Required]
        public bool Focalin { get; set; }

        [Required]
        public bool IntunivOrTenex { get; set; }

        [Required]
        public bool Nuvigil { get; set; }

        [Required]
        public bool Provigil { get; set; }

        [Required]
        public bool Qelbree { get; set; }

        [Required]
        public bool Ritalin { get; set; }

        [Required]
        public bool Strattera { get; set; }

        [Required]
        public bool Vyvanse { get; set; }

        public PreviousPsychotropicMedicationMaster PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId { get; set; }
    }
}
