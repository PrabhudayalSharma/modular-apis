using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("HistoryOfAbuse", Schema = "pat")]
    public class HistoryOfAbuse : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int HistoryOfAbuseId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        [Required]
        public string PhysicalAbuse { get; set; } = string.Empty;

        [Required]
        public string EmotionalAbuseWhoRaised { get; set; } = string.Empty;

        [Required]
        public string SexualAbuse { get; set; } = string.Empty;

        [Required]
        public string OtherAbuse { get; set; } = string.Empty;
        public int? ProgressNoteId { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
