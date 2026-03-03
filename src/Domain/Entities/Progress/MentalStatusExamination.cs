using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("MentalStatusExamination", Schema = "prog")]
    public class MentalStatusExamination : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MentalStatusExaminationId { get; set; }

        [MaxLength(50)]
        [Required]
        public string TypeName { get; set; } = string.Empty;
    }
}
