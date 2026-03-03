using Domain.Common;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("MiscellaneousNote", Schema = "prog")]
    public class MiscellaneousNote : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MiscellaneousNoteId { get; set; }
        public int? OrganizationId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }
        public int? StaffId { get; set; }
        public int? AppointmentId { get; set; }

        [Required]
        public string Opportunities { get; set; } = string.Empty;
        public int? MentalStatusExaminationId { get; set; }
        public int? AssessmentId { get; set; }
        public int? SuicideAndPreventionId { get; set; }

        [Required]
        public bool InformedConcent { get; set; }

        [Required]
        public bool ClientAdvisedToCall { get; set; }

        [Required]
        public bool ClientAdvisedToAdhere { get; set; }

        [Required]
        public string Signature { get; set; } = string.Empty;

        [Required]
        public int ProgressNotesId { get; set; }
        public string Note { get; set; }
        public string CoSignature { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
