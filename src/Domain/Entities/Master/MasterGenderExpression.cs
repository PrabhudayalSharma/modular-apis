using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Master
{
    [Table("MasterGenderExpression", Schema = "mst")]
    public class MasterGenderExpression : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GenderExpressionId { get; set; }

        [MaxLength(50)]
        public string GenderExpressionName { get; set; }
        public int? OrganizationId { get; set; }
    }
}
