using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("MentalType", Schema = "prog")]
    public class MentalType : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MentalTypeId { get; set; }

        [ForeignKey("ExaminationType_ExaminationTypeId")]
        public int? ExaminationTypeId { get; set; }

        [MaxLength(50)]
        [Required]
        public string Name { get; set; } = string.Empty;

        public ExaminationType ExaminationType_ExaminationTypeId { get; set; }
    }
}
