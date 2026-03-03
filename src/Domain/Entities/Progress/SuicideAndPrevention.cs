using Domain.Common;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("SuicideAndPrevention", Schema = "prog")]
    public class SuicideAndPrevention : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SuicideAndPreventionId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        [MaxLength(50)]
        [Required]
        public string SectionCode { get; set; } = string.Empty;
        public string SectionData { get; set; }

        [Required]
        public int ProgressNotesId { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
