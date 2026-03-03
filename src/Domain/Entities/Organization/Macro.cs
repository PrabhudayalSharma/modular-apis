using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Organization
{
    [Table("Macro", Schema = "org")]
    public class Macro : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MacroId { get; set; }

        [MaxLength(200)]
        public string MacroName { get; set; }
        public string MacroDesc { get; set; }
    }
}
