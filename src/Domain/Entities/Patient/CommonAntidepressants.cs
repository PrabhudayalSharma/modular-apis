using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("CommonAntidepressants", Schema = "pat")]
    public class CommonAntidepressants : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CommonAntidepressantsId { get; set; }

        [ForeignKey("PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId")]
        [Required]
        public int PreviousPsychotropicMedicationMasterId { get; set; }

        [Required]
        public bool Celexa { get; set; }

        [Required]
        public bool Cymbalta { get; set; }

        [Required]
        public bool Effexor { get; set; }

        [Required]
        public bool Fetzima { get; set; }

        [Required]
        public bool Lexapro { get; set; }

        [Required]
        public bool Luvox { get; set; }

        [Required]
        public bool Paxil { get; set; }

        [Required]
        public bool Pristiq { get; set; }

        [Required]
        public bool Prozac { get; set; }

        [Required]
        public bool Remeron { get; set; }

        [Required]
        public bool Serzone { get; set; }

        [Required]
        public bool Trintellix { get; set; }

        [Required]
        public bool Viibryd { get; set; }

        [Required]
        public bool Wellbutrin { get; set; }

        [Required]
        public bool Zoloft { get; set; }

        public PreviousPsychotropicMedicationMaster PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId { get; set; }
    }
}
