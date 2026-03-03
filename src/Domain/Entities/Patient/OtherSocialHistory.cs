using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("OtherSocialHistory", Schema = "pat")]
    public class OtherSocialHistory : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OtherSocialHistoryId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        [Required]
        public string ReligiousPrefrence { get; set; } = string.Empty;

        [Required]
        public string LegalProblems { get; set; } = string.Empty;

        [Required]
        public string SignificantChange { get; set; } = string.Empty;

        [Required]
        public string OtherPatientInformaion { get; set; } = string.Empty;

        [Required]
        public string AccessToFirearms { get; set; } = string.Empty;
        public string NarrativeSummary { get; set; }

        [Required]
        public string Hobbies { get; set; } = string.Empty;
        public int? ProgressNoteId { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
