using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("MedicalHistory", Schema = "pat")]
    public class MedicalHistory : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MedicalHistoryId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }
        public string MedicalCondition { get; set; }
        public string PastSurgeries { get; set; }
        public string CurrentMedication { get; set; }
        public string MediciationAllergies { get; set; }
        public string PrimaryCareProvider { get; set; }

        [Required]
        public bool IsContactThem { get; set; }
        public string PCPPhoneNumber { get; set; }
        public int? Pregnant { get; set; }
        public int? Breastfeeding { get; set; }
        public string NarrativeSummary { get; set; }

        [Required]
        public string OTCsSupplemets { get; set; } = string.Empty;

        [Required]
        public string OtherTreatingSpecialities { get; set; } = string.Empty;

        [Required]
        public string ResolvedDiagnosis { get; set; } = string.Empty;
        public int? ProgressNoteId { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
