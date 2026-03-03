using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("TranquilizersOrAntiAnxietyAgents", Schema = "pat")]
    public class TranquilizersOrAntiAnxietyAgents : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TranquilizersOrAntiAnxietyAgentsId { get; set; }

        [ForeignKey("PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId")]
        [Required]
        public int PreviousPsychotropicMedicationMasterId { get; set; }

        [Required]
        public bool Ativan { get; set; }

        [Required]
        public bool Buspar { get; set; }

        [Required]
        public bool Catapres { get; set; }

        [Required]
        public bool Halcion { get; set; }

        [Required]
        public bool Inderal { get; set; }

        [Required]
        public bool Klonopin { get; set; }

        [Required]
        public bool Librium { get; set; }

        [Required]
        public bool Serax { get; set; }

        [Required]
        public bool Tenormin { get; set; }

        [Required]
        public bool Tranxene { get; set; }

        [Required]
        public bool Valium { get; set; }

        [Required]
        public bool Vistaril { get; set; }

        [Required]
        public bool Xanax { get; set; }

        public PreviousPsychotropicMedicationMaster PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId { get; set; }
    }
}
