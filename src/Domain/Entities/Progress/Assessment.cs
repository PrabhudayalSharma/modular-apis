using Domain.Common;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("Assessment", Schema = "prog")]
    public class Assessment : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AssessmentId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }
        public string DiagnosisNarative { get; set; }
        public bool? IsknownAllergies { get; set; }
        public bool? IsPsychotropicMedication { get; set; }
        public string MdNarrativeSummary { get; set; }

        [Required]
        public int ProgressNotesId { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
