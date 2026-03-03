using Domain.Common;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("PsychiatricEvaluationTable", Schema = "prog")]
    public class PsychiatricEvaluationTable : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PsychiatricEvaluationId { get; set; }

        [Required]
        public string ChiefComplaint { get; set; } = string.Empty;

        [Required]
        public bool isInformedConsent { get; set; }

        [Required]
        public bool isPatientInfromedTocall { get; set; }

        [Required]
        public bool isPatientInfromedToPsychiatric { get; set; }

        [Required]
        public string ClientAdvised { get; set; } = string.Empty;

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        [Required]
        public string Signature { get; set; } = string.Empty;

        [ForeignKey("ProgressNotes_ProgressNotesId")]
        public int? ProgressNotesId { get; set; }
        public string Focus { get; set; }
        public string Goal { get; set; }
        public int? ModalityId { get; set; }
        public int? PsychotherapyId { get; set; }
        public string Note { get; set; }
        public string CoSignature { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
        public ProgressNotes ProgressNotes_ProgressNotesId { get; set; }
    }
}
