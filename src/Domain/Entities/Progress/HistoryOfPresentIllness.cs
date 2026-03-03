using Domain.Common;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("HistoryOfPresentIllness", Schema = "prog")]
    public class HistoryOfPresentIllness : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int HistoryOfPresentIllnessId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        [Required]
        public string SymptomData { get; set; } = string.Empty;

        [MaxLength(400)]
        public string IllnessType { get; set; }

        [Required]
        public string HistoryOfPresentIllnessText { get; set; } = string.Empty;

        [MaxLength(500)]
        [Required]
        public string PertinentNegatives { get; set; } = string.Empty;

        [Required]
        public int ProgressNotesId { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
