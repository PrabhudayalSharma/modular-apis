using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("FieldSetup", Schema = "prog")]
    public class FieldSetup : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FieldSetupId { get; set; }

        [MaxLength(100)]
        [Required]
        public string FieldCode { get; set; } = string.Empty;

        [MaxLength(100)]
        [Required]
        public string FieldName { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string DataType { get; set; } = string.Empty;
    }
}
