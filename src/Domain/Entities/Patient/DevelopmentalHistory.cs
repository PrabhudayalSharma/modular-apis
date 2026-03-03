using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Patient
{
    [Table("DevelopmentalHistory", Schema = "pat")]
    public class DevelopmentalHistory : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DevelopmentalHistoryId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        [Required]
        public string BoarnAndRaised { get; set; } = string.Empty;

        [Required]
        public string WhoRaised { get; set; } = string.Empty;

        [Required]
        public string ComplicationAtBirth { get; set; } = string.Empty;

        [Required]
        public string MilestoneDelays { get; set; } = string.Empty;

        [Required]
        public string NumberOfSibling { get; set; } = string.Empty;

        [Required]
        public string Birthplace { get; set; } = string.Empty;
        public int? ProgressNoteId { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
