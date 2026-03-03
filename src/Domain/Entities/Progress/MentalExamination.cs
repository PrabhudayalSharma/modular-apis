using Domain.Common;
using Domain.Entities.Patient;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("MentalExamination", Schema = "prog")]
    public class MentalExamination : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MentalExaminationId { get; set; }

        [ForeignKey("ClientInfo_ClientId")]
        [Required]
        public int ClientId { get; set; }

        [MaxLength(100)]
        [Required]
        public string SectionCode { get; set; } = string.Empty;
        public string SectionData { get; set; }

        [MaxLength(100)]
        public string WLN { get; set; }

        [Required]
        public int ProgressNotesId { get; set; }

        public ClientInfo ClientInfo_ClientId { get; set; }
    }
}
