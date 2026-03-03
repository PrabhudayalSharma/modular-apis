using Domain.Common;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("PsychiatricProgressNote", Schema = "prog")]
    public class PsychiatricProgressNote : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PsychiatricProgressNoteId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }
        public int? OrganizationId { get; set; }
        public int? StaffId { get; set; }
        public int? AppointmentId { get; set; }
        public string ChiefComplaint { get; set; }
        public string HistoryOfPresentIlliness { get; set; }
        public string UpdatesToHistory { get; set; }
        public int? PsychotherapyId { get; set; }
        public int? ModalityId { get; set; }
        public string Goal { get; set; }
        public string Focus { get; set; }

        [Required]
        public bool InformedConcent { get; set; }

        [Required]
        public bool ClientAdvisedToCall { get; set; }

        [Required]
        public bool ClientAdvisedToAdhere { get; set; }

        [MaxLength(500)]
        [Required]
        public string Signature { get; set; } = string.Empty;

        [ForeignKey("ProgressNotes_ProgressNotesId")]
        public int? ProgressNotesId { get; set; }
        public string ClientAdvised { get; set; }
        public bool? DeniesUpdatesToHistory { get; set; }
        public string Note { get; set; }
        public string CoSignature { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
        public ProgressNotes ProgressNotes_ProgressNotesId { get; set; }
    }
}
