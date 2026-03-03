using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("ExaminationType", Schema = "prog")]
    public class ExaminationType : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ExaminationTypeId { get; set; }

        [ForeignKey("MentalStatusExamination_MentalStatusExaminationId")]
        [Required]
        public int MentalStatusExaminationId { get; set; }

        [MaxLength(50)]
        [Required]
        public string MentalTypeName { get; set; } = string.Empty;

        public MentalStatusExamination MentalStatusExamination_MentalStatusExaminationId { get; set; }
    }
}
