using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("LessCommonAntidepressants", Schema = "pat")]
    public class LessCommonAntidepressants : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LessCommonAntidepressantsId { get; set; }

        [ForeignKey("PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId")]
        [Required]
        public int PreviousPsychotropicMedicationMasterId { get; set; }

        [Required]
        public bool Anafranil { get; set; }

        [Required]
        public bool Elavil { get; set; }

        [Required]
        public bool Emsam { get; set; }

        [Required]
        public bool Ludiomil { get; set; }

        [Required]
        public bool Marpan { get; set; }

        [Required]
        public bool Nardi { get; set; }

        [Required]
        public bool Norpramin { get; set; }

        [Required]
        public bool Pamelor { get; set; }

        [Required]
        public bool Parnate { get; set; }

        [Required]
        public bool Spravato { get; set; }

        [Required]
        public bool Sinequan { get; set; }

        [Required]
        public bool Tofranil { get; set; }

        public PreviousPsychotropicMedicationMaster PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId { get; set; }
    }
}
