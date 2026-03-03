using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Progress
{
    [Table("MasterLabsTestType", Schema = "prog")]
    public class MasterLabsTestType : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TestTypeId { get; set; }

        [MaxLength(50)]
        [Required]
        public string TestTypeName { get; set; } = string.Empty;
        public int? OrganizationId { get; set; }
    }
}
