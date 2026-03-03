using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("Others", Schema = "pat")]
    public class Others : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OtherPreviousPsychotropicMedicationId { get; set; }

        [ForeignKey("PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId")]
        [Required]
        public int PreviousPsychotropicMedicationMasterId { get; set; }
        public string OtherOne { get; set; }
        public string OtherTwo { get; set; }
        public string OtherThree { get; set; }

        public PreviousPsychotropicMedicationMaster PreviousPsychotropicMedicationMaster_PreviousPsychotropicMedicationMasterId { get; set; }
    }
}
