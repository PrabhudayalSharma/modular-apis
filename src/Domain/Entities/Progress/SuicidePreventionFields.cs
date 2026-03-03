using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("SuicidePreventionFields", Schema = "prog")]
    public class SuicidePreventionFields : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SuicidePreventionFieldsId { get; set; }

        [MaxLength(50)]
        [Required]
        public string FieldCode { get; set; } = string.Empty;

        [MaxLength(100)]
        [Required]
        public string FieldName { get; set; } = string.Empty;

        [MaxLength(100)]
        [Required]
        public string Datatype { get; set; } = string.Empty;
    }
}
