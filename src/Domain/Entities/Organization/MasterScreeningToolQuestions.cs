using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("MasterScreeningToolQuestions", Schema = "org")]
    public class MasterScreeningToolQuestions : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ScreeningToolQuestionId { get; set; }

        [Required]
        public int TypeId { get; set; }

        [Required]
        public string Question { get; set; } = string.Empty;
    }
}
