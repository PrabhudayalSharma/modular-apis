using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("PreviousPsychotropicMedicationMaster", Schema = "pat")]
    public class PreviousPsychotropicMedicationMaster : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PreviousPsychotropicMedicationMasterId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }
        public bool? DeniesPsychotropicMedication { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
