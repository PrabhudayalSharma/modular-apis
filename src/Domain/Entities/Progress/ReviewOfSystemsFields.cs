using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("ReviewOfSystemsFields", Schema = "prog")]
    public class ReviewOfSystemsFields : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReviewOfSystemsFieldsId { get; set; }

        [MaxLength(50)]
        [Required]
        public string FieldCode { get; set; } = string.Empty;

        [MaxLength(50)]
        [Required]
        public string FieldName { get; set; } = string.Empty;
    }
}
